// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Reflection;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp.Types;

public class TestDerivedType {
    public const string Prefix = "myprefix";

    public const string Name = "myname";

    public const string Value = "myvalue";

    protected internal XMPMetadata Xmp = null;

    protected internal string Type = null;

    protected internal Type Clz = null;

    protected internal ConstructorInfo Constructor = null;

    internal virtual void Before() {
        this.Xmp = XMPMetadata.CreateXMPMetadata();
    }

    static IEnumerable<object[]> InitializeParameters() {
        return JavaCompat.StreamOf(
            new object[] { typeof(AgentNameType), "AgentName" },
            new object[] { typeof(ChoiceType), "Choice" },
            new object[] { typeof(GUIDType), "GUID" },
            new object[] { typeof(LocaleType), "Locale" },
            new object[] { typeof(MIMEType), "MIME" },
            new object[] { typeof(PartType), "Part" },
            new object[] { typeof(ProperNameType), "ProperName" },
            new object[] { typeof(RenditionClassType), "RenditionClass" },
            new object[] { typeof(URIType), "URI" },
            new object[] { typeof(URLType), "URL" },
            new object[] { typeof(XPathType), "XPath" }
        );
    }

    protected internal virtual TextType Instanciate(
        XMPMetadata metadata,
        string namespaceURI,
        string prefix,
        string propertyName,
        object value
    ) {
        var initargs = new object[] { metadata, namespaceURI, prefix, propertyName, value };
        return JavaCompat.ConstructorInvoke<TextType>(this.Constructor, initargs);
    }

    internal virtual void Test1(Type clz, string type) {
        this.Constructor = JavaCompat.ClassGetDeclaredConstructor(
            clz,
            typeof(XMPMetadata),
            typeof(string),
            typeof(string),
            typeof(string),
            typeof(object)
        );
        var element = Instanciate(
            this.Xmp,
            (string)null,
            Support.TestPath("xmpbox", Prefix),
            Support.TestPath("xmpbox", Name),
            Value
        );
        JavaAssertions.Null(element.Namespace, null);
        JavaAssertions.True(element.Value is string, null);
        JavaAssertions.Equal(Value, element.Value, null);
    }

    public static IEnumerable<object[]> __Data_a6844f8ada0a8b25() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<Type>(row[0]),
                Support.TheoryArgument<string>(row[1]),
            };
        }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_a6844f8ada0a8b25))]
    public void __Upstream_2257735135_beb035c8195efe61(Type clz, string type) {
        Before();
        try {
            Test1(clz, type);
        } finally { }
    }
}
