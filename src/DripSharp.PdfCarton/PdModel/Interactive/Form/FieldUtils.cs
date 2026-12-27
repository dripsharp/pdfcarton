// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/FieldUtils.java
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

public sealed class FieldUtils {
    internal static readonly IComparer<KeyValue> BY_VALUE_COMPARATOR =
        JavaCompat.ComparatorComparing<KeyValue, string>((value0) => value0.Value);

    internal static readonly IComparer<KeyValue> BY_KEY_COMPARATOR =
        JavaCompat.ComparatorComparing<KeyValue, string>((value0) => value0.Key);

    internal class KeyValue {
        internal readonly string key = null;

        internal readonly string value = null;

        internal KeyValue(string theKey, string theValue) {
            this.key = theKey;
            this.value = theValue;
        }

        public virtual string Key => this.key;

        public virtual string Value => this.value;

        public override string ToString() {
            return $"({this.key}, {this.value})";
        }
    }

    FieldUtils() { }

    internal static IList<KeyValue> ToKeyValueList(IList<string> key, IList<string> value) {
        IList<KeyValue> list = new List<KeyValue>(key.Count);
        for (int i = 0; i < key.Count; i++) {
            list.Add(new KeyValue(key[i], value[i]));
        }
        return list;
    }

    internal static void SortByValue(IList<KeyValue> pairs) {
        JavaCompat.SortList(pairs, BY_VALUE_COMPARATOR);
    }

    internal static void SortByKey(IList<KeyValue> pairs) {
        JavaCompat.SortList(pairs, BY_KEY_COMPARATOR);
    }

    internal static IList<string> GetPairableItems(COSBase items, int pairIdx) {
        if (pairIdx < 0 || pairIdx > 1) {
            throw new ArgumentException("Only 0 and 1 are allowed as an index into two-element arrays");
        }
        if (items is COSString) {
            IList<string> array = new List<string>(1);
            array.Add(((COSString)items).String);
            return array;
        } else {
            if (items is COSArray) {
                IList<string> entryList = new List<string>();
                foreach (var entry in (COSArray)items) {
                    if (entry is COSString) {
                        entryList.Add(((COSString)entry).String);
                    } else {
                        if (entry is COSArray) {
                            var cosArray = (COSArray)entry;
                            if (cosArray.Count >= pairIdx + 1 && cosArray.Get(pairIdx) is COSString) {
                                entryList.Add(((COSString)cosArray.Get(pairIdx)).String);
                            }
                        }
                    }
                }
                return entryList;
            }
        }
        return Array.Empty<string>();
    }
}
