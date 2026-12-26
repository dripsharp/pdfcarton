// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp.Types;

public class TestSimpleMetadataProperties {
    readonly XMPMetadata parent = XMPMetadata.CreateXMPMetadata();

    internal virtual void TestBooleanBadTypeDetection() {
        JavaAssertions.Throws<ArgumentException>(
            () => {
                new BooleanType(this.parent, (string)null, "test", "boolean", "Not a Boolean");
            },
            null
        );
    }

    internal virtual void TestDateBadTypeDetection() {
        JavaAssertions.Throws<ArgumentException>(
            () => {
                new DateType(this.parent, (string)null, "test", "date", "Bad Date");
            },
            null
        );
        var date = new DateType(this.parent, (string)null, "test", "date", "");
        JavaAssertions.Throws<ArgumentException>(() => date.SetValue((object)null), null);
        JavaAssertions.Throws<ArgumentException>(() => date.SetValue(3), null);
    }

    internal virtual void TestIntegerBadTypeDetection() {
        JavaAssertions.Throws<ArgumentException>(
            () => {
                new IntegerType(this.parent, (string)null, "test", "integer", "Not an int");
            },
            null
        );
    }

    internal virtual void TestRealBadTypeDetection() {
        JavaAssertions.Throws<ArgumentException>(
            () => {
                new RealType(this.parent, (string)null, "test", "real", "Not a real");
            },
            null
        );
    }

    internal virtual void TestTextBadTypeDetection() {
        DateTimeOffset? calendar = DateTimeOffset.Now;
        JavaAssertions.Throws<ArgumentException>(
            () => {
                new TextType(this.parent, (string)null, "test", "text", calendar);
            },
            null
        );
    }

    internal virtual void TestElementAndObjectSynchronization() {
        bool boolv = true;
        DateTimeOffset? datev = DateTimeOffset.Now;
        int integerv = 1;
        var realv = JavaCompat.ParseFloat(Support.TestPath("xmpbox", "1.69"));
        string textv = "TEXTCONTENT";
        var @bool = this.parent.TypeMapping.CreateBoolean((string)null, "test", "boolean", boolv);
        var date = this.parent.TypeMapping.CreateDate((string)null, "test", "date", datev);
        var integer =
            this.parent.TypeMapping.CreateInteger((string)null, "test", "integer", integerv);
        var real = this.parent.TypeMapping.CreateReal((string)null, "test", "real", realv);
        var text = this.parent.TypeMapping.CreateText(
            (string)null,
            "test",
            "text",
            Support.TestPath("xmpbox", textv)
        );
        JavaAssertions.Equal(boolv, @bool.Value, null);
        JavaAssertions.Equal(datev, date.Value, null);
        JavaAssertions.Equal(integerv, integer.Value, null);
        JavaAssertions.Equal(realv, (float)real.Value, null, (float)0);
        JavaAssertions.Equal(textv, text.StringValue, null);
    }

    internal virtual void TestCreationFromString() {
        string boolv = "False";
        string datev = "2010-03-22T14:33:11+01:00";
        string integerv = "10";
        string realv = "1.92";
        string textv = "text";
        var @bool = new BooleanType(this.parent, (string)null, "test", "boolean", boolv);
        var date = new DateType(this.parent, (string)null, "test", "date", datev);
        var integer = new IntegerType(this.parent, (string)null, "test", "integer", integerv);
        var real = new RealType(this.parent, (string)null, "test", "real", realv);
        var text = new TextType(this.parent, (string)null, "test", "text", textv);
        JavaAssertions.Equal(boolv, @bool.StringValue, null);
        JavaAssertions.Equal(datev, date.StringValue, null);
        JavaAssertions.Equal(integerv, integer.StringValue, null);
        JavaAssertions.Equal(realv, real.StringValue, null);
        JavaAssertions.Equal(textv, text.StringValue, null);
    }

    internal virtual void TestObjectCreationWithNamespace() {
        string ns = "http://www.test.org/pdfa/";
        var @bool = this.parent.TypeMapping.CreateBoolean(
            Support.TestPath("xmpbox", ns),
            "test",
            "boolean",
            true
        );
        var date = this.parent.TypeMapping.CreateDate(
            Support.TestPath("xmpbox", ns),
            "test",
            "date",
            DateTimeOffset.Now
        );
        var integer = this.parent.TypeMapping.CreateInteger(
            Support.TestPath("xmpbox", ns),
            "test",
            "integer",
            1
        );
        var real = this.parent.TypeMapping.CreateReal(
            Support.TestPath("xmpbox", ns),
            "test",
            "real",
            (float)1.6D
        );
        var text = this.parent.TypeMapping.CreateText(
            Support.TestPath("xmpbox", ns),
            "test",
            "text",
            "TEST"
        );
        JavaAssertions.Equal(ns, @bool.Namespace, null);
        JavaAssertions.Equal(ns, date.Namespace, null);
        JavaAssertions.Equal(ns, integer.Namespace, null);
        JavaAssertions.Equal(ns, real.Namespace, null);
        JavaAssertions.Equal(ns, text.Namespace, null);
    }

    internal virtual void TestAttribute() {
        var integer = new IntegerType(this.parent, (string)null, "test", "integer", 1);
        var value = new Attribute(
            Support.TestPath("xmpbox", "http://www.test.org/test/"),
            "value1",
            "StringValue1"
        );
        var value2 = new Attribute(
            Support.TestPath("xmpbox", "http://www.test.org/test/"),
            "value2",
            "StringValue2"
        );
        integer.SetAttribute(value);
        JavaAssertions.Equal(
            value,
            integer.GetAttribute(Support.TestPath("xmpbox", value.Name)),
            null
        );
        JavaAssertions.True(
            integer.ContainsAttribute(Support.TestPath("xmpbox", value.Name)),
            null
        );
        integer.SetAttribute(value2);
        JavaAssertions.Equal(
            value2,
            integer.GetAttribute(Support.TestPath("xmpbox", value2.Name)),
            null
        );
        integer.RemoveAttribute(Support.TestPath("xmpbox", value2.Name));
        JavaAssertions.False(
            integer.ContainsAttribute(Support.TestPath("xmpbox", value2.Name)),
            null
        );
        var valueNS = new Attribute(
            Support.TestPath("xmpbox", "http://www.tefst2.org/test/"),
            "value2",
            Support.TestPath("xmpbox", "StringValue.2")
        );
        integer.SetAttribute(valueNS);
        var valueNS2 = new Attribute(
            Support.TestPath("xmpbox", "http://www.test2.org/test/"),
            "value2",
            "StringValueTwo"
        );
        integer.SetAttribute(valueNS2);
        var atts = integer.AllAttributes;
        JavaAssertions.False(atts.Contains(valueNS), null);
        JavaAssertions.True(atts.Contains(valueNS2), null);
    }

    [Xunit.Fact]
    public void __Upstream_2830273066_12819c66466f8198() {
        try {
            TestAttribute();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2473848764_46ea059e694ac716() {
        try {
            TestBooleanBadTypeDetection();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2287385804_e13f019269ffc9fd() {
        try {
            TestCreationFromString();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1426822118_e813094443fe972a() {
        try {
            TestDateBadTypeDetection();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2953585588_057cc31677cd25e4() {
        try {
            TestElementAndObjectSynchronization();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3994884306_5b7ed04e659d085c() {
        try {
            TestIntegerBadTypeDetection();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4086642853_0558798514de55a1() {
        try {
            TestObjectCreationWithNamespace();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3563068886_a716d090bf62d345() {
        try {
            TestRealBadTypeDetection();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3524135781_93fed16d043d9ef7() {
        try {
            TestTextBadTypeDetection();
        } finally { }
    }
}
