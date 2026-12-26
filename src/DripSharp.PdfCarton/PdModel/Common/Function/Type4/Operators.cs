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
    static readonly IOperator ABS = new ArithmeticOperators.Abs();

    static readonly IOperator ADD = new ArithmeticOperators.Add();

    static readonly IOperator ATAN = new ArithmeticOperators.Atan();

    static readonly IOperator CEILING = new ArithmeticOperators.Ceiling();

    static readonly IOperator COS = new ArithmeticOperators.Cos();

    static readonly IOperator CVI = new ArithmeticOperators.Cvi();

    static readonly IOperator CVR = new ArithmeticOperators.Cvr();

    static readonly IOperator DIV = new ArithmeticOperators.Div();

    static readonly IOperator EXP = new ArithmeticOperators.Exp();

    static readonly IOperator FLOOR = new ArithmeticOperators.Floor();

    static readonly IOperator IDIV = new ArithmeticOperators.IDiv();

    static readonly IOperator LN = new ArithmeticOperators.Ln();

    static readonly IOperator LOG = new ArithmeticOperators.Log();

    static readonly IOperator MOD = new ArithmeticOperators.Mod();

    static readonly IOperator MUL = new ArithmeticOperators.Mul();

    static readonly IOperator NEG = new ArithmeticOperators.Neg();

    static readonly IOperator ROUND = new ArithmeticOperators.Round();

    static readonly IOperator SIN = new ArithmeticOperators.Sin();

    static readonly IOperator SQRT = new ArithmeticOperators.Sqrt();

    static readonly IOperator SUB = new ArithmeticOperators.Sub();

    static readonly IOperator TRUNCATE = new ArithmeticOperators.Truncate();

    static readonly IOperator AND = new BitwiseOperators.And();

    static readonly IOperator BITSHIFT = new BitwiseOperators.Bitshift();

    static readonly IOperator EQ = new RelationalOperators.Eq();

    static readonly IOperator FALSE = new BitwiseOperators.False();

    static readonly IOperator GE = new RelationalOperators.Ge();

    static readonly IOperator GT = new RelationalOperators.Gt();

    static readonly IOperator LE = new RelationalOperators.Le();

    static readonly IOperator LT = new RelationalOperators.Lt();

    static readonly IOperator NE = new RelationalOperators.Ne();

    static readonly IOperator NOT = new BitwiseOperators.Not();

    static readonly IOperator OR = new BitwiseOperators.Or();

    static readonly IOperator TRUE = new BitwiseOperators.True();

    static readonly IOperator XOR = new BitwiseOperators.Xor();

    static readonly IOperator IF = new ConditionalOperators.If();

    static readonly IOperator IFELSE = new ConditionalOperators.IfElse();

    static readonly IOperator COPY = new StackOperators.Copy();

    static readonly IOperator DUP = new StackOperators.Dup();

    static readonly IOperator EXCH = new StackOperators.Exch();

    static readonly IOperator INDEX = new StackOperators.Index();

    static readonly IOperator POP = new StackOperators.Pop();

    static readonly IOperator ROLL = new StackOperators.Roll();

    readonly IDictionary<string, IOperator> operators =
        JavaCompat.NewJavaDictionary<string, IOperator>(42);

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

    public virtual IOperator GetOperator(string operatorName) {
        return JavaCompat.MapGet(this.operators, operatorName);
    }
}
