// Mechanically translated from: org/apache/fontbox/cff/CharStringCommand.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class CharStringCommand {
    readonly Type1KeyWord type1KeyWord = null;

    readonly Type2KeyWord type2KeyWord = null;

    static readonly IDictionary<int, CharStringCommand> CHAR_STRING_COMMANDS;

    public static readonly CharStringCommand CommandClosepath;

    public static readonly CharStringCommand CommandRlineto;

    public static readonly CharStringCommand CommandHlineto;

    public static readonly CharStringCommand CommandVlineto;

    public static readonly CharStringCommand CommandRrcurveto;

    public static readonly CharStringCommand CommandHsbw;

    public static readonly CharStringCommand CommandCallothersubr;

    public static readonly CharStringCommand CommandDiv;

    const int KEY_UNKNOWN = 99;

    static readonly CharStringCommand COMMAND_UNKNOWN;

    static IDictionary<int, CharStringCommand> CreateMap() {
        IDictionary<int, CharStringCommand> charStringCommandMap =
            JavaCompat.NewJavaDictionary<int, CharStringCommand>();
        charStringCommandMap[Key.Hstem.hashValue] = new CharStringCommand(Key.Hstem);
        charStringCommandMap[Key.Vstem.hashValue] = new CharStringCommand(Key.Vstem);
        charStringCommandMap[Key.Vmoveto.hashValue] = new CharStringCommand(Key.Vmoveto);
        charStringCommandMap[Key.Rlineto.hashValue] = new CharStringCommand(Key.Rlineto);
        charStringCommandMap[Key.Hlineto.hashValue] = new CharStringCommand(Key.Hlineto);
        charStringCommandMap[Key.Vlineto.hashValue] = new CharStringCommand(Key.Vlineto);
        charStringCommandMap[Key.Rrcurveto.hashValue] = new CharStringCommand(Key.Rrcurveto);
        charStringCommandMap[Key.Closepath.hashValue] = new CharStringCommand(Key.Closepath);
        charStringCommandMap[Key.Callsubr.hashValue] = new CharStringCommand(Key.Callsubr);
        charStringCommandMap[Key.Ret.hashValue] = new CharStringCommand(Key.Ret);
        charStringCommandMap[Key.Escape.hashValue] = new CharStringCommand(Key.Escape);
        charStringCommandMap[Key.Hsbw.hashValue] = new CharStringCommand(Key.Hsbw);
        charStringCommandMap[Key.Endchar.hashValue] = new CharStringCommand(Key.Endchar);
        charStringCommandMap[Key.Hstemhm.hashValue] = new CharStringCommand(Key.Hstemhm);
        charStringCommandMap[Key.Hintmask.hashValue] = new CharStringCommand(Key.Hintmask);
        charStringCommandMap[Key.Cntrmask.hashValue] = new CharStringCommand(Key.Cntrmask);
        charStringCommandMap[Key.Rmoveto.hashValue] = new CharStringCommand(Key.Rmoveto);
        charStringCommandMap[Key.Hmoveto.hashValue] = new CharStringCommand(Key.Hmoveto);
        charStringCommandMap[Key.Vstemhm.hashValue] = new CharStringCommand(Key.Vstemhm);
        charStringCommandMap[Key.Rcurveline.hashValue] = new CharStringCommand(Key.Rcurveline);
        charStringCommandMap[Key.Rlinecurve.hashValue] = new CharStringCommand(Key.Rlinecurve);
        charStringCommandMap[Key.Vvcurveto.hashValue] = new CharStringCommand(Key.Vvcurveto);
        charStringCommandMap[Key.Hhcurveto.hashValue] = new CharStringCommand(Key.Hhcurveto);
        charStringCommandMap[Key.Shortint.hashValue] = new CharStringCommand(Key.Shortint);
        charStringCommandMap[Key.Callgsubr.hashValue] = new CharStringCommand(Key.Callgsubr);
        charStringCommandMap[Key.Vhcurveto.hashValue] = new CharStringCommand(Key.Vhcurveto);
        charStringCommandMap[Key.Hvcurveto.hashValue] = new CharStringCommand(Key.Hvcurveto);
        charStringCommandMap[Key.Dotsection.hashValue] = new CharStringCommand(12, 0);
        charStringCommandMap[Key.Vstem3.hashValue] = new CharStringCommand(12, 1);
        charStringCommandMap[Key.Hstem3.hashValue] = new CharStringCommand(12, 2);
        charStringCommandMap[Key.And.hashValue] = new CharStringCommand(12, 3);
        charStringCommandMap[Key.Or.hashValue] = new CharStringCommand(12, 4);
        charStringCommandMap[Key.Not.hashValue] = new CharStringCommand(12, 5);
        charStringCommandMap[Key.Seac.hashValue] = new CharStringCommand(12, 6);
        charStringCommandMap[Key.Sbw.hashValue] = new CharStringCommand(12, 7);
        charStringCommandMap[Key.Abs.hashValue] = new CharStringCommand(12, 9);
        charStringCommandMap[Key.Add.hashValue] = new CharStringCommand(12, 10);
        charStringCommandMap[Key.Sub.hashValue] = new CharStringCommand(12, 11);
        charStringCommandMap[Key.Div.hashValue] = new CharStringCommand(12, 12);
        charStringCommandMap[Key.Neg.hashValue] = new CharStringCommand(12, 14);
        charStringCommandMap[Key.Eq.hashValue] = new CharStringCommand(12, 15);
        charStringCommandMap[Key.Callothersubr.hashValue] = new CharStringCommand(12, 16);
        charStringCommandMap[Key.Pop.hashValue] = new CharStringCommand(12, 17);
        charStringCommandMap[Key.Drop.hashValue] = new CharStringCommand(12, 18);
        charStringCommandMap[Key.Put.hashValue] = new CharStringCommand(12, 20);
        charStringCommandMap[Key.Get.hashValue] = new CharStringCommand(12, 21);
        charStringCommandMap[Key.Ifelse.hashValue] = new CharStringCommand(12, 22);
        charStringCommandMap[Key.Random.hashValue] = new CharStringCommand(12, 23);
        charStringCommandMap[Key.Mul.hashValue] = new CharStringCommand(12, 24);
        charStringCommandMap[Key.Sqrt.hashValue] = new CharStringCommand(12, 26);
        charStringCommandMap[Key.Dup.hashValue] = new CharStringCommand(12, 27);
        charStringCommandMap[Key.Exch.hashValue] = new CharStringCommand(12, 28);
        charStringCommandMap[Key.Index.hashValue] = new CharStringCommand(12, 29);
        charStringCommandMap[Key.Roll.hashValue] = new CharStringCommand(12, 30);
        charStringCommandMap[Key.Setcurrentpoint.hashValue] = new CharStringCommand(12, 33);
        charStringCommandMap[Key.Hflex.hashValue] = new CharStringCommand(12, 34);
        charStringCommandMap[Key.Flex.hashValue] = new CharStringCommand(12, 35);
        charStringCommandMap[Key.Hflex1.hashValue] = new CharStringCommand(12, 36);
        charStringCommandMap[Key.Flex1.hashValue] = new CharStringCommand(12, 37);
        return charStringCommandMap;
    }

    CharStringCommand(Key key) {
        this.type1KeyWord = Type1KeyWord.ValueOfKey(key.hashValue);
        this.type2KeyWord = Type2KeyWord.ValueOfKey(key.hashValue);
    }

    CharStringCommand(int b0, int b1) {
        this.type1KeyWord = Type1KeyWord.ValueOfKey(b0, b1);
        this.type2KeyWord = Type2KeyWord.ValueOfKey(b0, b1);
    }

    public static CharStringCommand GetInstance(int b0) {
        var command = JavaCompat.MapGet(CHAR_STRING_COMMANDS, b0);
        return command != null ? command : COMMAND_UNKNOWN;
    }

    public static CharStringCommand GetInstance(int b0, int b1) {
        var command = JavaCompat.MapGet(CHAR_STRING_COMMANDS, GetKeyHashValue(b0, b1));
        return command != null ? command : COMMAND_UNKNOWN;
    }

    public static CharStringCommand GetInstance(int[] values) {
        if (values.Length == 1) {
            return GetInstance(values[0]);
        } else {
            if (values.Length == 2) {
                return GetInstance(values[0], values[1]);
            }
        }
        return COMMAND_UNKNOWN;
    }

    static int GetKeyHashValue(int b0, int b1) {
        var type1Key = Type1KeyWord.ValueOfKey(b0, b1);
        if (type1Key != null) {
            return type1Key.key.hashValue;
        }
        var type2Key = Type2KeyWord.ValueOfKey(b0, b1);
        if (type2Key != null) {
            return type2Key.key.hashValue;
        }
        return KEY_UNKNOWN;
    }

    public virtual Type1KeyWord Type1KeyWord => this.type1KeyWord;

    public virtual Type2KeyWord Type2KeyWord => this.type2KeyWord;

    public override string ToString() {
        string str;
        if (this.type2KeyWord != null) {
            str = this.type2KeyWord.ToString();
        } else {
            if (this.type1KeyWord != null) {
                str = this.type1KeyWord.ToString();
            } else {
                str = "unknown command";
            }
        }
        return $"{str}|";
    }

    public override int GetHashCode() {
        return JavaCompat.Hash(this.type1KeyWord, this.type2KeyWord);
    }

    public override bool Equals(object @object) {
        if (@object == null || @object.GetType() != ((object)this).GetType()) {
            return false;
        }
        var that = (CharStringCommand)@object;
        return that.type1KeyWord == this.type1KeyWord && that.type2KeyWord == this.type2KeyWord;
    }

    public sealed class Key {
        [JavaEnumName("HSTEM")]
        [JavaEnumOrdinal(0)]
        public static readonly Key Hstem = new Key(1);

        [JavaEnumName("VSTEM")]
        [JavaEnumOrdinal(1)]
        public static readonly Key Vstem = new Key(3);

        [JavaEnumName("VMOVETO")]
        [JavaEnumOrdinal(2)]
        public static readonly Key Vmoveto = new Key(4);

        [JavaEnumName("RLINETO")]
        [JavaEnumOrdinal(3)]
        public static readonly Key Rlineto = new Key(5);

        [JavaEnumName("HLINETO")]
        [JavaEnumOrdinal(4)]
        public static readonly Key Hlineto = new Key(6);

        [JavaEnumName("VLINETO")]
        [JavaEnumOrdinal(5)]
        public static readonly Key Vlineto = new Key(7);

        [JavaEnumName("RRCURVETO")]
        [JavaEnumOrdinal(6)]
        public static readonly Key Rrcurveto = new Key(8);

        [JavaEnumName("CLOSEPATH")]
        [JavaEnumOrdinal(7)]
        public static readonly Key Closepath = new Key(9);

        [JavaEnumName("CALLSUBR")]
        [JavaEnumOrdinal(8)]
        public static readonly Key Callsubr = new Key(10);

        [JavaEnumName("RET")]
        [JavaEnumOrdinal(9)]
        public static readonly Key Ret = new Key(11);

        [JavaEnumName("ESCAPE")]
        [JavaEnumOrdinal(10)]
        public static readonly Key Escape = new Key(12);

        [JavaEnumName("DOTSECTION")]
        [JavaEnumOrdinal(11)]
        public static readonly Key Dotsection = new Key(12, 0);

        [JavaEnumName("VSTEM3")]
        [JavaEnumOrdinal(12)]
        public static readonly Key Vstem3 = new Key(12, 1);

        [JavaEnumName("HSTEM3")]
        [JavaEnumOrdinal(13)]
        public static readonly Key Hstem3 = new Key(12, 2);

        [JavaEnumName("AND")]
        [JavaEnumOrdinal(14)]
        public static readonly Key And = new Key(12, 3);

        [JavaEnumName("OR")]
        [JavaEnumOrdinal(15)]
        public static readonly Key Or = new Key(12, 4);

        [JavaEnumName("NOT")]
        [JavaEnumOrdinal(16)]
        public static readonly Key Not = new Key(12, 5);

        [JavaEnumName("SEAC")]
        [JavaEnumOrdinal(17)]
        public static readonly Key Seac = new Key(12, 6);

        [JavaEnumName("SBW")]
        [JavaEnumOrdinal(18)]
        public static readonly Key Sbw = new Key(12, 7);

        [JavaEnumName("ABS")]
        [JavaEnumOrdinal(19)]
        public static readonly Key Abs = new Key(12, 9);

        [JavaEnumName("ADD")]
        [JavaEnumOrdinal(20)]
        public static readonly Key Add = new Key(12, 10);

        [JavaEnumName("SUB")]
        [JavaEnumOrdinal(21)]
        public static readonly Key Sub = new Key(12, 11);

        [JavaEnumName("DIV")]
        [JavaEnumOrdinal(22)]
        public static readonly Key Div = new Key(12, 12);

        [JavaEnumName("NEG")]
        [JavaEnumOrdinal(23)]
        public static readonly Key Neg = new Key(12, 14);

        [JavaEnumName("EQ")]
        [JavaEnumOrdinal(24)]
        public static readonly Key Eq = new Key(12, 15);

        [JavaEnumName("CALLOTHERSUBR")]
        [JavaEnumOrdinal(25)]
        public static readonly Key Callothersubr = new Key(12, 16);

        [JavaEnumName("POP")]
        [JavaEnumOrdinal(26)]
        public static readonly Key Pop = new Key(12, 17);

        [JavaEnumName("DROP")]
        [JavaEnumOrdinal(27)]
        public static readonly Key Drop = new Key(12, 18);

        [JavaEnumName("PUT")]
        [JavaEnumOrdinal(28)]
        public static readonly Key Put = new Key(12, 20);

        [JavaEnumName("GET")]
        [JavaEnumOrdinal(29)]
        public static readonly Key Get = new Key(12, 21);

        [JavaEnumName("IFELSE")]
        [JavaEnumOrdinal(30)]
        public static readonly Key Ifelse = new Key(12, 22);

        [JavaEnumName("RANDOM")]
        [JavaEnumOrdinal(31)]
        public static readonly Key Random = new Key(12, 23);

        [JavaEnumName("MUL")]
        [JavaEnumOrdinal(32)]
        public static readonly Key Mul = new Key(12, 24);

        [JavaEnumName("SQRT")]
        [JavaEnumOrdinal(33)]
        public static readonly Key Sqrt = new Key(12, 26);

        [JavaEnumName("DUP")]
        [JavaEnumOrdinal(34)]
        public static readonly Key Dup = new Key(12, 27);

        [JavaEnumName("EXCH")]
        [JavaEnumOrdinal(35)]
        public static readonly Key Exch = new Key(12, 28);

        [JavaEnumName("INDEX")]
        [JavaEnumOrdinal(36)]
        public static readonly Key Index = new Key(12, 29);

        [JavaEnumName("ROLL")]
        [JavaEnumOrdinal(37)]
        public static readonly Key Roll = new Key(12, 30);

        [JavaEnumName("SETCURRENTPOINT")]
        [JavaEnumOrdinal(38)]
        public static readonly Key Setcurrentpoint = new Key(12, 33);

        [JavaEnumName("HFLEX")]
        [JavaEnumOrdinal(39)]
        public static readonly Key Hflex = new Key(12, 34);

        [JavaEnumName("FLEX")]
        [JavaEnumOrdinal(40)]
        public static readonly Key Flex = new Key(12, 35);

        [JavaEnumName("HFLEX1")]
        [JavaEnumOrdinal(41)]
        public static readonly Key Hflex1 = new Key(12, 36);

        [JavaEnumName("FLEX1")]
        [JavaEnumOrdinal(42)]
        public static readonly Key Flex1 = new Key(12, 37);

        [JavaEnumName("HSBW")]
        [JavaEnumOrdinal(43)]
        public static readonly Key Hsbw = new Key(13);

        [JavaEnumName("ENDCHAR")]
        [JavaEnumOrdinal(44)]
        public static readonly Key Endchar = new Key(14);

        [JavaEnumName("HSTEMHM")]
        [JavaEnumOrdinal(45)]
        public static readonly Key Hstemhm = new Key(18);

        [JavaEnumName("HINTMASK")]
        [JavaEnumOrdinal(46)]
        public static readonly Key Hintmask = new Key(19);

        [JavaEnumName("CNTRMASK")]
        [JavaEnumOrdinal(47)]
        public static readonly Key Cntrmask = new Key(20);

        [JavaEnumName("RMOVETO")]
        [JavaEnumOrdinal(48)]
        public static readonly Key Rmoveto = new Key(21);

        [JavaEnumName("HMOVETO")]
        [JavaEnumOrdinal(49)]
        public static readonly Key Hmoveto = new Key(22);

        [JavaEnumName("VSTEMHM")]
        [JavaEnumOrdinal(50)]
        public static readonly Key Vstemhm = new Key(23);

        [JavaEnumName("RCURVELINE")]
        [JavaEnumOrdinal(51)]
        public static readonly Key Rcurveline = new Key(24);

        [JavaEnumName("RLINECURVE")]
        [JavaEnumOrdinal(52)]
        public static readonly Key Rlinecurve = new Key(25);

        [JavaEnumName("VVCURVETO")]
        [JavaEnumOrdinal(53)]
        public static readonly Key Vvcurveto = new Key(26);

        [JavaEnumName("HHCURVETO")]
        [JavaEnumOrdinal(54)]
        public static readonly Key Hhcurveto = new Key(27);

        [JavaEnumName("SHORTINT")]
        [JavaEnumOrdinal(55)]
        public static readonly Key Shortint = new Key(28);

        [JavaEnumName("CALLGSUBR")]
        [JavaEnumOrdinal(56)]
        public static readonly Key Callgsubr = new Key(29);

        [JavaEnumName("VHCURVETO")]
        [JavaEnumOrdinal(57)]
        public static readonly Key Vhcurveto = new Key(30);

        [JavaEnumName("HVCURVETO")]
        [JavaEnumOrdinal(58)]
        public static readonly Key Hvcurveto = new Key(31);

        internal readonly int hashValue = default;

        internal Key(int b0) {
            this.hashValue = b0;
        }

        internal Key(int b0, int b1) {
            this.hashValue = (b0 << 4) + b1;
        }

        internal static readonly IDictionary<int, Key> BY_KEY = JavaCompat.NewJavaDictionary<int, Key>();

        static Key() {
            foreach (var e in Values()) {
                BY_KEY[e.hashValue] = e;
            }
        }

        public static Key ValueOfKey(int b0) {
            return JavaCompat.MapGet(BY_KEY, b0);
        }

        public static Key ValueOfKey(int b0, int b1) {
            return JavaCompat.MapGet(BY_KEY, (b0 << 4) + b1);
        }

        internal int HashValue => this.hashValue;

        public static Key[] Values() => JavaCompat.EnumValues<Key>();

        public static Key ValueOf(string name) => JavaCompat.EnumValueOf<Key>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }

    static CharStringCommand() {
        CHAR_STRING_COMMANDS = CreateMap();
        CommandClosepath = GetInstance(Key.Closepath.hashValue);
        CommandRlineto = GetInstance(Key.Rlineto.hashValue);
        CommandHlineto = GetInstance(Key.Hlineto.hashValue);
        CommandVlineto = GetInstance(Key.Vlineto.hashValue);
        CommandRrcurveto = GetInstance(Key.Rrcurveto.hashValue);
        CommandHsbw = GetInstance(Key.Hsbw.hashValue);
        CommandCallothersubr = GetInstance(Key.Callothersubr.hashValue);
        CommandDiv = GetInstance(Key.Div.hashValue);
        COMMAND_UNKNOWN = new CharStringCommand(KEY_UNKNOWN, 0);
    }
}

public sealed class Type2KeyWord {
    [JavaEnumName("HSTEM")]
    [JavaEnumOrdinal(0)]
    public static readonly Type2KeyWord Hstem = new Type2KeyWord(CharStringCommand.Key.Hstem);

    [JavaEnumName("VSTEM")]
    [JavaEnumOrdinal(1)]
    public static readonly Type2KeyWord Vstem = new Type2KeyWord(CharStringCommand.Key.Vstem);

    [JavaEnumName("VMOVETO")]
    [JavaEnumOrdinal(2)]
    public static readonly Type2KeyWord Vmoveto = new Type2KeyWord(CharStringCommand.Key.Vmoveto);

    [JavaEnumName("RLINETO")]
    [JavaEnumOrdinal(3)]
    public static readonly Type2KeyWord Rlineto = new Type2KeyWord(CharStringCommand.Key.Rlineto);

    [JavaEnumName("HLINETO")]
    [JavaEnumOrdinal(4)]
    public static readonly Type2KeyWord Hlineto = new Type2KeyWord(CharStringCommand.Key.Hlineto);

    [JavaEnumName("VLINETO")]
    [JavaEnumOrdinal(5)]
    public static readonly Type2KeyWord Vlineto = new Type2KeyWord(CharStringCommand.Key.Vlineto);

    [JavaEnumName("RRCURVETO")]
    [JavaEnumOrdinal(6)]
    public static readonly Type2KeyWord Rrcurveto = new Type2KeyWord(CharStringCommand.Key.Rrcurveto);

    [JavaEnumName("CALLSUBR")]
    [JavaEnumOrdinal(7)]
    public static readonly Type2KeyWord Callsubr = new Type2KeyWord(CharStringCommand.Key.Callsubr);

    [JavaEnumName("RET")]
    [JavaEnumOrdinal(8)]
    public static readonly Type2KeyWord Ret = new Type2KeyWord(CharStringCommand.Key.Ret);

    [JavaEnumName("ESCAPE")]
    [JavaEnumOrdinal(9)]
    public static readonly Type2KeyWord Escape = new Type2KeyWord(CharStringCommand.Key.Escape);

    [JavaEnumName("AND")]
    [JavaEnumOrdinal(10)]
    public static readonly Type2KeyWord And = new Type2KeyWord(CharStringCommand.Key.And);

    [JavaEnumName("OR")]
    [JavaEnumOrdinal(11)]
    public static readonly Type2KeyWord Or = new Type2KeyWord(CharStringCommand.Key.Or);

    [JavaEnumName("NOT")]
    [JavaEnumOrdinal(12)]
    public static readonly Type2KeyWord Not = new Type2KeyWord(CharStringCommand.Key.Not);

    [JavaEnumName("ABS")]
    [JavaEnumOrdinal(13)]
    public static readonly Type2KeyWord Abs = new Type2KeyWord(CharStringCommand.Key.Abs);

    [JavaEnumName("ADD")]
    [JavaEnumOrdinal(14)]
    public static readonly Type2KeyWord Add = new Type2KeyWord(CharStringCommand.Key.Add);

    [JavaEnumName("SUB")]
    [JavaEnumOrdinal(15)]
    public static readonly Type2KeyWord Sub = new Type2KeyWord(CharStringCommand.Key.Sub);

    [JavaEnumName("DIV")]
    [JavaEnumOrdinal(16)]
    public static readonly Type2KeyWord Div = new Type2KeyWord(CharStringCommand.Key.Div);

    [JavaEnumName("NEG")]
    [JavaEnumOrdinal(17)]
    public static readonly Type2KeyWord Neg = new Type2KeyWord(CharStringCommand.Key.Neg);

    [JavaEnumName("EQ")]
    [JavaEnumOrdinal(18)]
    public static readonly Type2KeyWord Eq = new Type2KeyWord(CharStringCommand.Key.Eq);

    [JavaEnumName("DROP")]
    [JavaEnumOrdinal(19)]
    public static readonly Type2KeyWord Drop = new Type2KeyWord(CharStringCommand.Key.Drop);

    [JavaEnumName("PUT")]
    [JavaEnumOrdinal(20)]
    public static readonly Type2KeyWord Put = new Type2KeyWord(CharStringCommand.Key.Put);

    [JavaEnumName("GET")]
    [JavaEnumOrdinal(21)]
    public static readonly Type2KeyWord Get = new Type2KeyWord(CharStringCommand.Key.Get);

    [JavaEnumName("IFELSE")]
    [JavaEnumOrdinal(22)]
    public static readonly Type2KeyWord Ifelse = new Type2KeyWord(CharStringCommand.Key.Ifelse);

    [JavaEnumName("RANDOM")]
    [JavaEnumOrdinal(23)]
    public static readonly Type2KeyWord Random = new Type2KeyWord(CharStringCommand.Key.Random);

    [JavaEnumName("MUL")]
    [JavaEnumOrdinal(24)]
    public static readonly Type2KeyWord Mul = new Type2KeyWord(CharStringCommand.Key.Mul);

    [JavaEnumName("SQRT")]
    [JavaEnumOrdinal(25)]
    public static readonly Type2KeyWord Sqrt = new Type2KeyWord(CharStringCommand.Key.Sqrt);

    [JavaEnumName("DUP")]
    [JavaEnumOrdinal(26)]
    public static readonly Type2KeyWord Dup = new Type2KeyWord(CharStringCommand.Key.Dup);

    [JavaEnumName("EXCH")]
    [JavaEnumOrdinal(27)]
    public static readonly Type2KeyWord Exch = new Type2KeyWord(CharStringCommand.Key.Exch);

    [JavaEnumName("INDEX")]
    [JavaEnumOrdinal(28)]
    public static readonly Type2KeyWord Index = new Type2KeyWord(CharStringCommand.Key.Index);

    [JavaEnumName("ROLL")]
    [JavaEnumOrdinal(29)]
    public static readonly Type2KeyWord Roll = new Type2KeyWord(CharStringCommand.Key.Roll);

    [JavaEnumName("HFLEX")]
    [JavaEnumOrdinal(30)]
    public static readonly Type2KeyWord Hflex = new Type2KeyWord(CharStringCommand.Key.Hflex);

    [JavaEnumName("FLEX")]
    [JavaEnumOrdinal(31)]
    public static readonly Type2KeyWord Flex = new Type2KeyWord(CharStringCommand.Key.Flex);

    [JavaEnumName("HFLEX1")]
    [JavaEnumOrdinal(32)]
    public static readonly Type2KeyWord Hflex1 = new Type2KeyWord(CharStringCommand.Key.Hflex1);

    [JavaEnumName("FLEX1")]
    [JavaEnumOrdinal(33)]
    public static readonly Type2KeyWord Flex1 = new Type2KeyWord(CharStringCommand.Key.Flex1);

    [JavaEnumName("ENDCHAR")]
    [JavaEnumOrdinal(34)]
    public static readonly Type2KeyWord Endchar = new Type2KeyWord(CharStringCommand.Key.Endchar);

    [JavaEnumName("HSTEMHM")]
    [JavaEnumOrdinal(35)]
    public static readonly Type2KeyWord Hstemhm = new Type2KeyWord(CharStringCommand.Key.Hstemhm);

    [JavaEnumName("HINTMASK")]
    [JavaEnumOrdinal(36)]
    public static readonly Type2KeyWord Hintmask = new Type2KeyWord(CharStringCommand.Key.Hintmask);

    [JavaEnumName("CNTRMASK")]
    [JavaEnumOrdinal(37)]
    public static readonly Type2KeyWord Cntrmask = new Type2KeyWord(CharStringCommand.Key.Cntrmask);

    [JavaEnumName("RMOVETO")]
    [JavaEnumOrdinal(38)]
    public static readonly Type2KeyWord Rmoveto = new Type2KeyWord(CharStringCommand.Key.Rmoveto);

    [JavaEnumName("HMOVETO")]
    [JavaEnumOrdinal(39)]
    public static readonly Type2KeyWord Hmoveto = new Type2KeyWord(CharStringCommand.Key.Hmoveto);

    [JavaEnumName("VSTEMHM")]
    [JavaEnumOrdinal(40)]
    public static readonly Type2KeyWord Vstemhm = new Type2KeyWord(CharStringCommand.Key.Vstemhm);

    [JavaEnumName("RCURVELINE")]
    [JavaEnumOrdinal(41)]
    public static readonly Type2KeyWord Rcurveline = new Type2KeyWord(CharStringCommand.Key.Rcurveline);

    [JavaEnumName("RLINECURVE")]
    [JavaEnumOrdinal(42)]
    public static readonly Type2KeyWord Rlinecurve = new Type2KeyWord(CharStringCommand.Key.Rlinecurve);

    [JavaEnumName("VVCURVETO")]
    [JavaEnumOrdinal(43)]
    public static readonly Type2KeyWord Vvcurveto = new Type2KeyWord(CharStringCommand.Key.Vvcurveto);

    [JavaEnumName("HHCURVETO")]
    [JavaEnumOrdinal(44)]
    public static readonly Type2KeyWord Hhcurveto = new Type2KeyWord(CharStringCommand.Key.Hhcurveto);

    [JavaEnumName("SHORTINT")]
    [JavaEnumOrdinal(45)]
    public static readonly Type2KeyWord Shortint = new Type2KeyWord(CharStringCommand.Key.Shortint);

    [JavaEnumName("CALLGSUBR")]
    [JavaEnumOrdinal(46)]
    public static readonly Type2KeyWord Callgsubr = new Type2KeyWord(CharStringCommand.Key.Callgsubr);

    [JavaEnumName("VHCURVETO")]
    [JavaEnumOrdinal(47)]
    public static readonly Type2KeyWord Vhcurveto = new Type2KeyWord(CharStringCommand.Key.Vhcurveto);

    [JavaEnumName("HVCURVETO")]
    [JavaEnumOrdinal(48)]
    public static readonly Type2KeyWord Hvcurveto = new Type2KeyWord(CharStringCommand.Key.Hvcurveto);

    internal readonly CharStringCommand.Key key = null;

    internal Type2KeyWord(CharStringCommand.Key key) {
        this.key = key;
    }

    internal static readonly IDictionary<CharStringCommand.Key, Type2KeyWord> BY_KEY =
        new Dictionary<CharStringCommand.Key, Type2KeyWord>();

    static Type2KeyWord() {
        foreach (var e in Values()) {
            BY_KEY[e.key] = e;
        }
    }

    public static Type2KeyWord ValueOfKey(int b0) {
        return JavaCompat.MapGet(BY_KEY, CharStringCommand.Key.ValueOfKey(b0));
    }

    public static Type2KeyWord ValueOfKey(int b0, int b1) {
        return JavaCompat.MapGet(BY_KEY, CharStringCommand.Key.ValueOfKey(b0, b1));
    }

    public static Type2KeyWord ValueOfKey(CharStringCommand.Key key) {
        return JavaCompat.MapGet(BY_KEY, key);
    }

    public static Type2KeyWord[] Values() => JavaCompat.EnumValues<Type2KeyWord>();

    public static Type2KeyWord ValueOf(string name) => JavaCompat.EnumValueOf<Type2KeyWord>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}

public sealed class Type1KeyWord {
    [JavaEnumName("HSTEM")]
    [JavaEnumOrdinal(0)]
    public static readonly Type1KeyWord Hstem = new Type1KeyWord(CharStringCommand.Key.Hstem);

    [JavaEnumName("VSTEM")]
    [JavaEnumOrdinal(1)]
    public static readonly Type1KeyWord Vstem = new Type1KeyWord(CharStringCommand.Key.Vstem);

    [JavaEnumName("VMOVETO")]
    [JavaEnumOrdinal(2)]
    public static readonly Type1KeyWord Vmoveto = new Type1KeyWord(CharStringCommand.Key.Vmoveto);

    [JavaEnumName("RLINETO")]
    [JavaEnumOrdinal(3)]
    public static readonly Type1KeyWord Rlineto = new Type1KeyWord(CharStringCommand.Key.Rlineto);

    [JavaEnumName("HLINETO")]
    [JavaEnumOrdinal(4)]
    public static readonly Type1KeyWord Hlineto = new Type1KeyWord(CharStringCommand.Key.Hlineto);

    [JavaEnumName("VLINETO")]
    [JavaEnumOrdinal(5)]
    public static readonly Type1KeyWord Vlineto = new Type1KeyWord(CharStringCommand.Key.Vlineto);

    [JavaEnumName("RRCURVETO")]
    [JavaEnumOrdinal(6)]
    public static readonly Type1KeyWord Rrcurveto = new Type1KeyWord(CharStringCommand.Key.Rrcurveto);

    [JavaEnumName("CLOSEPATH")]
    [JavaEnumOrdinal(7)]
    public static readonly Type1KeyWord Closepath = new Type1KeyWord(CharStringCommand.Key.Closepath);

    [JavaEnumName("CALLSUBR")]
    [JavaEnumOrdinal(8)]
    public static readonly Type1KeyWord Callsubr = new Type1KeyWord(CharStringCommand.Key.Callsubr);

    [JavaEnumName("RET")]
    [JavaEnumOrdinal(9)]
    public static readonly Type1KeyWord Ret = new Type1KeyWord(CharStringCommand.Key.Ret);

    [JavaEnumName("ESCAPE")]
    [JavaEnumOrdinal(10)]
    public static readonly Type1KeyWord Escape = new Type1KeyWord(CharStringCommand.Key.Escape);

    [JavaEnumName("DOTSECTION")]
    [JavaEnumOrdinal(11)]
    public static readonly Type1KeyWord Dotsection = new Type1KeyWord(CharStringCommand.Key.Dotsection);

    [JavaEnumName("VSTEM3")]
    [JavaEnumOrdinal(12)]
    public static readonly Type1KeyWord Vstem3 = new Type1KeyWord(CharStringCommand.Key.Vstem3);

    [JavaEnumName("HSTEM3")]
    [JavaEnumOrdinal(13)]
    public static readonly Type1KeyWord Hstem3 = new Type1KeyWord(CharStringCommand.Key.Hstem3);

    [JavaEnumName("SEAC")]
    [JavaEnumOrdinal(14)]
    public static readonly Type1KeyWord Seac = new Type1KeyWord(CharStringCommand.Key.Seac);

    [JavaEnumName("SBW")]
    [JavaEnumOrdinal(15)]
    public static readonly Type1KeyWord Sbw = new Type1KeyWord(CharStringCommand.Key.Sbw);

    [JavaEnumName("DIV")]
    [JavaEnumOrdinal(16)]
    public static readonly Type1KeyWord Div = new Type1KeyWord(CharStringCommand.Key.Div);

    [JavaEnumName("CALLOTHERSUBR")]
    [JavaEnumOrdinal(17)]
    public static readonly Type1KeyWord Callothersubr =
        new Type1KeyWord(CharStringCommand.Key.Callothersubr);

    [JavaEnumName("POP")]
    [JavaEnumOrdinal(18)]
    public static readonly Type1KeyWord Pop = new Type1KeyWord(CharStringCommand.Key.Pop);

    [JavaEnumName("SETCURRENTPOINT")]
    [JavaEnumOrdinal(19)]
    public static readonly Type1KeyWord Setcurrentpoint =
        new Type1KeyWord(CharStringCommand.Key.Setcurrentpoint);

    [JavaEnumName("HSBW")]
    [JavaEnumOrdinal(20)]
    public static readonly Type1KeyWord Hsbw = new Type1KeyWord(CharStringCommand.Key.Hsbw);

    [JavaEnumName("ENDCHAR")]
    [JavaEnumOrdinal(21)]
    public static readonly Type1KeyWord Endchar = new Type1KeyWord(CharStringCommand.Key.Endchar);

    [JavaEnumName("RMOVETO")]
    [JavaEnumOrdinal(22)]
    public static readonly Type1KeyWord Rmoveto = new Type1KeyWord(CharStringCommand.Key.Rmoveto);

    [JavaEnumName("HMOVETO")]
    [JavaEnumOrdinal(23)]
    public static readonly Type1KeyWord Hmoveto = new Type1KeyWord(CharStringCommand.Key.Hmoveto);

    [JavaEnumName("VHCURVETO")]
    [JavaEnumOrdinal(24)]
    public static readonly Type1KeyWord Vhcurveto = new Type1KeyWord(CharStringCommand.Key.Vhcurveto);

    [JavaEnumName("HVCURVETO")]
    [JavaEnumOrdinal(25)]
    public static readonly Type1KeyWord Hvcurveto = new Type1KeyWord(CharStringCommand.Key.Hvcurveto);

    internal readonly CharStringCommand.Key key = null;

    internal Type1KeyWord(CharStringCommand.Key key) {
        this.key = key;
    }

    internal static readonly IDictionary<CharStringCommand.Key, Type1KeyWord> BY_KEY =
        new Dictionary<CharStringCommand.Key, Type1KeyWord>();

    static Type1KeyWord() {
        foreach (var e in Values()) {
            BY_KEY[e.key] = e;
        }
    }

    public static Type1KeyWord ValueOfKey(int b0) {
        return JavaCompat.MapGet(BY_KEY, CharStringCommand.Key.ValueOfKey(b0));
    }

    public static Type1KeyWord ValueOfKey(int b0, int b1) {
        return JavaCompat.MapGet(BY_KEY, CharStringCommand.Key.ValueOfKey(b0, b1));
    }

    public static Type1KeyWord ValueOfKey(CharStringCommand.Key key) {
        return JavaCompat.MapGet(BY_KEY, key);
    }

    public static Type1KeyWord[] Values() => JavaCompat.EnumValues<Type1KeyWord>();

    public static Type1KeyWord ValueOf(string name) => JavaCompat.EnumValueOf<Type1KeyWord>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
