// Mechanically translated from: org/apache/pdfbox/rendering/ImageType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Rendering;

public abstract class ImageType {
    [JavaEnumName("BINARY")]
    [JavaEnumOrdinal(0)]
    public static readonly ImageType Binary = new Anonymous_27__867();

    [JavaEnumName("GRAY")]
    [JavaEnumOrdinal(1)]
    public static readonly ImageType Gray = new Anonymous_37__695();

    [JavaEnumName("RGB")]
    [JavaEnumOrdinal(2)]
    public static readonly ImageType Rgb = new Anonymous_47__524();

    [JavaEnumName("ARGB")]
    [JavaEnumOrdinal(3)]
    public static readonly ImageType Argb = new Anonymous_57__347();

    [JavaEnumName("BGR")]
    [JavaEnumOrdinal(4)]
    public static readonly ImageType Bgr = new Anonymous_67__177();

    internal abstract int ToBufferedImageType();

    ImageType() { }

    sealed class Anonymous_27__867 : ImageType {
        public Anonymous_27__867() { }

        internal override int ToBufferedImageType() {
            return DrawingHelpers.TYPE_BYTE_BINARY;
        }
    }

    sealed class Anonymous_37__695 : ImageType {
        public Anonymous_37__695() { }

        internal override int ToBufferedImageType() {
            return DrawingHelpers.TYPE_BYTE_GRAY;
        }
    }

    sealed class Anonymous_47__524 : ImageType {
        public Anonymous_47__524() { }

        internal override int ToBufferedImageType() {
            return DrawingHelpers.TYPE_INT_RGB;
        }
    }

    sealed class Anonymous_57__347 : ImageType {
        public Anonymous_57__347() { }

        internal override int ToBufferedImageType() {
            return DrawingHelpers.TYPE_INT_ARGB;
        }
    }

    sealed class Anonymous_67__177 : ImageType {
        public Anonymous_67__177() { }

        internal override int ToBufferedImageType() {
            return DrawingHelpers.TYPE_3BYTE_BGR;
        }
    }

    public static ImageType[] Values() => JavaCompat.EnumValues<ImageType>();

    public static ImageType ValueOf(string name) => JavaCompat.EnumValueOf<ImageType>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
