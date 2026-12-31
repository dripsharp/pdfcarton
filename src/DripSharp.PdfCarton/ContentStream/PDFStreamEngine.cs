// Mechanically translated from: org/apache/pdfbox/contentstream/PDFStreamEngine.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.ContentStream.Operators.State;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Common.Function.Type4;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.PdfCarton.PdModel.Graphics.Blend;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;
using DripSharp.PdfCarton.PdModel.Graphics.State;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.ContentStream;

public abstract class PDFStreamEngine {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDFStreamEngine));

    readonly IDictionary<string, OperatorProcessor> operators =
        JavaCompat.NewJavaDictionary<string, OperatorProcessor>();

    JavaDeque<PDGraphicsState> graphicsStack = new JavaDeque<PDGraphicsState>();

    PDResources resources = null;

    PDPage currentPage = null;

    bool isProcessingPage = default;

    Matrix initialMatrix = null;

    int level = 0;

    PDFont defaultFont = null;

    bool shouldProcessColorOperators = default;

    protected internal PDFStreamEngine() { }

    public void AddOperator(OperatorProcessor op) {
        this.operators[op.Name] = op;
    }

    void InitPage(PDPage page) {
        if (page == null) {
            throw new ArgumentException("Page cannot be null");
        }
        this.currentPage = page;
        this.graphicsStack.Clear();
        JavaCompat.DequePush(this.graphicsStack, new PDGraphicsState(page.CropBox));
        this.resources = null;
        this.initialMatrix = page.Matrix;
    }

    PDFont DefaultFont {
        get {
            if (this.defaultFont == null) {
                this.defaultFont = new PDType1Font(Standard14Fonts.FontName.Helvetica);
            }
            return this.defaultFont;
        }
    }

    public virtual void ProcessPage(PDPage page) {
        using var budget = PageBudget.Begin();
        InitPage(page);
        if (page.HasContents) {
            this.isProcessingPage = true;
            try {
                ProcessStream(page);
            } finally {
                this.isProcessingPage = false;
            }
        }
        budget.Complete();
    }

    public virtual void ShowTransparencyGroup(PDTransparencyGroup form) {
        ProcessTransparencyGroup(form);
    }

    public virtual void ShowForm(PDFormXObject form) {
        if (this.currentPage == null) {
            throw new InvalidOperationException(
                "No current page, call #processChildStream(PDContentStream, PDPage) instead"
            );
        }
        if (form.COSObject.Length > 0) {
            ProcessStream(form);
        }
    }

    protected internal virtual void ProcessSoftMask(PDTransparencyGroup group) {
        SaveGraphicsState();
        var graphicsState = GraphicsState;
        var softMaskCTM = graphicsState.SoftMask.InitialTransformationMatrix;
        graphicsState.CurrentTransformationMatrix = softMaskCTM;
        graphicsState.TextMatrix = new Matrix();
        graphicsState.TextLineMatrix = new Matrix();
        graphicsState.NonStrokingColorSpace = PDDeviceGray.Instance;
        graphicsState.NonStrokingColor = PDDeviceGray.Instance.InitialColor;
        graphicsState.StrokingColorSpace = PDDeviceGray.Instance;
        graphicsState.StrokingColor = PDDeviceGray.Instance.InitialColor;
        try {
            ProcessTransparencyGroup(group);
        } finally {
            RestoreGraphicsState();
        }
    }

    protected internal virtual void ProcessTransparencyGroup(PDTransparencyGroup group) {
        if (this.currentPage == null) {
            throw new InvalidOperationException(
                "No current page, call #processChildStream(PDContentStream, PDPage) instead"
            );
        }
        var parent = PushResources(group);
        var savedStack = SaveGraphicsStack();
        var parentMatrix = this.initialMatrix;
        var graphicsState = GraphicsState;
        try {
            this.initialMatrix = graphicsState.CurrentTransformationMatrix.Clone();
            graphicsState.CurrentTransformationMatrix.Concatenate(group.Matrix);
            graphicsState.BlendMode = BlendMode.Normal;
            graphicsState.AlphaConstant = 1;
            graphicsState.NonStrokeAlphaConstant = 1;
            graphicsState.SoftMask = (PDSoftMask)null;
            ClipToRect(group.BBox);
            ProcessStreamOperators(group);
        } finally {
            this.initialMatrix = parentMatrix;
            RestoreGraphicsStack(savedStack);
            PopResources(parent);
        }
    }

    protected internal virtual void ProcessType3Stream(
        PDType3CharProc charProc,
        Matrix textRenderingMatrix
    ) {
        if (this.currentPage == null) {
            throw new InvalidOperationException(
                "No current page, call #processChildStream(PDContentStream, PDPage) instead"
            );
        }
        var parent = PushResources(charProc);
        var savedStack = SaveGraphicsStack();
        var graphicsState = GraphicsState;
        try {
            graphicsState.CurrentTransformationMatrix = textRenderingMatrix;
            textRenderingMatrix.Concatenate(charProc.Matrix);
            graphicsState.TextMatrix = new Matrix();
            graphicsState.TextLineMatrix = new Matrix();
            ProcessStreamOperators(charProc);
        } finally {
            RestoreGraphicsStack(savedStack);
            PopResources(parent);
        }
    }

    protected internal virtual void ProcessAnnotation(
        PDAnnotation annotation,
        PDAppearanceStream appearance
    ) {
        var bbox = appearance.BBox;
        var rect = annotation.Rectangle;
        if (rect != null
            && rect.Width > 0
            && rect.Height > 0
            && bbox != null
            && bbox.Width > 0
            && bbox.Height > 0
        ) {
            var matrix = appearance.Matrix;
            var transformedBox = bbox.Transform(matrix).Bounds;
            // As in Java. SKRect.IsEmpty is only true when all four numbers are 0.
            if (!(transformedBox.Width > 0 && transformedBox.Height > 0)) {
                return;
            }
            Matrix aa;
            try {
                var a = Matrix.GetTranslateInstance(rect.LowerLeftX, rect.LowerLeftY);
                a.Scale(
                    (float)(rect.Width / (double)transformedBox.Width),
                    (float)(rect.Height / (double)transformedBox.Height)
                );
                a.Translate(-transformedBox.Left, -transformedBox.Top);
                aa = Matrix.Concatenate(a, matrix);
            } catch (MatrixOverflowException e) {
                LOG.LogWarning(e, "Annotation is left out: {Message}", e.Message);
                return;
            }
            var parent = PushResources(appearance);
            var savedStack = SaveGraphicsStack();
            try {
                GraphicsState.CurrentTransformationMatrix = aa;
                ClipToRect(bbox);
                this.initialMatrix = aa.Clone();
                ProcessStreamOperators(appearance);
            } finally {
                RestoreGraphicsStack(savedStack);
                PopResources(parent);
            }
        }
    }

    protected internal void ProcessTilingPattern(
        PDTilingPattern tilingPattern,
        PDColor color,
        PDColorSpace colorSpace
    ) {
        ProcessTilingPattern(tilingPattern, color, colorSpace, tilingPattern.Matrix);
    }

    protected internal void ProcessTilingPattern(
        PDTilingPattern tilingPattern,
        PDColor color,
        PDColorSpace colorSpace,
        Matrix patternMatrix
    ) {
        var parentMatrix = this.initialMatrix;
        var matrix = Matrix.Concatenate(parentMatrix, patternMatrix);
        var parent = PushResources(tilingPattern);
        var savedStack = SaveGraphicsStack();
        try {
            this.initialMatrix = matrix;
            var tilingBBox = tilingPattern.BBox;
            var bbox = tilingBBox.Transform(patternMatrix).Bounds;
            var rect = new PDRectangle(bbox.Left, bbox.Top, bbox.Width, bbox.Height);
            JavaCompat.DequePush(this.graphicsStack, new PDGraphicsState(rect));
            var graphicsState = GraphicsState;
            if (colorSpace != null) {
                color = new PDColor(color.Components, colorSpace);
                graphicsState.NonStrokingColorSpace = colorSpace;
                graphicsState.NonStrokingColor = color;
                graphicsState.StrokingColorSpace = colorSpace;
                graphicsState.StrokingColor = color;
            }
            graphicsState.CurrentTransformationMatrix.Concatenate(patternMatrix);
            ClipToRect(tilingBBox);
            ProcessStreamOperators(tilingPattern);
        } finally {
            this.initialMatrix = parentMatrix;
            RestoreGraphicsStack(savedStack);
            PopResources(parent);
        }
    }

    public virtual void ShowAnnotation(PDAnnotation annotation) {
        var appearanceStream = GetAppearance(annotation);
        if (appearanceStream != null) {
            ProcessAnnotation(annotation, appearanceStream);
        }
    }

    public virtual PDAppearanceStream GetAppearance(PDAnnotation annotation) {
        return annotation.GetNormalAppearanceStream();
    }

    protected internal virtual void ProcessChildStream(
        IPDContentStream contentStream,
        PDPage page
    ) {
        if (this.isProcessingPage) {
            throw new InvalidOperationException(
                "Current page has already been set via  #processPage(PDPage) call #processChildStream(PDContentStream) instead"
            );
        }
        // The time of the page this belongs to, or that of a page if it is used on its own.
        using var budget = PageBudget.Begin();
        InitPage(page);
        ProcessStream(contentStream);
        this.currentPage = null;
        budget.Complete();
    }

    void ProcessStream(IPDContentStream contentStream) {
        var parent = PushResources(contentStream);
        var savedStack = SaveGraphicsStack();
        var parentMatrix = this.initialMatrix;
        var graphicsState = GraphicsState;
        try {
            graphicsState.CurrentTransformationMatrix.Concatenate(contentStream.Matrix);
            this.initialMatrix = graphicsState.CurrentTransformationMatrix.Clone();
            var bbox = contentStream.BBox;
            ClipToRect(bbox);
            ProcessStreamOperators(contentStream);
        } finally {
            this.initialMatrix = parentMatrix;
            RestoreGraphicsStack(savedStack);
            PopResources(parent);
        }
    }

    void ProcessStreamOperators(IPDContentStream contentStream) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        IList<COSBase> arguments = new List<COSBase>();
        var parser = new PDFStreamParser(contentStream);
        var token = parser.ParseNextToken();
        bool isFirstOperator = true;
        var oldShouldProcessColorOperators = this.shouldProcessColorOperators;
        this.shouldProcessColorOperators = true;
        if (contentStream is PDTilingPattern
            && ((PDTilingPattern)contentStream).PaintType == PDTilingPattern.PaintUncolored
        ) {
            this.shouldProcessColorOperators = false;
        }
        try {
            while (token != null) {
                if (token is Operator) {
                    if (isFirstOperator
                        && contentStream is PDType3CharProc
                        && OperatorName.Type3D1 == ((Operator)token).Name
                    ) {
                        this.shouldProcessColorOperators = false;
                    }
                    isFirstOperator = false;
                    PageBudget.Check();
                    ProcessOperator((Operator)token, arguments);
                    arguments.Clear();
                } else {
                    arguments.Add((COSBase)token);
                }
                token = parser.ParseNextToken();
            }
        } finally {
            this.shouldProcessColorOperators = oldShouldProcessColorOperators;
        }
    }

    PDResources PushResources(IPDContentStream contentStream) {
        var parentResources = this.resources;
        var streamResources = contentStream.Resources;
        if (streamResources != null) {
            this.resources = streamResources;
        } else {
            if (this.resources != null) { } else {
                this.resources = this.currentPage.Resources;
                if (this.resources == null) {
                    this.resources = new PDResources();
                }
            }
        }
        return parentResources;
    }

    void PopResources(PDResources parentResources) {
        this.resources = parentResources;
    }

    void ClipToRect(PDRectangle rectangle) {
        if (rectangle != null) {
            var graphicsState = GraphicsState;
            var clip = rectangle.Transform(graphicsState.CurrentTransformationMatrix);
            graphicsState.IntersectClippingPath(clip);
        }
    }

    public virtual void BeginText() { }

    public virtual void EndText() { }

    public virtual void ShowTextString(byte[] @string) {
        ShowText(@string);
    }

    public virtual void ShowTextStrings(COSArray array) {
        var textState = GraphicsState.TextState;
        var fontSize = textState.FontSize;
        var horizontalScaling = textState.HorizontalScaling / 100.0F;
        var font = textState.Font;
        bool isVertical = false;
        if (font != null) {
            isVertical = font.IsVertical;
        }
        foreach (var obj in array) {
            if (obj is COSNumber) {
                var tj = ((COSNumber)obj).FloatValue;
                float tx;
                float ty;
                if (isVertical) {
                    tx = 0;
                    ty = -tj / 1000 * fontSize;
                } else {
                    tx = -tj / 1000 * fontSize * horizontalScaling;
                    ty = 0;
                }
                ApplyTextAdjustment(tx, ty);
            } else {
                if (obj is COSString) {
                    var @string = ((COSString)obj).SharedBytes;
                    ShowText(@string);
                } else {
                    if (obj is COSArray) {
                        LOG.LogError(
                            "Nested arrays are not allowed in an array for TJ operation: {Obj}",
                            obj
                        );
                    } else {
                        LOG.LogError(
                            "Unknown type {Name} in array for TJ operation: {Obj}",
                            ((object)obj).GetType().Name,
                            obj
                        );
                    }
                }
            }
        }
    }

    protected internal virtual void ApplyTextAdjustment(float tx, float ty) {
        GraphicsState.TextMatrix.Translate(tx, ty);
    }

    protected internal virtual void ShowText(byte[] @string) {
        var state = GraphicsState;
        var textState = state.TextState;
        var font = textState.Font;
        if (font == null) {
            LOG.LogWarning("No current font, will use default");
            font = DefaultFont;
        }
        var fontSize = textState.FontSize;
        var horizontalScaling = textState.HorizontalScaling / 100.0F;
        var charSpacing = textState.CharacterSpacing;
        // A Type 3 glyph can show text itself, so the spare matrices are taken while in use.
        var parameters = this.spareTextParameters ?? new Matrix();
        this.spareTextParameters = null;
        parameters.Set(fontSize * horizontalScaling, 0, 0, fontSize, 0, textState.Rise);
        Matrix glyphMatrix = null;
        if (this.ReusesGlyphMatrix) {
            glyphMatrix = this.spareGlyphMatrix ?? new Matrix();
            this.spareGlyphMatrix = null;
        }
        var textMatrix = state.TextMatrix;
        Stream @in = font.HasSingleByteCodes ? null : JavaCompat.NewMemoryStream(@string);
        int position = 0;
        while (position < @string.Length) {
            PageBudget.Check();
            int code;
            int codeLength;
            if (@in == null) {
                code = @string[position];
                codeLength = 1;
            } else {
                code = font.ReadCode(@in);
                codeLength = @string.Length - position - JavaCompat.InputStreamAvailable(@in);
            }
            position += codeLength;
            float wordSpacing = 0;
            if (codeLength == 1 && code == 32) {
                wordSpacing += textState.WordSpacing;
            }
            var ctm = state.CurrentTransformationMatrix;
            var textRenderingMatrix = glyphMatrix ?? new Matrix();
            textRenderingMatrix.SetProduct(parameters, textMatrix, ctm);
            if (font.IsVertical) {
                var v = font.GetPositionVector(code);
                textRenderingMatrix.Translate(v);
            }
            var w = font.GetDisplacement(code);
            ShowGlyph(textRenderingMatrix, font, code, w);
            float tx;
            float ty;
            if (font.IsVertical) {
                tx = 0;
                ty = w.Y * fontSize + charSpacing + wordSpacing;
            } else {
                tx = (w.X * fontSize + charSpacing + wordSpacing) * horizontalScaling;
                ty = 0;
            }
            textMatrix.Translate(tx, ty);
        }
        this.spareTextParameters = parameters;
        this.spareGlyphMatrix = glyphMatrix;
    }

    Matrix spareTextParameters;

    Matrix spareGlyphMatrix;

    /// <summary>
    /// Whether ShowGlyph is done with its matrix when it returns, so that every
    /// glyph can get the same one.
    /// </summary>
    private protected bool ReusesGlyphMatrix;

    protected internal virtual void ShowGlyph(
        Matrix textRenderingMatrix,
        PDFont font,
        int code,
        Vector displacement
    ) {
        if (font is PDType3Font) {
            ShowType3Glyph(textRenderingMatrix, (PDType3Font)font, code, displacement);
        } else {
            ShowFontGlyph(textRenderingMatrix, font, code, displacement);
        }
    }

    protected internal virtual void ShowFontGlyph(
        Matrix textRenderingMatrix,
        PDFont font,
        int code,
        Vector displacement
    ) { }

    protected internal virtual void ShowType3Glyph(
        Matrix textRenderingMatrix,
        PDType3Font font,
        int code,
        Vector displacement
    ) {
        var charProc = font.GetCharProc(code);
        if (charProc != null) {
            ProcessType3Stream(charProc, textRenderingMatrix);
        }
    }

    public virtual void BeginMarkedContentSequence(COSName tag, COSDictionary properties) { }

    public virtual void EndMarkedContentSequence() { }

    public virtual void ProcessOperator(string operation, IList<COSBase> arguments) {
        var @operator = Operator.GetOperator(operation);
        ProcessOperator(@operator, arguments);
    }

    protected internal virtual void ProcessOperator(Operator @operator, IList<COSBase> operands) {
        var name = @operator.Name;
        var processor = JavaCompat.MapGet(this.operators, name);
        if (processor != null) {
            try {
                processor.Process(@operator, operands);
            } catch (IOException e) {
                OperatorException(@operator, operands, e);
            } catch (MatrixOverflowException e) {
                OperatorException(@operator, operands, new IOException(e.Message, e));
            }
        } else {
            UnsupportedOperator(@operator, operands);
        }
    }

    protected internal virtual void UnsupportedOperator(
        Operator @operator,
        IList<COSBase> operands
    ) { }

    protected internal virtual void OperatorException(
        Operator @operator,
        IList<COSBase> operands,
        IOException exception
    ) {
        if (exception is PageLimitException) {
            throw exception;
        }
        if (exception is MissingOperandException
            || exception is MissingResourceException
            || exception is MissingImageReaderException
        ) {
            LOG.LogError(exception, "{Message}", exception.Message);
        } else {
            if (exception is EmptyGraphicsStackException) {
                LOG.LogWarning(exception, "{Message}", exception.Message);
            } else {
                // Images fail in "Do" for many reasons. Going over one of our limits never ends the page,
                // and neither does a calculator function that fails.
                if (@operator.Name == "Do"
                    || exception is LimitExceededException or CalculatorFunctionException
                    || exception.InnerException is LimitExceededException or MatrixOverflowException
                ) {
                    LOG.LogWarning(exception, "{Message}", exception.Message);
                } else {
                    if (JavaCompat.GetCause(exception) is InvalidDataException) {
                        LOG.LogWarning(exception, "{Message}", exception.Message);
                    } else {
                        throw exception;
                    }
                }
            }
        }
    }

    // Far deeper than any real page. A small file can hold millions of q operators,
    // and each would keep a copy of the graphics state.
    const int MaxSavedGraphicsStates = 100_000;

    bool savedGraphicsStatesLogged;

    public virtual void SaveGraphicsState() {
        if (this.graphicsStack.Count >= MaxSavedGraphicsStates) {
            if (!this.savedGraphicsStatesLogged) {
                this.savedGraphicsStatesLogged = true;
                LOG.LogWarning("Graphics state is nested too deeply; further q operators are ignored");
            }
            return;
        }
        JavaCompat.DequePush(this.graphicsStack, JavaCompat.DequePeek(this.graphicsStack).Clone());
    }

    public virtual void RestoreGraphicsState() {
        this.graphicsStack.Pop();
    }

    internal JavaDeque<PDGraphicsState> SaveGraphicsStack() {
        var savedStack = this.graphicsStack;
        this.graphicsStack = new JavaDeque<PDGraphicsState>(1);
        this.graphicsStack.Add(JavaCompat.DequePeek(savedStack).Clone());
        return savedStack;
    }

    internal void RestoreGraphicsStack(JavaDeque<PDGraphicsState> snapshot) {
        this.graphicsStack = snapshot;
    }

    public virtual int GraphicsStackSize => this.graphicsStack.Count;

    public virtual PDGraphicsState GraphicsState => JavaCompat.DequePeek(this.graphicsStack);

    public virtual Matrix TextLineMatrix {
        get => GraphicsState.TextLineMatrix;
        set => GraphicsState.TextLineMatrix = value;
    }

    public virtual Matrix TextMatrix {
        get => GraphicsState.TextMatrix;
        set => GraphicsState.TextMatrix = value;
    }

    public virtual void SetLineDashPattern(COSArray array, int phase) {
        var lineDash = new PDLineDashPattern(array, phase);
        GraphicsState.LineDashPattern = lineDash;
    }

    public virtual PDResources Resources => this.resources;

    public virtual PDPage CurrentPage => this.currentPage;

    public virtual Matrix InitialMatrix => this.initialMatrix;

    public virtual Point2D TransformedPoint(float x, float y) {
        var position = new float[] { x, y };
        DrawingHelpers.TransformPoints(
            GraphicsState.CurrentTransformationMatrix.CreateAffineTransform(),
            position,
            0,
            position,
            0,
            1
        );
        return new Point2D(position[0], position[1]);
    }

    protected internal virtual float TransformWidth(float width) {
        var ctm = GraphicsState.CurrentTransformationMatrix;
        var x = ctm.ScaleX + ctm.ShearX;
        var y = ctm.ScaleY + ctm.ShearY;
        return width * (float)Math.Sqrt((x * x + y * y) * 0.5D);
    }

    public virtual int Level => this.level;

    public virtual void IncreaseLevel() {
        ++this.level;
    }

    public virtual void DecreaseLevel() {
        --this.level;
        if (this.level < 0) {
            LOG.LogError("level is {Level}", this.level);
        }
    }

    public virtual bool IsShouldProcessColorOperators => this.shouldProcessColorOperators;

    public virtual void MarkedContentPoint(COSName tag, COSDictionary properties) { }
}
