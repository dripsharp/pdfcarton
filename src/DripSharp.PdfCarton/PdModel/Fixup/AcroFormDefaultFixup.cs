// Mechanically translated from: org/apache/pdfbox/pdmodel/fixup/AcroFormDefaultFixup.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.PdModel.Fixup.Processor;

namespace DripSharp.PdfCarton.PdModel.Fixup;

public class AcroFormDefaultFixup : AbstractFixup {
    public AcroFormDefaultFixup(PDDocument document) : base(document) { }

    public override void Apply() {
        new AcroFormDefaultsProcessor(base.Document).Process();
        var acroForm = base.Document.DocumentCatalog.GetAcroForm((IPDDocumentFixup)null);
        if (acroForm != null && acroForm.NeedAppearances) {
            if (acroForm.Fields.Count == 0) {
                new AcroFormOrphanWidgetsProcessor(base.Document).Process();
            }
            new AcroFormGenerateAppearancesProcessor(base.Document).Process();
        }
    }
}
