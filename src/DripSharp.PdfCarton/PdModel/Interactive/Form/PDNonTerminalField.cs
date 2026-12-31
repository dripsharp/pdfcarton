// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDNonTerminalField.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Fdf;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDNonTerminalField : PDField {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDNonTerminalField));

    public PDNonTerminalField(PDAcroForm acroForm) : base(acroForm) { }

    internal PDNonTerminalField(PDAcroForm acroForm, COSDictionary field, PDNonTerminalField parent)
        : base(acroForm, field, parent) { }

    public override void ImportFDF(FDFField fdfField) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        base.ImportFDF(fdfField);
        var fdfKids = fdfField.Kids;
        if (fdfKids == null) {
            return;
        }
        var children = Children;
        using var budget = FormAppearanceBudget.Begin();
        for (int i = 0; i < fdfKids.Count; i++) {
            foreach (var pdChild in children) {
                var fdfChild = fdfKids[i];
                var fdfName = fdfChild.PartialFieldName;
                if (fdfName != null && fdfName == pdChild.PartialName) {
                    pdChild.ImportFDF(fdfChild);
                }
            }
        }
    }

    internal override FDFField ExportFDF(NamedKids namedKids) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var fdfField = new FDFField();
        fdfField.PartialFieldName = PartialName;
        fdfField.SetValue(Value);
        var children = ReadChildren(namedKids);
        IList<FDFField> fdfChildren = new List<FDFField>(children.Count);
        foreach (var child in children) {
            fdfChildren.Add(child.ExportFDF(namedKids));
        }
        fdfField.Kids = fdfChildren;
        return fdfField;
    }

    public virtual IList<PDField> Children {
        get => ReadChildren(new NamedKids());
        set {
            var kidsArray = new COSArray(value);
            COSObject.SetItem(COSName.Kids, kidsArray);
        }
    }

    internal IList<PDField> ReadChildren(NamedKids namedKids) {
        IList<PDField> children = new List<PDField>();
        var kids = COSObject.GetCOSArray(COSName.Kids);
        if (kids == null) {
            return children;
        }
        for (int i = 0; i < kids.Count; i++) {
            var kid = kids.GetObject(i);
            if (kid is COSDictionary) {
                if (kid.COSObject == COSObject) {
                    LOG.LogWarning("Child field is same object as parent");
                    continue;
                }
                var formField =
                    PDField.FromDictionary(AcroForm, (COSDictionary)kid, this, namedKids);
                if (formField != null) {
                    children.Add(formField);
                }
            }
        }
        return children;
    }

    public override string FieldType => COSObject.GetNameAsString(COSName.Ft);

    public virtual COSBase Value {
        get => COSObject.GetDictionaryObject(COSName.V);
        set => COSObject.SetItem(COSName.V, value);
    }

    public override string ValueAsString {
        get {
            var fieldValue = COSObject.GetDictionaryObject(COSName.V);
            return fieldValue != null ? JavaCompat.StringValueOf(fieldValue) : "";
        }
    }

    public override void SetValue(string value) {
        COSObject.SetString(COSName.V, value);
    }

    public virtual COSBase DefaultValue {
        get => COSObject.GetDictionaryObject(COSName.Dv);
        set => COSObject.SetItem(COSName.Dv, value);
    }

    public override IList<PDAnnotationWidget> Widgets => Array.Empty<PDAnnotationWidget>();
}
