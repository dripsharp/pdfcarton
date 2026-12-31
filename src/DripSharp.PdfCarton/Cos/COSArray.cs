// Mechanically translated from: org/apache/pdfbox/cos/COSArray.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cos;

public class COSArray : COSBase, IEnumerable<COSBase>, ICOSUpdateInfo {
    readonly List<COSBase> objects;

    readonly COSUpdateState updateState = null;

    public COSArray() {
        this.objects = new List<COSBase>();

        this.updateState = new COSUpdateState(this);
        IsDirect = true;
    }

    public COSArray(IEnumerable<ICOSObjectable> cosObjectables) {
        this.objects = new List<COSBase>();

        if (cosObjectables == null) {
            throw new ArgumentException("List of COSObjectables cannot be null");
        }
        this.updateState = new COSUpdateState(this);
        IsDirect = true;
        JavaCompat.ForEach(
            cosObjectables,
            (cosObjectable) => JavaCompat.Add(
                this.objects,
                cosObjectable is not null ? cosObjectable.COSObject : (COSBase)null
            )
        );
    }

    public virtual void Add(COSBase @object) {
        var objectToAdd = MaybeWrap(@object);
        this.objects.Add(objectToAdd);
        UpdateState.Update(objectToAdd);
    }

    public virtual void Add(ICOSObjectable @object) {
        COSBase @base = null;
        if (@object != null) {
            @base = @object.COSObject;
        }
        Add(@base);
    }

    public virtual void Add(int i, COSBase @object) {
        var objectToAdd = MaybeWrap(@object);
        JavaCompat.ListAdd(this.objects, i, objectToAdd);
        UpdateState.Update(objectToAdd);
    }

    public virtual void Clear() {
        this.objects.Clear();
        UpdateState.Update();
    }

    public virtual void RemoveAll(ICollection<COSBase> objectsList) {
        JavaCompat.RemoveAll(this.objects, JavaCompat.CastObjects(objectsList));
        UpdateState.Update();
    }

    public virtual void RetainAll(ICollection<COSBase> objectsList) {
        if (JavaCompat.RetainAll(this.objects, JavaCompat.CastObjects(objectsList))) {
            UpdateState.Update();
        }
    }

    public virtual void AddAll(ICollection<COSBase> objectsList) {
        if (JavaCompat.AddAll(this.objects, objectsList)) {
            UpdateState.Update(objectsList);
        }
    }

    public virtual void AddAll(COSArray objectList) {
        if (objectList == null) {
            return;
        }
        if (JavaCompat.AddAll(this.objects, objectList.objects)) {
            UpdateState.Update(objectList);
        }
    }

    public virtual void AddAll(int i, ICollection<COSBase> objectList) {
        if (JavaCompat.ListAddAll(this.objects, i, objectList)) {
            UpdateState.Update(objectList);
        }
    }

    public virtual void Set(int index, COSBase @object) {
        var objectToAdd = MaybeWrap(@object);
        this.objects[index] = objectToAdd;
        UpdateState.Update(objectToAdd);
    }

    public virtual void Set(int index, int intVal) {
        this.objects[index] = COSInteger.Get(intVal);
        UpdateState.Update();
    }

    public virtual void Set(int index, ICOSObjectable @object) {
        COSBase @base = null;
        if (@object != null) {
            @base = @object.COSObject;
        }
        Set(index, @base);
    }

    public virtual COSBase GetObject(int index) {
        var obj = this.objects[index];
        if (obj is COSObject) {
            obj = ((COSObject)obj).GetObject();
        }
        if (obj is COSNull) {
            obj = null;
        }
        return obj;
    }

    public virtual COSBase Get(int index) {
        return this.objects[index];
    }

    public virtual int GetInt(int index) {
        return GetInt(index, -1);
    }

    public virtual int GetInt(int index, int defaultValue) {
        var retval = defaultValue;
        if (index < Count) {
            object obj = this.objects[index];
            if (obj is COSNumber) {
                retval = ((COSNumber)obj).IntValue;
            }
        }
        return retval;
    }

    public virtual void SetInt(int index, int value) {
        Set(index, COSInteger.Get(value));
    }

    public virtual void SetName(int index, string name) {
        Set(index, COSName.GetPDFName(name));
    }

    public virtual string GetName(int index) {
        return GetName(index, (string)null);
    }

    public virtual string GetName(int index, string defaultValue) {
        var retval = defaultValue;
        if (index < Count) {
            object obj = this.objects[index];
            if (obj is COSName) {
                retval = ((COSName)obj).Value;
            }
        }
        return retval;
    }

    public virtual void SetString(int index, string @string) {
        if (@string != null) {
            Set(index, new COSString(@string));
        } else {
            Set(index, (COSBase)null);
        }
    }

    public virtual string GetString(int index) {
        return GetString(index, (string)null);
    }

    public virtual string GetString(int index, string defaultValue) {
        var retval = defaultValue;
        if (index < Count) {
            object obj = this.objects[index];
            if (obj is COSString) {
                retval = ((COSString)obj).String;
            }
        }
        return retval;
    }

    public virtual int Count => this.objects.Count;

    public virtual COSBase Remove(int i) {
        var removedEntry = JavaCompat.ListRemove(this.objects, i);
        UpdateState.Update();
        return removedEntry;
    }

    public virtual bool Remove(COSBase o) {
        var removed = JavaCompat.CollectionRemove(this.objects, o);
        if (removed) {
            UpdateState.Update();
        }
        return removed;
    }

    // Asks once for each element, from first to last.
    internal void RemoveWhere(Predicate<COSBase> match) {
        if (this.objects.RemoveAll(match) > 0) {
            UpdateState.Update();
        }
    }

    public virtual bool RemoveObject(COSBase o) {
        var removed = Remove(o);
        if (!removed) {
            for (int i = 0; i < Count; i++) {
                var entry = Get(i);
                if (entry is COSObject) {
                    var objEntry = (COSObject)entry;
                    if (object.Equals(objEntry.GetObject(), o)) {
                        return Remove(entry);
                    }
                }
            }
        }
        return removed;
    }

    public override string ToString() {
        return $"COSArray{{{JavaCompat.StringValueOf(this.objects)}}}";
    }

    internal virtual IJavaIterator<COSBase> Iterator() {
        return JavaCompat.Iterator(this.objects);
    }

    public virtual int IndexOf(COSBase @object) {
        for (int i = 0; i < Count; i++) {
            var item = Get(i);
            if (item == null) {
                if (@object == null) {
                    return i;
                }
            } else {
                if (object.Equals(item, @object)) {
                    return i;
                }
            }
        }
        return -1;
    }

    public virtual int IndexOfObject(COSBase @object) {
        for (int i = 0; i < Count; i++) {
            var item = Get(i);
            if (item == null) {
                if (item == @object) {
                    return i;
                }
            } else {
                if (object.Equals(item, @object)) {
                    return i;
                } else {
                    if (item is COSObject) {
                        var cosBase = ((COSObject)item).GetObject();
                        if (cosBase != null && object.Equals(cosBase, @object)) {
                            return i;
                        }
                    }
                }
            }
        }
        return -1;
    }

    public virtual void GrowToSize(int size) {
        GrowToSize(size, (COSBase)null);
    }

    public virtual void GrowToSize(int size, COSBase @object) {
        while (Count < size) {
            Add(@object);
        }
        UpdateState.Update();
    }

    public override void Accept(ICOSVisitor visitor) {
        visitor.VisitFromArray(this);
    }

    public virtual float[] ToFloatArray() {
        var retval = new float[Count];
        for (int i = 0; i < retval.Length; i++) {
            var @base = GetObject(i);
            retval[i] = @base is COSNumber ? ((COSNumber)@base).FloatValue : 0;
        }
        return retval;
    }

    public virtual void SetFloatArray(float[] value) {
        Clear();
        foreach (var aValue in value) {
            Add(new COSFloat(aValue));
        }
    }

    public virtual IReadOnlyList<COSBase> ToList() {
        return new List<COSBase>(this.objects);
    }

    public virtual IList<string> ToCOSNameStringList() {
        return JavaCompat.ToListValues(
            JavaCompat.Map(JavaCompat.Stream(this.objects), (o) => ((COSName)o).Value)
        );
    }

    public virtual IList<string> ToCOSStringStringList() {
        return JavaCompat.ToListValues(
            JavaCompat.Map(JavaCompat.Stream(this.objects), (o) => ((COSString)o).String)
        );
    }

    public virtual IList<float?> ToCOSNumberFloatList() {
        var numbers = JavaCompat.CastList<float?>(new List<float>(Count));
        for (int i = 0; i < Count; i++) {
            var num = GetObject(i);
            if (num is COSNumber) {
                numbers.Add(((COSNumber)num).FloatValue);
            } else {
                numbers.Add((float?)(object)null);
            }
        }
        return JavaCompat.CastList<float?>(numbers);
    }

    public virtual IList<int?> ToCOSNumberIntegerList() {
        var numbers = JavaCompat.CastList<int?>(new List<int>(Count));
        for (int i = 0; i < Count; i++) {
            var num = GetObject(i);
            if (num is COSNumber) {
                numbers.Add(((COSNumber)num).IntValue);
            } else {
                numbers.Add((int?)(object)null);
            }
        }
        return JavaCompat.CastList<int?>(numbers);
    }

    public static COSArray OfCOSIntegers(IList<int> integer) {
        var retval = new COSArray();
        JavaCompat.ForEach(
            integer,
            (s) => retval.Add(COSInteger.Get(JavaCompat.NumberLongValue(s)))
        );
        return retval;
    }

    public static COSArray OfCOSNames(IList<string> strings) {
        var retval = new COSArray();
        JavaCompat.ForEach(strings, (s) => retval.Add(COSName.GetPDFName(s)));
        return retval;
    }

    public static COSArray OfCOSStrings(IList<string> strings) {
        var retval = new COSArray();
        JavaCompat.ForEach(strings, (s) => retval.Add(new COSString(s)));
        return retval;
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
        foreach (var cosBase2 in this.objects) {
            var cosBase = cosBase2;
            {
                if (cosBase == null) {
                    continue;
                }
                COSObjectKey indirectObjectKey = cosBase is COSObject ? cosBase.Key : (COSObjectKey)null;
                if (indirectObjectKey != null) {
                    if (indirectObjects.Contains(indirectObjectKey)) {
                        continue;
                    }
                    cosBase = ((COSObject)cosBase).GetObject();
                }
                if (cosBase is COSDictionary) {
                    ((COSDictionary)cosBase).GetIndirectObjectKeys(indirectObjects);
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
        foreach (var cosBase2 in this.objects) {
            var cosBase = cosBase2;
            {
                if (cosBase == null) {
                    continue;
                }
                COSObjectKey indirectObjectKey = cosBase is COSObject ? cosBase.Key : (COSObjectKey)null;
                if (indirectObjectKey != null) {
                    if (indirectObjects.Contains(indirectObjectKey)) {
                        continue;
                    }
                    var dereferencedObject = ((COSObject)cosBase).GetObject();
                    cosBase.Key = (COSObjectKey)null;
                    cosBase = dereferencedObject;
                }
                if (cosBase is COSDictionary) {
                    ((COSDictionary)cosBase).ResetObjectKeys(indirectObjects);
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
        }
        return indirectObjects;
    }

    COSBase MaybeWrap(COSBase @object) {
        var objectToAdd = @object;
        if ((@object is COSDictionary || @object is COSArray)
            && !@object.IsDirect
            && @object.Key != null
        ) {
            objectToAdd = new COSObject(@object, @object.Key);
        }
        return objectToAdd;
    }

    public virtual bool IsNeedToBeUpdated {
        get => UpdateState.IsUpdated;
        set => UpdateState.Update(value);
    }

    public virtual COSIncrement ToIncrement() {
        return UpdateState.ToIncrement();
    }

    IEnumerator<COSBase> IEnumerable<COSBase>.GetEnumerator() {
        return JavaCompat.AsEnumerator(Iterator());
    }

    IEnumerator IEnumerable.GetEnumerator() {
        return ((IEnumerable<COSBase>)this).GetEnumerator();
    }
}
