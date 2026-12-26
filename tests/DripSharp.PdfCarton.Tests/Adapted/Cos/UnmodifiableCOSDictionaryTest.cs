// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Cos;

public class UnmodifiableCOSDictionaryTest {
    internal virtual void TestUnmodifiableCOSDictionary() {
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

    internal virtual void TestSetItem() {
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

    internal virtual void TestSetBoolean() {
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

    internal virtual void TestSetName() {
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

    internal virtual void TestSetDate() {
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

    internal virtual void TestSetEmbeddedDate() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        DateTimeOffset? calendar = DateTimeOffset.Now;
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetEmbeddedDate(COSName.Params, COSName.A, calendar),
            null
        );
    }

    internal virtual void TestSetString() {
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

    internal virtual void TestSetEmbeddedString() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetEmbeddedString(COSName.Params, COSName.A, "A"),
            null
        );
    }

    internal virtual void TestSetInt() {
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

    internal virtual void TestSetEmbeddedInt() {
        var unmodifiableCOSDictionary = new COSDictionary().AsUnmodifiableDictionary();
        JavaAssertions.Throws<NotSupportedException>(
            () => unmodifiableCOSDictionary.SetEmbeddedInt(COSName.Params, COSName.A, 0),
            null
        );
    }

    internal virtual void TestSetLong() {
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

    internal virtual void TestSetFloat() {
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

    [Xunit.Fact]
    public void __Upstream_0176883608_e862db543f636ca0() {
        try {
            TestSetBoolean();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3739388478_b688b3b08b8eddc2() {
        try {
            TestSetDate();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1852519400_dab27b91e3fa617a() {
        try {
            TestSetEmbeddedDate();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2137973877_cac8b26f93fa8876() {
        try {
            TestSetEmbeddedInt();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2601614795_7216e7e68552457d() {
        try {
            TestSetEmbeddedString();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4254063052_ee39f608d799b979() {
        try {
            TestSetFloat();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3861408607_65fc66c5ada0a3c4() {
        try {
            TestSetInt();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3739555235_cda42010b550955b() {
        try {
            TestSetItem();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3739640076_7365be0117aeb8cc() {
        try {
            TestSetLong();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3739686171_f784745f02296860() {
        try {
            TestSetName();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3406599841_1f2a02dcb1231ace() {
        try {
            TestSetString();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4197954478_95aac2f4fe04f641() {
        try {
            TestUnmodifiableCOSDictionary();
        } finally { }
    }
}
