// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDChoice.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public abstract class PDChoice : PDVariableText {
    internal const int FLAG_COMBO = 1 << 17;

    const int FLAG_SORT = 1 << 19;

    const int FLAG_MULTI_SELECT = 1 << 21;

    const int FLAG_DO_NOT_SPELL_CHECK = 1 << 22;

    const int FLAG_COMMIT_ON_SEL_CHANGE = 1 << 26;

    public PDChoice(PDAcroForm acroForm) : base(acroForm) {
        COSObject.SetItem(COSName.Ft, COSName.Ch);
    }

    internal PDChoice(PDAcroForm acroForm, COSDictionary field, PDNonTerminalField parent)
        : base(acroForm, field, parent) { }

    public virtual IList<string> Options {
        get {
            var values = COSObject.GetDictionaryObject(COSName.Opt);
            return FieldUtils.GetPairableItems(values, 0);
        }
        set {
            if (value != null && value.Count > 0) {
                if (IsSort) {
                    JavaCompat.SortList(value);
                }
                COSObject.SetItem(COSName.Opt, COSArray.OfCOSStrings(value));
            } else {
                COSObject.RemoveItem(COSName.Opt);
            }
        }
    }

    public virtual void SetOptions(IList<string> exportValues, IList<string> displayValues) {
        if (exportValues != null
            && displayValues != null
            && exportValues.Count > 0
            && displayValues.Count > 0
        ) {
            if (exportValues.Count != displayValues.Count) {
                throw new ArgumentException(
                    "The number of entries for exportValue and displayValue shall be the same."
                );
            } else {
                var keyValuePairs = FieldUtils.ToKeyValueList(exportValues, displayValues);
                if (IsSort) {
                    FieldUtils.SortByValue(keyValuePairs);
                }
                var options = new COSArray();
                for (int i = 0; i < exportValues.Count; i++) {
                    var entry = new COSArray();
                    var pair = keyValuePairs[i];
                    entry.Add(new COSString(pair.Key));
                    entry.Add(new COSString(pair.Value));
                    options.Add(entry);
                }
                COSObject.SetItem(COSName.Opt, options);
            }
        } else {
            COSObject.RemoveItem(COSName.Opt);
        }
    }

    public virtual IList<string> OptionsDisplayValues {
        get {
            var values = COSObject.GetDictionaryObject(COSName.Opt);
            return FieldUtils.GetPairableItems(values, 1);
        }
    }

    public virtual IList<string> OptionsExportValues => Options;

    public virtual bool HasSeparateExportAndDisplayValues {
        get {
            var exportValues = OptionsExportValues;
            var displayValues = OptionsDisplayValues;
            return !JavaCompat.Equals(exportValues, displayValues);
        }
    }

    public virtual IList<int?> SelectedOptionsIndex {
        get {
            var value = COSObject.GetCOSArray(COSName.I);
            return JavaCompat.CastList<int?>(
                value != null ? value.ToCOSNumberIntegerList() : Array.Empty<int>()
            );
        }
    }

    public virtual void SetSelectedOptionsIndex(IList<int> values) {
        if (values != null && values.Count > 0) {
            if (!IsMultiSelect) {
                throw new ArgumentException(
                    "Setting the indices is not allowed for choice fields not allowing multiple selections."
                );
            }
            COSObject.SetItem(COSName.I, COSArray.OfCOSIntegers(values));
        } else {
            COSObject.RemoveItem(COSName.I);
        }
    }

    public virtual bool IsSort {
        get => COSObject.GetFlag(COSName.Ff, FLAG_SORT);
        set => COSObject.SetFlag(COSName.Ff, FLAG_SORT, value);
    }

    public virtual bool IsMultiSelect {
        get => COSObject.GetFlag(COSName.Ff, FLAG_MULTI_SELECT);
        set => COSObject.SetFlag(COSName.Ff, FLAG_MULTI_SELECT, value);
    }

    public virtual bool IsDoNotSpellCheck {
        get => COSObject.GetFlag(COSName.Ff, FLAG_DO_NOT_SPELL_CHECK);
        set => COSObject.SetFlag(COSName.Ff, FLAG_DO_NOT_SPELL_CHECK, value);
    }

    public virtual bool IsCommitOnSelChange {
        get => COSObject.GetFlag(COSName.Ff, FLAG_COMMIT_ON_SEL_CHANGE);
        set => COSObject.SetFlag(COSName.Ff, FLAG_COMMIT_ON_SEL_CHANGE, value);
    }

    public virtual bool IsCombo {
        get => COSObject.GetFlag(COSName.Ff, FLAG_COMBO);
        set => COSObject.SetFlag(COSName.Ff, FLAG_COMBO, value);
    }

    public override void SetValue(string value) {
        COSObject.SetString(COSName.V, value);
        SetSelectedOptionsIndex((IList<int>)null);
        ApplyChange();
    }

    public virtual void SetDefaultValue(string value) {
        COSObject.SetString(COSName.Dv, value);
    }

    public virtual IList<string> Value {
        get => GetValueFor(COSName.V);
        set {
            if (value != null && value.Count > 0) {
                if (!IsMultiSelect) {
                    throw new ArgumentException("The list box does not allow multiple selections.");
                }
                var options = Options;
                if (!JavaCompat.ContainsAll(options, JavaCompat.CastObjects(value))) {
                    throw new ArgumentException("The values are not contained in the selectable options.");
                }
                COSObject.SetItem(COSName.V, COSArray.OfCOSStrings(value));
                UpdateSelectedOptionsIndex(value, options);
            } else {
                COSObject.RemoveItem(COSName.V);
                COSObject.RemoveItem(COSName.I);
            }
            ApplyChange();
        }
    }

    public virtual IList<string> DefaultValue => GetValueFor(COSName.Dv);

    IList<string> GetValueFor(COSName name) {
        var value = COSObject.GetDictionaryObject(name);
        if (value is COSString) {
            return JavaCompat.ListOf(((COSString)value).String);
        } else {
            if (value is COSArray) {
                return ((COSArray)value).ToCOSStringStringList();
            }
        }
        return Array.Empty<string>();
    }

    public override string ValueAsString =>
        JavaCompat.ArrayToString(JavaCompat.ToObjectArray(Value));

    void UpdateSelectedOptionsIndex(IList<string> values, IList<string> options) {
        IList<int> indices = new List<int>(values.Count);
        foreach (var value in values) {
            indices.Add(JavaCompat.ListIndexOf(options, value));
        }
        JavaCompat.SortList(indices);
        SetSelectedOptionsIndex(indices);
    }

    internal abstract override void ConstructAppearances();
}
