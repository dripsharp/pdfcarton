// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFFieldTest {
    [Fact]
    public void TestCOSStringValue() {
        string testString = "Test value";
        var testCOSString = new COSString(Support.TestPath("pdfbox", testString));
        var field = new FDFField();
        field.SetValue(testCOSString);
        JavaAssertions.Equal(testCOSString, field.COSValue, null);
        JavaAssertions.Equal(testString, field.Value, null);
    }

    [Fact]
    public void TestTextAsCOSStreamValue() {
        string testString = "Test value";
        var testBytes = JavaCompat.StringGetBytes(testString, JavaStandardCharsets.USASCII);
        var stream = CreateStream(testBytes, (COSBase)null);
        var field = new FDFField();
        field.SetValue(stream);
        JavaAssertions.Equal(testString, field.Value, null);
    }

    [Fact]
    public void TestCOSNameValue() {
        string testString = "Yes";
        var testCOSSName = COSName.GetPDFName(Support.TestPath("pdfbox", testString));
        var field = new FDFField();
        field.SetValue(testCOSSName);
        JavaAssertions.Equal(testCOSSName, field.COSValue, null);
        JavaAssertions.Equal(testString, field.Value, null);
    }

    [Fact]
    public void TestCOSArrayValue() {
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
}
