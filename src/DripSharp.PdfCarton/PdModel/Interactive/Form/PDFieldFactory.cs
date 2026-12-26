// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDFieldFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public sealed class PDFieldFactory {
    const string FIELD_TYPE_TEXT = "Tx";

    const string FIELD_TYPE_BUTTON = "Btn";

    const string FIELD_TYPE_CHOICE = "Ch";

    const string FIELD_TYPE_SIGNATURE = "Sig";

    PDFieldFactory() { }

    public static PDField CreateField(
        PDAcroForm form,
        COSDictionary field,
        PDNonTerminalField parent
    ) {
        if (field.ContainsKey(COSName.Kids)) {
            var kids = field.GetCOSArray(COSName.Kids);
            if (kids != null && kids.Count > 0) {
                for (int i = 0; i < kids.Count; i++) {
                    var kid = kids.GetObject(i);
                    if (kid is COSDictionary && ((COSDictionary)kid).GetString(COSName.T) != null) {
                        return new PDNonTerminalField(form, field, parent);
                    }
                }
            }
        }
        var fieldType = FindFieldType(field, new HashSet<COSDictionary>());
        if (FIELD_TYPE_CHOICE == fieldType) {
            return CreateChoiceSubType(form, field, parent);
        } else {
            if (FIELD_TYPE_TEXT == fieldType) {
                return new PDTextField(form, field, parent);
            } else {
                if (FIELD_TYPE_SIGNATURE == fieldType) {
                    return new PDSignatureField(form, field, parent);
                } else {
                    if (FIELD_TYPE_BUTTON == fieldType) {
                        return CreateButtonSubType(form, field, parent);
                    } else {
                        return null;
                    }
                }
            }
        }
    }

    static PDField CreateChoiceSubType(
        PDAcroForm form,
        COSDictionary field,
        PDNonTerminalField parent
    ) {
        var flags = field.GetInt(COSName.Ff, 0);
        if ((flags & PDChoice.FLAG_COMBO) != 0) {
            return new PDComboBox(form, field, parent);
        } else {
            return new PDListBox(form, field, parent);
        }
    }

    static PDField CreateButtonSubType(
        PDAcroForm form,
        COSDictionary field,
        PDNonTerminalField parent
    ) {
        var flags = field.GetInt(COSName.Ff, 0);
        if ((flags & PDButton.FLAG_RADIO) != 0) {
            return new PDRadioButton(form, field, parent);
        } else {
            if ((flags & PDButton.FLAG_PUSHBUTTON) != 0) {
                return new PDPushButton(form, field, parent);
            } else {
                return new PDCheckBox(form, field, parent);
            }
        }
    }

    static string FindFieldType(COSDictionary dic, ISet<COSDictionary> seen) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (!seen.Add(dic)) {
            return null;
        }
        var retval = dic.GetNameAsString(COSName.Ft);
        if (retval == null) {
            var @base = dic.GetCOSDictionary(COSName.Parent, COSName.P);
            return @base != null ? FindFieldType(@base, seen) : (string)null;
        }
        seen.Remove(dic);
        return retval;
    }
}
