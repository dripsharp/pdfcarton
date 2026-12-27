// Mechanically translated from: org/apache/pdfbox/pdmodel/common/PDPageLabelRange.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDPageLabelRange : ICOSObjectable {
    readonly COSDictionary root = null;

    static readonly COSName KEY_START = COSName.St;

    static readonly COSName KEY_PREFIX = COSName.P;

    static readonly COSName KEY_STYLE = COSName.S;

    public const string StyleDecimal = "D";

    public const string StyleRomanUpper = "R";

    public const string StyleRomanLower = "r";

    public const string StyleLettersUpper = "A";

    public const string StyleLettersLower = "a";

    public PDPageLabelRange() : this(new COSDictionary()) { }

    public PDPageLabelRange(COSDictionary dict) {
        this.root = dict;
    }

    public virtual COSDictionary COSObject => this.root;

    public virtual string Style {
        get => this.root.GetNameAsString(KEY_STYLE);
        set {
            if (value != null) {
                this.root.SetName(KEY_STYLE, value);
            } else {
                this.root.RemoveItem(KEY_STYLE);
            }
        }
    }

    public virtual int Start {
        get => this.root.GetInt(KEY_START, 1);
        set {
            if (value <= 0) {
                throw new ArgumentException("The page numbering start value must be a positive integer");
            }
            this.root.SetInt(KEY_START, value);
        }
    }

    public virtual string Prefix {
        get => this.root.GetString(KEY_PREFIX);
        set {
            if (value != null) {
                this.root.SetString(KEY_PREFIX, value);
            } else {
                this.root.RemoveItem(KEY_PREFIX);
            }
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
