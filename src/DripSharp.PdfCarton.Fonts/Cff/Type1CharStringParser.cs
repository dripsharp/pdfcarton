// Mechanically translated from: org/apache/fontbox/cff/Type1CharStringParser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class Type1CharStringParser {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(Type1CharStringParser));

    const int CALLSUBR = 10;

    const int TWO_BYTE = 12;

    const int CALLOTHERSUBR = 16;

    const int POP = 17;

    readonly string fontName = null;

    string currentGlyph = null;

    // Subroutines that call others twice can double the work at every level.
    internal const int MaxSteps = 1000000;

    int steps;

    public Type1CharStringParser(string fontName) {
        this.fontName = fontName;
    }

    public virtual IList<object> Parse(byte[] bytes, IList<byte[]> subrs, string glyphName) {
        this.currentGlyph = glyphName;
        this.steps = 0;
        try {
            return Parse(bytes, subrs, new List<object>());
        } catch (Exception e) when (ExceptionFilters.ShouldWrap(e)) {
            throw new IOException(
                $"Damaged charstring of glyph {glyphName} in font {this.fontName}",
                e
            );
        }
    }

    IList<object> Parse(byte[] bytes, IList<byte[]> subrs, IList<object> sequence) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        IDataInput input = new DataInputByteArray(bytes);
        while (input.HasRemaining) {
            if (++this.steps > MaxSteps) {
                throw new IOException("Charstring is too long");
            }
            var b0 = input.ReadUnsignedByte();
            if (b0 == CALLSUBR) {
                ProcessCallSubr(subrs, sequence);
            } else {
                if (b0 == TWO_BYTE && input.PeekUnsignedByte(0) == CALLOTHERSUBR) {
                    ProcessCallOtherSubr(input, sequence);
                } else {
                    if (b0 >= 0 && b0 <= 31) {
                        sequence.Add(ReadCommand(input, b0));
                    } else {
                        if (b0 >= 32 && b0 <= 255) {
                            sequence.Add(ReadNumber(input, b0).Value);
                        } else {
                            throw new ArgumentException();
                        }
                    }
                }
            }
        }
        return sequence;
    }

    void ProcessCallSubr(IList<byte[]> subrs, IList<object> sequence) {
        var obj = JavaCompat.ListRemove(sequence, sequence.Count - 1);
        if (obj is not int) {
            LOG.LogWarning(
                "Parameter {Obj} for CALLSUBR is ignored, integer expected in glyph '{CurrentGlyph}' of font {FontName}",
                obj,
                this.currentGlyph,
                this.fontName
            );
            return;
        }
        var operand = (int)obj;
        if (operand >= 0 && operand < subrs.Count) {
            var subrBytes = subrs[operand];
            Parse(subrBytes, subrs, sequence);
            var lastItem = sequence[sequence.Count - 1];
            if (lastItem is CharStringCommand
                && Type1KeyWord.Ret == ((CharStringCommand)lastItem).Type1KeyWord
            ) {
                JavaCompat.ListRemove(sequence, sequence.Count - 1);
            }
        } else {
            LOG.LogWarning(
                "CALLSUBR is ignored, operand: {Operand}, subrs.size(): {Subrs} in glyph '{CurrentGlyph}' of font {FontName}",
                operand,
                subrs.Count,
                this.currentGlyph,
                this.fontName
            );
            while (sequence.Count > 0 && sequence[sequence.Count - 1] is int) {
                JavaCompat.ListRemove(sequence, sequence.Count - 1);
            }
        }
    }

    void ProcessCallOtherSubr(IDataInput input, IList<object> sequence) {
        input.ReadByte();
        var othersubrNum = ((int?)JavaCompat.ListRemove(sequence, sequence.Count - 1)).Value;
        var numArgs = ((int?)JavaCompat.ListRemove(sequence, sequence.Count - 1)).Value;
        var results = new JavaDeque<int>();
        switch (othersubrNum) {
            case 0:
                JavaCompat.DequePush(results, RemoveInteger(sequence).Value);
                JavaCompat.DequePush(results, RemoveInteger(sequence).Value);
                JavaCompat.ListRemove(sequence, sequence.Count - 1);
                sequence.Add(0);
                sequence.Add(CharStringCommand.CommandCallothersubr);
                break;
            case 1:
                sequence.Add(1);
                sequence.Add(CharStringCommand.CommandCallothersubr);
                break;
            case 3:
                JavaCompat.DequePush(results, RemoveInteger(sequence).Value);
                break;
            default:
                for (int i = 0; i < numArgs; i++) {
                    JavaCompat.DequePush(results, RemoveInteger(sequence).Value);
                }
                break;
        }
        while (input.PeekUnsignedByte(0) == TWO_BYTE && input.PeekUnsignedByte(1) == POP) {
            input.ReadByte();
            input.ReadByte();
            sequence.Add(results.Pop());
        }
        if (results.Count > 0) {
            LOG.LogWarning(
                "Value left on the PostScript stack in glyph {CurrentGlyph} of font {FontName}",
                this.currentGlyph,
                this.fontName
            );
        }
    }

    static int? RemoveInteger(IList<object> sequence) {
        var item = JavaCompat.ListRemove(sequence, sequence.Count - 1);
        if (item is int) {
            return (int?)item;
        }
        var command = (CharStringCommand)item;
        if (Type1KeyWord.Div == command.Type1KeyWord) {
            var a = ((int?)JavaCompat.ListRemove(sequence, sequence.Count - 1)).Value;
            var b = ((int?)JavaCompat.ListRemove(sequence, sequence.Count - 1)).Value;
            return JavaCompat.IntegralDivide(b, a);
        }
        throw new IOException($"Unexpected char string command: {command.Type1KeyWord}");
    }

    CharStringCommand ReadCommand(IDataInput input, int b0) {
        if (b0 == 12) {
            var b1 = input.ReadUnsignedByte();
            return CharStringCommand.GetInstance(b0, b1);
        }
        return CharStringCommand.GetInstance(b0);
    }

    int? ReadNumber(IDataInput input, int b0) {
        if (b0 >= 32 && b0 <= 246) {
            return b0 - 139;
        } else {
            if (b0 >= 247 && b0 <= 250) {
                var b1 = input.ReadUnsignedByte();
                return (b0 - 247) * 256 + b1 + 108;
            } else {
                if (b0 >= 251 && b0 <= 254) {
                    var b1 = input.ReadUnsignedByte();
                    return -(b0 - 251) * 256 - b1 - 108;
                } else {
                    if (b0 == 255) {
                        return input.ReadInt();
                    } else {
                        throw new ArgumentException();
                    }
                }
            }
        }
    }
}
