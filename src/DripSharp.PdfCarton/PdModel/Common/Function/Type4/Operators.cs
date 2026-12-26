// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/type4/Operators.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

public class Operators {
    static readonly Operator ABS = new ArithmeticOperators.Abs();

    static readonly Operator ADD = new ArithmeticOperators.Add();

    static readonly Operator ATAN = new ArithmeticOperators.Atan();

    static readonly Operator CEILING = new ArithmeticOperators.Ceiling();

    static readonly Operator COS = new ArithmeticOperators.Cos();

    static readonly Operator CVI = new ArithmeticOperators.Cvi();

    static readonly Operator CVR = new ArithmeticOperators.Cvr();

    static readonly Operator DIV = new ArithmeticOperators.Div();

    static readonly Operator EXP = new ArithmeticOperators.Exp();

    static readonly Operator FLOOR = new ArithmeticOperators.Floor();

    static readonly Operator IDIV = new ArithmeticOperators.IDiv();

    static readonly Operator LN = new ArithmeticOperators.Ln();

    static readonly Operator LOG = new ArithmeticOperators.Log();

    static readonly Operator MOD = new ArithmeticOperators.Mod();

    static readonly Operator MUL = new ArithmeticOperators.Mul();

    static readonly Operator NEG = new ArithmeticOperators.Neg();

    static readonly Operator ROUND = new ArithmeticOperators.Round();

    static readonly Operator SIN = new ArithmeticOperators.Sin();

    static readonly Operator SQRT = new ArithmeticOperators.Sqrt();

    static readonly Operator SUB = new ArithmeticOperators.Sub();

    static readonly Operator TRUNCATE = new ArithmeticOperators.Truncate();

    static readonly Operator AND = new BitwiseOperators.And();

    static readonly Operator BITSHIFT = new BitwiseOperators.Bitshift();

    static readonly Operator EQ = new RelationalOperators.Eq();

    static readonly Operator FALSE = new BitwiseOperators.False();

    static readonly Operator GE = new RelationalOperators.Ge();

    static readonly Operator GT = new RelationalOperators.Gt();

    static readonly Operator LE = new RelationalOperators.Le();

    static readonly Operator LT = new RelationalOperators.Lt();

    static readonly Operator NE = new RelationalOperators.Ne();

    static readonly Operator NOT = new BitwiseOperators.Not();

    static readonly Operator OR = new BitwiseOperators.Or();

    static readonly Operator TRUE = new BitwiseOperators.True();

    static readonly Operator XOR = new BitwiseOperators.Xor();

    static readonly Operator IF = new ConditionalOperators.If();

    static readonly Operator IFELSE = new ConditionalOperators.IfElse();

    static readonly Operator COPY = new StackOperators.Copy();

    static readonly Operator DUP = new StackOperators.Dup();

    static readonly Operator EXCH = new StackOperators.Exch();

    static readonly Operator INDEX = new StackOperators.Index();

    static readonly Operator POP = new StackOperators.Pop();

    static readonly Operator ROLL = new StackOperators.Roll();

    readonly IDictionary<string, Operator> operators = JavaCompat.NewJavaDictionary<string, Operator>(42);

    public Operators() {
        this.operators["add"] = ADD;
        this.operators["abs"] = ABS;
        this.operators["atan"] = ATAN;
        this.operators["ceiling"] = CEILING;
        this.operators["cos"] = COS;
        this.operators["cvi"] = CVI;
        this.operators["cvr"] = CVR;
        this.operators["div"] = DIV;
        this.operators["exp"] = EXP;
        this.operators["floor"] = FLOOR;
        this.operators["idiv"] = IDIV;
        this.operators["ln"] = LN;
        this.operators["log"] = LOG;
        this.operators["mod"] = MOD;
        this.operators["mul"] = MUL;
        this.operators["neg"] = NEG;
        this.operators["round"] = ROUND;
        this.operators["sin"] = SIN;
        this.operators["sqrt"] = SQRT;
        this.operators["sub"] = SUB;
        this.operators["truncate"] = TRUNCATE;
        this.operators["and"] = AND;
        this.operators["bitshift"] = BITSHIFT;
        this.operators["eq"] = EQ;
        this.operators["false"] = FALSE;
        this.operators["ge"] = GE;
        this.operators["gt"] = GT;
        this.operators["le"] = LE;
        this.operators["lt"] = LT;
        this.operators["ne"] = NE;
        this.operators["not"] = NOT;
        this.operators["or"] = OR;
        this.operators["true"] = TRUE;
        this.operators["xor"] = XOR;
        this.operators["if"] = IF;
        this.operators["ifelse"] = IFELSE;
        this.operators["copy"] = COPY;
        this.operators["dup"] = DUP;
        this.operators["exch"] = EXCH;
        this.operators["index"] = INDEX;
        this.operators["pop"] = POP;
        this.operators["roll"] = ROLL;
    }

    public virtual Operator GetOperator(string operatorName) {
        return JavaCompat.MapGet(this.operators, operatorName);
    }
}
