// Mechanically translated from: org/apache/pdfbox/multipdf/PageExtractor.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.PdModel;

namespace DripSharp.PdfCarton.MultiPdf;

public class PageExtractor {
    readonly PDDocument sourceDocument = null;

    int startPage = 1;

    int endPage = default;

    public PageExtractor(PDDocument sourceDocument) {
        this.sourceDocument = sourceDocument;
        this.endPage = sourceDocument.NumberOfPages;
    }

    public PageExtractor(PDDocument sourceDocument, int startPage, int endPage) {
        this.sourceDocument = sourceDocument;
        this.startPage = startPage;
        this.endPage = endPage;
    }

    public virtual PDDocument Extract() {
        if (this.endPage - this.startPage + 1 <= 0) {
            return new PDDocument();
        }
        var splitter = new Splitter();
        splitter.SetStartPage(Math.Max(this.startPage, 1));
        splitter.SetEndPage(Math.Min(this.endPage, this.sourceDocument.NumberOfPages));
        splitter.SetSplitAtPage(EndPage - StartPage + 1);
        var splitted = splitter.Split(this.sourceDocument);
        return splitted[0];
    }

    public virtual int StartPage {
        get => this.startPage;
        set => this.startPage = value;
    }

    public virtual int EndPage {
        get => this.endPage;
        set => this.endPage = value;
    }
}
