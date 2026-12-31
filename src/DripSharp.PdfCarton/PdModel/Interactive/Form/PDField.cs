// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDField.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Fdf;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public abstract class PDField : ICOSObjectable {
    const int FLAG_READ_ONLY = 1;

    const int FLAG_REQUIRED = 1 << 1;

    const int FLAG_NO_EXPORT = 1 << 2;

    readonly PDAcroForm acroForm = null;

    readonly PDNonTerminalField parent = null;

    readonly COSDictionary dictionary = null;

    internal PDField(PDAcroForm acroForm)
        : this(acroForm, new COSDictionary(), (PDNonTerminalField)null) { }

    internal PDField(PDAcroForm acroForm, COSDictionary field, PDNonTerminalField parent) {
        this.acroForm = acroForm;
        this.dictionary = field;
        this.parent = parent;
    }

    internal static PDField FromDictionary(
        PDAcroForm form,
        COSDictionary field,
        PDNonTerminalField parent
    ) {
        return PDFieldFactory.CreateField(form, field, parent);
    }

    internal static PDField FromDictionary(
        PDAcroForm form,
        COSDictionary field,
        PDNonTerminalField parent,
        NamedKids namedKids
    ) {
        return PDFieldFactory.CreateField(form, field, parent, namedKids);
    }

    protected internal virtual COSBase GetInheritableAttribute(COSName key) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (this.dictionary.ContainsKey(key)) {
            return this.dictionary.GetDictionaryObject(key);
        } else {
            if (this.parent != null) {
                return this.parent.GetInheritableAttribute(key);
            } else {
                return this.acroForm.COSObject.GetDictionaryObject(key);
            }
        }
    }

    public abstract string FieldType { get; }

    public abstract string ValueAsString { get; }

    public abstract void SetValue(string value);

    public abstract IList<PDAnnotationWidget> Widgets { get; }

    public virtual bool IsReadOnly {
        get => this.dictionary.GetFlag(COSName.Ff, FLAG_READ_ONLY);
        set => this.dictionary.SetFlag(COSName.Ff, FLAG_READ_ONLY, value);
    }

    public virtual bool IsRequired {
        get => this.dictionary.GetFlag(COSName.Ff, FLAG_REQUIRED);
        set => this.dictionary.SetFlag(COSName.Ff, FLAG_REQUIRED, value);
    }

    public virtual bool IsNoExport {
        get => this.dictionary.GetFlag(COSName.Ff, FLAG_NO_EXPORT);
        set => this.dictionary.SetFlag(COSName.Ff, FLAG_NO_EXPORT, value);
    }

    public virtual int FieldFlags {
        get => this.dictionary.GetInt(COSName.Ff, 0);
        set => this.dictionary.SetInt(COSName.Ff, value);
    }

    public virtual PDFormFieldAdditionalActions Actions {
        get {
            var aa = this.dictionary.GetCOSDictionary(COSName.Aa);
            return aa != null
                ? new PDFormFieldAdditionalActions(aa)
                : (PDFormFieldAdditionalActions)null;
        }
    }

    public virtual void ImportFDF(FDFField fdfField) {
        var fieldValue = fdfField.COSValue;
        if (fieldValue != null && this is PDTerminalField) {
            var currentField = (PDTerminalField)this;
            if (fieldValue is COSName) {
                currentField.SetValue(((COSName)fieldValue).Value);
            } else {
                if (fieldValue is COSString) {
                    currentField.SetValue(((COSString)fieldValue).String);
                } else {
                    if (fieldValue is COSStream) {
                        currentField.SetValue(((COSStream)fieldValue).ToTextString());
                    } else {
                        if (fieldValue is COSArray && this is PDChoice) {
                            ((PDChoice)this).Value = ((COSArray)fieldValue).ToCOSStringStringList();
                        } else {
                            throw new IOException($"Error:Unknown type for field import{fieldValue}");
                        }
                    }
                }
            }
        } else {
            if (fieldValue != null) {
                this.dictionary.SetItem(COSName.V, fieldValue);
            }
        }
        var ff = fdfField.FieldFlags;
        if (ff != null) {
            FieldFlags = ff.Value;
        } else {
            var setFf = fdfField.GetSetFieldFlags();
            var fieldFlags = FieldFlags;
            if (setFf != null) {
                var setFfInt = JavaCompat.UnboxObject<int>(setFf);
                fieldFlags = fieldFlags | setFfInt;
                FieldFlags = fieldFlags;
            }
            var clrFf = fdfField.ClearFieldFlags;
            if (clrFf != null) {
                var clrFfValue = JavaCompat.UnboxObject<int>(clrFf);
                clrFfValue ^= -1;
                fieldFlags = fieldFlags & clrFfValue;
                FieldFlags = fieldFlags;
            }
        }
    }

    internal abstract FDFField ExportFDF(NamedKids namedKids);

    public virtual PDNonTerminalField Parent => this.parent;

    internal virtual PDField FindKid(string[] name, int nameIndex) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        PDField retval = null;
        var kids = this.dictionary.GetCOSArray(COSName.Kids);
        if (kids != null) {
            for (int i = 0; retval == null && i < kids.Count; i++) {
                var kidDictionary = (COSDictionary)kids.GetObject(i);
                if (name[nameIndex] == kidDictionary.GetString(COSName.T)) {
                    retval = FromDictionary(this.acroForm, kidDictionary, (PDNonTerminalField)this);
                    if (retval != null && name.Length > nameIndex + 1) {
                        retval = retval.FindKid(name, nameIndex + 1);
                    }
                }
            }
        }
        return retval;
    }

    public virtual PDAcroForm AcroForm => this.acroForm;

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual string PartialName {
        get => this.dictionary.GetString(COSName.T);
        set {
            if (value.Contains(".")) {
                throw new ArgumentException(
                    $"A field partial name shall not contain a period character: {value}"
                );
            }
            this.dictionary.SetString(COSName.T, value);
        }
    }

    public virtual string FullyQualifiedName {
        get {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            var finalName = PartialName;
            string parentName = this.parent != null ? this.parent.FullyQualifiedName : (string)null;
            if (parentName != null) {
                if (finalName != null) {
                    finalName = $"{parentName}.{finalName}";
                } else {
                    finalName = parentName;
                }
            }
            return finalName;
        }
    }

    public virtual string AlternateFieldName {
        get => this.dictionary.GetString(COSName.Tu);
        set => this.dictionary.SetString(COSName.Tu, value);
    }

    public virtual string MappingName {
        get => this.dictionary.GetString(COSName.Tm);
        set => this.dictionary.SetString(COSName.Tm, value);
    }

    public override string ToString() {
        return $"{FullyQualifiedName}{{type: {((object)this).GetType().Name} value: {GetInheritableAttribute(COSName.V)}}}";
    }

    public override bool Equals(object o) {
        if (o == this) {
            return true;
        }
        if (o is not PDField) {
            return false;
        }
        var toBeCompared = ((PDField)o).COSObject;
        return object.Equals(toBeCompared, COSObject);
    }

    public override int GetHashCode() {
        return JavaCompat.Hash(this.dictionary);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
