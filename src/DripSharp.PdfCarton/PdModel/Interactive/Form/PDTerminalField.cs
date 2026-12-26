// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDTerminalField.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Fdf;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public abstract class PDTerminalField : PDField {
    protected internal PDTerminalField(PDAcroForm acroForm) : base(acroForm) { }

    internal PDTerminalField(PDAcroForm acroForm, COSDictionary field, PDNonTerminalField parent)
        : base(acroForm, field, parent) { }

    public virtual void SetActions(PDFormFieldAdditionalActions actions) {
        COSObject.SetItem(COSName.Aa, actions);
    }

    public override int FieldFlags {
        get {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            int retval = 0;
            var ff = (COSInteger)COSObject.GetDictionaryObject(COSName.Ff);
            if (ff != null) {
                retval = ff.IntValue;
            } else {
                if (Parent != null) {
                    retval = Parent.FieldFlags;
                }
            }
            return retval;
        }
    }

    public override string FieldType {
        get {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            var fieldType = COSObject.GetNameAsString(COSName.Ft);
            if (fieldType == null && Parent != null) {
                fieldType = Parent.FieldType;
            }
            return fieldType;
        }
    }

    public override void ImportFDF(FDFField fdfField) {
        base.ImportFDF(fdfField);
        var f = fdfField.WidgetFieldFlags;
        foreach (var widget in Widgets) {
            if (f != null) {
                widget.AnnotationFlags = f.Value;
            } else {
                var setF = fdfField.GetSetWidgetFieldFlags();
                var annotFlags = widget.AnnotationFlags;
                if (setF != null) {
                    annotFlags = annotFlags | setF.Value;
                    widget.AnnotationFlags = annotFlags;
                }
                var clrF = fdfField.ClearWidgetFieldFlags;
                if (clrF != null) {
                    var clrFValue = JavaCompat.UnboxObject<int>(clrF);
                    JavaCompat.CompoundAssign(
                        ref clrFValue,
                        __dripsharpValue_133_21_0 => (int)(__dripsharpValue_133_21_0 ^ 4294967295L)
                    );
                    annotFlags = annotFlags & clrFValue;
                    widget.AnnotationFlags = annotFlags;
                }
            }
        }
    }

    internal override FDFField ExportFDF() {
        var fdfField = new FDFField();
        fdfField.PartialFieldName = PartialName;
        fdfField.SetValue(COSObject.GetDictionaryObject(COSName.V));
        return fdfField;
    }

    public override IList<PDAnnotationWidget> Widgets {
        get {
            IList<PDAnnotationWidget> widgets = new List<PDAnnotationWidget>();
            var kids = COSObject.GetCOSArray(COSName.Kids);
            if (kids == null) {
                widgets.Add(new PDAnnotationWidget(COSObject));
            } else {
                if (kids.Count > 0) {
                    for (int i = 0; i < kids.Count; i++) {
                        var kid = kids.GetObject(i);
                        if (kid is COSDictionary) {
                            widgets.Add(new PDAnnotationWidget((COSDictionary)kid));
                        }
                    }
                }
            }
            return widgets;
        }
    }

    public virtual void SetWidgets(IList<PDAnnotationWidget> children) {
        var kidsArray = new COSArray(children);
        COSObject.SetItem(COSName.Kids, kidsArray);
        foreach (var widget in children) {
            widget.COSObject.SetItem(COSName.Parent, this);
        }
    }

    protected internal void ApplyChange() {
        ConstructAppearances();
    }

    internal abstract void ConstructAppearances();
}
