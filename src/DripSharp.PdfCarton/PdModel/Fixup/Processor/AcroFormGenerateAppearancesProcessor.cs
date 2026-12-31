// Mechanically translated from: org/apache/pdfbox/pdmodel/fixup/processor/AcroFormGenerateAppearancesProcessor.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Fixup.Processor;

public class AcroFormGenerateAppearancesProcessor : AbstractProcessor {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(AcroFormGenerateAppearancesProcessor));

    public AcroFormGenerateAppearancesProcessor(PDDocument document) : base(document) { }

    public override void Process() {
        var acroForm = base.Document.DocumentCatalog.GetAcroForm((IPDDocumentFixup)null);
        if (acroForm != null) {
            try {
                LOG.LogDebug(
                    "trying to generate appearance streams for fields as NeedAppearances is true()"
                );
                acroForm.RefreshAppearances();
                acroForm.SetNeedAppearances((bool?)false);
            } catch (LimitExceededException ex) {
                base.Document.DocumentCatalog.LacksFieldAppearances = true;
                LOG.LogWarning(
                    "{Message} The other fields keep the appearance they had, if any, and NeedAppearances stays true",
                    ex.Message
                );
            } catch (Exception ex)
                when (ex is IOException or ArgumentException && ExceptionFilters.CanHandle(ex)) {
                LOG.LogDebug("couldn't generate appearance stream for some fields - check output");
                LOG.LogDebug("{Message}", ex.Message);
            }
        }
    }
}
