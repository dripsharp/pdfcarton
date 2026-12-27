// Mechanically translated from: org/apache/pdfbox/contentstream/PDFGraphicsStreamEngine.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.ContentStream.Operators.Color;
using DripSharp.PdfCarton.ContentStream.Operators.Graphics;
using DripSharp.PdfCarton.ContentStream.Operators.MarkedContent;
using DripSharp.PdfCarton.ContentStream.Operators.State;
using DripSharp.PdfCarton.ContentStream.Operators.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Graphics.Image;

namespace DripSharp.PdfCarton.ContentStream;

public abstract class PDFGraphicsStreamEngine : PDFStreamEngine {
    readonly PDPage page = null;

    protected internal PDFGraphicsStreamEngine(PDPage page) {
        this.page = page;
        AddOperator(new CloseFillNonZeroAndStrokePath(this));
        AddOperator(new FillNonZeroAndStrokePath(this));
        AddOperator(new CloseFillEvenOddAndStrokePath(this));
        AddOperator(new FillEvenOddAndStrokePath(this));
        AddOperator(new BeginInlineImage(this));
        AddOperator(new BeginText(this));
        AddOperator(new CurveTo(this));
        AddOperator(new Concatenate(this));
        AddOperator(new SetStrokingColorSpace(this));
        AddOperator(new SetNonStrokingColorSpace(this));
        AddOperator(new SetLineDashPattern(this));
        AddOperator(new Operators.Graphics.DrawObject(this));
        AddOperator(new EndText(this));
        AddOperator(new FillNonZeroRule(this));
        AddOperator(new LegacyFillNonZeroRule(this));
        AddOperator(new FillEvenOddRule(this));
        AddOperator(new SetStrokingDeviceGrayColor(this));
        AddOperator(new SetNonStrokingDeviceGrayColor(this));
        AddOperator(new SetGraphicsStateParameters(this));
        AddOperator(new ClosePath(this));
        AddOperator(new SetFlatness(this));
        AddOperator(new SetLineJoinStyle(this));
        AddOperator(new SetLineCapStyle(this));
        AddOperator(new SetStrokingDeviceCMYKColor(this));
        AddOperator(new SetNonStrokingDeviceCMYKColor(this));
        AddOperator(new LineTo(this));
        AddOperator(new MoveTo(this));
        AddOperator(new SetLineMiterLimit(this));
        AddOperator(new EndPath(this));
        AddOperator(new Save(this));
        AddOperator(new Restore(this));
        AddOperator(new AppendRectangleToPath(this));
        AddOperator(new SetStrokingDeviceRGBColor(this));
        AddOperator(new SetNonStrokingDeviceRGBColor(this));
        AddOperator(new SetRenderingIntent(this));
        AddOperator(new CloseAndStrokePath(this));
        AddOperator(new StrokePath(this));
        AddOperator(new SetStrokingColor(this));
        AddOperator(new SetNonStrokingColor(this));
        AddOperator(new SetStrokingColorN(this));
        AddOperator(new SetNonStrokingColorN(this));
        AddOperator(new ShadingFill(this));
        AddOperator(new NextLine(this));
        AddOperator(new SetCharSpacing(this));
        AddOperator(new MoveText(this));
        AddOperator(new MoveTextSetLeading(this));
        AddOperator(new SetFontAndSize(this));
        AddOperator(new ShowText(this));
        AddOperator(new ShowTextAdjusted(this));
        AddOperator(new SetTextLeading(this));
        AddOperator(new SetMatrix(this));
        AddOperator(new SetTextRenderingMode(this));
        AddOperator(new SetTextRise(this));
        AddOperator(new SetWordSpacing(this));
        AddOperator(new SetTextHorizontalScaling(this));
        AddOperator(new CurveToReplicateInitialPoint(this));
        AddOperator(new SetLineWidth(this));
        AddOperator(new ClipNonZeroRule(this));
        AddOperator(new ClipEvenOddRule(this));
        AddOperator(new CurveToReplicateFinalPoint(this));
        AddOperator(new ShowTextLine(this));
        AddOperator(new ShowTextLineAndSpace(this));
        AddOperator(new BeginMarkedContentSequence(this));
        AddOperator(new BeginMarkedContentSequenceWithProperties(this));
        AddOperator(new EndMarkedContentSequence(this));
    }

    protected internal PDPage Page => this.page;

    public abstract void AppendRectangle(Point2D p0, Point2D p1, Point2D p2, Point2D p3);

    public abstract void DrawImage(IPDImage pdImage);

    public abstract void Clip(int windingRule);

    public abstract void MoveTo(float x, float y);

    public abstract void LineTo(float x, float y);

    public abstract void CurveTo(float x1, float y1, float x2, float y2, float x3, float y3);

    public abstract Point2D CurrentPoint { get; }

    public abstract void ClosePath();

    public abstract void EndPath();

    public abstract void StrokePath();

    public abstract void FillPath(int windingRule);

    public abstract void FillAndStrokePath(int windingRule);

    public abstract void ShadingFill(COSName shadingName);
}
