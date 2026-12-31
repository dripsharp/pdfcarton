// Mechanically translated from: org/apache/pdfbox/rendering/GlyphCache.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Rendering;

sealed class GlyphCache {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(GlyphCache));

    readonly IPDVectorFont font = null;

    readonly IDictionary<int, Path2D> cache = JavaCompat.NewJavaDictionary<int, Path2D>();

    internal GlyphCache(IPDVectorFont font) {
        this.font = font;
    }

    public Path2D GetPathForCharacterCode(int code) {
        var path = JavaCompat.MapGet(this.cache, code);
        if (path != null) {
            return path;
        }
        try {
            if (!this.font.HasGlyph(code)) {
                var fontName = ((IPDFontLike)this.font).Name;
                if (this.font is PDType0Font) {
                    var cid = ((PDType0Font)this.font).CodeToCID(code);
                    var cidHex = JavaCompat.JavaStringFormat("%04x", cid);
                    LOG.LogWarning(
                        "No glyph for code {Code} (CID {CidHex}) in font {FontName}",
                        code,
                        cidHex,
                        fontName
                    );
                } else {
                    if (this.font is PDSimpleFont) {
                        var simpleFont = (PDSimpleFont)this.font;
                        LOG.LogWarning(
                            "No glyph for code {Code} in {Name} {FontName} (embedded or system font used: {FontBoxFontName})",
                            code,
                            ((object)this.font).GetType().Name,
                            fontName,
                            simpleFont.FontBoxFont.Name
                        );
                        if (code == 10 && simpleFont.IsStandard14) {
                            path = PathHelpers.CreatePath();
                            this.cache[code] = path;
                            return path;
                        }
                    } else {
                        LOG.LogWarning(
                            "No glyph for code {Code} in font {FontName}",
                            code,
                            fontName
                        );
                    }
                }
            }
            path = this.font.GetNormalizedPath(code);
            this.cache[code] = path;
            return path;
        } catch (Exception e) when (ExceptionFilters.CanHandle(e)) {
            var fontName = ((IPDFontLike)this.font).Name;
            LOG.LogError(
                e,
                "Glyph rendering failed for code {Code} in font {FontName}",
                code,
                fontName
            );
            return PathHelpers.CreatePath();
        }
    }
}
