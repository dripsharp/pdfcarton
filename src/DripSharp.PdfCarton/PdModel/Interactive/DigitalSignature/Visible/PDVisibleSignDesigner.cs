// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/visible/PDVisibleSignDesigner.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature.Visible;

public class PDVisibleSignDesigner {
    float? imageWidth = null;

    float? imageHeight = null;

    float xAxis = default;

    float yAxis = default;

    float pageHeight = default;

    float pageWidth = default;

    Bitmap image = null;

    string signatureFieldName = "sig";

    int[] formatterRectangleParameters = new int[] { 0, 0, 100, 50 };

    SKMatrix affineTransform = DrawingHelpers.Identity();

    float imageSizeInPercents = default;

    int rotation = 0;

    public PDVisibleSignDesigner(string filename, Stream imageStream, int page) {
        ReadImageStream(imageStream);
        CalculatePageSizeFromFile(filename, page);
    }

    public PDVisibleSignDesigner(RandomAccessRead documentSource, Stream imageStream, int page) {
        ReadImageStream(imageStream);
        CalculatePageSizeFromRandomAccessRead(documentSource, page);
    }

    public PDVisibleSignDesigner(PDDocument document, Stream imageStream, int page) {
        ReadImageStream(imageStream);
        CalculatePageSize(document, page);
    }

    public PDVisibleSignDesigner(string filename, Bitmap image, int page) {
        Image = image;
        CalculatePageSizeFromFile(filename, page);
    }

    public PDVisibleSignDesigner(RandomAccessRead documentSource, Bitmap image, int page) {
        Image = image;
        CalculatePageSizeFromRandomAccessRead(documentSource, page);
    }

    public PDVisibleSignDesigner(PDDocument document, Bitmap image, int page) {
        Image = image;
        CalculatePageSize(document, page);
    }

    public PDVisibleSignDesigner(Stream imageStream) {
        ReadImageStream(imageStream);
    }

    void CalculatePageSizeFromFile(string filename, int page) {
        using (var document = Loader.LoadPDF(JavaCompat.NewJavaFile(filename))) {
            CalculatePageSize(document, page);
        }
    }

    void CalculatePageSizeFromRandomAccessRead(RandomAccessRead documentSource, int page) {
        using (var document = Loader.LoadPDF(documentSource)) {
            CalculatePageSize(document, page);
        }
    }

    void CalculatePageSize(PDDocument document, int page) {
        if (page < 1) {
            throw new ArgumentException($"First page of pdf is 1, not {page}");
        }
        var firstPage = document.GetPage(page - 1);
        var mediaBox = firstPage.MediaBox;
        SetPageHeight(mediaBox.Height);
        this.pageWidth = mediaBox.Width;
        this.imageSizeInPercents = 100;
        this.rotation = firstPage.Rotation % 360;
    }

    public virtual PDVisibleSignDesigner AdjustForRotation() {
        switch (this.rotation) {
            case var __case_220_18_0 when __case_220_18_0 == 90:
                var temp = this.yAxis;
                this.yAxis = this.pageHeight - this.xAxis - this.imageWidth.Value;
                this.xAxis = temp;
                this.affineTransform = DrawingHelpers.AffineTransform(
                    (float)0,
                    this.imageHeight.Value / this.imageWidth.Value,
                    -this.imageWidth.Value / this.imageHeight.Value,
                    (float)0,
                    this.imageWidth.Value,
                    (float)0
                );
                temp = JavaCompat.UnboxObject<float>(this.imageHeight);
                this.imageHeight = this.imageWidth;
                this.imageWidth = temp;
                break;
            case var __case_234_18_0 when __case_234_18_0 == 180:
                var newX = this.pageWidth - this.xAxis - this.imageWidth.Value;
                var newY = this.pageHeight - this.yAxis - this.imageHeight.Value;
                this.xAxis = newX;
                this.yAxis = newY;
                this.affineTransform = DrawingHelpers.AffineTransform(
                    (float)-1,
                    (float)0,
                    (float)0,
                    (float)-1,
                    this.imageWidth.Value,
                    this.imageHeight.Value
                );
                break;
            case var __case_243_18_0 when __case_243_18_0 == 270:
                temp = this.xAxis;
                this.xAxis = this.pageWidth - this.yAxis - this.imageHeight.Value;
                this.yAxis = temp;
                this.affineTransform = DrawingHelpers.AffineTransform(
                    (float)0,
                    -this.imageHeight.Value / this.imageWidth.Value,
                    this.imageWidth.Value / this.imageHeight.Value,
                    (float)0,
                    (float)0,
                    this.imageHeight.Value
                );
                temp = JavaCompat.UnboxObject<float>(this.imageHeight);
                this.imageHeight = this.imageWidth;
                this.imageWidth = temp;
                break;
            case var __case_256_18_0 when __case_256_18_0 == 0:
            default:
                break;
        }
        return this;
    }

    public virtual PDVisibleSignDesigner SetSignatureImage(string path) {
        using (Stream @in = new BufferedStream(JavaCompat.OpenFileInput(path))) {
            ReadImageStream(@in);
        }
        return this;
    }

    public virtual PDVisibleSignDesigner Zoom(float percent) {
        this.imageHeight += this.imageHeight.Value * percent / 100;
        this.imageWidth += this.imageWidth.Value * percent / 100;
        this.formatterRectangleParameters[2] = JavaCompat.NumberIntValue(this.imageWidth.Value);
        this.formatterRectangleParameters[3] = JavaCompat.NumberIntValue(this.imageHeight.Value);
        return this;
    }

    public virtual PDVisibleSignDesigner SetCoordinates(float x, float y) {
        SetXAxis(x);
        SetYAxis(y);
        return this;
    }

    public virtual float XAxis => this.xAxis;

    public virtual PDVisibleSignDesigner SetXAxis(float xAxis) {
        this.xAxis = xAxis;
        return this;
    }

    public virtual float YAxis => this.yAxis;

    public virtual PDVisibleSignDesigner SetYAxis(float yAxis) {
        this.yAxis = yAxis;
        return this;
    }

    public virtual float Width => JavaCompat.UnboxObject<float>(this.imageWidth);

    public virtual PDVisibleSignDesigner SetWidth(float width) {
        this.imageWidth = width;
        this.formatterRectangleParameters[2] = JavaCompat.NumberIntValue(width);
        return this;
    }

    public virtual float Height => JavaCompat.UnboxObject<float>(this.imageHeight);

    public virtual PDVisibleSignDesigner SetHeight(float height) {
        this.imageHeight = height;
        this.formatterRectangleParameters[3] = JavaCompat.NumberIntValue(height);
        return this;
    }

    protected internal virtual float TemplateHeight => PageHeight;

    PDVisibleSignDesigner SetPageHeight(float templateHeight) {
        this.pageHeight = templateHeight;
        return this;
    }

    public virtual string SignatureFieldName => this.signatureFieldName;

    public virtual PDVisibleSignDesigner SetSignatureFieldName(string signatureFieldName) {
        this.signatureFieldName = signatureFieldName;
        return this;
    }

    public virtual Bitmap Image {
        get => this.image;
        private set {
            this.image = value;
            this.imageHeight = (float)DrawingHelpers.GetImageHeight(value);
            this.imageWidth = (float)DrawingHelpers.GetImageWidth(value);
            this.formatterRectangleParameters[2] = DrawingHelpers.GetImageWidth(value);
            this.formatterRectangleParameters[3] = DrawingHelpers.GetImageHeight(value);
        }
    }

    void ReadImageStream(Stream stream) {
        DrawingHelpers.SetImageIoUseCache(false);
        Image = DrawingHelpers.ReadImage(stream);
    }

    public virtual SKMatrix Transform => this.affineTransform;

    public virtual PDVisibleSignDesigner SetTransform(SKMatrix affineTransform) {
        this.affineTransform = affineTransform;
        return this;
    }

    public virtual int[] FormatterRectangleParameters => this.formatterRectangleParameters;

    public virtual PDVisibleSignDesigner SetFormatterRectangleParameters(
        int[] formatterRectangleParameters
    ) {
        this.formatterRectangleParameters = formatterRectangleParameters;
        return this;
    }

    public virtual float PageWidth => this.pageWidth;

    public virtual PDVisibleSignDesigner SetPageWidth(float pageWidth) {
        this.pageWidth = pageWidth;
        return this;
    }

    public virtual float PageHeight => this.pageHeight;

    public virtual float ImageSizeInPercents {
        get => this.imageSizeInPercents;
        set => this.imageSizeInPercents = value;
    }

    public virtual string SignatureText {
        get { throw new NotSupportedException("That method is not yet implemented"); }
    }

    public virtual PDVisibleSignDesigner SetSignatureText(string signatureText) {
        throw new NotSupportedException("That method is not yet implemented");
    }
}
