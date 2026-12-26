// Mechanically translated from: org/apache/pdfbox/pdmodel/PDDocumentNameDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel;

public class PDDocumentNameDictionary : ICOSObjectable {
    readonly COSDictionary nameDictionary = null;

    readonly PDDocumentCatalog catalog = null;

    public PDDocumentNameDictionary(PDDocumentCatalog cat) {
        var names = cat.COSObject.GetCOSDictionary(COSName.Names);
        if (names == null) {
            names = new COSDictionary();
            cat.COSObject.SetItem(COSName.Names, names);
        }
        this.nameDictionary = names;
        this.catalog = cat;
    }

    public PDDocumentNameDictionary(PDDocumentCatalog cat, COSDictionary names) {
        this.catalog = cat;
        this.nameDictionary = names;
    }

    public virtual COSDictionary COSObject => this.nameDictionary;

    public virtual PDDestinationNameTreeNode Dests {
        get {
            var dic = this.nameDictionary.GetCOSDictionary(COSName.Dests);
            if (dic == null) {
                dic = this.catalog.COSObject.GetCOSDictionary(COSName.Dests);
            }
            return dic != null
                ? new PDDestinationNameTreeNode(dic)
                : (PDDestinationNameTreeNode)null;
        }
        set {
            this.nameDictionary.SetItem(COSName.Dests, value);
            this.catalog.COSObject.SetItem(COSName.Dests, (ICOSObjectable)null);
        }
    }

    public virtual PDEmbeddedFilesNameTreeNode EmbeddedFiles {
        get {
            var dic = this.nameDictionary.GetCOSDictionary(COSName.EmbeddedFiles);
            return dic != null
                ? new PDEmbeddedFilesNameTreeNode(dic)
                : (PDEmbeddedFilesNameTreeNode)null;
        }
        set => this.nameDictionary.SetItem(COSName.EmbeddedFiles, value);
    }

    public virtual PDJavascriptNameTreeNode JavaScript {
        get {
            var dic = this.nameDictionary.GetCOSDictionary(COSName.JavaScript);
            return dic != null ? new PDJavascriptNameTreeNode(dic) : (PDJavascriptNameTreeNode)null;
        }
    }

    public virtual void SetJavascript(PDJavascriptNameTreeNode js) {
        this.nameDictionary.SetItem(COSName.JavaScript, js);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
