// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFFieldTest {
    internal virtual void TestCOSStringValue() {
        string testString = "Test value";
        var testCOSString = new COSString(Support.TestPath("pdfbox", testString));
        var field = new FDFField();
        field.SetValue(testCOSString);
        JavaAssertions.Equal(testCOSString, field.COSValue, null);
        JavaAssertions.Equal(testString, field.Value, null);
    }

    internal virtual void TestTextAsCOSStreamValue() {
        string testString = "Test value";
        var testBytes = JavaCompat.StringGetBytes(testString, JavaStandardCharsets.USASCII);
        var stream = CreateStream(testBytes, (COSBase)null);
        var field = new FDFField();
        field.SetValue(stream);
        JavaAssertions.Equal(testString, field.Value, null);
    }

    internal virtual void TestCOSNameValue() {
        string testString = "Yes";
        var testCOSSName = COSName.GetPDFName(Support.TestPath("pdfbox", testString));
        var field = new FDFField();
        field.SetValue(testCOSSName);
        JavaAssertions.Equal(testCOSSName, field.COSValue, null);
        JavaAssertions.Equal(testString, field.Value, null);
    }

    internal virtual void TestCOSArrayValue() {
        IList<string> testList = new List<string>();
        testList.Add("A");
        testList.Add("B");
        var testCOSArray = COSArray.OfCOSStrings(testList);
        var field = new FDFField();
        field.SetValue(testCOSArray);
        JavaAssertions.Equal(testCOSArray, field.COSValue, null);
        JavaAssertions.Equal(testList, field.Value, null);
    }

    COSStream CreateStream(byte[] testString, COSBase filters) {
        var stream = new COSStream();
        using (var output = stream.CreateOutputStream(filters)) {
            output.Write(testString, 0, testString.Length);
        }
        return stream;
    }

    [Xunit.Fact]
    public void __Upstream_0031294477_0feb3bb8980db47c() {
        try {
            TestCOSArrayValue();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2650881425_1ec668f790dcffb5() {
        try {
            TestCOSNameValue();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2952891659_ca7e0751ac8b33c8() {
        try {
            TestCOSStringValue();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2380719515_937f4c2d73e9a2d0() {
        try {
            TestTextAsCOSStreamValue();
        } finally { }
    }
}
