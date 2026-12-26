// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFIconFit.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFIconFit : ICOSObjectable {
    readonly COSDictionary fit = null;

    public const string ScaleOptionAlways = "A";

    public const string ScaleOptionOnlyWhenIconIsBigger = "B";

    public const string ScaleOptionOnlyWhenIconIsSmaller = "S";

    public const string ScaleOptionNever = "N";

    public const string ScaleTypeAnamorphic = "A";

    public const string ScaleTypeProportional = "P";

    public FDFIconFit() {
        this.fit = new COSDictionary();
    }

    public FDFIconFit(COSDictionary f) {
        this.fit = f;
    }

    public virtual COSDictionary COSObject => this.fit;

    public virtual string ScaleOption {
        get {
            var retval = this.fit.GetNameAsString(COSName.Sw);
            if (retval == null) {
                retval = ScaleOptionAlways;
            }
            return retval;
        }
        set => this.fit.SetName(COSName.Sw, value);
    }

    public virtual string ScaleType {
        get {
            var retval = this.fit.GetNameAsString(COSName.S);
            if (retval == null) {
                retval = ScaleTypeProportional;
            }
            return retval;
        }
        set => this.fit.SetName(COSName.S, value);
    }

    public virtual PDRange FractionalSpaceToAllocate {
        get {
            PDRange retval = null;
            var array = this.fit.GetCOSArray(COSName.A);
            if (array == null) {
                retval = new PDRange();
                retval.Min = 0.5F;
                retval.Max = 0.5F;
                FractionalSpaceToAllocate = retval;
            } else {
                retval = new PDRange(array);
            }
            return retval;
        }
        set => this.fit.SetItem(COSName.A, value);
    }

    public virtual bool ShouldScaleToFitAnnotation {
        get => this.fit.GetBoolean(COSName.Fb, false);
        set => this.fit.SetBoolean(COSName.Fb, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
