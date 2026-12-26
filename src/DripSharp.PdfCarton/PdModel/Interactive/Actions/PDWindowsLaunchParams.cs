// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDWindowsLaunchParams.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDWindowsLaunchParams : ICOSObjectable {
    public const string OperationOpen = "open";

    public const string OperationPrint = "print";

    protected internal readonly COSDictionary @Params = null;

    public PDWindowsLaunchParams() {
        this.@Params = new COSDictionary();
    }

    public PDWindowsLaunchParams(COSDictionary p) {
        this.@Params = p;
    }

    public virtual COSDictionary COSObject => this.@Params;

    public virtual string Filename {
        get => this.@Params.GetString(COSName.F);
        set => this.@Params.SetString(COSName.F, value);
    }

    public virtual string Directory {
        get => this.@Params.GetString(COSName.D);
        set => this.@Params.SetString(COSName.D, value);
    }

    public virtual string Operation {
        get => this.@Params.GetString(COSName.O, OperationOpen);
        set => this.@Params.SetString(COSName.D, value);
    }

    public virtual string ExecuteParam {
        get => this.@Params.GetString(COSName.P);
        set => this.@Params.SetString(COSName.P, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
