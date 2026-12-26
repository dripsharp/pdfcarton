// Mechanically translated from: org/apache/fontbox/util/BoundingBox.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Util;

public class BoundingBox {
    float lowerLeftX = default;

    float lowerLeftY = default;

    float upperRightX = default;

    float upperRightY = default;

    public BoundingBox() { }

    public BoundingBox(float minX, float minY, float maxX, float maxY) {
        this.lowerLeftX = minX;
        this.lowerLeftY = minY;
        this.upperRightX = maxX;
        this.upperRightY = maxY;
    }

    public BoundingBox(IList<IConvertible> numbers) {
        this.lowerLeftX = Convert.ToSingle(numbers[0], CultureInfo.InvariantCulture);
        this.lowerLeftY = Convert.ToSingle(numbers[1], CultureInfo.InvariantCulture);
        this.upperRightX = Convert.ToSingle(numbers[2], CultureInfo.InvariantCulture);
        this.upperRightY = Convert.ToSingle(numbers[3], CultureInfo.InvariantCulture);
    }

    public virtual float LowerLeftX {
        get => this.lowerLeftX;
        set => this.lowerLeftX = value;
    }

    public virtual float LowerLeftY {
        get => this.lowerLeftY;
        set => this.lowerLeftY = value;
    }

    public virtual float UpperRightX {
        get => this.upperRightX;
        set => this.upperRightX = value;
    }

    public virtual float UpperRightY {
        get => this.upperRightY;
        set => this.upperRightY = value;
    }

    public virtual float Width => UpperRightX - LowerLeftX;

    public virtual float Height => UpperRightY - LowerLeftY;

    public virtual bool Contains(float x, float y) {
        return x >= this.lowerLeftX
            && x <= this.upperRightX
            && y >= this.lowerLeftY
            && y <= this.upperRightY;
    }

    public override string ToString() {
        return $"[{JavaCompat.StringValueOf(LowerLeftX)},{JavaCompat.StringValueOf(LowerLeftY)},{JavaCompat.StringValueOf(UpperRightX)},{JavaCompat.StringValueOf(UpperRightY)}]";
    }
}
