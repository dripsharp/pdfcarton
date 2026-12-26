// Mechanically translated from: org/apache/pdfbox/util/IterativeMergeSort.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Util;

public sealed class IterativeMergeSort {
    IterativeMergeSort() { }

    public static void Sort<T>(IList<T> list, IComparer<T> cmp) {
        if (list.Count < 2) {
            return;
        }
        var arr = JavaCompat.ToObjectArray(list);
        iterativeMergeSort(arr, JavaCompat.EraseComparer(cmp));
        var i = JavaCompat.ListIterator(list);
        foreach (var e in arr) {
            i.Next();
            i.Set(JavaCompat.CastReference<T>(e));
        }
    }

    static void iterativeMergeSort<T>(T[] arr, IComparer<T> cmp) {
        var aux = JavaCompat.Clone(arr);
        for (int blockSize = 1; blockSize < arr.Length; blockSize = blockSize << 1) {
            for (int start = 0; start < arr.Length; start += blockSize << 1) {
                Merge(arr, aux, start, start + blockSize, start + (blockSize << 1), cmp);
            }
        }
    }

    static void Merge<T>(T[] arr, T[] aux, int from, int mid, int to, IComparer<T> cmp) {
        if (mid >= arr.Length) {
            return;
        }
        if (to > arr.Length) {
            to = arr.Length;
        }
        var i = from;
        var j = mid;
        for (int k = from; k < to; k++) {
            if (i == mid) {
                aux[k] = arr[j++];
            } else {
                if (j == to) {
                    aux[k] = arr[i++];
                } else {
                    if (JavaCompat.ComparatorCompare(cmp, arr[j], arr[i]) < 0) {
                        aux[k] = arr[j++];
                    } else {
                        aux[k] = arr[i++];
                    }
                }
            }
        }
        JavaCompat.ArrayCopy(aux, from, arr, from, to - from);
    }
}
