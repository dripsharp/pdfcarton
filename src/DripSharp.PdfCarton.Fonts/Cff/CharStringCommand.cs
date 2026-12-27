// Mechanically translated from: org/apache/fontbox/cff/CharStringCommand.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class CharStringCommand {
    const int EscapeByte = 12;

    static readonly CharStringCommand Unknown = new CharStringCommand(null, null);

    // Indexed by the number of the keyword; null where there is none.
    static readonly CharStringCommand[] Commands = CreateCommands();

    public static readonly CharStringCommand CommandClosepath = Get(Cff.Type1KeyWord.Closepath);

    public static readonly CharStringCommand CommandRlineto = Get(Cff.Type1KeyWord.Rlineto);

    public static readonly CharStringCommand CommandHlineto = Get(Cff.Type1KeyWord.Hlineto);

    public static readonly CharStringCommand CommandVlineto = Get(Cff.Type1KeyWord.Vlineto);

    public static readonly CharStringCommand CommandRrcurveto = Get(Cff.Type1KeyWord.Rrcurveto);

    public static readonly CharStringCommand CommandHsbw = Get(Cff.Type1KeyWord.Hsbw);

    public static readonly CharStringCommand CommandCallothersubr = Get(Cff.Type1KeyWord.Callothersubr);

    public static readonly CharStringCommand CommandDiv = Get(Cff.Type1KeyWord.Div);

    CharStringCommand(Type1KeyWord? type1KeyWord, Type2KeyWord? type2KeyWord) {
        Type1KeyWord = type1KeyWord;
        Type2KeyWord = type2KeyWord;
    }

    /// <summary>The Type 1 meaning of the command; null if it has none.</summary>
    public Type1KeyWord? Type1KeyWord { get; }

    /// <summary>The Type 2 meaning of the command; null if it has none.</summary>
    public Type2KeyWord? Type2KeyWord { get; }

    static CharStringCommand[] CreateCommands() {
        var commands = new CharStringCommand[(EscapeByte << 4) + 38];
        for (var i = 0; i < commands.Length; i++) {
            Type1KeyWord? type1 = Enum.IsDefined(typeof(Type1KeyWord), i) ? (Type1KeyWord)i : null;
            Type2KeyWord? type2 = Enum.IsDefined(typeof(Type2KeyWord), i) ? (Type2KeyWord)i : null;
            if (type1 != null || type2 != null) {
                commands[i] = new CharStringCommand(type1, type2);
            }
        }
        return commands;
    }

    static CharStringCommand Get(Type1KeyWord keyWord) => GetInstance((int)keyWord);

    public static CharStringCommand GetInstance(int b0) =>
        (uint)b0 < (uint)Commands.Length ? Commands[b0] ?? Unknown : Unknown;

    public static CharStringCommand GetInstance(int b0, int b1) =>
        b0 == EscapeByte && b1 >= 0 ? GetInstance((b0 << 4) + b1) : Unknown;

    public static CharStringCommand GetInstance(int[] values) => values.Length switch {
        1 => GetInstance(values[0]),
        2 => GetInstance(values[0], values[1]),
        _ => Unknown,
    };

    public override string ToString() {
        var name = Type2KeyWord?.ToString() ?? Type1KeyWord?.ToString();
        return $"{name?.ToUpperInvariant() ?? "unknown command"}|";
    }

    public override int GetHashCode() => ((int?)Type1KeyWord ?? 0) * 31 + ((int?)Type2KeyWord ?? 0);

    public override bool Equals(object other) => other is CharStringCommand that
        && that.Type1KeyWord == Type1KeyWord
        && that.Type2KeyWord == Type2KeyWord;
}

// Commands of two bytes, 12 and n, have the number (12 << 4) + n.
public enum Type2KeyWord {
    Hstem = 1,
    Vstem = 3,
    Vmoveto = 4,
    Rlineto = 5,
    Hlineto = 6,
    Vlineto = 7,
    Rrcurveto = 8,
    Callsubr = 10,
    Ret = 11,
    Escape = 12,
    And = (12 << 4) + 3,
    Or = (12 << 4) + 4,
    Not = (12 << 4) + 5,
    Abs = (12 << 4) + 9,
    Add = (12 << 4) + 10,
    Sub = (12 << 4) + 11,
    Div = (12 << 4) + 12,
    Neg = (12 << 4) + 14,
    Eq = (12 << 4) + 15,
    Drop = (12 << 4) + 18,
    Put = (12 << 4) + 20,
    Get = (12 << 4) + 21,
    Ifelse = (12 << 4) + 22,
    Random = (12 << 4) + 23,
    Mul = (12 << 4) + 24,
    Sqrt = (12 << 4) + 26,
    Dup = (12 << 4) + 27,
    Exch = (12 << 4) + 28,
    Index = (12 << 4) + 29,
    Roll = (12 << 4) + 30,
    Hflex = (12 << 4) + 34,
    Flex = (12 << 4) + 35,
    Hflex1 = (12 << 4) + 36,
    Flex1 = (12 << 4) + 37,
    Endchar = 14,
    Hstemhm = 18,
    Hintmask = 19,
    Cntrmask = 20,
    Rmoveto = 21,
    Hmoveto = 22,
    Vstemhm = 23,
    Rcurveline = 24,
    Rlinecurve = 25,
    Vvcurveto = 26,
    Hhcurveto = 27,
    Shortint = 28,
    Callgsubr = 29,
    Vhcurveto = 30,
    Hvcurveto = 31,
}

public enum Type1KeyWord {
    Hstem = 1,
    Vstem = 3,
    Vmoveto = 4,
    Rlineto = 5,
    Hlineto = 6,
    Vlineto = 7,
    Rrcurveto = 8,
    Closepath = 9,
    Callsubr = 10,
    Ret = 11,
    Escape = 12,
    Dotsection = (12 << 4) + 0,
    Vstem3 = (12 << 4) + 1,
    Hstem3 = (12 << 4) + 2,
    Seac = (12 << 4) + 6,
    Sbw = (12 << 4) + 7,
    Div = (12 << 4) + 12,
    Callothersubr = (12 << 4) + 16,
    Pop = (12 << 4) + 17,
    Setcurrentpoint = (12 << 4) + 33,
    Hsbw = 13,
    Endchar = 14,
    Rmoveto = 21,
    Hmoveto = 22,
    Vhcurveto = 30,
    Hvcurveto = 31,
}
