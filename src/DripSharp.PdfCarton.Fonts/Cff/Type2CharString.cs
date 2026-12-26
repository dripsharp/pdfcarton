// Mechanically translated from: org/apache/fontbox/cff/Type2CharString.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class Type2CharString : Type1CharString {
    float defWidthX;

    float nominalWidthX;

    int pathCount;

    readonly int gid = default;

    public Type2CharString(
        IType1CharStringReader font,
        string fontName,
        string glyphName,
        int gid,
        IList<object> sequence,
        int defaultWidthX,
        int nomWidthX
    )
        : base(font, fontName, glyphName) {
        this.defWidthX = 0;
        this.nominalWidthX = 0;
        this.pathCount = 0;

        this.gid = gid;
        this.defWidthX = defaultWidthX;
        this.nominalWidthX = nomWidthX;
        ConvertType1ToType2(sequence);
    }

    public virtual int GID => this.gid;

    void ConvertType1ToType2(IList<object> sequence) {
        this.pathCount = 0;
        IList<object> newSequence = new List<object>(sequence.Count);
        for (int i = 0; i < sequence.Count; ++i) {
            if (CharStringCommand.CommandDiv.Equals(sequence[i]) && i >= 2) {
                var num = sequence[i - 2];
                var den = sequence[i - 1];
                if (num is IConvertible && den is IConvertible) {
                    var f = Convert.ToSingle((IConvertible)num, CultureInfo.InvariantCulture)
                        / Convert.ToSingle((IConvertible)den, CultureInfo.InvariantCulture);
                    JavaCompat.ListRemove(newSequence, newSequence.Count - 1);
                    JavaCompat.ListRemove(newSequence, newSequence.Count - 1);
                    newSequence.Add(f);
                } else {
                    newSequence.Add(sequence[i]);
                }
            } else {
                newSequence.Add(sequence[i]);
            }
        }
        IList<IConvertible> numbers = new List<IConvertible>();
        JavaCompat.ForEach(
            newSequence,
            (obj) => {
                if (obj is CharStringCommand) {
                    var results = ConvertType2Command(numbers, (CharStringCommand)obj);
                    numbers.Clear();
                    JavaCompat.AddAll(numbers, results);
                } else {
                    numbers.Add((IConvertible)obj);
                }
            }
        );
    }

    IList<IConvertible> ConvertType2Command(
        IList<IConvertible> numbers,
        CharStringCommand command
    ) {
        var type2KeyWord = command.Type2KeyWord;
        if (type2KeyWord == null) {
            AddCommand(numbers, command);
            return Array.Empty<IConvertible>();
        }
        switch (type2KeyWord) {
            case Type2KeyWord.Hstem:
            case Type2KeyWord.Hstemhm:
            case Type2KeyWord.Vstem:
            case Type2KeyWord.Vstemhm:
            case Type2KeyWord.Hintmask:
            case Type2KeyWord.Cntrmask:
                numbers = ClearStack(numbers, (numbers.Count % 2) != 0);
                ExpandStemHints(
                    numbers,
                    type2KeyWord == Type2KeyWord.Hstem || type2KeyWord == Type2KeyWord.Hstemhm
                );
                break;
            case Type2KeyWord.Hmoveto:
            case Type2KeyWord.Vmoveto:
                numbers = ClearStack(numbers, numbers.Count > 1);
                MarkPath();
                AddCommand(numbers, command);
                break;
            case Type2KeyWord.Rlineto:
                AddCommandList(Split(numbers, 2), command);
                break;
            case Type2KeyWord.Hlineto:
            case Type2KeyWord.Vlineto:
                AddAlternatingLine(numbers, type2KeyWord == Type2KeyWord.Hlineto);
                break;
            case Type2KeyWord.Rrcurveto:
                AddCommandList(Split(numbers, 6), command);
                break;
            case Type2KeyWord.Endchar:
                numbers = ClearStack(numbers, numbers.Count == 5 || numbers.Count == 1);
                CloseCharString2Path();
                if (numbers.Count == 4) {
                    JavaCompat.ListAdd(numbers, 0, 0);
                    AddCommand(numbers, CharStringCommand.GetInstance(12, 6));
                } else {
                    AddCommand(numbers, command);
                }
                break;
            case Type2KeyWord.Rmoveto:
                numbers = ClearStack(numbers, numbers.Count > 2);
                MarkPath();
                AddCommand(numbers, command);
                break;
            case Type2KeyWord.Hvcurveto:
            case Type2KeyWord.Vhcurveto:
                AddAlternatingCurve(numbers, type2KeyWord == Type2KeyWord.Hvcurveto);
                break;
            case Type2KeyWord.Hflex:
                if (numbers.Count >= 7) {
                    var first =
                        JavaCompat.AsList(numbers[0], 0, numbers[1], numbers[2], numbers[3], 0);
                    var second = JavaCompat.AsList(
                        numbers[4],
                        0,
                        numbers[5],
                        -Convert.ToSingle(numbers[2], CultureInfo.InvariantCulture),
                        numbers[6],
                        0
                    );
                    AddCommandList(
                        JavaCompat.AsList(first, second),
                        CharStringCommand.CommandRrcurveto
                    );
                }
                break;
            case Type2KeyWord.Flex: {
                var first = JavaCompat.SubList(numbers, 0, 6);
                var second = JavaCompat.SubList(numbers, 6, 12);
                AddCommandList(
                    JavaCompat.AsList(first, second),
                    CharStringCommand.CommandRrcurveto
                );
                break;
            }
            case Type2KeyWord.Hflex1:
                if (numbers.Count >= 9) {
                    var first = JavaCompat.AsList(
                        numbers[0],
                        numbers[1],
                        numbers[2],
                        numbers[3],
                        numbers[4],
                        0
                    );
                    var second =
                        JavaCompat.AsList(numbers[5], 0, numbers[6], numbers[7], numbers[8], 0);
                    AddCommandList(
                        JavaCompat.AsList(first, second),
                        CharStringCommand.CommandRrcurveto
                    );
                }
                break;
            case Type2KeyWord.Flex1: {
                int dx = 0;
                int dy = 0;
                for (int i = 0; i < 5; i++) {
                    dx += JavaCompat.NumberIntValue(numbers[i * 2]);
                    dy += JavaCompat.NumberIntValue(numbers[i * 2 + 1]);
                }
                var first = JavaCompat.SubList(numbers, 0, 6);
                var dxIsBigger = Math.Abs(dx) > Math.Abs(dy);
                var second = JavaCompat.AsList(
                    numbers[6],
                    numbers[7],
                    numbers[8],
                    numbers[9],
                    dxIsBigger ? numbers[10] : (IConvertible)(-dx),
                    dxIsBigger ? (IConvertible)(-dy) : numbers[10]
                );
                AddCommandList(
                    JavaCompat.AsList(first, second),
                    CharStringCommand.CommandRrcurveto
                );
                break;
            }
            case Type2KeyWord.Rcurveline:
                if (numbers.Count >= 2) {
                    AddCommandList(
                        Split(JavaCompat.SubList(numbers, 0, numbers.Count - 2), 6),
                        CharStringCommand.CommandRrcurveto
                    );
                    AddCommand(
                        JavaCompat.SubList(numbers, numbers.Count - 2, numbers.Count),
                        CharStringCommand.CommandRlineto
                    );
                }
                break;
            case Type2KeyWord.Rlinecurve:
                if (numbers.Count >= 6) {
                    AddCommandList(
                        Split(JavaCompat.SubList(numbers, 0, numbers.Count - 6), 2),
                        CharStringCommand.CommandRlineto
                    );
                    AddCommand(
                        JavaCompat.SubList(numbers, numbers.Count - 6, numbers.Count),
                        CharStringCommand.CommandRrcurveto
                    );
                }
                break;
            case Type2KeyWord.Hhcurveto:
            case Type2KeyWord.Vvcurveto:
                AddCurve(numbers, type2KeyWord == Type2KeyWord.Hhcurveto);
                break;
            default:
                AddCommand(numbers, command);
                break;
        }
        return Array.Empty<IConvertible>();
    }

    IList<IConvertible> ClearStack(IList<IConvertible> numbers, bool flag) {
        if (IsSequenceEmpty) {
            if (flag) {
                AddCommand(
                    JavaCompat.AsList<IConvertible>(
                        0,
                        Convert.ToSingle(numbers[0], CultureInfo.InvariantCulture)
                            + this.nominalWidthX
                    ),
                    CharStringCommand.CommandHsbw
                );
                numbers = JavaCompat.SubList(numbers, 1, numbers.Count);
            } else {
                AddCommand(
                    JavaCompat.AsList<IConvertible>(0, this.defWidthX),
                    CharStringCommand.CommandHsbw
                );
            }
        }
        return numbers;
    }

    void ExpandStemHints(IList<IConvertible> numbers, bool horizontal) { }

    void MarkPath() {
        if (this.pathCount > 0) {
            CloseCharString2Path();
        }
        this.pathCount++;
    }

    void CloseCharString2Path() {
        CharStringCommand command =
            this.pathCount > 0 ? (CharStringCommand)LastSequenceEntry : (CharStringCommand)null;
        if (command != null && command.Type1KeyWord != Type1KeyWord.Closepath) {
            AddCommand(Array.Empty<IConvertible>(), CharStringCommand.CommandClosepath);
        }
    }

    void AddAlternatingLine(IList<IConvertible> numbers, bool horizontal) {
        while (numbers.Count > 0) {
            AddCommand(
                JavaCompat.SubList(numbers, 0, 1),
                horizontal ? CharStringCommand.CommandHlineto : CharStringCommand.CommandVlineto
            );
            numbers = JavaCompat.SubList(numbers, 1, numbers.Count);
            horizontal = !horizontal;
        }
    }

    void AddAlternatingCurve(IList<IConvertible> numbers, bool horizontal) {
        while (numbers.Count >= 4) {
            var last = numbers.Count == 5;
            if (horizontal) {
                AddCommand(
                    JavaCompat.AsList(
                        numbers[0],
                        0,
                        numbers[1],
                        numbers[2],
                        last ? numbers[4] : (IConvertible)0,
                        numbers[3]
                    ),
                    CharStringCommand.CommandRrcurveto
                );
            } else {
                AddCommand(
                    JavaCompat.AsList(
                        0,
                        numbers[0],
                        numbers[1],
                        numbers[2],
                        numbers[3],
                        last ? numbers[4] : (IConvertible)0
                    ),
                    CharStringCommand.CommandRrcurveto
                );
            }
            numbers = JavaCompat.SubList(numbers, last ? 5 : 4, numbers.Count);
            horizontal = !horizontal;
        }
    }

    void AddCurve(IList<IConvertible> numbers, bool horizontal) {
        while (numbers.Count >= 4) {
            var first = (numbers.Count % 4) == 1;
            if (horizontal) {
                AddCommand(
                    JavaCompat.AsList(
                        numbers[first ? 1 : 0],
                        first ? numbers[0] : (IConvertible)0,
                        numbers[first ? 2 : 1],
                        numbers[first ? 3 : 2],
                        numbers[first ? 4 : 3],
                        0
                    ),
                    CharStringCommand.CommandRrcurveto
                );
            } else {
                AddCommand(
                    JavaCompat.AsList(
                        first ? numbers[0] : (IConvertible)0,
                        numbers[first ? 1 : 0],
                        numbers[first ? 2 : 1],
                        numbers[first ? 3 : 2],
                        0,
                        numbers[first ? 4 : 3]
                    ),
                    CharStringCommand.CommandRrcurveto
                );
            }
            numbers = JavaCompat.SubList(numbers, first ? 5 : 4, numbers.Count);
        }
    }

    void AddCommandList(IList<IList<IConvertible>> numbers, CharStringCommand command) {
        JavaCompat.ForEach(numbers, (ns) => AddCommand(ns, command));
    }

    static IList<IList<E>> Split<E>(IList<E> list, int size) {
        var listSize = JavaCompat.IntegralDivide(list.Count, size);
        IList<IList<E>> result = new List<IList<E>>(listSize);
        for (int i = 0; i < listSize; i++) {
            result.Add(JavaCompat.SubList(list, i * size, (i + 1) * size));
        }
        return result;
    }
}
