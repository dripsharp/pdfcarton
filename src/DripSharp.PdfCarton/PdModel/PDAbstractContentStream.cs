// Mechanically translated from: org/apache/pdfbox/pdmodel/PDAbstractContentStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Ttf.Gsub;
using DripSharp.PdfCarton.Fonts.Ttf.Model;
using DripSharp.PdfCarton.PdfWriter;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Graphics.Shading;
using DripSharp.PdfCarton.PdModel.Graphics.State;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel;

public abstract class PDAbstractContentStream : IDisposable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDAbstractContentStream));

    protected internal readonly PDDocument Document = null;

    protected internal readonly Stream OutputStream = null;

    protected internal readonly PDResources Resources = null;

    protected internal bool InTextMode = false;

    internal readonly JavaDeque<PDFont> FontStack = new JavaDeque<PDFont>();

    internal readonly JavaDeque<PDColorSpace> NonStrokingColorSpaceStack = new JavaDeque<PDColorSpace>();

    internal readonly JavaDeque<PDColorSpace> StrokingColorSpaceStack = new JavaDeque<PDColorSpace>();

    readonly JavaDecimalFormat formatDecimal =
        JavaDecimalFormat.GetNumberInstance(CultureInfo.InvariantCulture);

    readonly byte[] formatBuffer = new byte[32];

    readonly IDictionary<PDType0Font, IGsubWorker> gsubWorkers =
        JavaCompat.NewJavaDictionary<PDType0Font, IGsubWorker>();

    readonly GsubWorkerFactory gsubWorkerFactory = new GsubWorkerFactory();

    internal PDAbstractContentStream(
        PDDocument document,
        Stream outputStream,
        PDResources resources
    ) {
        this.Document = document;
        this.OutputStream = outputStream;
        this.Resources = resources;
        this.formatDecimal.SetMaximumFractionDigits(4);
        this.formatDecimal.SetGroupingUsed(false);
    }

    protected internal virtual void SetMaximumFractionDigits(int fractionDigitsNumber) {
        this.formatDecimal.SetMaximumFractionDigits(fractionDigitsNumber);
    }

    public virtual void BeginText() {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: Nested beginText() calls are not allowed.");
        }
        WriteOperator(OperatorName.BeginText);
        this.InTextMode = true;
    }

    public virtual void EndText() {
        if (!this.InTextMode) {
            throw new InvalidOperationException(
                "Error: You must call beginText() before calling endText."
            );
        }
        WriteOperator(OperatorName.EndText);
        this.InTextMode = false;
    }

    public virtual void SetFont(PDFont font, float fontSize) {
        if (this.FontStack.Count == 0) {
            this.FontStack.Add(font);
        } else {
            this.FontStack.Pop();
            JavaCompat.DequePush(this.FontStack, font);
        }
        if (font.WillBeSubset) {
            if (this.Document != null) {
                this.Document.FontsToSubset.Add(font);
            } else {
                LOG.LogWarning(
                    "Using the subsetted font '{FontName}' without a PDDocument context; call subset() before saving",
                    font.Name
                );
            }
        } else {
            if (!font.IsEmbedded && !font.IsStandard14) {
                LOG.LogWarning(
                    "attempting to use font '{FontName}' that isn't embedded",
                    font.Name
                );
            }
        }
        if (font is PDType0Font) {
            var type0Font = (PDType0Font)font;
            var gsubData = type0Font.GsubData;
            if (gsubData != GsubDataStatics.NoDataFound) {
                var gsubWorker =
                    this.gsubWorkerFactory.GetGsubWorker(type0Font.CmapLookup, gsubData);
                this.gsubWorkers[(PDType0Font)font] = gsubWorker;
            } else {
                if (LOG.IsEnabled(LogLevel.Debug)) {
                    LOG.LogDebug("No GSUB data found in font{FontName}", font.Name);
                }
            }
        }
        WriteOperand(this.Resources.Add(font));
        WriteOperand(fontSize);
        WriteOperator(OperatorName.SetFontAndSize);
    }

    public virtual void ShowTextWithPositioning(object[] textWithPositioningArray) {
        Write("[");
        foreach (var obj in textWithPositioningArray) {
            if (obj is string) {
                ShowTextInternal((string)obj);
            } else {
                if (obj is float) {
                    WriteOperand(((float?)obj).Value);
                } else {
                    throw new ArgumentException(
                        "Argument must consist of array of Float and String types"
                    );
                }
            }
        }
        Write("] ");
        WriteOperator(OperatorName.ShowTextAdjusted);
    }

    public virtual void ShowText(string text) {
        ShowTextInternal(text);
        Write(" ");
        WriteOperator(OperatorName.ShowText);
    }

    protected internal virtual void ShowTextInternal(string text) {
        if (!this.InTextMode) {
            throw new InvalidOperationException("Must call beginText() before showText()");
        }
        if (this.FontStack.Count == 0) {
            throw new InvalidOperationException("Must call setFont() before showText()");
        }
        var font = JavaCompat.DequePeek(this.FontStack);
        byte[] encodedText = null;
        if (font is PDType0Font) {
            var gsubWorker = JavaCompat.MapGet(this.gsubWorkers, font);
            if (gsubWorker != null) {
                var type0Font = (PDType0Font)font;
                ISet<int> glyphIds = new HashSet<int>();
                encodedText = EncodeForGsub(gsubWorker, glyphIds, type0Font, text);
                if (type0Font.WillBeSubset) {
                    type0Font.AddGlyphsToSubset(glyphIds);
                }
            }
        }
        if (encodedText == null) {
            encodedText = font.Encode(text);
        }
        if (font.WillBeSubset) {
            int offset = 0;
            while (offset < text.Length) {
                var codePoint = JavaCompat.CodePointAt(text, offset);
                font.AddToSubset(codePoint);
                offset += JavaCompat.CharacterCharCount(codePoint);
            }
        }
        COSWriter.WriteString(encodedText, this.OutputStream);
    }

    public virtual void SetLeading(float leading) {
        WriteOperand(leading);
        WriteOperator(OperatorName.SetTextLeading);
    }

    public virtual void NewLine() {
        if (!this.InTextMode) {
            throw new InvalidOperationException("Must call beginText() before newLine()");
        }
        WriteOperator(OperatorName.NextLine);
    }

    public virtual void NewLineAtOffset(float tx, float ty) {
        if (!this.InTextMode) {
            throw new InvalidOperationException("Error: must call beginText() before newLineAtOffset()");
        }
        WriteOperand(tx);
        WriteOperand(ty);
        WriteOperator(OperatorName.MoveText);
    }

    public virtual void SetTextMatrix(Matrix matrix) {
        if (!this.InTextMode) {
            throw new InvalidOperationException("Error: must call beginText() before setTextMatrix");
        }
        WriteAffineTransform(matrix.CreateAffineTransform());
        WriteOperator(OperatorName.SetMatrix);
    }

    public virtual void DrawImage(PDImageXObject image, float x, float y) {
        DrawImage(image, x, y, image.Width, image.Height);
    }

    public virtual void DrawImage(
        PDImageXObject image,
        float x,
        float y,
        float width,
        float height
    ) {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: drawImage is not allowed within a text block.");
        }
        SaveGraphicsState();
        var transform = DrawingHelpers.AffineTransform(width, (float)0, (float)0, height, x, y);
        Transform(new Matrix(transform));
        WriteOperand(this.Resources.Add(image));
        WriteOperator(OperatorName.DrawObject);
        RestoreGraphicsState();
    }

    public virtual void DrawImage(PDImageXObject image, Matrix matrix) {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: drawImage is not allowed within a text block.");
        }
        SaveGraphicsState();
        var transform = matrix.CreateAffineTransform();
        Transform(new Matrix(transform));
        WriteOperand(this.Resources.Add(image));
        WriteOperator(OperatorName.DrawObject);
        RestoreGraphicsState();
    }

    public virtual void DrawImage(PDInlineImage inlineImage, float x, float y) {
        DrawImage(inlineImage, x, y, inlineImage.Width, inlineImage.Height);
    }

    public virtual void DrawImage(
        PDInlineImage inlineImage,
        float x,
        float y,
        float width,
        float height
    ) {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: drawImage is not allowed within a text block.");
        }
        SaveGraphicsState();
        Transform(new Matrix(width, 0, 0, height, x, y));
        var sb = new StringBuilder();
        sb.Append(OperatorName.BeginInlineImage);
        sb.Append("\n /W ");
        sb.Append(inlineImage.Width);
        sb.Append("\n /H ");
        sb.Append(inlineImage.Height);
        sb.Append("\n /CS ");
        sb.Append('/');
        sb.Append(inlineImage.ColorSpace.Name);
        var decodeArray = inlineImage.Decode;
        if (decodeArray != null && decodeArray.Count > 0) {
            sb.Append("\n /D ");
            sb.Append('[');
            foreach (var @base in decodeArray) {
                sb.Append(((COSNumber)@base).IntValue);
                sb.Append(' ');
            }
            sb.Append(']');
        }
        if (inlineImage.IsStencil) {
            sb.Append("\n /IM true");
        }
        sb.Append("\n /BPC ");
        sb.Append(inlineImage.BitsPerComponent);
        Write(sb.ToString());
        WriteLine();
        WriteOperator(OperatorName.BeginInlineImageData);
        WriteBytes(inlineImage.Data);
        WriteLine();
        WriteOperator(OperatorName.EndInlineImage);
        RestoreGraphicsState();
    }

    public virtual void DrawForm(PDFormXObject form) {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: drawForm is not allowed within a text block.");
        }
        WriteOperand(this.Resources.Add(form));
        WriteOperator(OperatorName.DrawObject);
    }

    public virtual void Transform(Matrix matrix) {
        if (this.InTextMode) {
            throw new InvalidOperationException(
                "Error: Modifying the current transformation matrix is not allowed within text objects."
            );
        }
        WriteAffineTransform(matrix.CreateAffineTransform());
        WriteOperator(OperatorName.Concat);
    }

    public virtual void SaveGraphicsState() {
        if (this.InTextMode) {
            throw new InvalidOperationException(
                "Error: Saving the graphics state is not allowed within text objects."
            );
        }
        if (this.FontStack.Count > 0) {
            JavaCompat.DequePush(this.FontStack, JavaCompat.DequePeek(this.FontStack));
        }
        if (this.StrokingColorSpaceStack.Count > 0) {
            JavaCompat.DequePush(
                this.StrokingColorSpaceStack,
                JavaCompat.DequePeek(this.StrokingColorSpaceStack)
            );
        }
        if (this.NonStrokingColorSpaceStack.Count > 0) {
            JavaCompat.DequePush(
                this.NonStrokingColorSpaceStack,
                JavaCompat.DequePeek(this.NonStrokingColorSpaceStack)
            );
        }
        WriteOperator(OperatorName.Save);
    }

    public virtual void RestoreGraphicsState() {
        if (this.InTextMode) {
            throw new InvalidOperationException(
                "Error: Restoring the graphics state is not allowed within text objects."
            );
        }
        if (this.FontStack.Count > 0) {
            this.FontStack.Pop();
        }
        if (this.StrokingColorSpaceStack.Count > 0) {
            this.StrokingColorSpaceStack.Pop();
        }
        if (this.NonStrokingColorSpaceStack.Count > 0) {
            this.NonStrokingColorSpaceStack.Pop();
        }
        WriteOperator(OperatorName.Restore);
    }

    protected internal virtual COSName GetName(PDColorSpace colorSpace) {
        if (colorSpace is PDDeviceGray || colorSpace is PDDeviceRGB || colorSpace is PDDeviceCMYK) {
            return COSName.GetPDFName(colorSpace.Name);
        } else {
            return this.Resources.Add(colorSpace);
        }
    }

    public virtual void SetStrokingColor(PDColor color) {
        var colorSpace = color.ColorSpace;
        if (this.StrokingColorSpaceStack.Count == 0
            || JavaCompat.DequePeek(this.StrokingColorSpaceStack) != colorSpace
        ) {
            WriteOperand(GetName(colorSpace));
            WriteOperator(OperatorName.StrokingColorspace);
            SetStrokingColorSpaceStack(colorSpace);
        }
        foreach (var value in color.Components) {
            WriteOperand(value);
        }
        if (colorSpace is PDPattern) {
            WriteOperand(color.PatternName);
        }
        if (colorSpace is PDPattern
            || colorSpace is PDSeparation
            || colorSpace is PDDeviceN
            || colorSpace is PDICCBased
        ) {
            WriteOperator(OperatorName.StrokingColorN);
        } else {
            WriteOperator(OperatorName.StrokingColor);
        }
    }

    public virtual void SetStrokingColor(RgbColor color) {
        var components = new float[] {
            color.Red / 255.0F,
            color.Green / 255.0F,
            color.Blue / 255.0F,
        };
        var pdColor = new PDColor(components, PDDeviceRGB.Instance);
        SetStrokingColor(pdColor);
    }

    public virtual void SetStrokingColor(float r, float g, float b) {
        if (IsOutsideOneInterval(r) || IsOutsideOneInterval(g) || IsOutsideOneInterval(b)) {
            throw new ArgumentException(
                $"Parameters must be within 0..1, but are {JavaCompat.JavaStringFormat("(%.2f,%.2f,%.2f)", r, g, b)}"
            );
        }
        WriteOperand(r);
        WriteOperand(g);
        WriteOperand(b);
        WriteOperator(OperatorName.StrokingColorRgb);
        SetStrokingColorSpaceStack(PDDeviceRGB.Instance);
    }

    public virtual void SetStrokingColor(float c, float m, float y, float k) {
        if (IsOutsideOneInterval(c)
            || IsOutsideOneInterval(m)
            || IsOutsideOneInterval(y)
            || IsOutsideOneInterval(k)
        ) {
            throw new ArgumentException(
                $"Parameters must be within 0..1, but are {JavaCompat.JavaStringFormat("(%.2f,%.2f,%.2f,%.2f)", c, m, y,
        k)}"
            );
        }
        WriteOperand(c);
        WriteOperand(m);
        WriteOperand(y);
        WriteOperand(k);
        WriteOperator(OperatorName.StrokingColorCmyk);
        SetStrokingColorSpaceStack(PDDeviceCMYK.Instance);
    }

    public virtual void SetStrokingColor(float g) {
        if (IsOutsideOneInterval(g)) {
            throw new ArgumentException(
                $"Parameter must be within 0..1, but is {JavaCompat.StringValueOf(g)}"
            );
        }
        WriteOperand(g);
        WriteOperator(OperatorName.StrokingColorGray);
        SetStrokingColorSpaceStack(PDDeviceGray.Instance);
    }

    public virtual void SetNonStrokingColor(PDColor color) {
        var colorSpace = color.ColorSpace;
        if (this.NonStrokingColorSpaceStack.Count == 0
            || JavaCompat.DequePeek(this.NonStrokingColorSpaceStack) != colorSpace
        ) {
            WriteOperand(GetName(colorSpace));
            WriteOperator(OperatorName.NonStrokingColorspace);
            SetNonStrokingColorSpaceStack(colorSpace);
        }
        foreach (var value in color.Components) {
            WriteOperand(value);
        }
        if (colorSpace is PDPattern) {
            WriteOperand(color.PatternName);
        }
        if (colorSpace is PDPattern
            || colorSpace is PDSeparation
            || colorSpace is PDDeviceN
            || colorSpace is PDICCBased
        ) {
            WriteOperator(OperatorName.NonStrokingColorN);
        } else {
            WriteOperator(OperatorName.NonStrokingColor);
        }
    }

    public virtual void SetNonStrokingColor(RgbColor color) {
        var components = new float[] {
            color.Red / 255.0F,
            color.Green / 255.0F,
            color.Blue / 255.0F,
        };
        var pdColor = new PDColor(components, PDDeviceRGB.Instance);
        SetNonStrokingColor(pdColor);
    }

    public virtual void SetNonStrokingColor(float r, float g, float b) {
        if (IsOutsideOneInterval(r) || IsOutsideOneInterval(g) || IsOutsideOneInterval(b)) {
            throw new ArgumentException(
                $"Parameters must be within 0..1, but are {JavaCompat.JavaStringFormat("(%.2f,%.2f,%.2f)", r, g, b)}"
            );
        }
        WriteOperand(r);
        WriteOperand(g);
        WriteOperand(b);
        WriteOperator(OperatorName.NonStrokingRgb);
        SetNonStrokingColorSpaceStack(PDDeviceRGB.Instance);
    }

    public virtual void SetNonStrokingColor(float c, float m, float y, float k) {
        if (IsOutsideOneInterval(c)
            || IsOutsideOneInterval(m)
            || IsOutsideOneInterval(y)
            || IsOutsideOneInterval(k)
        ) {
            throw new ArgumentException(
                $"Parameters must be within 0..1, but are {JavaCompat.JavaStringFormat("(%.2f,%.2f,%.2f,%.2f)", c, m, y,
        k)}"
            );
        }
        WriteOperand(c);
        WriteOperand(m);
        WriteOperand(y);
        WriteOperand(k);
        WriteOperator(OperatorName.NonStrokingCmyk);
        SetNonStrokingColorSpaceStack(PDDeviceCMYK.Instance);
    }

    public virtual void SetNonStrokingColor(float g) {
        if (IsOutsideOneInterval(g)) {
            throw new ArgumentException(
                $"Parameter must be within 0..1, but is {JavaCompat.StringValueOf(g)}"
            );
        }
        WriteOperand(g);
        WriteOperator(OperatorName.NonStrokingGray);
        SetNonStrokingColorSpaceStack(PDDeviceGray.Instance);
    }

    public virtual void AddRect(float x, float y, float width, float height) {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: addRect is not allowed within a text block.");
        }
        WriteOperand(x);
        WriteOperand(y);
        WriteOperand(width);
        WriteOperand(height);
        WriteOperator(OperatorName.AppendRect);
    }

    public virtual void CurveTo(float x1, float y1, float x2, float y2, float x3, float y3) {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: curveTo is not allowed within a text block.");
        }
        WriteOperand(x1);
        WriteOperand(y1);
        WriteOperand(x2);
        WriteOperand(y2);
        WriteOperand(x3);
        WriteOperand(y3);
        WriteOperator(OperatorName.CurveTo);
    }

    public virtual void CurveTo2(float x2, float y2, float x3, float y3) {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: curveTo2 is not allowed within a text block.");
        }
        WriteOperand(x2);
        WriteOperand(y2);
        WriteOperand(x3);
        WriteOperand(y3);
        WriteOperator(OperatorName.CurveToReplicateInitialPoint);
    }

    public virtual void CurveTo1(float x1, float y1, float x3, float y3) {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: curveTo1 is not allowed within a text block.");
        }
        WriteOperand(x1);
        WriteOperand(y1);
        WriteOperand(x3);
        WriteOperand(y3);
        WriteOperator(OperatorName.CurveToReplicateFinalPoint);
    }

    public virtual void MoveTo(float x, float y) {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: moveTo is not allowed within a text block.");
        }
        WriteOperand(x);
        WriteOperand(y);
        WriteOperator(OperatorName.MoveTo);
    }

    public virtual void LineTo(float x, float y) {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: lineTo is not allowed within a text block.");
        }
        WriteOperand(x);
        WriteOperand(y);
        WriteOperator(OperatorName.LineTo);
    }

    public virtual void Stroke() {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: stroke is not allowed within a text block.");
        }
        WriteOperator(OperatorName.StrokePath);
    }

    public virtual void CloseAndStroke() {
        if (this.InTextMode) {
            throw new InvalidOperationException(
                "Error: closeAndStroke is not allowed within a text block."
            );
        }
        WriteOperator(OperatorName.CloseAndStroke);
    }

    public virtual void Fill() {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: fill is not allowed within a text block.");
        }
        WriteOperator(OperatorName.FillNonZero);
    }

    public virtual void FillEvenOdd() {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: fillEvenOdd is not allowed within a text block.");
        }
        WriteOperator(OperatorName.FillEvenOdd);
    }

    public virtual void FillAndStroke() {
        if (this.InTextMode) {
            throw new InvalidOperationException(
                "Error: fillAndStroke is not allowed within a text block."
            );
        }
        WriteOperator(OperatorName.FillNonZeroAndStroke);
    }

    public virtual void FillAndStrokeEvenOdd() {
        if (this.InTextMode) {
            throw new InvalidOperationException(
                "Error: fillAndStrokeEvenOdd is not allowed within a text block."
            );
        }
        WriteOperator(OperatorName.FillEvenOddAndStroke);
    }

    public virtual void CloseAndFillAndStroke() {
        if (this.InTextMode) {
            throw new InvalidOperationException(
                "Error: closeAndFillAndStroke is not allowed within a text block."
            );
        }
        WriteOperator(OperatorName.CloseFillNonZeroAndStroke);
    }

    public virtual void CloseAndFillAndStrokeEvenOdd() {
        if (this.InTextMode) {
            throw new InvalidOperationException(
                "Error: closeAndFillAndStrokeEvenOdd is not allowed within a text block."
            );
        }
        WriteOperator(OperatorName.CloseFillEvenOddAndStroke);
    }

    public virtual void ShadingFill(PDShading shading) {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: shadingFill is not allowed within a text block.");
        }
        WriteOperand(this.Resources.Add(shading));
        WriteOperator(OperatorName.ShadingFill);
    }

    public virtual void ClosePath() {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: closePath is not allowed within a text block.");
        }
        WriteOperator(OperatorName.ClosePath);
    }

    public virtual void Clip() {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: clip is not allowed within a text block.");
        }
        WriteOperator(OperatorName.ClipNonZero);
        WriteOperator(OperatorName.Endpath);
    }

    public virtual void ClipEvenOdd() {
        if (this.InTextMode) {
            throw new InvalidOperationException("Error: clipEvenOdd is not allowed within a text block.");
        }
        WriteOperator(OperatorName.ClipEvenOdd);
        WriteOperator(OperatorName.Endpath);
    }

    public virtual void SetLineWidth(float lineWidth) {
        WriteOperand(lineWidth);
        WriteOperator(OperatorName.SetLineWidth);
    }

    public virtual void SetLineJoinStyle(int lineJoinStyle) {
        if (lineJoinStyle >= 0 && lineJoinStyle <= 2) {
            WriteOperand(lineJoinStyle);
            WriteOperator(OperatorName.SetLineJoinstyle);
        } else {
            throw new ArgumentException("Error: unknown value for line join style");
        }
    }

    public virtual void SetLineCapStyle(int lineCapStyle) {
        if (lineCapStyle >= 0 && lineCapStyle <= 2) {
            WriteOperand(lineCapStyle);
            WriteOperator(OperatorName.SetLineCapstyle);
        } else {
            throw new ArgumentException("Error: unknown value for line cap style");
        }
    }

    public virtual void SetLineDashPattern(float[] pattern, float phase) {
        Write("[");
        foreach (var value in pattern) {
            WriteOperand(value);
        }
        Write("] ");
        WriteOperand(phase);
        WriteOperator(OperatorName.SetLineDashpattern);
    }

    public virtual void SetMiterLimit(float miterLimit) {
        if (miterLimit <= 0.0D) {
            throw new ArgumentException(
                "A miter limit <= 0 is invalid and will not render in Acrobat Reader"
            );
        }
        WriteOperand(miterLimit);
        WriteOperator(OperatorName.SetLineMiterlimit);
    }

    public virtual void BeginMarkedContent(COSName tag) {
        WriteOperand(tag);
        WriteOperator(OperatorName.BeginMarkedContent);
    }

    public virtual void BeginMarkedContent(COSName tag, int mcid) {
        if (mcid < 0) {
            throw new ArgumentException("mcid should not be negative");
        }
        WriteOperand(tag);
        Write($"<</MCID {mcid}>> ");
        WriteOperator(OperatorName.BeginMarkedContentSeq);
    }

    public virtual void BeginMarkedContent(COSName tag, PDPropertyList propertyList) {
        WriteOperand(tag);
        var dict = propertyList.COSObject;
        if (dict.GetInt(COSName.Mcid) > -1 && dict.Count == 1) {
            Write($"<</MCID {dict.GetInt(COSName.Mcid)}>> ");
        } else {
            WriteOperand(this.Resources.Add(propertyList));
        }
        WriteOperator(OperatorName.BeginMarkedContentSeq);
    }

    public virtual void EndMarkedContent() {
        WriteOperator(OperatorName.EndMarkedContent);
    }

    public virtual void SetMarkedContentPoint(COSName tag) {
        WriteOperand(tag);
        WriteOperator(OperatorName.MarkedContentPoint);
    }

    public virtual void SetMarkedContentPointWithProperties(
        COSName tag,
        PDPropertyList propertyList
    ) {
        WriteOperand(tag);
        WriteOperand(this.Resources.Add(propertyList));
        WriteOperator(OperatorName.MarkedContentPointWithProps);
    }

    public virtual void SetGraphicsStateParameters(PDExtendedGraphicsState state) {
        WriteOperand(this.Resources.Add(state));
        WriteOperator(OperatorName.SetGraphicsStateParams);
    }

    public virtual void AddComment(string comment) {
        if (JavaCompat.StringIndexOf(comment, (int)'\n') >= 0
            || JavaCompat.StringIndexOf(comment, (int)'\r') >= 0
        ) {
            throw new ArgumentException("comment should not include a newline");
        }
        this.OutputStream.WriteByte((byte)(int)'%');
        JavaCompat.OutputStreamWrite(
            this.OutputStream,
            JavaCompat.StringGetBytes(comment, JavaStandardCharsets.USASCII)
        );
        this.OutputStream.WriteByte((byte)(int)'\n');
    }

    protected internal virtual void WriteOperand(float real) {
        if (!JavaCompat.IsFinite(real)) {
            throw new ArgumentException($"{JavaCompat.StringValueOf(real)} is not a finite number");
        }
        var byteCount = NumberFormatUtil.FormatFloatFast(
            real,
            this.formatDecimal.GetMaximumFractionDigits(),
            this.formatBuffer
        );
        if (byteCount == -1) {
            Write(this.formatDecimal.Format(real));
        } else {
            this.OutputStream.Write(this.formatBuffer, 0, byteCount);
        }
        this.OutputStream.WriteByte((byte)(int)' ');
    }

    protected internal virtual void WriteOperand(int integer) {
        Write(this.formatDecimal.Format(integer));
        this.OutputStream.WriteByte((byte)(int)' ');
    }

    protected internal virtual void WriteOperand(COSName name) {
        name.WritePDF(this.OutputStream);
        this.OutputStream.WriteByte((byte)(int)' ');
    }

    protected internal virtual void WriteOperator(string text) {
        Write(text);
        WriteLine();
    }

    protected internal virtual void Write(string text) {
        WriteBytes(JavaCompat.StringGetBytes(text, JavaStandardCharsets.USASCII));
    }

    protected internal virtual void WriteLine() {
        this.OutputStream.WriteByte((byte)(int)'\n');
    }

    protected internal virtual void WriteBytes(byte[] data) {
        this.OutputStream.Write(data, 0, data.Length);
    }

    void WriteAffineTransform(SKMatrix transform) {
        var values = new double[6];
        DrawingHelpers.GetMatrix(transform, values);
        foreach (var v in values) {
            WriteOperand((float)v);
        }
    }

    public virtual void Dispose() {
        if (this.InTextMode) {
            LOG.LogWarning("You did not call endText(), some viewers won't display your text");
        }
        this.OutputStream.Dispose();
    }

    protected internal virtual bool IsOutside255Interval(int val) {
        return val < 0 || val > 255;
    }

    bool IsOutsideOneInterval(double val) {
        return val < 0 || val > 1;
    }

    protected internal virtual void SetStrokingColorSpaceStack(PDColorSpace colorSpace) {
        if (this.StrokingColorSpaceStack.Count == 0) {
            this.StrokingColorSpaceStack.Add(colorSpace);
        } else {
            this.StrokingColorSpaceStack.Pop();
            JavaCompat.DequePush(this.StrokingColorSpaceStack, colorSpace);
        }
    }

    protected internal virtual void SetNonStrokingColorSpaceStack(PDColorSpace colorSpace) {
        if (this.NonStrokingColorSpaceStack.Count == 0) {
            this.NonStrokingColorSpaceStack.Add(colorSpace);
        } else {
            this.NonStrokingColorSpaceStack.Pop();
            JavaCompat.DequePush(this.NonStrokingColorSpaceStack, colorSpace);
        }
    }

    public virtual void SetCharacterSpacing(float spacing) {
        WriteOperand(spacing);
        WriteOperator(OperatorName.SetCharSpacing);
    }

    public virtual void SetWordSpacing(float spacing) {
        WriteOperand(spacing);
        WriteOperator(OperatorName.SetWordSpacing);
    }

    public virtual void SetHorizontalScaling(float scale) {
        WriteOperand(scale);
        WriteOperator(OperatorName.SetTextHorizontalScaling);
    }

    public virtual void SetRenderingMode(RenderingMode rm) {
        WriteOperand(rm.IntValue);
        WriteOperator(OperatorName.SetTextRenderingmode);
    }

    public virtual void SetTextRise(float rise) {
        WriteOperand(rise);
        WriteOperator(OperatorName.SetTextRise);
    }

    byte[] EncodeForGsub(
        IGsubWorker gsubWorker,
        ISet<int> glyphIds,
        PDType0Font font,
        string text
    ) {
        var words = StringUtil.TokenizeOnSpace(text);
        var @out = new JavaByteArrayOutputStream(2 * text.Length);
        foreach (var word in words) {
            if (word == null) {
                continue;
            }
            if (word.Length == 1 && JavaCompat.IsWhitespace(word[0])) {
                JavaCompat.OutputStreamWrite(@out, font.Encode(word));
            } else {
                JavaCompat.AddAll(glyphIds, ApplyGSUBRules(gsubWorker, @out, font, word));
            }
        }
        return @out.ToArray();
    }

    IList<int> ApplyGSUBRules(
        IGsubWorker gsubWorker,
        JavaByteArrayOutputStream @out,
        PDType0Font font,
        string word
    ) {
        var codePointArray = Enumerable.ToArray(JavaCompat.StringCodePoints(word));
        IList<int> originalGlyphIds =
            new List<int>(JavaCompat.StringCodePointCount(word, 0, word.Length));
        var cmapLookup = font.CmapLookup;
        foreach (var codePoint in codePointArray) {
            var glyphId = cmapLookup.GetGlyphId(codePoint);
            if (glyphId <= 0) {
                string source;
                if (JavaCompat.IsBmpCodePoint(codePoint)) {
                    source = JavaCompat.StringValueOf((char)codePoint);
                } else {
                    if (JavaCompat.IsValidCodePoint(codePoint)) {
                        source = JavaCompat.NewString(new int[] { codePoint }, 0, 1);
                    } else {
                        source = "?";
                    }
                }
                throw new InvalidOperationException(
                    $"could not find the glyphId for the character: {source}, codePoint: {codePoint} (0x{JavaCompat.ToHexString(codePoint).ToUpper()})"
                );
            }
            originalGlyphIds.Add(glyphId);
        }
        var glyphIdsAfterGsub = gsubWorker.ApplyTransforms(originalGlyphIds);
        foreach (var glyphId in glyphIdsAfterGsub) {
            JavaCompat.OutputStreamWrite(@out, font.EncodeGlyphId(glyphId));
        }
        return glyphIdsAfterGsub;
    }
}
