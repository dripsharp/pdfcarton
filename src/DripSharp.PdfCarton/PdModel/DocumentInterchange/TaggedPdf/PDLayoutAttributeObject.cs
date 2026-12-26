// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/taggedpdf/PDLayoutAttributeObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.TaggedPdf;

public class PDLayoutAttributeObject : PDStandardAttributeObject {
    public const string OwnerLayout = "Layout";

    const string PLACEMENT = "Placement";

    const string WRITING_MODE = "WritingMode";

    const string BACKGROUND_COLOR = "BackgroundColor";

    const string BORDER_COLOR = "BorderColor";

    const string BORDER_STYLE = "BorderStyle";

    const string BORDER_THICKNESS = "BorderThickness";

    const string PADDING = "Padding";

    const string COLOR = "Color";

    const string SPACE_BEFORE = "SpaceBefore";

    const string SPACE_AFTER = "SpaceAfter";

    const string START_INDENT = "StartIndent";

    const string END_INDENT = "EndIndent";

    const string TEXT_INDENT = "TextIndent";

    const string TEXT_ALIGN = "TextAlign";

    const string BBOX = "BBox";

    const string WIDTH = "Width";

    const string HEIGHT = "Height";

    const string BLOCK_ALIGN = "BlockAlign";

    const string INLINE_ALIGN = "InlineAlign";

    const string T_BORDER_STYLE = "TBorderStyle";

    const string T_PADDING = "TPadding";

    const string BASELINE_SHIFT = "BaselineShift";

    const string LINE_HEIGHT = "LineHeight";

    const string TEXT_DECORATION_COLOR = "TextDecorationColor";

    const string TEXT_DECORATION_THICKNESS = "TextDecorationThickness";

    const string TEXT_DECORATION_TYPE = "TextDecorationType";

    const string RUBY_ALIGN = "RubyAlign";

    const string RUBY_POSITION = "RubyPosition";

    const string GLYPH_ORIENTATION_VERTICAL = "GlyphOrientationVertical";

    const string COLUMN_COUNT = "ColumnCount";

    const string COLUMN_GAP = "ColumnGap";

    const string COLUMN_WIDTHS = "ColumnWidths";

    public const string PlacementBlock = "Block";

    public const string PlacementInline = "Inline";

    public const string PlacementBefore = "Before";

    public const string PlacementStart = "Start";

    public const string PlacementEnd = "End";

    public const string WritingModeLrtb = "LrTb";

    public const string WritingModeRltb = "RlTb";

    public const string WritingModeTbrl = "TbRl";

    public const string BorderStyleNone = "None";

    public const string BorderStyleHidden = "Hidden";

    public const string BorderStyleDotted = "Dotted";

    public const string BorderStyleDashed = "Dashed";

    public const string BorderStyleSolid = "Solid";

    public const string BorderStyleDouble = "Double";

    public const string BorderStyleGroove = "Groove";

    public const string BorderStyleRidge = "Ridge";

    public const string BorderStyleInset = "Inset";

    public const string BorderStyleOutset = "Outset";

    public const string TextAlignStart = "Start";

    public const string TextAlignCenter = "Center";

    public const string TextAlignEnd = "End";

    public const string TextAlignJustify = "Justify";

    public const string WidthAuto = "Auto";

    public const string HeightAuto = "Auto";

    public const string BlockAlignBefore = "Before";

    public const string BlockAlignMiddle = "Middle";

    public const string BlockAlignAfter = "After";

    public const string BlockAlignJustify = "Justify";

    public const string InlineAlignStart = "Start";

    public const string InlineAlignCenter = "Center";

    public const string InlineAlignEnd = "End";

    public const string LineHeightNormal = "Normal";

    public const string LineHeightAuto = "Auto";

    public const string TextDecorationTypeNone = "None";

    public const string TextDecorationTypeUnderline = "Underline";

    public const string TextDecorationTypeOverline = "Overline";

    public const string TextDecorationTypeLineThrough = "LineThrough";

    public const string RubyAlignStart = "Start";

    public const string RubyAlignCenter = "Center";

    public const string RubyAlignEnd = "End";

    public const string RubyAlignJustify = "Justify";

    public const string RubyAlignDistribute = "Distribute";

    public const string RubyPositionBefore = "Before";

    public const string RubyPositionAfter = "After";

    public const string RubyPositionWarichu = "Warichu";

    public const string RubyPositionInline = "Inline";

    public const string GlyphOrientationVerticalAuto = "Auto";

    public const string GlyphOrientationVerticalMinus180Degrees = "-180";

    public const string GlyphOrientationVerticalMinus90Degrees = "-90";

    public const string GlyphOrientationVerticalZeroDegrees = "0";

    public const string GlyphOrientationVertical90Degrees = "90";

    public const string GlyphOrientationVertical180Degrees = "180";

    public const string GlyphOrientationVertical270Degrees = "270";

    public const string GlyphOrientationVertical360Degrees = "360";

    public PDLayoutAttributeObject() {
        Owner = OwnerLayout;
    }

    public PDLayoutAttributeObject(COSDictionary dictionary) : base(dictionary) { }

    public virtual string Placement {
        get => GetName(PLACEMENT, PlacementInline);
        set => SetName(PLACEMENT, value);
    }

    public virtual string WritingMode {
        get => GetName(WRITING_MODE, WritingModeLrtb);
        set => SetName(WRITING_MODE, value);
    }

    public virtual PDGamma BackgroundColor {
        get => GetColor(BACKGROUND_COLOR);
        set => SetColor(BACKGROUND_COLOR, value);
    }

    public virtual object BorderColors => GetColorOrFourColors(BORDER_COLOR);

    public virtual void SetAllBorderColors(PDGamma borderColor) {
        SetColor(BORDER_COLOR, borderColor);
    }

    public virtual void SetBorderColors(PDFourColours borderColors) {
        SetFourColors(BORDER_COLOR, borderColors);
    }

    public virtual object BorderStyle => GetNameOrArrayOfName(BORDER_STYLE, BorderStyleNone);

    public virtual void SetAllBorderStyles(string borderStyle) {
        SetName(BORDER_STYLE, borderStyle);
    }

    public virtual void SetBorderStyles(string[] borderStyles) {
        SetArrayOfName(BORDER_STYLE, borderStyles);
    }

    public virtual object BorderThickness =>
        GetNumberOrArrayOfNumber(BORDER_THICKNESS, PDStandardAttributeObject.Unspecified);

    public virtual void SetAllBorderThicknesses(float borderThickness) {
        SetNumber(BORDER_THICKNESS, borderThickness);
    }

    public virtual void SetAllBorderThicknesses(int borderThickness) {
        SetNumber(BORDER_THICKNESS, borderThickness);
    }

    public virtual void SetBorderThicknesses(float[] borderThicknesses) {
        SetArrayOfNumber(BORDER_THICKNESS, borderThicknesses);
    }

    public virtual object Padding => GetNumberOrArrayOfNumber(PADDING, 0.0F);

    public virtual void SetAllPaddings(float padding) {
        SetNumber(PADDING, padding);
    }

    public virtual void SetAllPaddings(int padding) {
        SetNumber(PADDING, padding);
    }

    public virtual void SetPaddings(float[] paddings) {
        SetArrayOfNumber(PADDING, paddings);
    }

    public virtual PDGamma Color {
        get => GetColor(COLOR);
        set => SetColor(COLOR, value);
    }

    public virtual float SpaceBefore {
        get => GetNumber(SPACE_BEFORE, 0.0F);
        set => SetNumber(SPACE_BEFORE, value);
    }

    public virtual void SetSpaceBefore(int spaceBefore) {
        SetNumber(SPACE_BEFORE, spaceBefore);
    }

    public virtual float SpaceAfter {
        get => GetNumber(SPACE_AFTER, 0.0F);
        set => SetNumber(SPACE_AFTER, value);
    }

    public virtual void SetSpaceAfter(int spaceAfter) {
        SetNumber(SPACE_AFTER, spaceAfter);
    }

    public virtual float StartIndent {
        get => GetNumber(START_INDENT, 0.0F);
        set => SetNumber(START_INDENT, value);
    }

    public virtual void SetStartIndent(int startIndent) {
        SetNumber(START_INDENT, startIndent);
    }

    public virtual float EndIndent {
        get => GetNumber(END_INDENT, 0.0F);
        set => SetNumber(END_INDENT, value);
    }

    public virtual void SetEndIndent(int endIndent) {
        SetNumber(END_INDENT, endIndent);
    }

    public virtual float TextIndent {
        get => GetNumber(TEXT_INDENT, 0.0F);
        set => SetNumber(TEXT_INDENT, value);
    }

    public virtual void SetTextIndent(int textIndent) {
        SetNumber(TEXT_INDENT, textIndent);
    }

    public virtual string TextAlign {
        get => GetName(TEXT_ALIGN, TextAlignStart);
        set => SetName(TEXT_ALIGN, value);
    }

    public virtual PDRectangle BBox {
        get {
            var array = COSObject.GetCOSArray(COSName.Bbox);
            if (array != null) {
                return new PDRectangle(array);
            }
            return null;
        }
        set {
            var name = BBOX;
            var oldValue = COSObject.GetDictionaryObject(name);
            COSObject.SetItem(name, value);
            COSBase newValue = value == null ? (COSBase)null : value.COSObject;
            PotentiallyNotifyChanged(oldValue, newValue);
        }
    }

    public virtual object Width => GetNumberOrName(WIDTH, WidthAuto);

    public virtual void SetWidthAuto() {
        SetName(WIDTH, WidthAuto);
    }

    public virtual void SetWidth(float width) {
        SetNumber(WIDTH, width);
    }

    public virtual void SetWidth(int width) {
        SetNumber(WIDTH, width);
    }

    public virtual object Height => GetNumberOrName(HEIGHT, HeightAuto);

    public virtual void SetHeightAuto() {
        SetName(HEIGHT, HeightAuto);
    }

    public virtual void SetHeight(float height) {
        SetNumber(HEIGHT, height);
    }

    public virtual void SetHeight(int height) {
        SetNumber(HEIGHT, height);
    }

    public virtual string BlockAlign {
        get => GetName(BLOCK_ALIGN, BlockAlignBefore);
        set => SetName(BLOCK_ALIGN, value);
    }

    public virtual string InlineAlign {
        get => GetName(INLINE_ALIGN, InlineAlignStart);
        set => SetName(INLINE_ALIGN, value);
    }

    public virtual object TBorderStyle => GetNameOrArrayOfName(T_BORDER_STYLE, BorderStyleNone);

    public virtual void SetAllTBorderStyles(string tBorderStyle) {
        SetName(T_BORDER_STYLE, tBorderStyle);
    }

    public virtual void SetTBorderStyles(string[] tBorderStyles) {
        SetArrayOfName(T_BORDER_STYLE, tBorderStyles);
    }

    public virtual object TPadding => GetNumberOrArrayOfNumber(T_PADDING, 0.0F);

    public virtual void SetAllTPaddings(float tPadding) {
        SetNumber(T_PADDING, tPadding);
    }

    public virtual void SetAllTPaddings(int tPadding) {
        SetNumber(T_PADDING, tPadding);
    }

    public virtual void SetTPaddings(float[] tPaddings) {
        SetArrayOfNumber(T_PADDING, tPaddings);
    }

    public virtual float BaselineShift {
        get => GetNumber(BASELINE_SHIFT, 0.0F);
        set => SetNumber(BASELINE_SHIFT, value);
    }

    public virtual void SetBaselineShift(int baselineShift) {
        SetNumber(BASELINE_SHIFT, baselineShift);
    }

    public virtual object LineHeight => GetNumberOrName(LINE_HEIGHT, LineHeightNormal);

    public virtual void SetLineHeightNormal() {
        SetName(LINE_HEIGHT, LineHeightNormal);
    }

    public virtual void SetLineHeightAuto() {
        SetName(LINE_HEIGHT, LineHeightAuto);
    }

    public virtual void SetLineHeight(float lineHeight) {
        SetNumber(LINE_HEIGHT, lineHeight);
    }

    public virtual void SetLineHeight(int lineHeight) {
        SetNumber(LINE_HEIGHT, lineHeight);
    }

    public virtual PDGamma TextDecorationColor {
        get => GetColor(TEXT_DECORATION_COLOR);
        set => SetColor(TEXT_DECORATION_COLOR, value);
    }

    public virtual float TextDecorationThickness {
        get => GetNumber(TEXT_DECORATION_THICKNESS);
        set => SetNumber(TEXT_DECORATION_THICKNESS, value);
    }

    public virtual void SetTextDecorationThickness(int textDecorationThickness) {
        SetNumber(TEXT_DECORATION_THICKNESS, textDecorationThickness);
    }

    public virtual string TextDecorationType {
        get => GetName(TEXT_DECORATION_TYPE, TextDecorationTypeNone);
        set => SetName(TEXT_DECORATION_TYPE, value);
    }

    public virtual string RubyAlign {
        get => GetName(RUBY_ALIGN, RubyAlignDistribute);
        set => SetName(RUBY_ALIGN, value);
    }

    public virtual string RubyPosition {
        get => GetName(RUBY_POSITION, RubyPositionBefore);
        set => SetName(RUBY_POSITION, value);
    }

    public virtual string GlyphOrientationVertical {
        get => GetName(GLYPH_ORIENTATION_VERTICAL, GlyphOrientationVerticalAuto);
        set => SetName(GLYPH_ORIENTATION_VERTICAL, value);
    }

    public virtual int ColumnCount {
        get => GetInteger(COLUMN_COUNT, 1);
        set => SetInteger(COLUMN_COUNT, value);
    }

    public virtual object ColumnGap =>
        GetNumberOrArrayOfNumber(COLUMN_GAP, PDStandardAttributeObject.Unspecified);

    public virtual void SetColumnGap(float columnGap) {
        SetNumber(COLUMN_GAP, columnGap);
    }

    public virtual void SetColumnGap(int columnGap) {
        SetNumber(COLUMN_GAP, columnGap);
    }

    public virtual void SetColumnGaps(float[] columnGaps) {
        SetArrayOfNumber(COLUMN_GAP, columnGaps);
    }

    public virtual object ColumnWidths =>
        GetNumberOrArrayOfNumber(COLUMN_WIDTHS, PDStandardAttributeObject.Unspecified);

    public virtual void SetAllColumnWidths(float columnWidth) {
        SetNumber(COLUMN_WIDTHS, columnWidth);
    }

    public virtual void SetAllColumnWidths(int columnWidth) {
        SetNumber(COLUMN_WIDTHS, columnWidth);
    }

    public virtual void SetColumnWidths(float[] columnWidths) {
        SetArrayOfNumber(COLUMN_WIDTHS, columnWidths);
    }

    public override string ToString() {
        var sb = new StringBuilder().Append(base.ToString());
        if (IsSpecified(PLACEMENT)) {
            sb.Append(", Placement=").Append(Placement);
        }
        if (IsSpecified(WRITING_MODE)) {
            sb.Append(", WritingMode=").Append(WritingMode);
        }
        if (IsSpecified(BACKGROUND_COLOR)) {
            sb.Append(", BackgroundColor=").Append(JavaCompat.StringValueOf(BackgroundColor));
        }
        if (IsSpecified(BORDER_COLOR)) {
            sb.Append(", BorderColor=").Append(JavaCompat.StringValueOf(BorderColors));
        }
        if (IsSpecified(BORDER_STYLE)) {
            var borderStyle = BorderStyle;
            sb.Append(", BorderStyle=");
            if (borderStyle is string[]) {
                sb.Append(PDAttributeObject.ArrayToString((string[])borderStyle));
            } else {
                sb.Append(JavaCompat.StringValueOf(borderStyle));
            }
        }
        if (IsSpecified(BORDER_THICKNESS)) {
            var borderThickness = BorderThickness;
            sb.Append(", BorderThickness=");
            if (borderThickness is float[]) {
                sb.Append(PDAttributeObject.ArrayToString((float[])borderThickness));
            } else {
                sb.Append(JavaCompat.StringValueOf(borderThickness));
            }
        }
        if (IsSpecified(PADDING)) {
            var padding = Padding;
            sb.Append(", Padding=");
            if (padding is float[]) {
                sb.Append(PDAttributeObject.ArrayToString((float[])padding));
            } else {
                sb.Append(JavaCompat.StringValueOf(padding));
            }
        }
        if (IsSpecified(COLOR)) {
            sb.Append(", Color=").Append(JavaCompat.StringValueOf(Color));
        }
        if (IsSpecified(SPACE_BEFORE)) {
            JavaCompat.StringBuilderAppendInvariant(sb.Append(", SpaceBefore="), SpaceBefore);
        }
        if (IsSpecified(SPACE_AFTER)) {
            JavaCompat.StringBuilderAppendInvariant(sb.Append(", SpaceAfter="), SpaceAfter);
        }
        if (IsSpecified(START_INDENT)) {
            JavaCompat.StringBuilderAppendInvariant(sb.Append(", StartIndent="), StartIndent);
        }
        if (IsSpecified(END_INDENT)) {
            JavaCompat.StringBuilderAppendInvariant(sb.Append(", EndIndent="), EndIndent);
        }
        if (IsSpecified(TEXT_INDENT)) {
            JavaCompat.StringBuilderAppendInvariant(sb.Append(", TextIndent="), TextIndent);
        }
        if (IsSpecified(TEXT_ALIGN)) {
            sb.Append(", TextAlign=").Append(TextAlign);
        }
        if (IsSpecified(BBOX)) {
            sb.Append(", BBox=").Append(JavaCompat.StringValueOf(BBox));
        }
        if (IsSpecified(WIDTH)) {
            sb.Append(", Width=").Append(JavaCompat.StringValueOf(Width));
        }
        if (IsSpecified(HEIGHT)) {
            sb.Append(", Height=").Append(JavaCompat.StringValueOf(Height));
        }
        if (IsSpecified(BLOCK_ALIGN)) {
            sb.Append(", BlockAlign=").Append(BlockAlign);
        }
        if (IsSpecified(INLINE_ALIGN)) {
            sb.Append(", InlineAlign=").Append(InlineAlign);
        }
        if (IsSpecified(T_BORDER_STYLE)) {
            var tBorderStyle = TBorderStyle;
            sb.Append(", TBorderStyle=");
            if (tBorderStyle is string[]) {
                sb.Append(PDAttributeObject.ArrayToString((string[])tBorderStyle));
            } else {
                sb.Append(JavaCompat.StringValueOf(tBorderStyle));
            }
        }
        if (IsSpecified(T_PADDING)) {
            var tPadding = TPadding;
            sb.Append(", TPadding=");
            if (tPadding is float[]) {
                sb.Append(PDAttributeObject.ArrayToString((float[])tPadding));
            } else {
                sb.Append(JavaCompat.StringValueOf(tPadding));
            }
        }
        if (IsSpecified(BASELINE_SHIFT)) {
            JavaCompat.StringBuilderAppendInvariant(sb.Append(", BaselineShift="), BaselineShift);
        }
        if (IsSpecified(LINE_HEIGHT)) {
            sb.Append(", LineHeight=").Append(JavaCompat.StringValueOf(LineHeight));
        }
        if (IsSpecified(TEXT_DECORATION_COLOR)) {
            sb.Append(", TextDecorationColor=")
                .Append(JavaCompat.StringValueOf(TextDecorationColor));
        }
        if (IsSpecified(TEXT_DECORATION_THICKNESS)) {
            JavaCompat.StringBuilderAppendInvariant(
                sb.Append(", TextDecorationThickness="),
                TextDecorationThickness
            );
        }
        if (IsSpecified(TEXT_DECORATION_TYPE)) {
            sb.Append(", TextDecorationType=").Append(TextDecorationType);
        }
        if (IsSpecified(RUBY_ALIGN)) {
            sb.Append(", RubyAlign=").Append(RubyAlign);
        }
        if (IsSpecified(RUBY_POSITION)) {
            sb.Append(", RubyPosition=").Append(RubyPosition);
        }
        if (IsSpecified(GLYPH_ORIENTATION_VERTICAL)) {
            sb.Append(", GlyphOrientationVertical=").Append(GlyphOrientationVertical);
        }
        if (IsSpecified(COLUMN_COUNT)) {
            sb.Append(", ColumnCount=").Append(ColumnCount);
        }
        if (IsSpecified(COLUMN_GAP)) {
            var columnGap = ColumnGap;
            sb.Append(", ColumnGap=");
            if (columnGap is float[]) {
                sb.Append(PDAttributeObject.ArrayToString((float[])columnGap));
            } else {
                sb.Append(JavaCompat.StringValueOf(columnGap));
            }
        }
        if (IsSpecified(COLUMN_WIDTHS)) {
            var columnWidth = ColumnWidths;
            sb.Append(", ColumnWidths=");
            if (columnWidth is float[]) {
                sb.Append(PDAttributeObject.ArrayToString((float[])columnWidth));
            } else {
                sb.Append(JavaCompat.StringValueOf(columnWidth));
            }
        }
        return sb.ToString();
    }
}
