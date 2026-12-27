// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDTextField.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public sealed class PDTextField : PDVariableText {
    const int FLAG_MULTILINE = 1 << 12;

    const int FLAG_PASSWORD = 1 << 13;

    const int FLAG_FILE_SELECT = 1 << 20;

    const int FLAG_DO_NOT_SPELL_CHECK = 1 << 22;

    const int FLAG_DO_NOT_SCROLL = 1 << 23;

    const int FLAG_COMB = 1 << 24;

    const int FLAG_RICH_TEXT = 1 << 25;

    public PDTextField(PDAcroForm acroForm) : base(acroForm) {
        COSObject.SetItem(COSName.Ft, COSName.Tx);
    }

    internal PDTextField(PDAcroForm acroForm, COSDictionary field, PDNonTerminalField parent)
        : base(acroForm, field, parent) { }

    public bool IsMultiline {
        get => COSObject.GetFlag(COSName.Ff, FLAG_MULTILINE);
        set => COSObject.SetFlag(COSName.Ff, FLAG_MULTILINE, value);
    }

    public bool IsPassword {
        get => COSObject.GetFlag(COSName.Ff, FLAG_PASSWORD);
        set => COSObject.SetFlag(COSName.Ff, FLAG_PASSWORD, value);
    }

    public bool IsFileSelect {
        get => COSObject.GetFlag(COSName.Ff, FLAG_FILE_SELECT);
        set => COSObject.SetFlag(COSName.Ff, FLAG_FILE_SELECT, value);
    }

    public bool DoNotSpellCheck {
        get => COSObject.GetFlag(COSName.Ff, FLAG_DO_NOT_SPELL_CHECK);
        set => COSObject.SetFlag(COSName.Ff, FLAG_DO_NOT_SPELL_CHECK, value);
    }

    public bool DoNotScroll {
        get => COSObject.GetFlag(COSName.Ff, FLAG_DO_NOT_SCROLL);
        set => COSObject.SetFlag(COSName.Ff, FLAG_DO_NOT_SCROLL, value);
    }

    public bool IsComb {
        get => COSObject.GetFlag(COSName.Ff, FLAG_COMB);
        set => COSObject.SetFlag(COSName.Ff, FLAG_COMB, value);
    }

    public bool IsRichText {
        get => COSObject.GetFlag(COSName.Ff, FLAG_RICH_TEXT);
        set => COSObject.SetFlag(COSName.Ff, FLAG_RICH_TEXT, value);
    }

    public int MaxLen {
        get => COSObject.GetInt(COSName.MaxLen);
        set => COSObject.SetInt(COSName.MaxLen, value);
    }

    public override void SetValue(string value) {
        COSObject.SetString(COSName.V, value);
        ApplyChange();
    }

    public string Value => GetStringOrStream(GetInheritableAttribute(COSName.V));

    public string DefaultValue {
        get => GetStringOrStream(GetInheritableAttribute(COSName.Dv));
        set => COSObject.SetString(COSName.Dv, value);
    }

    public override string ValueAsString => Value;

    internal override void ConstructAppearances() {
        AppearanceGeneratorHelper apHelper;
        apHelper = new AppearanceGeneratorHelper(this);
        apHelper.SetAppearanceValue(Value);
    }
}
