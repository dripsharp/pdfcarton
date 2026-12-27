// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Xmp.Types;

public class AttributeTest {
    [Fact]
    public void TestAtt() {
        string nsUri = "nsUri";
        string localName = "localName";
        string value = "value";
        var att = new Attribute(
            Support.TestPath("xmpbox", nsUri),
            Support.TestPath("xmpbox", localName),
            Support.TestPath("xmpbox", value)
        );
        JavaAssertions.Equal(nsUri, att.Namespace, null);
        JavaAssertions.Equal(localName, att.Name, null);
        JavaAssertions.Equal(value, att.Value, null);
        string nsUri2 = "nsUri2";
        string localName2 = "localName2";
        string value2 = "value2";
        att.SetNsURI(Support.TestPath("xmpbox", nsUri2));
        att.Name = Support.TestPath("xmpbox", localName2);
        att.Value = Support.TestPath("xmpbox", value2);
        JavaAssertions.Equal(nsUri2, att.Namespace, null);
        JavaAssertions.Equal(localName2, att.Name, null);
        JavaAssertions.Equal(value2, att.Value, null);
    }

    [Fact]
    public void TestAttWithoutPrefix() {
        string nsUri = "nsUri";
        string localName = "localName";
        string value = "value";
        var att = new Attribute(
            Support.TestPath("xmpbox", nsUri),
            Support.TestPath("xmpbox", localName),
            Support.TestPath("xmpbox", value)
        );
        JavaAssertions.Equal(nsUri, att.Namespace, null);
        JavaAssertions.Equal(localName, att.Name, null);
        att = new Attribute(
            Support.TestPath("xmpbox", nsUri),
            Support.TestPath("xmpbox", localName),
            Support.TestPath("xmpbox", value)
        );
        JavaAssertions.Equal(nsUri, att.Namespace, null);
        JavaAssertions.Equal(localName, att.Name, null);
    }
}
