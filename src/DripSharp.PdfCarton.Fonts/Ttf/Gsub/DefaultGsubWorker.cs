// Mechanically translated from: org/apache/fontbox/ttf/gsub/DefaultGsubWorker.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

class DefaultGsubWorker : IGsubWorker {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(DefaultGsubWorker));

    public virtual IList<int> ApplyTransforms(IList<int> originalGlyphIds) {
        LOG.LogWarning(
            "{Name} class does not perform actual GSUB substitutions. Perhaps the selected language is not yet supported by the FontBox library.",
            ((object)this).GetType().Name
        );
        return JavaCompat.UnmodifiableList(originalGlyphIds);
    }
}
