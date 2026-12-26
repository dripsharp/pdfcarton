// Mechanically translated from: org/apache/pdfbox/preflight/font/FontValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Preflight.Font.Container;
using DripSharp.PdfCarton.Preflight.Font.Descriptor;

namespace DripSharp.PdfCarton.Preflight.Font;

public abstract class FontValidator<T> : IFontValidator
    where T : IFontContainer {
    protected internal readonly T fontContainer = default;

    protected internal readonly PreflightContext Context = null;

    protected internal FontDescriptorHelper<T> DescriptorHelper = null;

    public FontValidator(PreflightContext context, COSDictionary dict, T fContainer) : base() {
        this.Context = context;
        this.fontContainer = fContainer;
        this.Context.AddFontContainer(dict, fContainer);
    }

    public abstract void Validate();

    protected internal virtual void CheckEncoding() { }

    protected internal virtual void CheckToUnicode() { }

    public virtual T FontContainer => this.fontContainer;

    void IFontValidator.CheckEncoding() => CheckEncoding();

    void IFontValidator.CheckToUnicode() => CheckToUnicode();

    IFontContainer IFontValidator.FontContainer => FontContainer;
}

public interface IFontValidator {
    void Validate();
    void CheckEncoding();
    void CheckToUnicode();
    IFontContainer FontContainer { get; }
}
