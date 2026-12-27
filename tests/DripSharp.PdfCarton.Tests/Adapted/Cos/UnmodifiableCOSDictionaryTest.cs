// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Cos;

public class UnmodifiableCOSDictionaryTest {
    [Fact]
    public void TestUnmodifiableCOSDictionary() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        JavaAssertions.Throws<NotSupportedException>(unmodifiableCOSDictionary.Clear, null);
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.RemoveItem(COSName.A),
            null
        );
        var cosDictionary = new COSDictionary();
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.AddAll(cosDictionary),
            null
        );
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetFlag(COSName.A, 0, true),
            null
        );
        JavaAssertions.Throws<NotSupportedException>(
            () => ((ICOSUpdateInfo)unmodifiableCOSDictionary).IsNeedToBeUpdated = true,
            null
        );
    }

    [Fact]
    public void TestSetItem() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetItem(COSName.A, COSName.A),
            null
        );
        var standardEncoding = Encoding.GetInstance(COSName.StandardEncoding);
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetItem(COSName.A, standardEncoding),
            null
        );
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetItem("A", COSName.A),
            null
        );
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetItem("A", standardEncoding),
            null
        );
    }

    [Fact]
    public void TestSetBoolean() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetBoolean(COSName.A, true),
            null
        );
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetBoolean("A", true),
            null
        );
    }

    [Fact]
    public void TestSetName() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetName(COSName.A, "A"),
            null
        );
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetName("A", "A"),
            null
        );
    }

    [Fact]
    public void TestSetDate() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        DateTimeOffset? calendar = DateTimeOffset.Now;
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetDate(COSName.A, calendar),
            null
        );
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetDate("A", calendar),
            null
        );
    }

    [Fact]
    public void TestSetEmbeddedDate() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        DateTimeOffset? calendar = DateTimeOffset.Now;
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetEmbeddedDate(COSName.Params, COSName.A, calendar),
            null
        );
    }

    [Fact]
    public void TestSetString() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetString(COSName.A, "A"),
            null
        );
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetString("A", "A"),
            null
        );
    }

    [Fact]
    public void TestSetEmbeddedString() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetEmbeddedString(COSName.Params, COSName.A, "A"),
            null
        );
    }

    [Fact]
    public void TestSetInt() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetInt(COSName.A, 0),
            null
        );
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetInt("A", 0),
            null
        );
    }

    [Fact]
    public void TestSetEmbeddedInt() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetEmbeddedInt(COSName.Params, COSName.A, 0),
            null
        );
    }

    [Fact]
    public void TestSetLong() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetLong(COSName.A, 0),
            null
        );
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetLong("A", 0),
            null
        );
    }

    [Fact]
    public void TestSetFloat() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetFloat(COSName.A, 0),
            null
        );
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetFloat("A", 0),
            null
        );
    }
}
