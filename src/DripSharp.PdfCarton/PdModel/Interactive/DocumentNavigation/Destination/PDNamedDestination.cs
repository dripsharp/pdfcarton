// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/documentnavigation/destination/PDNamedDestination.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

public class PDNamedDestination : PDDestination {
    COSBase namedDestination = null;

    public PDNamedDestination(COSString dest) {
        this.namedDestination = dest;
    }

    public PDNamedDestination(COSName dest) {
        this.namedDestination = dest;
    }

    public PDNamedDestination() { }

    public PDNamedDestination(string dest) {
        this.namedDestination = new COSString(dest);
    }

    public override COSBase COSObject => this.namedDestination;

    public virtual string NamedDestination {
        get {
            string retval = null;
            if (this.namedDestination is COSString) {
                retval = ((COSString)this.namedDestination).String;
            } else {
                if (this.namedDestination is COSName) {
                    retval = ((COSName)this.namedDestination).Value;
                }
            }
            return retval;
        }
        set {
            if (value == null) {
                this.namedDestination = null;
            } else {
                this.namedDestination = new COSString(value);
            }
        }
    }
}
