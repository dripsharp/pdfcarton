// Mechanically translated from: org/apache/fontbox/ttf/gsub/GsubWorkerFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Fonts.Ttf.Model;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class GsubWorkerFactory {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(GsubWorkerFactory));

    public virtual IGsubWorker GetGsubWorker(ICmapLookup cmapLookup, IGsubData gsubData) {
        if (LOG.IsEnabled(LogLevel.Debug)) {
            LOG.LogDebug("Language: {Language}", gsubData.Language);
        }
        switch (gsubData.Language) {
            case Language.Bengali:
                return new GsubWorkerForBengali(cmapLookup, gsubData);
            case Language.Devanagari:
                return new GsubWorkerForDevanagari(cmapLookup, gsubData);
            case Language.Gujarati:
                return new GsubWorkerForGujarati(cmapLookup, gsubData);
            case Language.Latin:
                return new GsubWorkerForLatin(gsubData);
            case Language.Dflt:
                return new GsubWorkerForDflt(gsubData);
            default:
                return new DefaultGsubWorker();
        }
    }
}
