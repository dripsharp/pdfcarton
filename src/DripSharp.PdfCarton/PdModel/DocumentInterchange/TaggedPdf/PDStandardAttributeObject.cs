// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/taggedpdf/PDStandardAttributeObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.TaggedPdf;

public abstract class PDStandardAttributeObject : PDAttributeObject {
    protected internal const float Unspecified = -1.0F;

    public PDStandardAttributeObject() { }

    public PDStandardAttributeObject(COSDictionary dictionary) : base(dictionary) { }

    public virtual bool IsSpecified(string name) {
        return COSObject.GetDictionaryObject(name) != null;
    }

    protected internal virtual string GetString(string name) {
        return COSObject.GetString(name);
    }

    protected internal virtual void SetString(string name, string value) {
        var oldBase = COSObject.GetDictionaryObject(name);
        COSObject.SetString(name, value);
        var newBase = COSObject.GetDictionaryObject(name);
        PotentiallyNotifyChanged(oldBase, newBase);
    }

    protected internal virtual string[] GetArrayOfString(string name) {
        var v = COSObject.GetDictionaryObject(name);
        if (v is COSArray) {
            var array = (COSArray)v;
            var strings = new string[array.Count];
            for (int i = 0; i < array.Count; i++) {
                strings[i] = ((COSName)array.GetObject(i)).Value;
            }
            return strings;
        }
        return null;
    }

    protected internal virtual void SetArrayOfString(string name, string[] values) {
        var oldBase = COSObject.GetDictionaryObject(name);
        var array = new COSArray();
        foreach (var value in values) {
            array.Add(new COSString(value));
        }
        COSObject.SetItem(name, array);
        var newBase = COSObject.GetDictionaryObject(name);
        PotentiallyNotifyChanged(oldBase, newBase);
    }

    protected internal virtual string GetName(string name) {
        return COSObject.GetNameAsString(name);
    }

    protected internal virtual string GetName(string name, string defaultValue) {
        return COSObject.GetNameAsString(name, defaultValue);
    }

    protected internal virtual object GetNameOrArrayOfName(string name, string defaultValue) {
        var v = COSObject.GetDictionaryObject(name);
        if (v is COSArray) {
            var array = (COSArray)v;
            var names = new string[array.Count];
            for (int i = 0; i < array.Count; i++) {
                var item = array.GetObject(i);
                if (item is COSName) {
                    names[i] = ((COSName)item).Value;
                }
            }
            return names;
        }
        if (v is COSName) {
            return ((COSName)v).Value;
        }
        return defaultValue;
    }

    protected internal virtual void SetName(string name, string value) {
        var oldBase = COSObject.GetDictionaryObject(name);
        COSObject.SetName(name, value);
        var newBase = COSObject.GetDictionaryObject(name);
        PotentiallyNotifyChanged(oldBase, newBase);
    }

    protected internal virtual void SetArrayOfName(string name, string[] values) {
        var oldBase = COSObject.GetDictionaryObject(name);
        var array = new COSArray();
        foreach (var value in values) {
            array.Add(COSName.GetPDFName(value));
        }
        COSObject.SetItem(name, array);
        var newBase = COSObject.GetDictionaryObject(name);
        PotentiallyNotifyChanged(oldBase, newBase);
    }

    protected internal virtual object GetNumberOrName(string name, string defaultValue) {
        var value = COSObject.GetDictionaryObject(name);
        if (value is COSNumber) {
            return ((COSNumber)value).FloatValue;
        }
        if (value is COSName) {
            return ((COSName)value).Value;
        }
        return defaultValue;
    }

    protected internal virtual int GetInteger(string name, int defaultValue) {
        return COSObject.GetInt(name, defaultValue);
    }

    protected internal virtual void SetInteger(string name, int value) {
        var oldBase = COSObject.GetDictionaryObject(name);
        COSObject.SetInt(name, value);
        var newBase = COSObject.GetDictionaryObject(name);
        PotentiallyNotifyChanged(oldBase, newBase);
    }

    protected internal virtual float GetNumber(string name, float defaultValue) {
        return COSObject.GetFloat(name, defaultValue);
    }

    protected internal virtual float GetNumber(string name) {
        return COSObject.GetFloat(name);
    }

    protected internal virtual object GetNumberOrArrayOfNumber(string name, float defaultValue) {
        var v = COSObject.GetDictionaryObject(name);
        if (v is COSArray) {
            var array = (COSArray)v;
            var values = new float[array.Count];
            for (int i = 0; i < array.Count; i++) {
                var item = array.GetObject(i);
                if (item is COSNumber) {
                    values[i] = ((COSNumber)item).FloatValue;
                }
            }
            return values;
        }
        if (v is COSNumber) {
            return ((COSNumber)v).FloatValue;
        }
        if (JavaCompat.CompareFloat(defaultValue, Unspecified) == 0) {
            return null;
        }
        return defaultValue;
    }

    protected internal virtual void SetNumber(string name, float value) {
        var oldBase = COSObject.GetDictionaryObject(name);
        COSObject.SetFloat(name, value);
        var newBase = COSObject.GetDictionaryObject(name);
        PotentiallyNotifyChanged(oldBase, newBase);
    }

    protected internal virtual void SetNumber(string name, int value) {
        var oldBase = COSObject.GetDictionaryObject(name);
        COSObject.SetInt(name, value);
        var newBase = COSObject.GetDictionaryObject(name);
        PotentiallyNotifyChanged(oldBase, newBase);
    }

    protected internal virtual void SetArrayOfNumber(string name, float[] values) {
        var array = new COSArray();
        foreach (var value in values) {
            array.Add(new COSFloat(value));
        }
        var oldBase = COSObject.GetDictionaryObject(name);
        COSObject.SetItem(name, array);
        var newBase = COSObject.GetDictionaryObject(name);
        PotentiallyNotifyChanged(oldBase, newBase);
    }

    protected internal virtual PDGamma GetColor(string name) {
        var c = (COSArray)COSObject.GetDictionaryObject(name);
        if (c != null) {
            return new PDGamma(c);
        }
        return null;
    }

    protected internal virtual object GetColorOrFourColors(string name) {
        var array = (COSArray)COSObject.GetDictionaryObject(name);
        if (array == null) {
            return null;
        }
        if (array.Count == 3) {
            return new PDGamma(array);
        } else {
            if (array.Count == 4) {
                return new PDFourColours(array);
            }
        }
        return null;
    }

    protected internal virtual void SetColor(string name, PDGamma value) {
        var oldValue = COSObject.GetDictionaryObject(name);
        COSObject.SetItem(name, value);
        COSBase newValue = value == null ? (COSBase)null : value.COSObject;
        PotentiallyNotifyChanged(oldValue, newValue);
    }

    protected internal virtual void SetFourColors(string name, PDFourColours value) {
        var oldValue = COSObject.GetDictionaryObject(name);
        COSObject.SetItem(name, value);
        COSBase newValue = value == null ? (COSBase)null : value.COSObject;
        PotentiallyNotifyChanged(oldValue, newValue);
    }
}
