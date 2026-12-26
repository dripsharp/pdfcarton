// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Xmp.Types;

public class TestAbstractStructuredType {
    public class MyStructuredType : AbstractStructuredType {
        [PropertyType(XmpType.Text, Cardinality.Simple)]
        public const string MytextKey = "my-text";

        [PropertyType(XmpType.Date, Cardinality.Simple)]
        public const string MydateKey = "my-date";

        internal MyStructuredType(XMPMetadata metadata, string namespaceURI, string fieldPrefix)
            : base(
                metadata,
                Support.TestPath("xmpbox", namespaceURI),
                Support.TestPath("xmpbox", fieldPrefix),
                "structuredPN") { }
    }

    internal readonly XMPMetadata xmp = XMPMetadata.CreateXMPMetadata();

    public const string MyNs = "http://www.apache.org/test#";

    public const string MyPrefix = "test";

    protected internal readonly MyStructuredType St;

    [Fact]
    public void Validate() {
        JavaAssertions.Equal(MyNs, this.St.Namespace, null);
        JavaAssertions.Equal(MyPrefix, this.St.Prefix, null);
        JavaAssertions.Equal(MyPrefix, this.St.Prefix, null);
    }

    [Fact]
    public void TestNonExistingProperty() {
        JavaAssertions.Null(this.St.GetProperty("NOT_EXISTING"), null);
    }

    [Fact]
    public void TestNotValuatedPropertyProperty() {
        JavaAssertions.Null(
            this.St.GetProperty(Support.TestPath("xmpbox", MyStructuredType.MytextKey)),
            null
        );
    }

    [Fact]
    public void TestValuatedTextProperty() {
        string s = "my value";
        this.St.AddSimpleProperty(Support.TestPath("xmpbox", MyStructuredType.MytextKey), s);
        JavaAssertions.Equal(
            s,
            this.St.GetPropertyValueAsString(
                Support.TestPath("xmpbox", MyStructuredType.MytextKey)
            ),
            null
        );
        JavaAssertions.Null(
            this.St.GetPropertyValueAsString(
                Support.TestPath("xmpbox", MyStructuredType.MydateKey)
            ),
            null
        );
        JavaAssertions.NotNull(
            this.St.GetProperty(Support.TestPath("xmpbox", MyStructuredType.MytextKey)),
            null
        );
    }

    [Fact]
    public void TestValuatedDateProperty() {
        DateTimeOffset? c = DateTimeOffset.Now;
        this.St.AddSimpleProperty(Support.TestPath("xmpbox", MyStructuredType.MydateKey), c);
        JavaAssertions.Equal(
            c,
            this.St.GetDatePropertyAsCalendar(
                Support.TestPath("xmpbox", MyStructuredType.MydateKey)
            ),
            null
        );
        JavaAssertions.Null(
            this.St.GetDatePropertyAsCalendar(
                Support.TestPath("xmpbox", MyStructuredType.MytextKey)
            ),
            null
        );
        JavaAssertions.NotNull(
            this.St.GetProperty(Support.TestPath("xmpbox", MyStructuredType.MydateKey)),
            null
        );
    }

    public TestAbstractStructuredType() {
        this.St = new MyStructuredType(
            this.xmp,
            Support.TestPath("xmpbox", MyNs),
            Support.TestPath("xmpbox", MyPrefix)
        );
    }
}
