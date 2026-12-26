// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/documentnavigation/destination/PDDestination.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

public abstract class PDDestination : PDDestinationOrAction {
    public static PDDestination Create(COSBase @base) {
        PDDestination retval = null;
        if (@base == null) { } else {
            if (@base is COSArray
                && ((COSArray)@base).Count > 1
                && ((COSArray)@base).GetObject(1) is COSName
            ) {
                var array = (COSArray)@base;
                var type = (COSName)array.GetObject(1);
                var typeString = type.Value;
                switch (typeString) {
                    case var __case_62_22_0
                        when object.Equals(__case_62_22_0, PDPageFitDestination.Type):
                    case var __case_63_22_0
                        when object.Equals(__case_63_22_0, PDPageFitDestination.TypeBounded):
                        retval = new PDPageFitDestination(array);
                        break;
                    case var __case_66_22_0
                        when object.Equals(__case_66_22_0, PDPageFitHeightDestination.Type):
                    case var __case_67_22_0
                        when object.Equals(__case_67_22_0, PDPageFitHeightDestination.TypeBounded):
                        retval = new PDPageFitHeightDestination(array);
                        break;
                    case var __case_70_22_0
                        when object.Equals(__case_70_22_0, PDPageFitRectangleDestination.Type):
                        retval = new PDPageFitRectangleDestination(array);
                        break;
                    case var __case_73_22_0
                        when object.Equals(__case_73_22_0, PDPageFitWidthDestination.Type):
                    case var __case_74_22_0
                        when object.Equals(__case_74_22_0, PDPageFitWidthDestination.TypeBounded):
                        retval = new PDPageFitWidthDestination(array);
                        break;
                    case var __case_77_22_0
                        when object.Equals(__case_77_22_0, PDPageXYZDestination.Type):
                        retval = new PDPageXYZDestination(array);
                        break;
                    default:
                        throw new IOException($"Unknown destination type: {type.Value}");
                }
            } else {
                if (@base is COSString) {
                    retval = new PDNamedDestination((COSString)@base);
                } else {
                    if (@base is COSName) {
                        retval = new PDNamedDestination((COSName)@base);
                    } else {
                        throw new IOException($"Error: can't convert to Destination {@base}");
                    }
                }
            }
        }
        return retval;
    }

    public abstract COSBase COSObject { get; }

    public PDDestination() { }
}
