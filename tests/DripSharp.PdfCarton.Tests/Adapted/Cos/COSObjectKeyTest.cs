// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.MultiPdf;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Cos;

public class COSObjectKeyTest {
    internal virtual void TestInputValues() {
        JavaAssertions.Throws<ArgumentException>(() => new COSObjectKey(-1L, 0), null);
        JavaAssertions.Throws<ArgumentException>(() => new COSObjectKey(1L, -1), null);
    }

    internal virtual void CompareToInputNotNullOutputZero() {
        var objectUnderTest = new COSObjectKey(1L, 0);
        var other = new COSObjectKey(1L, 0);
        var retval = objectUnderTest.CompareTo(other);
        JavaAssertions.Equal(0, retval, null);
    }

    internal virtual void CompareToInputNotNullOutputNotNull() {
        var objectUnderTest = new COSObjectKey(1L, 0);
        var other = new COSObjectKey(9999999L, 0);
        var retvalNegative = objectUnderTest.CompareTo(other);
        var retvalPositive = other.CompareTo(objectUnderTest);
        JavaAssertions.Equal(-1, retvalNegative, null);
        JavaAssertions.Equal(1, retvalPositive, null);
    }

    internal virtual void TestEquals() {
        JavaAssertions.Equal(new COSObjectKey(100, 0), new COSObjectKey(100, 0), null);
        JavaAssertions.NotEqual(new COSObjectKey(100, 0), new COSObjectKey(101, 0), null);
    }

    internal virtual void TestInternalRepresentation() {
        var key = new COSObjectKey(100, 0);
        JavaAssertions.Equal((long)100, key.Number, null);
        JavaAssertions.Equal(0, key.Generation, null);
        key = new COSObjectKey(200, 4);
        JavaAssertions.Equal((long)200, key.Number, null);
        JavaAssertions.Equal(4, key.Generation, null);
        key = new COSObjectKey(200000, 0);
        JavaAssertions.Equal((long)200000, key.Number, null);
        JavaAssertions.Equal(0, key.Generation, null);
        key = new COSObjectKey(87654321, 123);
        JavaAssertions.Equal((long)87654321, key.Number, null);
        JavaAssertions.Equal(123, key.Generation, null);
    }

    internal virtual void TestSortingOrder() {
        var key40 = new COSObjectKey(4, 0);
        var key41 = new COSObjectKey(4, 1);
        var key50 = new COSObjectKey(5, 0);
        JavaAssertions.Equal(0, key40.CompareTo(key40), null);
        JavaAssertions.Equal(0, key41.CompareTo(key41), null);
        JavaAssertions.Equal(-1, key40.CompareTo(key41), null);
        JavaAssertions.Equal(-1, key40.CompareTo(key50), null);
        JavaAssertions.Equal(-1, key41.CompareTo(key50), null);
    }

    internal virtual void CheckHashCode() {
        JavaAssertions.Equal(
            new COSObjectKey(100, 0).GetHashCode(),
            new COSObjectKey(100, 0).GetHashCode(),
            null
        );
        JavaAssertions.NotEqual(
            new COSObjectKey(100, 0).GetHashCode(),
            new COSObjectKey(200, 0).GetHashCode(),
            null
        );
        JavaAssertions.NotEqual(
            new COSObjectKey(100, 0).GetHashCode(),
            new COSObjectKey(99, 1).GetHashCode(),
            null
        );
    }

    internal virtual void TestPDFBox5742() {
        var baos1 = new JavaByteArrayOutputStream();
        var baos2 = new JavaByteArrayOutputStream();
        Bitmap bim1orig;
        Bitmap bim2orig;
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", "target/pdfs"),
                Support.TestPath("pdfbox", "PDFBOX-5742.pdf")
            )
        )) {
            var renderer = new PDFRenderer(doc);
            bim1orig = renderer.RenderImage(0);
            bim2orig = renderer.RenderImage(1);
            var splitter = new Splitter();
            var splits = splitter.Split(doc);
            JavaAssertions.Equal(2, splits.Count, null);
            using (var doc1 = splits[0])
            using (var doc2 = splits[1]) {
                doc1.Save(baos1);
                doc2.Save(baos2);
            }
        }

        using (var doc1 = Loader.LoadPDF(baos1.ToArray()))
        using (var doc2 = Loader.LoadPDF(baos2.ToArray())) {
            JavaAssertions.Equal(1, doc1.NumberOfPages, null);
            JavaAssertions.Equal(1, doc2.NumberOfPages, null);
            var renderer1 = new PDFRenderer(doc1);
            var renderer2 = new PDFRenderer(doc2);
            var bim1new = renderer1.RenderImage(0);
            var bim2new = renderer2.RenderImage(0);
            ValidateXImage.CheckIdent(bim1orig, bim1new);
            ValidateXImage.CheckIdent(bim2orig, bim2new);
        }
    }

    [Xunit.Fact]
    public void __Upstream_0414870851_f30412dc496283a4() {
        try {
            CheckHashCode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2578868841_43ab294bcad116e1() {
        try {
            CompareToInputNotNullOutputNotNull();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3049629081_d98440224a86372a() {
        try {
            CompareToInputNotNullOutputZero();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3471735537_544d0c96d4870e40() {
        try {
            TestEquals();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1250203034_d4f17768df5da2b2() {
        try {
            TestInputValues();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1596929052_5696a30cbac20e9b() {
        try {
            TestInternalRepresentation();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724609995_c3e6fa3c642b66c7() {
        try {
            TestPDFBox5742();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3283968476_69b69ebfa3a84b72() {
        try {
            TestSortingOrder();
        } finally { }
    }
}
