// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFCatalog.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using System.Xml;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFCatalog : ICOSObjectable {
    readonly COSDictionary catalog = null;

    public FDFCatalog() {
        this.catalog = new COSDictionary();
    }

    public FDFCatalog(COSDictionary cat) {
        this.catalog = cat;
    }

    public FDFCatalog(XmlElement element) : this() {
        var fdfDict = new FDFDictionary(element);
        FDF = fdfDict;
    }

    public virtual void WriteXML(TextWriter output) {
        var fdf = FDF;
        fdf.WriteXML(output);
    }

    public virtual COSDictionary COSObject => this.catalog;

    public virtual string Version {
        get => this.catalog.GetNameAsString(COSName.Version);
        set => this.catalog.SetName(COSName.Version, value);
    }

    public virtual FDFDictionary FDF {
        get {
            var fdf = this.catalog.GetCOSDictionary(COSName.Fdf);
            FDFDictionary retval;
            if (fdf != null) {
                retval = new FDFDictionary(fdf);
            } else {
                retval = new FDFDictionary();
                FDF = retval;
            }
            return retval;
        }
        set => this.catalog.SetItem(COSName.Fdf, value);
    }

    public virtual PDSignature Signature {
        get {
            var sig = this.catalog.GetCOSDictionary(COSName.Sig);
            return sig != null ? new PDSignature(sig) : (PDSignature)null;
        }
        set => this.catalog.SetItem(COSName.Sig, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
