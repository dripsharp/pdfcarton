// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/PDFontSetting.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;

namespace DripSharp.PdfCarton.PdModel.Graphics;

public class PDFontSetting : ICOSObjectable {
    COSArray fontSetting = null;

    public PDFontSetting() {
        this.fontSetting = new COSArray();
        this.fontSetting.Add((COSBase)null);
        this.fontSetting.Add(new COSFloat(1));
    }

    public PDFontSetting(COSArray fs) {
        this.fontSetting = fs;
    }

    public virtual COSBase COSObject => this.fontSetting;

    public virtual PDFont Font {
        get {
            PDFont retval = null;
            var font = this.fontSetting.GetObject(0);
            if (font is COSDictionary) {
                retval = PDFontFactory.CreateFont((COSDictionary)font);
            }
            return retval;
        }
        set => this.fontSetting.Set(0, value);
    }

    public virtual float FontSize {
        get {
            var size = (COSNumber)this.fontSetting.Get(1);
            return size.FloatValue;
        }
        set => this.fontSetting.Set(1, new COSFloat(value));
    }
}
