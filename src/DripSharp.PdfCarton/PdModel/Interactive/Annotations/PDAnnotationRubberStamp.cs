// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationRubberStamp.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationRubberStamp : PDAnnotationMarkup {
    public const string NameApproved = "Approved";

    public const string NameExperimental = "Experimental";

    public const string NameNotApproved = "NotApproved";

    public const string NameAsIs = "AsIs";

    public const string NameExpired = "Expired";

    public const string NameNotForPublicRelease = "NotForPublicRelease";

    public const string NameForPublicRelease = "ForPublicRelease";

    public const string NameDraft = "Draft";

    public const string NameForComment = "ForComment";

    public const string NameTopSecret = "TopSecret";

    public const string NameDepartmental = "Departmental";

    public const string NameConfidential = "Confidential";

    public const string NameFinal = "Final";

    public const string NameSold = "Sold";

    public const string SubType = "Stamp";

    public PDAnnotationRubberStamp() {
        COSObject.SetName(COSName.Subtype, SubType);
    }

    public PDAnnotationRubberStamp(COSDictionary field) : base(field) { }

    public virtual string Name {
        get => COSObject.GetNameAsString(COSName.Name, NameDraft);
        set => COSObject.SetName(COSName.Name, value);
    }
}
