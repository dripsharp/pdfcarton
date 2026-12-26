// Mechanically translated from: org/apache/pdfbox/pdmodel/font/FontCache.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Concurrent;
using System.Collections.Generic;
using DripSharp.PdfCarton.Fonts;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font;

public sealed class FontCache {
    readonly IDictionary<FontInfo, JavaSoftReference<IFontBoxFont>> cache =
        new ConcurrentDictionary<FontInfo, JavaSoftReference<IFontBoxFont>>();

    public void AddFont(FontInfo info, IFontBoxFont font) {
        this.cache[info] = new JavaSoftReference<IFontBoxFont>(font);
    }

    public IFontBoxFont GetFont(FontInfo info) {
        var reference = JavaCompat.MapGet(this.cache, info);
        return reference != null ? reference.Get() : (IFontBoxFont)null;
    }
}
