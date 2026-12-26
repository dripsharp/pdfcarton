// Mechanically translated from: org/apache/pdfbox/printing/PDFPageable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel;

namespace DripSharp.PdfCarton.Printing;

public sealed class PDFPageable : Book {
    readonly PDDocument document = null;

    readonly int numberOfPages = default;

    readonly bool showPageBorder = default;

    readonly float dpi = default;

    readonly bool center = default;

    readonly Orientation orientation;

    bool subsamplingAllowed;

    RenderingHints renderingHints;

    public PDFPageable(PDDocument document)
        : this(document, Orientation.Auto, false, (float)0, true) { }

    public PDFPageable(PDDocument document, Orientation orientation)
        : this(document, orientation, false, (float)0, true) { }

    public PDFPageable(PDDocument document, Orientation orientation, bool showPageBorder)
        : this(document, orientation, showPageBorder, (float)0, true) { }

    public PDFPageable(PDDocument document, Orientation orientation, bool showPageBorder, float dpi)
        : this(document, orientation, showPageBorder, dpi, true) { }

    public PDFPageable(
        PDDocument document,
        Orientation orientation,
        bool showPageBorder,
        float dpi,
        bool center
    ) {
        this.subsamplingAllowed = false;
        this.renderingHints = null;

        this.document = document;
        this.orientation = orientation;
        this.showPageBorder = showPageBorder;
        this.dpi = dpi;
        this.center = center;
        this.numberOfPages = document.NumberOfPages;
    }

    public RenderingHints RenderingHints {
        get => this.renderingHints;
        set => this.renderingHints = value;
    }

    public bool IsSubsamplingAllowed {
        get => this.subsamplingAllowed;
        set => this.subsamplingAllowed = value;
    }

    public override int NumberOfPages => this.numberOfPages;

    public override PageFormat GetPageFormat(int pageIndex) {
        var page = this.document.GetPage(pageIndex);
        var mediaBox = PDFPrintable.GetRotatedMediaBox(page);
        var cropBox = PDFPrintable.GetRotatedCropBox(page);
        var paper = new Paper();
        bool isLandscape;
        if (mediaBox.Width > mediaBox.Height) {
            paper.SetSize(mediaBox.Height, mediaBox.Width);
            paper.SetImageableArea(
                cropBox.LowerLeftY,
                cropBox.LowerLeftX,
                cropBox.Height,
                cropBox.Width
            );
            isLandscape = true;
        } else {
            paper.SetSize(mediaBox.Width, mediaBox.Height);
            paper.SetImageableArea(
                cropBox.LowerLeftX,
                cropBox.LowerLeftY,
                cropBox.Width,
                cropBox.Height
            );
            isLandscape = false;
        }
        var format = new PageFormat();
        format.Paper = paper;
        switch (this.orientation) {
            case Orientation.Auto:
                format.Orientation = isLandscape ? PageFormat.LANDSCAPE : PageFormat.PORTRAIT;
                break;
            case Orientation.Landscape:
                format.Orientation = PageFormat.LANDSCAPE;
                break;
            case Orientation.ReverseLandscape:
                format.Orientation = PageFormat.REVERSE_LANDSCAPE;
                break;
            case Orientation.Portrait:
                format.Orientation = PageFormat.PORTRAIT;
                break;
            default:
                break;
        }
        return format;
    }

    public override IPrintable GetPrintable(int i) {
        if (i >= this.numberOfPages) {
            throw new ArgumentOutOfRangeException($"{i} >= {this.numberOfPages}");
        }
        var printable = new PDFPrintable(
            this.document,
            Scaling.ActualSize,
            this.showPageBorder,
            this.dpi,
            this.center
        );
        printable.IsSubsamplingAllowed = this.subsamplingAllowed;
        printable.RenderingHints = this.renderingHints;
        return printable;
    }
}
