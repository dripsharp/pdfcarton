// Mechanically translated from: org/apache/pdfbox/pdmodel/common/filespecification/PDFileSpecification.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Common.FileSpecification;

public abstract class PDFileSpecification : ICOSObjectable {
    public static PDFileSpecification CreateFS(COSBase @base) {
        PDFileSpecification retval = null;
        if (@base == null) { } else {
            if (@base is COSString) {
                retval = new PDSimpleFileSpecification((COSString)@base);
            } else {
                if (@base is COSDictionary) {
                    retval = new PDComplexFileSpecification((COSDictionary)@base);
                } else {
                    throw new IOException($"Error: Unknown file specification {@base}");
                }
            }
        }
        return retval;
    }

    public abstract string File { get; set; }

    public abstract COSBase COSObject { get; }

    public PDFileSpecification() { }
}
