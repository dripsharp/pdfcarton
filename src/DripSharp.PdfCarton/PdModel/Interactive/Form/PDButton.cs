// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDButton.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public abstract class PDButton : PDTerminalField {
    internal const int FLAG_RADIO = 1 << 15;

    internal const int FLAG_PUSHBUTTON = 1 << 16;

    internal const int FLAG_RADIOS_IN_UNISON = 1 << 25;

    internal PDButton(PDAcroForm acroForm) : base(acroForm) {
        COSObject.SetItem(COSName.Ft, COSName.Btn);
    }

    internal PDButton(PDAcroForm acroForm, COSDictionary field, PDNonTerminalField parent)
        : base(acroForm, field, parent) { }

    public virtual bool IsPushButton => COSObject.GetFlag(COSName.Ff, FLAG_PUSHBUTTON);

    public virtual bool IsRadioButton => COSObject.GetFlag(COSName.Ff, FLAG_RADIO);

    public virtual string Value {
        get {
            var value = GetInheritableAttribute(COSName.V);
            if (value is COSName) {
                var stringValue = ((COSName)value).Value;
                var exportValues = ExportValues;
                if (exportValues.Count > 0) {
                    try {
                        var idx = JavaCompat.ParseInt(stringValue, 10);
                        if (idx >= 0 && idx < exportValues.Count) {
                            return exportValues[idx];
                        }
                    } catch (JavaNumberFormatException) {
                        return stringValue;
                    }
                }
                return stringValue;
            } else {
                return "Off";
            }
        }
    }

    public override void SetValue(string value) {
        CheckValue(value);
        if (ExportValues.Count > 0) {
            UpdateByOption(value);
        } else {
            UpdateByValue(value);
        }
        ApplyChange();
    }

    public virtual void SetValue(int index) {
        var exportValues = ExportValues;
        if (exportValues.Count == 0 || index < 0 || index >= exportValues.Count) {
            throw new ArgumentException(
                $"index '{index}' is not a valid index for the field {FullyQualifiedName}, valid indices are from 0 to {exportValues.Count - 1}"
            );
        }
        UpdateByValue(JavaCompat.StringValueOf(index));
        ApplyChange();
    }

    public virtual string DefaultValue {
        get {
            var value = GetInheritableAttribute(COSName.Dv);
            if (value is COSName) {
                return ((COSName)value).Value;
            } else {
                return "";
            }
        }
        set {
            CheckValue(value);
            COSObject.SetName(COSName.Dv, value);
        }
    }

    public override string ValueAsString => Value;

    public virtual IList<string> ExportValues {
        get {
            var value = GetInheritableAttribute(COSName.Opt);
            if (value is COSString) {
                var stringValue = ((COSString)value).String;
                if (stringValue.Length == 0) {
                    return Array.Empty<string>();
                }
                return JavaCompat.ListOf(stringValue);
            } else {
                if (value is COSArray) {
                    return ((COSArray)value).ToCOSStringStringList();
                }
            }
            return Array.Empty<string>();
        }
        set {
            COSArray cosValues;
            if (value != null && value.Count > 0) {
                cosValues = COSArray.OfCOSStrings(value);
                COSObject.SetItem(COSName.Opt, cosValues);
            } else {
                COSObject.RemoveItem(COSName.Opt);
            }
        }
    }

    internal override void ConstructAppearances() {
        foreach (var widget in Widgets) {
            var appearance = widget.Appearance;
            if (appearance == null) {
                continue;
            }
            var appearanceEntry = appearance.NormalAppearance;
            var value = COSObject.GetCOSName(COSName.V);
            if (appearanceEntry.COSObject.ContainsKey(value)) {
                widget.AppearanceState = value;
            } else {
                widget.AppearanceState = COSName.Off;
            }
        }
    }

    public virtual ISet<string> GetOnValues() {
        ISet<string> onValues = new HashSet<string>();
        var exportValues = ExportValues;
        if (exportValues.Count > 0) {
            JavaCompat.AddAll(onValues, exportValues);
            return onValues;
        }
        var widgets = Widgets;
        foreach (var widget in widgets) {
            onValues.Add(GetOnValueForWidget(widget));
        }
        return onValues;
    }

    string GetOnValue(int index) {
        var widgets = Widgets;
        if (index < widgets.Count) {
            return GetOnValueForWidget(widgets[index]);
        }
        return "";
    }

    string GetOnValueForWidget(PDAnnotationWidget widget) {
        var apDictionary = widget.Appearance;
        if (apDictionary != null) {
            var normalAppearance = apDictionary.NormalAppearance;
            if (normalAppearance != null) {
                var entries = JavaCompat.MapKeySet(normalAppearance.GetSubDictionary());
                foreach (var entry in entries) {
                    if (COSName.Off.CompareTo(entry) != 0) {
                        return entry.Value;
                    }
                }
            }
        }
        return "";
    }

    internal virtual void CheckValue(string value) {
        var onValues = GetOnValues();
        if (JavaCompat.StringCompareTo(COSName.Off.Value, value) != 0 && !onValues.Contains(value)) {
            throw new ArgumentException(
                $"value '{value}' is not a valid option for the field {FullyQualifiedName}, valid values are: {JavaCompat.StringValueOf(onValues)} and {COSName.Off.Value}"
            );
        }
    }

    void UpdateByValue(string value) {
        COSName matchingKey = null;
        foreach (var widget in Widgets) {
            var appearance = widget.Appearance;
            if (appearance == null) {
                continue;
            }
            var appearanceEntry = appearance.NormalAppearance;
            var appearanceDict = appearanceEntry.COSObject;
            var widgetMatchingKey = FindMatchingAppearanceKey(appearanceDict, value);
            if (widgetMatchingKey != null && matchingKey == null) {
                matchingKey = widgetMatchingKey;
            }
            if (widgetMatchingKey != null) {
                widget.AppearanceState = widgetMatchingKey;
            } else {
                widget.AppearanceState = COSName.Off;
            }
        }
        if (matchingKey != null) {
            COSObject.SetItem(COSName.V, matchingKey);
        } else {
            COSObject.SetName(COSName.V, value);
        }
    }

    COSName FindMatchingAppearanceKey(COSDictionary appearanceDict, string value) {
        foreach (var key in appearanceDict.KeySet()) {
            if (value == key.Value) {
                return key;
            }
        }
        return null;
    }

    void UpdateByOption(string value) {
        var widgets = Widgets;
        var options = ExportValues;
        if (widgets.Count != options.Count) {
            throw new ArgumentException("The number of options doesn't match the number of widgets");
        }
        if (value == COSName.Off.Value) {
            UpdateByValue(value);
        } else {
            var optionsIndex = JavaCompat.ListIndexOf(options, value);
            if (optionsIndex != -1) {
                UpdateByValue(GetOnValue(optionsIndex));
            }
        }
    }
}
