// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/AppearanceGeneratorHelper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdfWriter;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

class AppearanceGeneratorHelper {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(AppearanceGeneratorHelper));

    static readonly Operator BMC = Operator.GetOperator("BMC");

    static readonly Operator EMC = Operator.GetOperator("EMC");

    static readonly Regex PATTERN = JavaCompat.CompileRegex(
        "\\u000D\\u000A|[\\u000A\\u000B\\u000C\\u000D\\u0085\\u2028\\u2029]"
    );

    readonly PDVariableText field = null;

    PDDefaultAppearanceString defaultAppearance = null;

    string value = null;

    static readonly float[] HIGHLIGHT_COLOR = new float[] {
        153 / 255.0F,
        193 / 255.0F,
        215 / 255.0F,
    };

    const int FONTSCALE = 1000;

    const float DEFAULT_FONT_SIZE = 12;

    const float MINIMUM_FONT_SIZE = 4;

    const float DEFAULT_PADDING = 0.5F;

    // More than fits on an A4 page at the smallest automatic font size, about 55,000.
    const int MAX_VALUE_LENGTH = 100_000;

    internal AppearanceGeneratorHelper(PDVariableText field) {
        this.field = field;
        ValidateAndEnsureAcroFormResources();
        try {
            this.defaultAppearance = field.DefaultAppearanceString;
        } catch (IOException ex) when (ExceptionFilters.CanHandle(ex)) {
            throw new IOException(
                $"Could not process default appearance string '{field.DefaultAppearance}' for field '{field.FullyQualifiedName}': {ex.Message}",
                ex
            );
        }
    }

    void ValidateAndEnsureAcroFormResources() {
        var acroFormResources = this.field.AcroForm.DefaultResources;
        if (acroFormResources == null) {
            return;
        }
        foreach (var widget in this.field.Widgets) {
            PageBudget.Check();
            var stream = widget.GetNormalAppearanceStream();
            if (stream == null) {
                continue;
            }
            var widgetResources = stream.Resources;
            if (widgetResources == null) {
                continue;
            }
            var widgetFontDict = widgetResources.COSObject.GetCOSDictionary(COSName.Font);
            var acroFormFontDict = acroFormResources.COSObject.GetCOSDictionary(COSName.Font);
            foreach (var fontResourceName in widgetResources.FontNames) {
                // A font that cannot be loaded is not cached, so each widget tries it again.
                PageBudget.Check();
                try {
                    if (acroFormResources.GetFont(fontResourceName) == null) {
                        LOG.LogDebug(
                            "Adding font resource {FontResourceName} from widget to AcroForm",
                            fontResourceName
                        );
                        acroFormFontDict.SetItem(
                            fontResourceName,
                            widgetFontDict.GetItem(fontResourceName)
                        );
                    }
                } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
                    LOG.LogWarning(e, "Unable to match field level font with AcroForm font");
                }
            }
        }
    }

    // PDFBox puts a new or half-made appearance into the widget first. Here a widget gets its new one
    // when that is complete, and keeps what it had if a limit or an error ends the work.
    public virtual void SetAppearanceValue(string apValue) {
        this.value = LimitLength(GetFormattedValue(apValue));
        if (this.field is PDTextField && !((PDTextField)this.field).IsMultiline) {
            this.value = JavaCompat.RegexMatcher(PATTERN, this.value).ReplaceAll(" ");
        }
        foreach (var widget in this.field.Widgets) {
            PageBudget.Check();
            if (widget.COSObject.ContainsKey("PMD")) {
                LOG.LogWarning(
                    "widget of field {FullyQualifiedName} is a PaperMetaData widget, no appearance stream created",
                    this.field.FullyQualifiedName
                );
                continue;
            }
            var acroFormAppearance = this.defaultAppearance;
            if (widget.COSObject.GetDictionaryObject(COSName.Da) != null) {
                this.defaultAppearance = GetWidgetDefaultAppearanceString(widget);
            }
            var rect = widget.Rectangle;
            if (rect == null) {
                widget.COSObject.RemoveItem(COSName.Ap);
                LOG.LogWarning(
                    "widget of field {FullyQualifiedName} has no rectangle, no appearance stream created",
                    this.field.FullyQualifiedName
                );
                continue;
            }
            var appearanceDict = widget.Appearance;
            if (appearanceDict == null) {
                appearanceDict = new PDAppearanceDictionary();
            }
            var appearance = appearanceDict.NormalAppearance;
            PDAppearanceStream appearanceStream;
            bool isNew = false;
            if (IsValidAppearanceStream(appearance)) {
                appearanceStream = appearance.AppearanceStream;
            } else {
                appearanceStream = PrepareNormalAppearanceStream(widget);
                isNew = true;
            }
            var appearanceCharacteristics = widget.AppearanceCharacteristics;
            PDFStreamParser parser;
            if (appearanceCharacteristics != null || appearanceStream.ContentStream.Length == 0) {
                parser = new PDFStreamParser(
                    InitialAppearanceContent(widget, appearanceCharacteristics, appearanceStream)
                );
            } else {
                parser = new PDFStreamParser(appearanceStream);
            }
            var content = AppearanceContent(widget, appearanceStream, parser);
            // Something that ran out of time may have been skipped.
            PageBudget.Check();
            WriteToStream(content, appearanceStream);
            if (isNew) {
                appearanceDict.SetNormalAppearance(appearanceStream);
                widget.Appearance = appearanceDict;
            }
            this.defaultAppearance = acroFormAppearance;
        }
    }

    string LimitLength(string text) {
        if (text == null || text.Length <= MAX_VALUE_LENGTH) {
            return text;
        }
        LOG.LogWarning(
            "Value of field {FullyQualifiedName} has {Length} characters, its appearance shows the first {Limit}",
            this.field.FullyQualifiedName,
            text.Length,
            MAX_VALUE_LENGTH
        );
        var length = char.IsHighSurrogate(text[MAX_VALUE_LENGTH - 1])
            ? MAX_VALUE_LENGTH - 1
            : MAX_VALUE_LENGTH;
        return text.Substring(0, length);
    }

    string GetFormattedValue(string apValue) {
        var actions = this.field.Actions;
        if (actions == null) {
            return apValue;
        }
        var actionF = actions.F;
        if (actionF != null) {
            var scriptingHandler = this.field.AcroForm.ScriptingHandler;
            if (scriptingHandler != null) {
                return scriptingHandler.Format((PDActionJavaScript)actionF, apValue);
            }
            LOG.LogInformation(
                "Field contains a formatting action but no ScriptingHandler has been supplied - formatted value might be incorrect"
            );
        }
        return apValue;
    }

    static bool IsValidAppearanceStream(PDAppearanceEntry appearance) {
        if (appearance == null) {
            return false;
        }
        if (!appearance.IsStream) {
            return false;
        }
        var bbox = appearance.AppearanceStream.BBox;
        if (bbox == null) {
            return false;
        }
        return Math.Abs(bbox.Width) > 0 && Math.Abs(bbox.Height) > 0;
    }

    PDAppearanceStream PrepareNormalAppearanceStream(PDAnnotationWidget widget) {
        var appearanceStream = new PDAppearanceStream(this.field.AcroForm.Document);
        var rotation = ResolveRotation(widget);
        var rect = widget.Rectangle;
        var matrix = Matrix.GetRotateInstance(JavaCompat.ToRadians(rotation), 0, 0);
        var point2D = matrix.TransformPoint(rect.Width, rect.Height);
        var bbox = new PDRectangle(Math.Abs((float)point2D.X), Math.Abs((float)point2D.Y));
        appearanceStream.BBox = bbox;
        var at = CalculateMatrix(bbox, rotation);
        if (!DrawingHelpers.IsIdentity(at)) {
            appearanceStream.SetMatrix(at);
        }
        appearanceStream.FormType = 1;
        appearanceStream.Resources = new PDResources();
        return appearanceStream;
    }

    PDDefaultAppearanceString GetWidgetDefaultAppearanceString(PDAnnotationWidget widget) {
        var da = (COSString)widget.COSObject.GetDictionaryObject(COSName.Da);
        var dr = this.field.AcroForm.DefaultResources;
        return new PDDefaultAppearanceString(da, dr);
    }

    int ResolveRotation(PDAnnotationWidget widget) {
        var characteristicsDictionary = widget.AppearanceCharacteristics;
        if (characteristicsDictionary != null) {
            return characteristicsDictionary.Rotation;
        }
        return 0;
    }

    byte[] InitialAppearanceContent(
        PDAnnotationWidget widget,
        PDAppearanceCharacteristicsDictionary appearanceCharacteristics,
        PDAppearanceStream appearanceStream
    ) {
        using (var output = new FormAppearanceBudget.Output())
        using (var contents = new PDAppearanceContentStream(appearanceStream, output)) {
            if (appearanceCharacteristics != null) {
                var backgroundColour = appearanceCharacteristics.Background;
                if (backgroundColour != null) {
                    contents.SetNonStrokingColor(backgroundColour);
                    var bbox = ResolveBoundingBox(widget, appearanceStream);
                    contents.AddRect(bbox.LowerLeftX, bbox.LowerLeftY, bbox.Width, bbox.Height);
                    contents.Fill();
                }
                float lineWidth = 0.0F;
                var borderColour = appearanceCharacteristics.BorderColour;
                if (borderColour != null) {
                    contents.SetStrokingColor(borderColour);
                    lineWidth = 1.0F;
                }
                var borderStyle = widget.BorderStyle;
                if (borderStyle != null && borderStyle.Width > 0) {
                    lineWidth = borderStyle.Width;
                }
                if (lineWidth > 0 && borderColour != null) {
                    if (JavaCompat.CompareFloat(lineWidth, 1) != 0) {
                        contents.SetLineWidth(lineWidth);
                    }
                    var bbox = ResolveBoundingBox(widget, appearanceStream);
                    var clipRect = ApplyPadding(bbox, Math.Max(DEFAULT_PADDING, lineWidth / 2));
                    contents.AddRect(
                        clipRect.LowerLeftX,
                        clipRect.LowerLeftY,
                        clipRect.Width,
                        clipRect.Height
                    );
                    contents.CloseAndStroke();
                }
                if (borderColour != null && ShallComb()) {
                    var maxLen = ((PDTextField)this.field).MaxLen;
                    var bbox = ResolveBoundingBox(widget, appearanceStream);
                    var clipRect = ApplyPadding(bbox, Math.Max(DEFAULT_PADDING, lineWidth / 2));
                    var lowerLeft = clipRect.LowerLeftX;
                    var height = clipRect.Height;
                    var combWidth = bbox.Width / maxLen;
                    // Not an int, in which the lowest MaxLen would wrap around to the most dividers.
                    var dividers = (long)maxLen - 1;
                    FormAppearanceBudget.CheckDividers(dividers);
                    for (int i = 0; i < dividers; i++) {
                        contents.MoveTo(combWidth + combWidth * i, height);
                        contents.LineTo(combWidth + combWidth * i, lowerLeft);
                    }
                    contents.CloseAndStroke();
                }
            }
            return output.ToArray();
        }
    }

    byte[] AppearanceContent(
        PDAnnotationWidget widget,
        PDAppearanceStream appearanceStream,
        PDFStreamParser parser
    ) {
        this.defaultAppearance.CopyNeededResourcesTo(appearanceStream);
        using (var output = new FormAppearanceBudget.Output()) {
            var writer = new ContentStreamWriter(output);
            var tokens = parser.Parse();
            var bmcIndex = JavaCompat.ListIndexOf(tokens, BMC);
            if (bmcIndex == -1) {
                writer.WriteTokens(JavaCompat.CastObjects(tokens));
                writer.WriteTokens(COSName.Tx, BMC);
            } else {
                writer.WriteTokens(
                    JavaCompat.CastObjects(JavaCompat.SubList(tokens, 0, bmcIndex + 1))
                );
            }
            InsertGeneratedAppearance(widget, appearanceStream, output);
            var emcIndex = JavaCompat.ListIndexOf(tokens, EMC);
            if (emcIndex == -1) {
                writer.WriteTokens(EMC);
            } else {
                writer.WriteTokens(
                    JavaCompat.CastObjects(JavaCompat.SubList(tokens, emcIndex, tokens.Count))
                );
            }
            return output.ToArray();
        }
    }

    void InsertGeneratedAppearance(
        PDAnnotationWidget widget,
        PDAppearanceStream appearanceStream,
        Stream output
    ) {
        using (var contents = new PDAppearanceContentStream(appearanceStream, output)) {
            var bbox = ResolveBoundingBox(widget, appearanceStream);
            float borderWidth = 0;
            if (widget.BorderStyle != null) {
                borderWidth = widget.BorderStyle.Width;
            }
            var padding = Math.Max(1.0F, borderWidth);
            var clipRect = ApplyPadding(bbox, padding);
            var clipRectLowerLeftY = clipRect.LowerLeftY;
            var clipRectHeight = clipRect.Height;
            var contentRect = ApplyPadding(clipRect, padding);
            contents.SaveGraphicsState();
            contents.AddRect(
                clipRect.LowerLeftX,
                clipRectLowerLeftY,
                clipRect.Width,
                clipRectHeight
            );
            contents.Clip();
            var font = this.defaultAppearance.Font;
            if (font == null) {
                throw new ArgumentException(
                    "font is null, check whether /DA entry is incomplete or incorrect"
                );
            }
            if (font.Name != null && font.Name.Contains("+")) {
                LOG.LogWarning(
                    "Font '{FontNameValue}' of field '{FullyQualifiedName}' contains subsetted font '{FontName}'",
                    this.defaultAppearance.FontName.Value,
                    this.field.FullyQualifiedName,
                    font.Name
                );
                LOG.LogWarning(
                    "This may bring trouble with PDField.setValue(), PDAcroForm.flatten() or PDAcroForm.refreshAppearances()"
                );
                LOG.LogWarning("You should replace this font with a non-subsetted font:");
                LOG.LogWarning(
                    "PDFont font = PDType0Font.load(doc, new FileInputStream(fontfile), false);"
                );
                LOG.LogWarning(
                    "acroForm.getDefaultResources().put(COSName.getPDFName(\"{FontNameValue}\", font);",
                    this.defaultAppearance.FontName.Value
                );
            }
            var fontSize = this.defaultAppearance.FontSize;
            if (JavaCompat.CompareFloat(fontSize, 0) == 0) {
                fontSize = CalculateFontSize(font, contentRect);
            }
            if (this.field is PDListBox) {
                InsertGeneratedListboxSelectionHighlight(
                    contents,
                    appearanceStream,
                    font,
                    fontSize
                );
            }
            contents.BeginText();
            this.defaultAppearance.WriteTo(contents, fontSize);
            float y;
            var fontScaleY = fontSize / FONTSCALE;
            var fontBoundingBoxAtSize = font.BoundingBox.Height * fontScaleY;
            float fontCapAtSize;
            float fontDescentAtSize;
            if (font.FontDescriptor != null) {
                fontCapAtSize = font.FontDescriptor.CapHeight * fontScaleY;
                fontDescentAtSize = font.FontDescriptor.Descent * fontScaleY;
            } else {
                var fontCapHeight = ResolveCapHeight(font);
                var fontDescent = ResolveDescent(font);
                LOG.LogDebug(
                    "missing font descriptor - resolved Cap/Descent to {FontCapHeight}/{FontDescent}",
                    fontCapHeight,
                    fontDescent
                );
                fontCapAtSize = fontCapHeight * fontScaleY;
                fontDescentAtSize = fontDescent * fontScaleY;
            }
            if (this.field is PDTextField && ((PDTextField)this.field).IsMultiline) {
                y = contentRect.UpperRightY - fontBoundingBoxAtSize;
            } else {
                if (fontCapAtSize > clipRectHeight) {
                    y = clipRectLowerLeftY + -fontDescentAtSize;
                } else {
                    y = clipRectLowerLeftY + (clipRectHeight - fontCapAtSize) / 2;
                    if (y - clipRectLowerLeftY < -fontDescentAtSize) {
                        var contentRectLowerLeftY = contentRect.LowerLeftY;
                        var fontDescentBased = -fontDescentAtSize + contentRectLowerLeftY;
                        var fontCapBased = contentRect.Height - contentRectLowerLeftY - fontCapAtSize;
                        y = Math.Min(fontDescentBased, Math.Max(y, fontCapBased));
                    }
                }
            }
            var x = contentRect.LowerLeftX;
            if (ShallComb()) {
                InsertGeneratedCombAppearance(contents, appearanceStream, font, fontSize);
            } else {
                if (this.field is PDListBox) {
                    InsertGeneratedListboxAppearance(
                        contents,
                        appearanceStream,
                        contentRect,
                        font,
                        fontSize
                    );
                } else {
                    var textContent = new PlainText(this.value);
                    var appearanceStyle = new AppearanceStyle();
                    appearanceStyle.Font = font;
                    appearanceStyle.FontSize = fontSize;
                    appearanceStyle.Leading = font.BoundingBox.Height * fontScaleY;
                    var formatter = new PlainTextFormatter.Builder(contents)
                        .Style(appearanceStyle)
                        .Text(textContent)
                        .Width(contentRect.Width)
                        .WrapLines(IsMultiLine)
                        .InitialOffset(x, y)
                        .TextAlign(GetTextAlign(widget))
                        .Build();
                    formatter.Format();
                }
            }
            contents.EndText();
            contents.RestoreGraphicsState();
        }
    }

    int GetTextAlign(PDAnnotationWidget widget) {
        return widget.COSObject.GetInt(COSName.Q, this.field.Q);
    }

    SKMatrix CalculateMatrix(PDRectangle bbox, int rotation) {
        if (rotation == 0) {
            return DrawingHelpers.Identity();
        }
        float tx = 0;
        float ty = 0;
        switch (rotation) {
            case 90:
                tx = bbox.UpperRightY;
                break;
            case 180:
                tx = bbox.UpperRightY;
                ty = bbox.UpperRightX;
                break;
            case 270:
                ty = bbox.UpperRightX;
                break;
            default:
                break;
        }
        var matrix = Matrix.GetRotateInstance(JavaCompat.ToRadians(rotation), tx, ty);
        return matrix.CreateAffineTransform();
    }

    bool IsMultiLine => this.field is PDTextField && ((PDTextField)this.field).IsMultiline;

    bool ShallComb() {
        return this.field is PDTextField
            && ((PDTextField)this.field).IsComb
            && ((PDTextField)this.field).MaxLen != -1
            && !((PDTextField)this.field).IsMultiline
            && !((PDTextField)this.field).IsPassword
            && !((PDTextField)this.field).IsFileSelect;
    }

    void InsertGeneratedCombAppearance(
        PDAppearanceContentStream contents,
        PDAppearanceStream appearanceStream,
        PDFont font,
        float fontSize
    ) {
        if (this.value == null || this.value.Length == 0) {
            return;
        }
        var maxLen = ((PDTextField)this.field).MaxLen;
        var quadding = this.field.Q;
        var numChars = Math.Min(this.value.Length, maxLen);
        var bBox = appearanceStream.BBox;
        var combWidth = bBox.Width / maxLen;
        var ascentAtFontSize = font.FontDescriptor.Ascent / FONTSCALE * fontSize;
        var baselineOffset = bBox.LowerLeftY + (bBox.Height - ascentAtFontSize) / 2;
        float prevCharWidth = 0.0F;
        var firstCharWidth = font.GetStringWidth(this.value.Substring(0, 1)) / FONTSCALE * fontSize;
        var initialOffset = (combWidth - firstCharWidth) / 2;
        if (quadding == 2) {
            initialOffset = initialOffset + (maxLen - numChars) * combWidth;
        } else {
            if (quadding == 1) {
                initialOffset =
                    initialOffset + JavaCompat.FloorDiv(maxLen - numChars, 2) * combWidth;
            }
        }
        var xOffset = initialOffset;
        for (int i = 0; i < numChars; i++) {
            var combString = this.value.Substring(i, i + 1 - i);
            var currCharWidth = font.GetStringWidth(combString) / FONTSCALE * fontSize / 2;
            xOffset = xOffset + prevCharWidth / 2 - currCharWidth / 2;
            if (i == 0) {
                contents.NewLineAtOffset(initialOffset, baselineOffset);
            } else {
                contents.NewLineAtOffset(xOffset, baselineOffset);
            }
            contents.ShowText(combString);
            baselineOffset = 0;
            prevCharWidth = currCharWidth;
            xOffset = combWidth;
        }
    }

    void InsertGeneratedListboxSelectionHighlight(
        PDAppearanceContentStream contents,
        PDAppearanceStream appearanceStream,
        PDFont font,
        float fontSize
    ) {
        var listBox = (PDListBox)this.field;
        var indexEntries = JavaCompat.CastList<int?>(listBox.SelectedOptionsIndex);
        var values = listBox.Value;
        var options = listBox.OptionsExportValues;
        if (values.Count > 0 && options.Count > 0 && indexEntries.Count == 0) {
            indexEntries = JavaCompat.CastList<int?>(new List<int>(values.Count));
            foreach (var v in values) {
                PageBudget.Check();
                indexEntries.Add(JavaCompat.ListIndexOf(options, v));
            }
        }
        var topIndex = listBox.TopIndex;
        var highlightBoxHeight = font.BoundingBox.Height * fontSize / FONTSCALE;
        var paddingEdge = ApplyPadding(appearanceStream.BBox, 1);
        foreach (int selectedIndex in indexEntries) {
            contents.SetNonStrokingColor(
                HIGHLIGHT_COLOR[0],
                HIGHLIGHT_COLOR[1],
                HIGHLIGHT_COLOR[2]
            );
            contents.AddRect(
                paddingEdge.LowerLeftX,
                paddingEdge.UpperRightY - highlightBoxHeight * (selectedIndex - topIndex + 1) + 2,
                paddingEdge.Width,
                highlightBoxHeight
            );
            contents.Fill();
        }
        contents.SetNonStrokingColor(0.0F);
    }

    void InsertGeneratedListboxAppearance(
        PDAppearanceContentStream contents,
        PDAppearanceStream appearanceStream,
        PDRectangle contentRect,
        PDFont font,
        float fontSize
    ) {
        contents.SetNonStrokingColor(0.0F);
        var q = this.field.Q;
        if (q == PDVariableText.QuaddingCentered || q == PDVariableText.QuaddingRight) {
            var fieldWidth = appearanceStream.BBox.Width;
            var stringWidth = font.GetStringWidth(this.value) / FONTSCALE * fontSize;
            var adjustAmount = fieldWidth - stringWidth - 4;
            if (q == PDVariableText.QuaddingCentered) {
                adjustAmount = adjustAmount / 2.0F;
            }
            contents.NewLineAtOffset(adjustAmount, 0);
        } else {
            if (q != PDVariableText.QuaddingLeft) {
                throw new IOException($"Error: Unknown justification value:{q}");
            }
        }
        var options = ((PDListBox)this.field).OptionsDisplayValues;
        var numOptions = options.Count;
        var yTextPos = contentRect.UpperRightY;
        var topIndex = ((PDListBox)this.field).TopIndex;
        var ascent = font.FontDescriptor.Ascent;
        var height = font.BoundingBox.Height;
        for (int i = topIndex; i < numOptions; i++) {
            if (i == topIndex) {
                yTextPos = yTextPos - ascent / FONTSCALE * fontSize;
            } else {
                yTextPos = yTextPos - height / FONTSCALE * fontSize;
                contents.BeginText();
            }
            contents.NewLineAtOffset(contentRect.LowerLeftX, yTextPos);
            contents.ShowText(options[i]);
            if (i != numOptions - 1) {
                contents.EndText();
            }
        }
    }

    void WriteToStream(byte[] data, PDAppearanceStream appearanceStream) {
        using (var @out = appearanceStream.COSObject.CreateOutputStream()) {
            @out.Write(data, 0, data.Length);
        }
    }

    float CalculateFontSize(PDFont font, PDRectangle contentRect) {
        var fontSize = this.defaultAppearance.FontSize;
        if (JavaCompat.CompareFloat(fontSize, 0) == 0) {
            if (IsMultiLine) {
                var textContent = new PlainText(this.value);
                if (textContent.Paragraphs != null) {
                    var width = contentRect.Width - contentRect.LowerLeftX;
                    float fs = MINIMUM_FONT_SIZE;
                    while (fs <= DEFAULT_FONT_SIZE) {
                        int numLines = 0;
                        foreach (var paragraph in textContent.Paragraphs) {
                            numLines += paragraph.GetLines(font, fs, width).Count;
                        }
                        var fontScaleY = fs / FONTSCALE;
                        var leading = font.BoundingBox.Height * fontScaleY;
                        var height = leading * numLines;
                        if (height > contentRect.Height) {
                            return Math.Max(fs - 1, MINIMUM_FONT_SIZE);
                        }
                        fs++;
                    }
                    return Math.Min(fs, DEFAULT_FONT_SIZE);
                }
                return DEFAULT_FONT_SIZE;
            } else {
                var fontMatrix = font.FontMatrix;
                var yScalingFactor = FONTSCALE * fontMatrix.ScaleY;
                var xScalingFactor = FONTSCALE * fontMatrix.ScaleX;
                var width = font.GetStringWidth(this.value) * fontMatrix.ScaleX;
                var widthBasedFontSize = contentRect.Width / width * xScalingFactor;
                var height = (font.FontDescriptor.CapHeight + -font.FontDescriptor.Descent)
                    * fontMatrix.ScaleY;
                if (height <= 0) {
                    height = font.BoundingBox.Height * fontMatrix.ScaleY;
                }
                var heightBasedFontSize = contentRect.Height / height * yScalingFactor;
                if (float.IsInfinity(widthBasedFontSize)) {
                    return heightBasedFontSize;
                }
                return Math.Min(heightBasedFontSize, widthBasedFontSize);
            }
        }
        return fontSize;
    }

    float ResolveCapHeight(PDFont font) {
        return ResolveGlyphHeight(font, JavaCompat.CodePointAt("H", 0));
    }

    float ResolveDescent(PDFont font) {
        return ResolveGlyphHeight(font, JavaCompat.CodePointAt("y", 0))
            - ResolveGlyphHeight(font, JavaCompat.CodePointAt("a", 0));
    }

    float ResolveGlyphHeight(PDFont font, int code) {
        Path2D path = null;
        if (font is PDType3Font) {
            var t3Font = (PDType3Font)font;
            var charProc = t3Font.GetCharProc(code);
            if (charProc != null) {
                var fontBBox = t3Font.BoundingBox;
                var glyphBBox = charProc.GetGlyphBBox();
                if (glyphBBox != null) {
                    glyphBBox.LowerLeftX = Math.Max(fontBBox.LowerLeftX, glyphBBox.LowerLeftX);
                    glyphBBox.LowerLeftY = Math.Max(fontBBox.LowerLeftY, glyphBBox.LowerLeftY);
                    glyphBBox.UpperRightX = Math.Min(fontBBox.UpperRightX, glyphBBox.UpperRightX);
                    glyphBBox.UpperRightY = Math.Min(fontBBox.UpperRightY, glyphBBox.UpperRightY);
                    path = glyphBBox.ToGeneralPath();
                }
            }
        } else {
            if (font is IPDVectorFont) {
                var vectorFont = (IPDVectorFont)font;
                path = vectorFont.GetPath(code);
            } else {
                if (font is PDSimpleFont) {
                    var simpleFont = (PDSimpleFont)font;
                    var name = simpleFont.Encoding.GetName(code);
                    path = simpleFont.GetPath(name);
                } else {
                    LOG.LogWarning("Unknown font class: {Type}", ((object)font).GetType());
                }
            }
        }
        if (path == null) {
            return -1;
        }
        return path.Bounds.Height;
    }

    PDRectangle ResolveBoundingBox(
        PDAnnotationWidget fieldWidget,
        PDAppearanceStream appearanceStream
    ) {
        var boundingBox = appearanceStream.BBox;
        if (boundingBox == null) {
            boundingBox = fieldWidget.Rectangle.CreateRetranslatedRectangle();
        }
        return boundingBox;
    }

    PDRectangle ApplyPadding(PDRectangle box, float padding) {
        return new PDRectangle(
            box.LowerLeftX + padding,
            box.LowerLeftY + padding,
            box.Width - 2 * padding,
            box.Height - 2 * padding
        );
    }
}
