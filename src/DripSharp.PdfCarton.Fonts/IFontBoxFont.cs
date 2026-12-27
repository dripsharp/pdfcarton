// Mechanically translated from: org/apache/fontbox/FontBoxFont.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Util;

namespace DripSharp.PdfCarton.Fonts;

public interface IFontBoxFont {
    public string Name { get; }

    public BoundingBox FontBBox { get; }

    public IList<IConvertible> FontMatrix { get; }

    public Path2D GetPath(string name);

    public float GetWidth(string name);

    public bool HasGlyph(string name);
}
