// Mechanically translated from: org/apache/pdfbox/pdmodel/font/FontMappers.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.PdModel.Font;

public sealed class FontMappers {
    static IFontMapper instance = null;

    FontMappers() { }

    internal class DefaultFontMapper {
        internal static readonly IFontMapper INSTANCE = new FontMapperImpl();
    }

    public static IFontMapper Instance {
        get {
            if (instance == null) {
                instance = DefaultFontMapper.INSTANCE;
            }
            return instance;
        }
    }

    public static void Set(IFontMapper fontMapper) {
        instance = fontMapper;
    }
}
