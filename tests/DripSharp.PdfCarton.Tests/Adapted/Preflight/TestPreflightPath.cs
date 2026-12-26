// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Preflight;

public class TestPreflightPath {
    [Fact]
    public void Test() {
        var path = new PreflightPath();
        JavaAssertions.True(path.IsEmpty, null);
        JavaAssertions.Equal(0, path.Count, null);
        path.PushObject("a");
        JavaAssertions.Equal(1, path.Count, null);
        JavaAssertions.False(path.IsEmpty, null);
        var position = path.GetClosestTypePosition(typeof(string));
        JavaAssertions.Equal(0, position, null);
        path.PushObject(6);
        JavaAssertions.Equal(2, path.Count, null);
        position = path.GetClosestTypePosition(typeof(string));
        JavaAssertions.Equal(0, position, null);
        position = path.GetClosestTypePosition(typeof(int));
        JavaAssertions.Equal(1, position, null);
        path.PushObject("b");
        JavaAssertions.Equal(3, path.Count, null);
        position = path.GetClosestTypePosition(typeof(string));
        JavaAssertions.Equal(2, position, null);
        position = path.GetClosestTypePosition(typeof(int));
        JavaAssertions.Equal(1, position, null);
        int? i = path.GetPathElement<int>(position, typeof(int));
        JavaAssertions.Equal(6, i, null);
        var str = path.Peek();
        JavaAssertions.Equal(3, path.Count, null);
        JavaAssertions.Equal(typeof(string), str.GetType(), null);
        JavaAssertions.Equal("b", str, null);
        str = path.Pop();
        JavaAssertions.Equal(2, path.Count, null);
        JavaAssertions.Equal(typeof(string), str.GetType(), null);
        JavaAssertions.Equal("b", str, null);
        path.Clear();
        JavaAssertions.True(path.IsEmpty, null);
        JavaAssertions.Equal(0, path.Count, null);
    }

    [Fact]
    public void TestPush() {
        var path = new PreflightPath();
        JavaAssertions.True(path.PushObject("a"), null);
        JavaAssertions.False(path.PushObject((object)null), null);
    }
}
