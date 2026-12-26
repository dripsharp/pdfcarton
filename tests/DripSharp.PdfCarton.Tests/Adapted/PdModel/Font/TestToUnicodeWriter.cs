// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Font;

public class TestToUnicodeWriter {
    internal virtual void TestCMapLigatures() {
        var toUnicodeWriter = new ToUnicodeWriter();
        toUnicodeWriter.Add(1024, "a");
        toUnicodeWriter.Add(1025, "b");
        toUnicodeWriter.Add(1026, "ff");
        toUnicodeWriter.Add(1027, "fi");
        toUnicodeWriter.Add(1028, "ffl");
        var baos = new JavaByteArrayOutputStream();
        toUnicodeWriter.WriteTo(baos);
        var output = JavaCompat.MemoryStreamToString(baos, "ISO-8859-1");
        JavaAssertions.True(output.Contains("4 beginbfrange"), null);
        JavaAssertions.True(output.Contains("<0402> <0402> <00660066>"), null);
        JavaAssertions.True(output.Contains("<0403> <0403> <00660069>"), null);
        JavaAssertions.True(output.Contains("<0404> <0404> <00660066006C>"), null);
    }

    internal virtual void TestCMapCIDOverflow() {
        var toUnicodeWriter = new ToUnicodeWriter();
        toUnicodeWriter.Add(1023, "6");
        toUnicodeWriter.Add(1024, "7");
        var baos = new JavaByteArrayOutputStream();
        toUnicodeWriter.WriteTo(baos);
        var output = JavaCompat.MemoryStreamToString(baos, "ISO-8859-1");
        JavaAssertions.True(output.Contains("2 beginbfrange"), null);
        JavaAssertions.True(output.Contains("<03FF> <03FF> <0036>"), null);
        JavaAssertions.True(output.Contains("<0400> <0400> <0037>"), null);
    }

    internal virtual void TestCMapStringOverflow() {
        var toUnicodeWriter = new ToUnicodeWriter();
        var string1 = new StringBuilder();
        JavaCompat.AppendCodePoint(string1, 1279);
        var string2 = new StringBuilder();
        JavaCompat.AppendCodePoint(string2, 1280);
        toUnicodeWriter.Add(1023, Support.TestPath("pdfbox", string1.ToString()));
        toUnicodeWriter.Add(1024, Support.TestPath("pdfbox", string2.ToString()));
        var baos = new JavaByteArrayOutputStream();
        toUnicodeWriter.WriteTo(baos);
        var output = JavaCompat.MemoryStreamToString(baos, "ISO-8859-1");
        JavaAssertions.True(output.Contains("2 beginbfrange"), null);
        JavaAssertions.True(output.Contains("<03FF> <03FF> <04FF>"), null);
        JavaAssertions.True(output.Contains("<0400> <0400> <0500>"), null);
    }

    internal virtual void TestCMapSurrogates() {
        var toUnicodeWriter = new ToUnicodeWriter();
        toUnicodeWriter.Add(
            768,
            Support.TestPath("pdfbox", JavaCompat.NewString(new int[] { 194676 }, 0, 1))
        );
        toUnicodeWriter.Add(
            769,
            Support.TestPath("pdfbox", JavaCompat.NewString(new int[] { 194678 }, 0, 1))
        );
        toUnicodeWriter.Add(
            772,
            Support.TestPath("pdfbox", JavaCompat.NewString(new int[] { 194692 }, 0, 1))
        );
        toUnicodeWriter.Add(
            773,
            Support.TestPath("pdfbox", JavaCompat.NewString(new int[] { 194693 }, 0, 1))
        );
        toUnicodeWriter.Add(
            774,
            Support.TestPath("pdfbox", JavaCompat.NewString(new int[] { 194694 }, 0, 1))
        );
        var baos = new JavaByteArrayOutputStream();
        toUnicodeWriter.WriteTo(baos);
        var output = JavaCompat.MemoryStreamToString(baos, "ISO-8859-1");
        JavaAssertions.True(output.Contains("3 beginbfrange"), null);
        JavaAssertions.True(output.Contains("<0300> <0300> <D87EDC74>"), null);
        JavaAssertions.True(output.Contains("<0301> <0301> <D87EDC76>"), null);
        JavaAssertions.True(output.Contains("<0304> <0306> <D87EDC84>"), null);
    }

    internal virtual void TestAllowCIDToUnicodeRange() {
        JavaMapEntry<int, string> six = new JavaSimpleEntry<int, string>(1023, "6");
        JavaMapEntry<int, string> seven = new JavaSimpleEntry<int, string>(1024, "7");
        JavaMapEntry<int, string> eight = new JavaSimpleEntry<int, string>(1025, "8");
        JavaAssertions.False(
            ToUnicodeWriter.AllowCIDToUnicodeRange((JavaMapEntry<int, string>)null, seven),
            null
        );
        JavaAssertions.False(
            ToUnicodeWriter.AllowCIDToUnicodeRange(six, (JavaMapEntry<int, string>)null),
            null
        );
        JavaAssertions.False(ToUnicodeWriter.AllowCIDToUnicodeRange(six, seven), null);
        JavaAssertions.True(ToUnicodeWriter.AllowCIDToUnicodeRange(seven, eight), null);
    }

    internal virtual void TestAllowCodeRange() {
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(15, 7), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(255, 0), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(1023, 768), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(1025, 1024), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(65535, 0), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(0, 0), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(0, 15), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(0, 127), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(0, 255), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(7, 15), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(127, 255), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(255, 255), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(255, 256), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(511, 512), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(1023, 1024), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(2047, 2048), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(4095, 4096), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(8191, 8192), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(16383, 16384), null);
        JavaAssertions.False(ToUnicodeWriter.AllowCodeRange(32767, 32768), null);
        JavaAssertions.True(ToUnicodeWriter.AllowCodeRange(0, 1), null);
        JavaAssertions.True(ToUnicodeWriter.AllowCodeRange(1, 2), null);
        JavaAssertions.True(ToUnicodeWriter.AllowCodeRange(3, 4), null);
        JavaAssertions.True(ToUnicodeWriter.AllowCodeRange(7, 8), null);
        JavaAssertions.True(ToUnicodeWriter.AllowCodeRange(14, 15), null);
        JavaAssertions.True(ToUnicodeWriter.AllowCodeRange(31, 32), null);
        JavaAssertions.True(ToUnicodeWriter.AllowCodeRange(63, 64), null);
        JavaAssertions.True(ToUnicodeWriter.AllowCodeRange(127, 128), null);
        JavaAssertions.True(ToUnicodeWriter.AllowCodeRange(254, 255), null);
        JavaAssertions.True(ToUnicodeWriter.AllowCodeRange(1022, 1023), null);
        JavaAssertions.True(ToUnicodeWriter.AllowCodeRange(1024, 1025), null);
        JavaAssertions.True(ToUnicodeWriter.AllowCodeRange(65534, 65535), null);
    }

    internal virtual void TestAllowDestinationRange() {
        JavaAssertions.False(ToUnicodeWriter.AllowDestinationRange("", ""), null);
        JavaAssertions.False(ToUnicodeWriter.AllowDestinationRange("0", ""), null);
        JavaAssertions.False(ToUnicodeWriter.AllowDestinationRange("", "0"), null);
        JavaAssertions.False(ToUnicodeWriter.AllowDestinationRange("0", "A"), null);
        JavaAssertions.False(ToUnicodeWriter.AllowDestinationRange("A", "a"), null);
        JavaAssertions.False(ToUnicodeWriter.AllowDestinationRange("\u00FF", "\u0100"), null);
        JavaAssertions.True(ToUnicodeWriter.AllowDestinationRange(" ", "!"), null);
        JavaAssertions.True(ToUnicodeWriter.AllowDestinationRange("(", ")"), null);
        JavaAssertions.True(ToUnicodeWriter.AllowDestinationRange("0", "1"), null);
        JavaAssertions.True(ToUnicodeWriter.AllowDestinationRange("a", "b"), null);
        JavaAssertions.True(ToUnicodeWriter.AllowDestinationRange("A", "B"), null);
        JavaAssertions.True(ToUnicodeWriter.AllowDestinationRange("\u00C0", "\u00C1"), null);
        JavaAssertions.True(ToUnicodeWriter.AllowDestinationRange("\u00FE", "\u00FF"), null);
        JavaAssertions.False(ToUnicodeWriter.AllowDestinationRange("ff", "fi"), null);
    }

    internal virtual void TestAllowDestinationRangeSurrogates() {
        var endOfBMP = new StringBuilder();
        JavaCompat.AppendCodePoint(endOfBMP, 65535);
        var beyondBMP = new StringBuilder();
        JavaCompat.AppendCodePoint(beyondBMP, 65536);
        var cjk1 = new StringBuilder();
        JavaCompat.AppendCodePoint(cjk1, 194692);
        var cjk2 = new StringBuilder();
        JavaCompat.AppendCodePoint(cjk2, 194693);
        var cjk3 = new StringBuilder();
        JavaCompat.AppendCodePoint(cjk3, 194694);
        JavaAssertions.False(
            ToUnicodeWriter.AllowDestinationRange(
                Support.TestPath("pdfbox", endOfBMP.ToString()),
                Support.TestPath("pdfbox", beyondBMP.ToString())
            ),
            null
        );
        JavaAssertions.True(
            ToUnicodeWriter.AllowDestinationRange(
                Support.TestPath("pdfbox", cjk1.ToString()),
                Support.TestPath("pdfbox", cjk2.ToString())
            ),
            null
        );
        JavaAssertions.True(
            ToUnicodeWriter.AllowDestinationRange(
                Support.TestPath("pdfbox", cjk2.ToString()),
                Support.TestPath("pdfbox", cjk3.ToString())
            ),
            null
        );
        JavaAssertions.False(
            ToUnicodeWriter.AllowDestinationRange(
                Support.TestPath("pdfbox", cjk1.ToString()),
                Support.TestPath("pdfbox", cjk3.ToString())
            ),
            null
        );
    }

    [Xunit.Fact]
    public void __Upstream_1501988290_43e5ecd2b2218c2d() {
        try {
            TestAllowCIDToUnicodeRange();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4184674105_715f01461a728fd0() {
        try {
            TestAllowCodeRange();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2574486982_290a917f0a0d7162() {
        try {
            TestAllowDestinationRange();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1345294081_3832774d42cc47ff() {
        try {
            TestAllowDestinationRangeSurrogates();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0152021045_a735d958c0e1a1e8() {
        try {
            TestCMapCIDOverflow();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1569044573_0797b76fcfa04507() {
        try {
            TestCMapLigatures();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3105237438_15624095a5c72ae1() {
        try {
            TestCMapStringOverflow();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3842667686_d7f0c6032a689470() {
        try {
            TestCMapSurrogates();
        } finally { }
    }
}
