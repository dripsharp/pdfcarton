// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/taggedpdf/PDFourColours.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Color;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.TaggedPdf;

public class PDFourColours : ICOSObjectable {
    readonly COSArray array = null;

    public PDFourColours() {
        this.array = new COSArray();
        this.array.Add(COSNull.Null);
        this.array.Add(COSNull.Null);
        this.array.Add(COSNull.Null);
        this.array.Add(COSNull.Null);
    }

    public PDFourColours(COSArray array) {
        this.array = array;
        if (this.array.Count < 4) {
            for (int i = this.array.Count - 1; i < 4; i++) {
                this.array.Add(COSNull.Null);
            }
        }
    }

    public virtual PDGamma BeforeColour {
        get => GetColourByIndex(0);
        set => SetColourByIndex(0, value);
    }

    public virtual PDGamma AfterColour {
        get => GetColourByIndex(1);
        set => SetColourByIndex(1, value);
    }

    public virtual PDGamma StartColour {
        get => GetColourByIndex(2);
        set => SetColourByIndex(2, value);
    }

    public virtual PDGamma EndColour {
        get => GetColourByIndex(3);
        set => SetColourByIndex(3, value);
    }

    public virtual COSBase COSObject => this.array;

    PDGamma GetColourByIndex(int index) {
        PDGamma retval = null;
        var item = this.array.GetObject(index);
        if (item is COSArray) {
            retval = new PDGamma((COSArray)item);
        }
        return retval;
    }

    void SetColourByIndex(int index, PDGamma colour) {
        COSBase @base;
        if (colour == null) {
            @base = COSNull.Null;
        } else {
            @base = colour.COSArray;
        }
        this.array.Set(index, @base);
    }
}
