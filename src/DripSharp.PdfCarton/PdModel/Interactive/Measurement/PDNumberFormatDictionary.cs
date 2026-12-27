// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/measurement/PDNumberFormatDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Measurement;

public class PDNumberFormatDictionary : ICOSObjectable {
    public const string TypeValue = "NumberFormat";

    public const string LabelSuffixToValue = "S";

    public const string LabelPrefixToValue = "P";

    public const string FractionalDisplayDecimal = "D";

    public const string FractionalDisplayFraction = "F";

    public const string FractionalDisplayRound = "R";

    public const string FractionalDisplayTruncate = "T";

    readonly COSDictionary numberFormatDictionary = null;

    public PDNumberFormatDictionary() {
        this.numberFormatDictionary = new COSDictionary();
        this.numberFormatDictionary.SetName(COSName.Type, TypeValue);
    }

    public PDNumberFormatDictionary(COSDictionary dictionary) {
        this.numberFormatDictionary = dictionary;
    }

    public virtual COSDictionary COSObject => this.numberFormatDictionary;

    public virtual string Type => TypeValue;

    public virtual string Units {
        get => COSObject.GetString("U");
        set => COSObject.SetString("U", value);
    }

    public virtual float ConversionFactor {
        get => COSObject.GetFloat("C");
        set => COSObject.SetFloat("C", value);
    }

    public virtual string FractionalDisplay {
        get => COSObject.GetString("F", FractionalDisplayDecimal);
        set {
            if (value == null
                || FractionalDisplayDecimal == value
                || FractionalDisplayFraction == value
                || FractionalDisplayRound == value
                || FractionalDisplayTruncate == value
            ) {
                COSObject.SetString("F", value);
            } else {
                throw new ArgumentException("Value must be \"D\", \"F\", \"R\", or \"T\", (or null).");
            }
        }
    }

    public virtual int Denominator {
        get => COSObject.GetInt("D");
        set => COSObject.SetInt("D", value);
    }

    public virtual bool IsFD {
        get => COSObject.GetBoolean("FD", false);
        set => COSObject.SetBoolean("FD", value);
    }

    public virtual string ThousandsSeparator {
        get => COSObject.GetString("RT", ",");
        set => COSObject.SetString("RT", value);
    }

    public virtual string DecimalSeparator {
        get => COSObject.GetString("RD", ".");
        set => COSObject.SetString("RD", value);
    }

    public virtual string LabelPrefixString {
        get => COSObject.GetString("PS", " ");
        set => COSObject.SetString("PS", value);
    }

    public virtual string LabelSuffixString {
        get => COSObject.GetString("SS", " ");
        set => COSObject.SetString("SS", value);
    }

    public virtual string LabelPositionToValue {
        get => COSObject.GetString("O", LabelSuffixToValue);
        set {
            if (value == null || LabelPrefixToValue == value || LabelSuffixToValue == value) {
                COSObject.SetString("O", value);
            } else {
                throw new ArgumentException("Value must be \"S\", or \"P\" (or null).");
            }
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
