// Mechanically translated from: org/apache/pdfbox/cos/COSDictionary.java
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
using System.Text;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Cos;

public class COSDictionary : COSBase, ICOSUpdateInfo {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(COSDictionary));

    const string PATH_SEPARATOR = "/";

    internal readonly COSNameMap Items;

    // For UnmodifiableCOSDictionary, which shares the entries of another one.
    readonly bool isReadOnly;

    readonly COSUpdateState updateState = null;

    public COSDictionary() {
        this.Items = new COSNameMap();

        this.updateState = new COSUpdateState(this);
    }

    public COSDictionary(COSDictionary dict) {
        this.Items = new COSNameMap();

        this.updateState = new COSUpdateState(this);
        AddAll(dict);
    }

    private protected COSDictionary(COSNameMap items) {
        this.Items = items;
        this.isReadOnly = true;
        this.updateState = new COSUpdateState(this);
    }

    void CheckModifiable() {
        if (this.isReadOnly) {
            throw new NotSupportedException("This dictionary cannot be changed.");
        }
    }

    public virtual bool ContainsValue(object value) {
        return HasValue(value) || (value is COSObject indirect && HasValue(indirect.GetObject()));
    }

    bool HasValue(object value) {
        foreach (var entry in this.Items) {
            if (JavaCompat.Equals(entry.Value, value)) {
                return true;
            }
        }
        return false;
    }

    public virtual COSName GetKeyForValue(object value) {
        foreach (var entry in this.Items) {
            object nextValue = entry.Value;
            if (JavaCompat.Equals(nextValue, value)
                || (nextValue is COSObject
                    && !((COSObject)nextValue).IsObjectNull
                    && JavaCompat.Equals(((COSObject)nextValue).GetObject(), value)
                )
            ) {
                return entry.Key;
            }
        }
        return null;
    }

    public virtual int Count => this.Items.Count;

    public virtual void Clear() {
        CheckModifiable();
        this.Items.Clear();
        UpdateState.Update();
    }

    public virtual COSBase GetDictionaryObject(string key) {
        return GetDictionaryObject(COSName.GetPDFName(key));
    }

    public virtual COSBase GetDictionaryObject(COSName firstKey, COSName secondKey) {
        var retval = GetDictionaryObject(firstKey);
        if (retval == null && secondKey != null) {
            retval = GetDictionaryObject(secondKey);
        }
        return retval;
    }

    public virtual COSBase GetDictionaryObject(COSName key) {
        var retval = this.Items.Get(key);
        if (retval is COSObject) {
            retval = ((COSObject)retval).GetObject();
        }
        if (retval is COSNull) {
            retval = null;
        }
        return retval;
    }

    public virtual void SetItem(COSName key, COSBase value) {
        if (value == null) {
            RemoveItem(key);
        } else {
            CheckModifiable();
            if ((value is COSDictionary || value is COSArray) && !value.IsDirect && value.Key != null) {
                var cosObject = new COSObject(value, value.Key);
                this.Items.Set(key, cosObject);
                UpdateState.Update(cosObject);
            } else {
                this.Items.Set(key, value);
                UpdateState.Update(value);
            }
        }
    }

    public virtual void SetItem(COSName key, ICOSObjectable value) {
        COSBase @base = null;
        if (value != null) {
            @base = value.COSObject;
        }
        SetItem(key, @base);
    }

    public virtual void SetItem(string key, ICOSObjectable value) {
        SetItem(COSName.GetPDFName(key), value);
    }

    public virtual void SetBoolean(string key, bool value) {
        SetItem(COSName.GetPDFName(key), COSBoolean.GetBoolean(value));
    }

    public virtual void SetBoolean(COSName key, bool value) {
        SetItem(key, COSBoolean.GetBoolean(value));
    }

    public virtual void SetItem(string key, COSBase value) {
        SetItem(COSName.GetPDFName(key), value);
    }

    public virtual void SetName(string key, string value) {
        SetName(COSName.GetPDFName(key), value);
    }

    public virtual void SetName(COSName key, string value) {
        COSName name = null;
        if (value != null) {
            name = COSName.GetPDFName(value);
        }
        SetItem(key, name);
    }

    public virtual void SetDate(string key, DateTimeOffset? date) {
        SetDate(COSName.GetPDFName(key), date);
    }

    public virtual void SetDate(COSName key, DateTimeOffset? date) {
        SetString(key, DateConverter.ToString(date));
    }

    public virtual void SetEmbeddedDate(COSName embedded, COSName key, DateTimeOffset? date) {
        var dic = GetCOSDictionary(embedded);
        if (dic == null && date != null) {
            dic = new COSDictionary();
            SetItem(embedded, dic);
        }
        if (dic != null) {
            dic.SetDate(key, date);
        }
    }

    public virtual void SetString(string key, string value) {
        SetString(COSName.GetPDFName(key), value);
    }

    public virtual void SetString(COSName key, string value) {
        COSString name = null;
        if (value != null) {
            name = new COSString(value);
        }
        SetItem(key, name);
    }

    public virtual void SetEmbeddedString(COSName embedded, COSName key, string value) {
        var dic = GetCOSDictionary(embedded);
        if (dic == null && value != null) {
            dic = new COSDictionary();
            SetItem(embedded, dic);
        }
        if (dic != null) {
            dic.SetString(key, value);
        }
    }

    public virtual void SetInt(string key, int value) {
        SetInt(COSName.GetPDFName(key), value);
    }

    public virtual void SetInt(COSName key, int value) {
        SetItem(key, COSInteger.Get(value));
    }

    public virtual void SetLong(string key, long value) {
        SetLong(COSName.GetPDFName(key), value);
    }

    public virtual void SetLong(COSName key, long value) {
        var intVal = COSInteger.Get(value);
        SetItem(key, intVal);
    }

    public virtual void SetEmbeddedInt(COSName embeddedDictionary, COSName key, int value) {
        var embedded = GetCOSDictionary(embeddedDictionary);
        if (embedded == null) {
            embedded = new COSDictionary();
            SetItem(embeddedDictionary, embedded);
        }
        embedded.SetInt(key, value);
    }

    public virtual void SetFloat(string key, float value) {
        SetFloat(COSName.GetPDFName(key), value);
    }

    public virtual void SetFloat(COSName key, float value) {
        var fltVal = new COSFloat(value);
        SetItem(key, fltVal);
    }

    public virtual void SetFlag(COSName field, int bitFlag, bool value) {
        var currentFlags = GetInt(field, 0);
        if (value) {
            currentFlags = currentFlags | bitFlag;
        } else {
            currentFlags &= ~bitFlag;
        }
        SetInt(field, currentFlags);
    }

    public virtual COSName GetCOSName(COSName key) {
        var name = GetDictionaryObject(key);
        if (name is COSName) {
            return (COSName)name;
        }
        return null;
    }

    public virtual COSObject GetCOSObject(COSName key) {
        var @object = GetItem(key);
        if (@object is COSObject) {
            return (COSObject)@object;
        }
        return null;
    }

    public virtual COSDictionary GetCOSDictionary(COSName key) {
        var dictionary = GetDictionaryObject(key);
        if (dictionary is COSDictionary) {
            return (COSDictionary)dictionary;
        }
        return null;
    }

    public virtual COSDictionary GetCOSDictionary(COSName firstKey, COSName secondKey) {
        var dictionary = GetDictionaryObject(firstKey, secondKey);
        if (dictionary is COSDictionary) {
            return (COSDictionary)dictionary;
        }
        return null;
    }

    public virtual COSStream GetCOSStream(COSName key) {
        var @base = GetDictionaryObject(key);
        if (@base is COSStream) {
            return (COSStream)@base;
        }
        return null;
    }

    public virtual COSArray GetCOSArray(COSName key) {
        var array = GetDictionaryObject(key);
        if (array is COSArray) {
            return (COSArray)array;
        }
        return null;
    }

    public virtual COSName GetCOSName(COSName key, COSName defaultValue) {
        var name = GetDictionaryObject(key);
        if (name is COSName) {
            return (COSName)name;
        }
        return defaultValue;
    }

    public virtual string GetNameAsString(string key) {
        return GetNameAsString(COSName.GetPDFName(key));
    }

    public virtual string GetNameAsString(COSName key) {
        string retval = null;
        var name = GetDictionaryObject(key);
        if (name is COSName) {
            retval = ((COSName)name).Value;
        } else {
            if (name is COSString) {
                retval = ((COSString)name).String;
            }
        }
        return retval;
    }

    public virtual string GetNameAsString(string key, string defaultValue) {
        return GetNameAsString(COSName.GetPDFName(key), defaultValue);
    }

    public virtual string GetNameAsString(COSName key, string defaultValue) {
        var retval = GetNameAsString(key);
        if (retval == null) {
            retval = defaultValue;
        }
        return retval;
    }

    public virtual string GetString(string key) {
        return GetString(COSName.GetPDFName(key));
    }

    public virtual string GetString(COSName key) {
        string retval = null;
        var value = GetDictionaryObject(key);
        if (value is COSString) {
            retval = ((COSString)value).String;
        }
        return retval;
    }

    public virtual string GetString(string key, string defaultValue) {
        return GetString(COSName.GetPDFName(key), defaultValue);
    }

    public virtual string GetString(COSName key, string defaultValue) {
        var retval = GetString(key);
        if (retval == null) {
            retval = defaultValue;
        }
        return retval;
    }

    public virtual string GetEmbeddedString(COSName embedded, COSName key) {
        return GetEmbeddedString(embedded, key, (string)null);
    }

    public virtual string GetEmbeddedString(COSName embedded, COSName key, string defaultValue) {
        var eDic = GetCOSDictionary(embedded);
        return eDic != null ? eDic.GetString(key, defaultValue) : defaultValue;
    }

    public virtual DateTimeOffset? GetDate(string key) {
        return GetDate(COSName.GetPDFName(key));
    }

    public virtual DateTimeOffset? GetDate(COSName key) {
        var @base = GetDictionaryObject(key);
        if (@base is COSString) {
            return DateConverter.ToCalendar((COSString)@base);
        }
        return null;
    }

    public virtual DateTimeOffset? GetDate(string key, DateTimeOffset? defaultValue) {
        return GetDate(COSName.GetPDFName(key), defaultValue);
    }

    public virtual DateTimeOffset? GetDate(COSName key, DateTimeOffset? defaultValue) {
        var retval = GetDate(key);
        if (retval == null) {
            retval = defaultValue;
        }
        return retval;
    }

    public virtual DateTimeOffset? GetEmbeddedDate(COSName embedded, COSName key) {
        return GetEmbeddedDate(embedded, key, (DateTimeOffset?)null);
    }

    public virtual DateTimeOffset? GetEmbeddedDate(
        COSName embedded,
        COSName key,
        DateTimeOffset? defaultValue
    ) {
        var eDic = GetCOSDictionary(embedded);
        return eDic != null ? eDic.GetDate(key, defaultValue) : defaultValue;
    }

    public virtual bool GetBoolean(string key, bool defaultValue) {
        return GetBoolean(COSName.GetPDFName(key), defaultValue);
    }

    public virtual bool GetBoolean(COSName key, bool defaultValue) {
        return GetBoolean(key, (COSName)null, defaultValue);
    }

    public virtual bool GetBoolean(COSName firstKey, COSName secondKey, bool defaultValue) {
        var retval = defaultValue;
        var @bool = GetDictionaryObject(firstKey, secondKey);
        if (@bool is COSBoolean) {
            retval = @bool == COSBoolean.True;
        }
        return retval;
    }

    public virtual int GetEmbeddedInt(COSName embeddedDictionary, COSName key) {
        return GetEmbeddedInt(embeddedDictionary, key, -1);
    }

    public virtual int GetEmbeddedInt(COSName embeddedDictionary, COSName key, int defaultValue) {
        var embedded = GetCOSDictionary(embeddedDictionary);
        return embedded != null ? embedded.GetInt(key, defaultValue) : defaultValue;
    }

    public virtual int GetInt(string key) {
        return GetInt(COSName.GetPDFName(key), -1);
    }

    public virtual int GetInt(COSName key) {
        return GetInt(key, -1);
    }

    public virtual int GetInt(string key, int defaultValue) {
        return GetInt(COSName.GetPDFName(key), defaultValue);
    }

    public virtual int GetInt(COSName key, int defaultValue) {
        return GetInt(key, (COSName)null, defaultValue);
    }

    public virtual int GetInt(COSName firstKey, COSName secondKey) {
        return GetInt(firstKey, secondKey, -1);
    }

    public virtual int GetInt(COSName firstKey, COSName secondKey, int defaultValue) {
        var retval = defaultValue;
        var obj = GetDictionaryObject(firstKey, secondKey);
        if (obj is COSNumber) {
            retval = ((COSNumber)obj).IntValue;
        }
        return retval;
    }

    public virtual long GetLong(string key) {
        return GetLong(COSName.GetPDFName(key), -1L);
    }

    public virtual long GetLong(COSName key) {
        return GetLong(key, -1L);
    }

    public virtual long GetLong(string key, long defaultValue) {
        return GetLong(COSName.GetPDFName(key), defaultValue);
    }

    public virtual long GetLong(COSName key, long defaultValue) {
        var retval = defaultValue;
        var obj = GetDictionaryObject(key);
        if (obj is COSNumber) {
            retval = ((COSNumber)obj).LongValue;
        }
        return retval;
    }

    public virtual float GetFloat(string key) {
        return GetFloat(COSName.GetPDFName(key), -1);
    }

    public virtual float GetFloat(COSName key) {
        return GetFloat(key, -1);
    }

    public virtual float GetFloat(string key, float defaultValue) {
        return GetFloat(COSName.GetPDFName(key), defaultValue);
    }

    public virtual float GetFloat(COSName key, float defaultValue) {
        var retval = defaultValue;
        var obj = GetDictionaryObject(key);
        if (obj is COSNumber) {
            retval = ((COSNumber)obj).FloatValue;
        }
        return retval;
    }

    public virtual bool GetFlag(COSName field, int bitFlag) {
        var ff = GetInt(field, 0);
        return (ff & bitFlag) == bitFlag;
    }

    public virtual void RemoveItem(COSName key) {
        CheckModifiable();
        this.Items.Remove(key);
        UpdateState.Update();
    }

    public virtual COSBase GetItem(COSName key) {
        return this.Items.Get(key);
    }

    public virtual COSBase GetItem(string key) {
        return GetItem(COSName.GetPDFName(key));
    }

    public virtual COSBase GetItem(COSName firstKey, COSName secondKey) {
        var retval = GetItem(firstKey);
        if (retval == null && secondKey != null) {
            retval = GetItem(secondKey);
        }
        return retval;
    }

    /// <summary>The names in this dictionary, in the order they were added.</summary>
    public virtual IReadOnlyCollection<COSName> KeySet() {
        return new COSNameMap.KeyCollection(this.Items);
    }

    /// <summary>The entries of this dictionary, in the order they were added.</summary>
    public IEnumerable<KeyValuePair<COSName, COSBase>> Entries => this.Items;

    public virtual void ForEach(Action<COSName, COSBase> action) {
        foreach (var entry in this.Items) {
            action(entry.Key, entry.Value);
        }
    }

    public virtual IReadOnlyCollection<COSBase> Values =>
        new COSNameMap.ValueCollection(this.Items);

    public override void Accept(ICOSVisitor visitor) {
        visitor.VisitFromDictionary(this);
    }

    public virtual void AddAll(COSDictionary dict) {
        CheckModifiable();
        foreach (var entry in dict.Items) {
            this.Items.Set(entry.Key, entry.Value);
        }
    }

    public virtual bool ContainsKey(COSName name) {
        return this.Items.ContainsKey(name);
    }

    public virtual bool ContainsKey(string name) {
        return ContainsKey(COSName.GetPDFName(name));
    }

    public virtual COSBase GetObjectFromPath(string objPath) {
        var path = JavaCompat.StringSplit(objPath, PATH_SEPARATOR, 0);
        COSBase retval = this;
        foreach (var pathString in path) {
            if (retval is COSArray) {
                var idx = JavaCompat.ParseInt(
                    JavaCompat.ReplaceOrdinal(
                        JavaCompat.ReplaceOrdinal(pathString, "\\[", ""),
                        "\\]",
                        ""
                    ),
                    10
                );
                retval = ((COSArray)retval).GetObject(idx);
            } else {
                if (retval is COSDictionary) {
                    retval = ((COSDictionary)retval).GetDictionaryObject(pathString);
                }
            }
        }
        return retval;
    }

    public virtual COSDictionary AsUnmodifiableDictionary() {
        return new UnmodifiableCOSDictionary(this);
    }

    public override string ToString() {
        try {
            return GetDictionaryString(this, new HashSet<COSBase>());
        } catch (IOException e) {
            LOG.LogDebug(e, "An exception occurred trying - returning error message instead");
            return $"COSDictionary{{{e.Message}}}";
        }
    }

    static string GetDictionaryString(COSBase @base, ISet<COSBase> objs) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (@base == null) {
            return "null";
        }
        if (objs.Contains(@base)) {
            return $"hash:{@base.GetHashCode()}";
        }
        if (@base is COSDictionary) {
            objs.Add(@base);
            var sb = new StringBuilder("COSDictionary{");
            foreach (var x in ((COSDictionary)@base).Items) {
                sb.Append(JavaCompat.StringValueOf(x.Key));
                sb.Append(":");
                sb.Append(GetDictionaryString(x.Value, objs));
                sb.Append(";");
            }
            sb.Append("}");
            if (@base is COSStream) {
                using (var stream = ((COSStream)@base).CreateRawInputStream()) {
                    var b = IOUtils.ToByteArray(stream);
                    sb.Append("COSStream{").Append(JavaCompat.ArrayHash(b)).Append("}");
                }
            }
            return sb.ToString();
        }
        if (@base is COSArray) {
            objs.Add(@base);
            var sb = new StringBuilder("COSArray{");
            foreach (var x in (COSArray)@base) {
                sb.Append(GetDictionaryString(x, objs));
                sb.Append(";");
            }
            sb.Append("}");
            return sb.ToString();
        }
        if (@base is COSObject) {
            objs.Add(@base);
            var obj = (COSObject)@base;
            return $"COSObject{{{(GetDictionaryString(obj.IsObjectNull
        ? (COSBase)COSNull.Null
        : obj.GetObject(), objs))}}}";
        }
        return JavaCompat.StringValueOf(@base);
    }

    public virtual COSUpdateState UpdateState => this.updateState;

    public virtual void GetIndirectObjectKeys(IList<COSObjectKey> indirectObjects) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        GetIndirectObjectKeys((ICollection<COSObjectKey>)indirectObjects);
    }

    public virtual void GetIndirectObjectKeys(ICollection<COSObjectKey> indirectObjects) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (indirectObjects == null) {
            return;
        }
        var key = Key;
        if (key != null) {
            if (indirectObjects.Contains(key)) {
                return;
            }
            indirectObjects.Add(key);
        }
        foreach (var entry in this.Items) {
            var cosBase = entry.Value;
            COSObjectKey indirectObjectKey = cosBase is COSObject ? cosBase.Key : (COSObjectKey)null;
            if (indirectObjectKey != null) {
                if (indirectObjects.Contains(indirectObjectKey)) {
                    continue;
                }
                cosBase = ((COSObject)cosBase).GetObject();
            }
            if (cosBase is COSDictionary) {
                var entryKey = entry.Key;
                if (!COSName.Parent.Equals(entryKey) && !COSName.P.Equals(entryKey)) {
                    ((COSDictionary)cosBase).GetIndirectObjectKeys(indirectObjects);
                }
            } else {
                if (cosBase is COSArray) {
                    ((COSArray)cosBase).GetIndirectObjectKeys(indirectObjects);
                } else {
                    if (indirectObjectKey != null) {
                        indirectObjects.Add(indirectObjectKey);
                    }
                }
            }
        }
    }

    public virtual void ResetImportedObjectKeys() {
        ResetObjectKeys(new HashSet<COSObjectKey>()).Clear();
    }

    protected internal virtual ICollection<COSObjectKey> ResetObjectKeys(
        ICollection<COSObjectKey> indirectObjects
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (indirectObjects == null) {
            return indirectObjects;
        }
        var key = Key;
        if (key != null) {
            if (indirectObjects.Contains(key)) {
                return indirectObjects;
            }
            indirectObjects.Add(key);
            Key = (COSObjectKey)null;
        }
        foreach (var entry in this.Items) {
            var cosBase = entry.Value;
            COSObjectKey indirectObjectKey = cosBase is COSObject ? cosBase.Key : (COSObjectKey)null;
            if (indirectObjectKey != null) {
                if (indirectObjects.Contains(indirectObjectKey)) {
                    continue;
                }
                cosBase = ((COSObject)cosBase).GetObject();
                entry.Value.Key = (COSObjectKey)null;
            }
            if (cosBase is COSDictionary) {
                var entryKey = entry.Key;
                if (!COSName.Parent.Equals(entryKey) && !COSName.P.Equals(entryKey)) {
                    ((COSDictionary)cosBase).ResetObjectKeys(indirectObjects);
                }
            } else {
                if (cosBase is COSArray) {
                    ((COSArray)cosBase).ResetObjectKeys(indirectObjects);
                } else {
                    if (indirectObjectKey != null) {
                        indirectObjects.Add(indirectObjectKey);
                    }
                }
            }
        }
        return indirectObjects;
    }

    public virtual bool IsNeedToBeUpdated {
        get => UpdateState.IsUpdated;
        set => UpdateState.Update(value);
    }

    public virtual COSIncrement ToIncrement() {
        return UpdateState.ToIncrement();
    }
}
