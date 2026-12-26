// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp.Types;

public class TestAbstractStructuredType {
    public class MyStructuredType : AbstractStructuredType {
        [PropertyType("Text", "Simple")]
        public const string MytextKey = "my-text";

        [PropertyType("Date", "Simple")]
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

    internal virtual void Validate() {
        JavaAssertions.Equal(MyNs, this.St.Namespace, null);
        JavaAssertions.Equal(MyPrefix, this.St.Prefix, null);
        JavaAssertions.Equal(MyPrefix, this.St.Prefix, null);
    }

    internal virtual void TestNonExistingProperty() {
        JavaAssertions.Null(this.St.GetProperty("NOT_EXISTING"), null);
    }

    internal virtual void TestNotValuatedPropertyProperty() {
        JavaAssertions.Null(
            this.St.GetProperty(Support.TestPath("xmpbox", MyStructuredType.MytextKey)),
            null
        );
    }

    internal virtual void TestValuatedTextProperty() {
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

    internal virtual void TestValuatedDateProperty() {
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

    [Xunit.Fact]
    public void __Upstream_0125417339_6c2d0ec0ca7c5818() {
        try {
            TestNonExistingProperty();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0286764145_1779d3c7c070f4af() {
        try {
            TestNotValuatedPropertyProperty();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2297067003_e4ffcd2b74a40329() {
        try {
            TestValuatedDateProperty();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3636452474_fd8c6c49503b71e9() {
        try {
            TestValuatedTextProperty();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0726210838_5848c22cbd312611() {
        try {
            Validate();
        } finally { }
    }

    public TestAbstractStructuredType() {
        this.St = new MyStructuredType(
            this.xmp,
            Support.TestPath("xmpbox", MyNs),
            Support.TestPath("xmpbox", MyPrefix)
        );
    }
}
