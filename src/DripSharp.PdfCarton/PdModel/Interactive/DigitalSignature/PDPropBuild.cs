// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/PDPropBuild.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;

public class PDPropBuild : ICOSObjectable {
    readonly COSDictionary dictionary = null;

    public PDPropBuild() {
        this.dictionary = new COSDictionary();
        this.dictionary.IsDirect = true;
    }

    public PDPropBuild(COSDictionary dict) {
        this.dictionary = dict;
        this.dictionary.IsDirect = true;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual PDPropBuildDataDict Filter {
        get {
            PDPropBuildDataDict filter = null;
            var filterDic = this.dictionary.GetCOSDictionary(COSName.Filter);
            if (filterDic != null) {
                filter = new PDPropBuildDataDict(filterDic);
            }
            return filter;
        }
    }

    public virtual void SetPDPropBuildFilter(PDPropBuildDataDict filter) {
        this.dictionary.SetItem(COSName.Filter, filter);
    }

    public virtual PDPropBuildDataDict PubSec {
        get {
            PDPropBuildDataDict pubSec = null;
            var pubSecDic = this.dictionary.GetCOSDictionary(COSName.PubSec);
            if (pubSecDic != null) {
                pubSec = new PDPropBuildDataDict(pubSecDic);
            }
            return pubSec;
        }
    }

    public virtual void SetPDPropBuildPubSec(PDPropBuildDataDict pubSec) {
        this.dictionary.SetItem(COSName.PubSec, pubSec);
    }

    public virtual PDPropBuildDataDict App {
        get {
            PDPropBuildDataDict app = null;
            var appDic = this.dictionary.GetCOSDictionary(COSName.App);
            if (appDic != null) {
                app = new PDPropBuildDataDict(appDic);
            }
            return app;
        }
    }

    public virtual void SetPDPropBuildApp(PDPropBuildDataDict app) {
        this.dictionary.SetItem(COSName.App, app);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
