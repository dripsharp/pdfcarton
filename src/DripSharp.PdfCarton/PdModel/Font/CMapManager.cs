// Mechanically translated from: org/apache/pdfbox/pdmodel/font/CMapManager.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Concurrent;
using System.Collections.Generic;
using DripSharp.PdfCarton.Fonts.Cmap;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font;

sealed class CMapManager {
    static readonly IDictionary<string, CMap> CMAP_CACHE = new ConcurrentDictionary<string, CMap>();

    CMapManager() { }

    public static CMap GetPredefinedCMap(string cMapName) {
        var cmap = JavaCompat.MapGet(CMAP_CACHE, cMapName);
        if (cmap != null) {
            return cmap;
        }
        var targetCmap = new CMapParser().ParsePredefined(cMapName);
        CMAP_CACHE[targetCmap.Name] = targetCmap;
        return targetCmap;
    }

    public static CMap ParseCMap(IRandomAccessRead randomAccessRead) {
        CMap targetCmap = null;
        if (randomAccessRead != null) {
            targetCmap = new CMapParser().Parse(randomAccessRead);
        }
        return targetCmap;
    }
}
