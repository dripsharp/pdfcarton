// Mechanically translated from: org/apache/fontbox/ttf/FontHeaders.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Ttf;

public sealed class FontHeaders {
    internal const int BYTES_GCID = 142;

    string error = null;

    string name = null;

    int? headerMacStyle = null;

    OS2WindowsMetricsTable os2Windows = null;

    string fontFamily = null;

    string fontSubFamily = null;

    byte[] nonOtfGcid142 = null;

    bool isOTFAndPostScript = default;

    string otfRegistry = null;

    string otfOrdering = null;

    int otfSupplement = default;

    public string Error {
        get => this.error;
        set => this.error = value;
    }

    public string Name {
        get => this.name;
        internal set => this.name = value;
    }

    public int? HeaderMacStyle {
        get => this.headerMacStyle;
        internal set => this.headerMacStyle = value;
    }

    public OS2WindowsMetricsTable OS2Windows => this.os2Windows;

    public string FontFamily => this.fontFamily;

    public string FontSubFamily => this.fontSubFamily;

    public bool IsOpenTypePostScript => this.isOTFAndPostScript;

    public byte[] NonOtfTableGCID142 => this.nonOtfGcid142;

    public string OtfRegistry => this.otfRegistry;

    public string OtfOrdering => this.otfOrdering;

    public int OtfSupplement => this.otfSupplement;

    internal void SetOs2Windows(OS2WindowsMetricsTable os2Windows) {
        this.os2Windows = os2Windows;
    }

    internal void SetFontFamily(string fontFamily, string fontSubFamily) {
        this.fontFamily = fontFamily;
        this.fontSubFamily = fontSubFamily;
    }

    internal void SetNonOtfGcid142(byte[] nonOtfGcid142) {
        this.nonOtfGcid142 = nonOtfGcid142;
    }

    internal void SetIsOTFAndPostScript(bool isOTFAndPostScript) {
        this.isOTFAndPostScript = isOTFAndPostScript;
    }

    public void SetOtfROS(string otfRegistry, string otfOrdering, int otfSupplement) {
        this.otfRegistry = otfRegistry;
        this.otfOrdering = otfOrdering;
        this.otfSupplement = otfSupplement;
    }
}
