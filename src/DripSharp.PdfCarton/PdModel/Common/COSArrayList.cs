// Mechanically translated from: org/apache/pdfbox/pdmodel/common/COSArrayList.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common;

public class COSArrayList<E> : IList<E> {
    readonly COSArray array = null;

    readonly IList<E> actual = null;

    bool isFiltered = false;

    COSDictionary parentDict = null;

    COSName dictKey = null;

    public COSArrayList() {
        this.array = new COSArray();
        this.actual = new List<E>();
    }

    public COSArrayList(IList<E> actualList, COSArray cosArray) {
        this.actual = actualList;
        this.array = cosArray;
        if (this.actual.Count != this.array.Count) {
            this.isFiltered = true;
        }
    }

    public COSArrayList(COSDictionary dictionary, COSName dictionaryKey) {
        this.array = new COSArray();
        this.actual = new List<E>();
        this.parentDict = dictionary;
        this.dictKey = dictionaryKey;
    }

    public COSArrayList(
        E actualObject,
        COSBase item,
        COSDictionary dictionary,
        COSName dictionaryKey
    ) {
        this.array = new COSArray();
        this.array.Add(item);
        this.actual = new List<E>(1);
        this.actual.Add(actualObject);
        this.parentDict = dictionary;
        this.dictKey = dictionaryKey;
    }

    public virtual int Count => this.actual.Count;

    public virtual bool IsEmpty => this.actual.Count == 0;

    public virtual bool Contains(object o) {
        return JavaCompat.CollectionContains(this.actual, o);
    }

    internal virtual IJavaIterator<E> Iterator() {
        return JavaCompat.Iterator(this.actual);
    }

    public virtual object[] ToArray() {
        return JavaCompat.ToObjectArray(this.actual);
    }

    public virtual X[] ToArray<X>(X[] a) {
        return JavaCompat.CollectionToArray(this.actual, a);
    }

    public virtual bool Add(E o) {
        if (this.parentDict != null) {
            this.parentDict.SetItem(this.dictKey, this.array);
            this.parentDict = null;
        }
        if (o is string) {
            this.array.Add(new COSString(JavaCompat.CastReference<string>(o)));
        } else {
            if (this.array != null) {
                this.array.Add(JavaCompat.CastReference<ICOSObjectable>(o).COSObject);
            }
        }
        return JavaCompat.Add(this.actual, o);
    }

    public virtual bool Remove(object o) {
        if (this.isFiltered) {
            throw new NotSupportedException("removing entries from a filtered List is not permitted");
        }
        bool retval = true;
        var index = JavaCompat.ListIndexOf(this.actual, o);
        if (index >= 0) {
            JavaCompat.ListRemove(this.actual, index);
            this.array.Remove(index);
        } else {
            retval = false;
        }
        return retval;
    }

    public virtual bool ContainsAll(ICollection<object> c) {
        return JavaCompat.ContainsAll(this.actual, JavaCompat.CastObjects(c));
    }

    public virtual bool AddAll(ICollection<E> c) {
        if (this.isFiltered) {
            throw new NotSupportedException("Adding to a filtered List is not permitted");
        }
        if (this.parentDict != null && c.Count > 0) {
            this.parentDict.SetItem(this.dictKey, this.array);
            this.parentDict = null;
        }
        this.array.AddAll(ToCOSObjectList(JavaCompat.CastObjects(c)));
        return JavaCompat.AddAll(this.actual, c);
    }

    public virtual bool AddAll(int index, ICollection<E> c) {
        if (this.isFiltered) {
            throw new NotSupportedException("Inserting to a filtered List is not permitted");
        }
        if (this.parentDict != null && c.Count > 0) {
            this.parentDict.SetItem(this.dictKey, this.array);
            this.parentDict = null;
        }
        this.array.AddAll(index, ToCOSObjectList(JavaCompat.CastObjects(c)));
        return JavaCompat.ListAddAll(this.actual, index, c);
    }

    public static COSArray ConverterToCOSArray(IEnumerable<object> cosObjectableList) {
        COSArray array = null;
        if (cosObjectableList != null) {
            if (cosObjectableList is COSArrayList<object>) {
                array = ((COSArrayList<object>)cosObjectableList).array;
            } else {
                array = new COSArray();
                foreach (var next in cosObjectableList) {
                    if (next is string) {
                        array.Add(new COSString((string)next));
                    } else {
                        if (next is int || next is long) {
                            array.Add(
                                COSInteger.Get(JavaCompat.NumberLongValue((IConvertible)next))
                            );
                        } else {
                            if (next is float || next is double) {
                                array.Add(
                                    new COSFloat(
                                        Convert.ToSingle(
                                            (IConvertible)next,
                                            CultureInfo.InvariantCulture
                                        )
                                    )
                                );
                            } else {
                                if (next is ICOSObjectable) {
                                    var @object = (ICOSObjectable)next;
                                    array.Add(@object.COSObject);
                                } else {
                                    if (next == null) {
                                        array.Add(COSNull.Null);
                                    } else {
                                        throw new ArgumentException(
                                            $"Error: Don't know how to convert type to COSBase '{JavaCompat.ClassName(next.GetType(),
                      "DripSharp.PdfCarton", "org.apache.pdfbox")}'"
                                        );
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        return array;
    }

    IList<COSBase> ToCOSObjectList(ICollection<object> list) {
        IList<COSBase> cosObjects = new List<COSBase>(list.Count);
        JavaCompat.ForEach(
            list,
            (next) => {
                if (next is string) {
                    cosObjects.Add(new COSString(JavaCompat.CastReference<string>(next)));
                } else {
                    var cos = JavaCompat.CastReference<ICOSObjectable>(next);
                    cosObjects.Add(cos.COSObject);
                }
            }
        );
        return cosObjects;
    }

    public virtual bool RemoveAll(ICollection<object> c) {
        JavaCompat.ForEach(
            c,
            (item) => {
                var itemCOSBase = JavaCompat.CastReference<ICOSObjectable>(item).COSObject;
                for (int i = this.array.Count - 1; i >= 0; i--) {
                    if (object.Equals(itemCOSBase, this.array.GetObject(i))) {
                        this.array.Remove(i);
                    }
                }
            }
        );
        return JavaCompat.RemoveAll(this.actual, JavaCompat.CastObjects(c));
    }

    public virtual bool RetainAll(ICollection<object> c) {
        JavaCompat.ForEach(
            c,
            (item) => {
                var itemCOSBase = JavaCompat.CastReference<ICOSObjectable>(item).COSObject;
                for (int i = this.array.Count - 1; i >= 0; i--) {
                    if (!object.Equals(itemCOSBase, this.array.GetObject(i))) {
                        this.array.Remove(i);
                    }
                }
            }
        );
        return JavaCompat.RetainAll(this.actual, JavaCompat.CastObjects(c));
    }

    public virtual void Clear() {
        if (this.parentDict != null) {
            this.parentDict.SetItem(this.dictKey, (COSBase)null);
        }
        this.actual.Clear();
        this.array.Clear();
    }

    public override bool Equals(object o) {
        return JavaCompat.Equals(this.actual, o);
    }

    public override int GetHashCode() {
        return JavaCompat.HashCode(this.actual);
    }

    public virtual E Get(int index) {
        return this.actual[index];
    }

    public virtual E Set(int index, E element) {
        if (this.isFiltered) {
            throw new NotSupportedException("Replacing an element in a filtered List is not permitted");
        }
        if (element is string) {
            var item = new COSString(JavaCompat.CastReference<string>(element));
            if (this.parentDict != null && index == 0) {
                this.parentDict.SetItem(this.dictKey, item);
            }
            this.array.Set(index, item);
        } else {
            var cosObject = JavaCompat.CastReference<ICOSObjectable>(element).COSObject;
            if (this.parentDict != null && index == 0) {
                this.parentDict.SetItem(this.dictKey, cosObject);
            }
            this.array.Set(index, cosObject);
        }
        return JavaCompat.ListSet(this.actual, index, element);
    }

    public virtual void Add(int index, E element) {
        if (this.isFiltered) {
            throw new NotSupportedException("Adding an element in a filtered List is not permitted");
        }
        if (this.parentDict != null) {
            this.parentDict.SetItem(this.dictKey, this.array);
            this.parentDict = null;
        }
        JavaCompat.ListAdd(this.actual, index, element);
        if (element is string) {
            this.array.Add(index, new COSString(JavaCompat.CastReference<string>(element)));
        } else {
            this.array.Add(index, JavaCompat.CastReference<ICOSObjectable>(element).COSObject);
        }
    }

    public virtual E Remove(int index) {
        if (this.isFiltered) {
            throw new NotSupportedException("removing entries from a filtered List is not permitted");
        }
        this.array.Remove(index);
        return JavaCompat.ListRemove(this.actual, index);
    }

    public virtual int IndexOf(object o) {
        return JavaCompat.ListIndexOf(this.actual, o);
    }

    public virtual int LastIndexOf(object o) {
        return JavaCompat.ListLastIndexOf(this.actual, o);
    }

    internal virtual JavaListIterator<E> ListIterator() {
        return JavaCompat.ListIterator(this.actual);
    }

    internal virtual JavaListIterator<E> ListIterator(int index) {
        return JavaCompat.ListIterator(this.actual, index);
    }

    public virtual IList<E> SubList(int fromIndex, int toIndex) {
        return JavaCompat.SubList(this.actual, fromIndex, toIndex);
    }

    public override string ToString() {
        return $"COSArrayList{{{this.array.ToString()}}}";
    }

    public virtual COSArray ToList() {
        return this.array;
    }

    int ICollection<E>.Count => Count;
    bool ICollection<E>.IsReadOnly => false;
    E IList<E>.this[int index] {
        get => Get(index);
        set => Set(index, value);
    }

    void ICollection<E>.Add(E item) => Add(item);

    bool ICollection<E>.Contains(E item) => Contains(item);

    void ICollection<E>.CopyTo(E[] array, int arrayIndex) {
        JavaCompat.ThrowIfNull(array, nameof(array));
        foreach (var item in (IEnumerable<E>)this) {
            array[arrayIndex++] = item;
        }
    }

    bool ICollection<E>.Remove(E item) => Remove(item);

    int IList<E>.IndexOf(E item) => IndexOf(item);

    void IList<E>.Insert(int index, E item) => Add(index, item);

    void IList<E>.RemoveAt(int index) => Remove(index);

    IEnumerator<E> IEnumerable<E>.GetEnumerator() {
        return JavaCompat.AsEnumerator(Iterator());
    }

    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<E>)this).GetEnumerator();
}
