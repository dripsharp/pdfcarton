// Mechanically translated from: org/apache/pdfbox/pdmodel/fixup/processor/AcroFormDefaultsProcessor.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Interactive.Form;

namespace DripSharp.PdfCarton.PdModel.Fixup.Processor;

public class AcroFormDefaultsProcessor : AbstractProcessor {
    public AcroFormDefaultsProcessor(PDDocument document) : base(document) { }

    public override void Process() {
        var acroForm = base.Document.DocumentCatalog.GetAcroForm((IPDDocumentFixup)null);
        if (acroForm != null) {
            VerifyOrCreateDefaults(acroForm);
        }
    }

    void VerifyOrCreateDefaults(PDAcroForm acroForm) {
        string adobeDefaultAppearanceString = "/Helv 0 Tf 0 g ";
        if (acroForm.DefaultAppearance.Length == 0) {
            acroForm.DefaultAppearance = adobeDefaultAppearanceString;
            ((ICOSUpdateInfo)acroForm.COSObject).IsNeedToBeUpdated = true;
        }
        var defaultResources = acroForm.DefaultResources;
        if (defaultResources == null) {
            defaultResources = new PDResources();
            acroForm.DefaultResources = defaultResources;
            ((ICOSUpdateInfo)acroForm.COSObject).IsNeedToBeUpdated = true;
        }
        var fontDict = defaultResources.COSObject.GetCOSDictionary(COSName.Font);
        if (fontDict == null) {
            fontDict = new COSDictionary();
            defaultResources.COSObject.SetItem(COSName.Font, fontDict);
        }
        if (!fontDict.ContainsKey(COSName.Helv)) {
            defaultResources.Put(COSName.Helv, new PDType1Font(Standard14Fonts.FontName.Helvetica));
            ((ICOSUpdateInfo)defaultResources.COSObject).IsNeedToBeUpdated = true;
            ((ICOSUpdateInfo)fontDict).IsNeedToBeUpdated = true;
        }
        if (!fontDict.ContainsKey(COSName.ZaDb)) {
            defaultResources.Put(
                COSName.ZaDb,
                new PDType1Font(Standard14Fonts.FontName.ZapfDingbats)
            );
            ((ICOSUpdateInfo)defaultResources.COSObject).IsNeedToBeUpdated = true;
            ((ICOSUpdateInfo)fontDict).IsNeedToBeUpdated = true;
        }
    }
}
