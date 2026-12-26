// Mechanically translated from: org/apache/fontbox/cff/Type2CharStringParser.java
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

namespace DripSharp.PdfCarton.Fonts.Cff;

public class Type2CharStringParser {
    static readonly int CALLSUBR = CharStringCommand.Key.Callsubr.HashValue;

    static readonly int CALLGSUBR = CharStringCommand.Key.Callgsubr.HashValue;

    static readonly int HINTMASK = CharStringCommand.Key.Hintmask.HashValue;

    static readonly int CNTRMASK = CharStringCommand.Key.Cntrmask.HashValue;

    readonly string fontName = null;

    public Type2CharStringParser(string fontName) {
        this.fontName = fontName;
    }

    public virtual IList<object> Parse(
        byte[] bytes,
        byte[][] globalSubrIndex,
        byte[][] localSubrIndex,
        string glyphName
    ) {
        var glyphData = new GlyphData(this);
        ParseSequence(bytes, globalSubrIndex, localSubrIndex, glyphData);
        return glyphData.sequence;
    }

    void ParseSequence(
        byte[] bytes,
        byte[][] globalSubrIndex,
        byte[][] localSubrIndex,
        GlyphData glyphData
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        DataInput input = new DataInputByteArray(bytes);
        while (input.HasRemaining) {
            if (++glyphData.steps > Type1CharStringParser.MaxSteps) {
                throw new IOException("Charstring is too long");
            }
            var b0 = input.ReadUnsignedByte();
            if (b0 == CALLSUBR) {
                ProcessCallSubr(globalSubrIndex, localSubrIndex, glyphData);
            } else {
                if (b0 == CALLGSUBR) {
                    ProcessCallGSubr(globalSubrIndex, localSubrIndex, glyphData);
                } else {
                    if (b0 == HINTMASK || b0 == CNTRMASK) {
                        glyphData.vstemCount += CountNumbers(glyphData.sequence) / 2;
                        var maskLength = GetMaskLength(glyphData.hstemCount, glyphData.vstemCount);
                        for (int i = 0; i < maskLength; i++) {
                            input.ReadUnsignedByte();
                        }
                        glyphData.sequence.Add(CharStringCommand.GetInstance(b0));
                    } else {
                        if ((b0 >= 0 && b0 <= 18) || (b0 >= 21 && b0 <= 27) || (b0 >= 29 && b0 <= 31)) {
                            glyphData.sequence.Add(ReadCommand(b0, input, glyphData));
                        } else {
                            if (b0 == 28 || (b0 >= 32 && b0 <= 255)) {
                                glyphData.sequence.Add(ReadNumber(b0, input));
                            } else {
                                throw new ArgumentException();
                            }
                        }
                    }
                }
            }
        }
    }

    byte[] GetSubrBytes(byte[][] subrIndex, GlyphData glyphData) {
        var subrNumber = CalculateSubrNumber(
            ((int?)JavaCompat.ListRemove(glyphData.sequence, glyphData.sequence.Count - 1)).Value,
            subrIndex.Length
        );
        return subrNumber < subrIndex.Length ? subrIndex[subrNumber] : (byte[])null;
    }

    void ProcessCallSubr(byte[][] globalSubrIndex, byte[][] localSubrIndex, GlyphData glyphData) {
        if (localSubrIndex != null && localSubrIndex.Length > 0) {
            var subrBytes = GetSubrBytes(localSubrIndex, glyphData);
            ProcessSubr(globalSubrIndex, localSubrIndex, subrBytes, glyphData);
        }
    }

    void ProcessCallGSubr(byte[][] globalSubrIndex, byte[][] localSubrIndex, GlyphData glyphData) {
        if (globalSubrIndex != null && globalSubrIndex.Length > 0) {
            var subrBytes = GetSubrBytes(globalSubrIndex, glyphData);
            ProcessSubr(globalSubrIndex, localSubrIndex, subrBytes, glyphData);
        }
    }

    void ProcessSubr(
        byte[][] globalSubrIndex,
        byte[][] localSubrIndex,
        byte[] subrBytes,
        GlyphData glyphData
    ) {
        ParseSequence(subrBytes, globalSubrIndex, localSubrIndex, glyphData);
        var lastItem = glyphData.sequence[glyphData.sequence.Count - 1];
        if (lastItem is CharStringCommand
            && Type2KeyWord.Ret == ((CharStringCommand)lastItem).Type2KeyWord
        ) {
            JavaCompat.ListRemove(glyphData.sequence, glyphData.sequence.Count - 1);
        }
    }

    int CalculateSubrNumber(int operand, int subrIndexlength) {
        if (subrIndexlength < 1240) {
            return 107 + operand;
        }
        if (subrIndexlength < 33900) {
            return 1131 + operand;
        }
        return 32768 + operand;
    }

    CharStringCommand ReadCommand(int b0, DataInput input, GlyphData glyphData) {
        switch (b0) {
            case var __case_171_14_0 when __case_171_14_0 == 1:
            case var __case_172_14_0 when __case_172_14_0 == 18:
                glyphData.hstemCount += CountNumbers(glyphData.sequence) / 2;
                return CharStringCommand.GetInstance(b0);
            case var __case_175_14_0 when __case_175_14_0 == 3:
            case var __case_176_14_0 when __case_176_14_0 == 23:
                glyphData.vstemCount += CountNumbers(glyphData.sequence) / 2;
                return CharStringCommand.GetInstance(b0);
            case var __case_179_14_0 when __case_179_14_0 == 12:
                return CharStringCommand.GetInstance(b0, input.ReadUnsignedByte());
            default:
                return CharStringCommand.GetInstance(b0);
        }
    }

    IConvertible ReadNumber(int b0, DataInput input) {
        if (b0 == 28) {
            return (int)input.ReadShort();
        }
        if (b0 >= 32 && b0 <= 246) {
            return b0 - 139;
        }
        if (b0 >= 247 && b0 <= 250) {
            var b1 = input.ReadUnsignedByte();
            return (b0 - 247) * 256 + b1 + 108;
        }
        if (b0 >= 251 && b0 <= 254) {
            var b1 = input.ReadUnsignedByte();
            return -(b0 - 251) * 256 - b1 - 108;
        }
        if (b0 == 255) {
            var value = input.ReadShort();
            var fraction = input.ReadUnsignedShort() / 65535.0D;
            return value + fraction;
        }
        throw new ArgumentException();
    }

    int GetMaskLength(int hstemCount, int vstemCount) {
        var hintCount = hstemCount + vstemCount;
        var length = hintCount / 8;
        if ((hintCount % 8) > 0) {
            length++;
        }
        return length;
    }

    int CountNumbers(IList<object> sequence) {
        int count = 0;
        for (int i = sequence.Count - 1; i > -1; i--) {
            if (sequence[i] is not IConvertible) {
                return count;
            }
            count++;
        }
        return count;
    }

    public override string ToString() {
        return this.fontName;
    }

    internal class GlyphData {
        internal readonly IList<object> sequence = new List<object>();

        internal int hstemCount = 0;

        internal int vstemCount = 0;

        internal int steps = 0;

        internal GlyphData(Type2CharStringParser __outer) {
            this.outer = __outer;
        }

        readonly Type2CharStringParser outer;
    }
}
