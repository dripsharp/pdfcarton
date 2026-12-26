// Mechanically translated from: org/apache/pdfbox/pdmodel/PageMode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel;

public sealed class PageMode {
    [JavaEnumName("USE_NONE")]
    [JavaEnumOrdinal(0)]
    public static readonly PageMode UseNone = new PageMode("UseNone");

    [JavaEnumName("USE_OUTLINES")]
    [JavaEnumOrdinal(1)]
    public static readonly PageMode UseOutlines = new PageMode("UseOutlines");

    [JavaEnumName("USE_THUMBS")]
    [JavaEnumOrdinal(2)]
    public static readonly PageMode UseThumbs = new PageMode("UseThumbs");

    [JavaEnumName("FULL_SCREEN")]
    [JavaEnumOrdinal(3)]
    public static readonly PageMode FullScreen = new PageMode("FullScreen");

    [JavaEnumName("USE_OPTIONAL_CONTENT")]
    [JavaEnumOrdinal(4)]
    public static readonly PageMode UseOptionalContent = new PageMode("UseOC");

    [JavaEnumName("USE_ATTACHMENTS")]
    [JavaEnumOrdinal(5)]
    public static readonly PageMode UseAttachments = new PageMode("UseAttachments");

    public static PageMode FromString(string value) {
        foreach (var instance in Values()) {
            if (instance.value == value) {
                return instance;
            }
        }
        throw new ArgumentException(value);
    }

    readonly string value = null;

    PageMode(string value) {
        this.value = value;
    }

    public string StringValue => this.value;

    public static PageMode[] Values() => JavaCompat.EnumValues<PageMode>();

    public static PageMode ValueOf(string name) => JavaCompat.EnumValueOf<PageMode>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
