// Mechanically translated from: org/apache/pdfbox/preflight/utils/RenderingIntents.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Utils;

public sealed class RenderingIntents {
    static readonly IList<COSName> RENDERING_INTENTS = null;

    static RenderingIntents() {
        IList<COSName> al = new List<COSName>(4);
        al.Add(COSName.RelativeColorimetric);
        al.Add(COSName.AbsoluteColorimetric);
        al.Add(COSName.Perceptual);
        al.Add(COSName.Saturation);
        RENDERING_INTENTS = JavaCompat.UnmodifiableList(al);
    }

    RenderingIntents() { }

    public static bool Contains(COSName renderingIntent) {
        return RENDERING_INTENTS.Contains(renderingIntent);
    }
}
