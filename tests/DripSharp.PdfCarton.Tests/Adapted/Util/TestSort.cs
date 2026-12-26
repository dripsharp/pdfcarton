// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Util;

public class TestSort {
    internal virtual void DoTest<T>(T[] input, T[] expected)
        where T : IComparable<T> {
        var list = JavaCompat.AsList(input);
        IterativeMergeSort.Sort(
            list,
            Comparer<T>.Create((value0, value1) => value0.CompareTo(value1))
        );
        JavaAssertions.True(
            JavaAssertions.DeepEqual(
                JavaCompat.CollectionToArray(list, new object[input.Length]),
                expected
            ),
            null
        );
    }

    internal virtual void testSort() {
        {
            var input = new int[] { 9, 8, 7, 6, 5, 4, 3, 2, 1 };
            var expected = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            DoTest(input, expected);
        }
        {
            var input = new int[] { 4, 3, 2, 1, 9, 8, 7, 6, 5 };
            var expected = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            DoTest(input, expected);
        }
        {
            var input = new int[] { };
            var expected = new int[] { };
            DoTest(input, expected);
        }
        {
            var input = new int[] { 5 };
            var expected = new int[] { 5 };
            DoTest(input, expected);
        }
        {
            var input = new int[] { 5, 6 };
            var expected = new int[] { 5, 6 };
            DoTest(input, expected);
        }
        {
            var input = new int[] { 6, 5 };
            var expected = new int[] { 5, 6 };
            DoTest(input, expected);
        }
        var rnd = new Tests.JavaRandom(12345);
        for (int cnt = 0; cnt < 100; ++cnt) {
            var len = rnd.NextInt(20000) + 2;
            var input = new int[len];
            var expected = new int[len];
            for (int i = 0; i < len; ++i) {
                expected[i] = input[i] = rnd.NextInt(rnd.NextInt(100) + 1);
            }
            Array.Sort(expected);
            DoTest(input, expected);
        }
    }

    [Xunit.Fact]
    public void __Upstream_1000674640_c8811ce803e76a9d() {
        try {
            testSort();
        } finally { }
    }
}
