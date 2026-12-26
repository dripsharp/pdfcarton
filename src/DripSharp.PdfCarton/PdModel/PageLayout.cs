// Mechanically translated from: org/apache/pdfbox/pdmodel/PageLayout.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel;

public sealed class PageLayout {
    [JavaEnumName("SINGLE_PAGE")]
    [JavaEnumOrdinal(0)]
    public static readonly PageLayout SinglePage = new PageLayout("SinglePage");

    [JavaEnumName("ONE_COLUMN")]
    [JavaEnumOrdinal(1)]
    public static readonly PageLayout OneColumn = new PageLayout("OneColumn");

    [JavaEnumName("TWO_COLUMN_LEFT")]
    [JavaEnumOrdinal(2)]
    public static readonly PageLayout TwoColumnLeft = new PageLayout("TwoColumnLeft");

    [JavaEnumName("TWO_COLUMN_RIGHT")]
    [JavaEnumOrdinal(3)]
    public static readonly PageLayout TwoColumnRight = new PageLayout("TwoColumnRight");

    [JavaEnumName("TWO_PAGE_LEFT")]
    [JavaEnumOrdinal(4)]
    public static readonly PageLayout TwoPageLeft = new PageLayout("TwoPageLeft");

    [JavaEnumName("TWO_PAGE_RIGHT")]
    [JavaEnumOrdinal(5)]
    public static readonly PageLayout TwoPageRight = new PageLayout("TwoPageRight");

    public static PageLayout FromString(string value) {
        foreach (var instance in Values()) {
            if (instance.value == value) {
                return instance;
            }
        }
        throw new ArgumentException(value);
    }

    readonly string value = null;

    PageLayout(string value) {
        this.value = value;
    }

    public string StringValue => this.value;

    public static PageLayout[] Values() => JavaCompat.EnumValues<PageLayout>();

    public static PageLayout ValueOf(string name) => JavaCompat.EnumValueOf<PageLayout>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
