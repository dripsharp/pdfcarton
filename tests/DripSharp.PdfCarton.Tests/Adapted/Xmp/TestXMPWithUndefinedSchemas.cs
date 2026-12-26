// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp;

public class TestXMPWithUndefinedSchemas {
    internal static IEnumerable<object[]> InitializeParameters() {
        return JavaCompat.Stream(
            JavaCompat.StreamOf<object[]>(new object[] {
                "/undefinedxmp/prism.xmp",
                "http://prismstandard.org/namespaces/basic/2.0/",
                "aggregationType",
                "journal",
            })
        );
    }

    internal virtual void Main(
        string path,
        string @namespace,
        string propertyName,
        string propertyValue
    ) {
        var builder = new DomXmpParser();
        builder.IsStrictParsing = false;
        XMPMetadata rxmp;
        using (var @is =
            Support.ResourceStream(((object)this).GetType(), Support.TestPath("xmpbox", path))
        ) {
            rxmp = builder.Parse(@is);
        }
        JavaAssertions.False(rxmp.AllSchemas.Count == 0, "There should be a least one schema");
        JavaAssertions.NotNull(
            rxmp.GetSchema(Support.TestPath("xmpbox", @namespace)),
            Support.TestPath("xmpbox", $"The schema for {{{@namespace}}} should be available")
        );
        JavaAssertions.NotNull(
            rxmp.GetSchema(Support.TestPath("xmpbox", @namespace))
                .GetProperty(Support.TestPath("xmpbox", propertyName)),
            Support.TestPath(
                "xmpbox",
                $"The schema for {{{@namespace}}} should have a property {{{propertyName}}} "
            )
        );
        JavaAssertions.Equal(
            rxmp.GetSchema(Support.TestPath("xmpbox", @namespace))
                .GetProperty(Support.TestPath("xmpbox", propertyName))
                .PropertyName,
            propertyName,
            Support.TestPath(
                "xmpbox",
                $"The schema for {{{@namespace}}} should have a property {{{propertyName}}} "
            )
        );
        JavaAssertions.Equal(
            rxmp.GetSchema(Support.TestPath("xmpbox", @namespace))
                .GetUnqualifiedTextPropertyValue(Support.TestPath("xmpbox", propertyName)),
            propertyValue,
            Support.TestPath(
                "xmpbox",
                $"The property {{{propertyName}}} should have a value of {{{propertyValue}}}"
            )
        );
    }

    public static IEnumerable<object[]> __Data_0027e67377d2e607() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<string>(row[1]),
                Support.TheoryArgument<string>(row[2]),
                Support.TheoryArgument<string>(row[3]),
            };
        }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_0027e67377d2e607))]
    public void __Upstream_2150827449_b12f06de62e0acfb(
        string path,
        string @namespace,
        string propertyName,
        string propertyValue
    ) {
        try {
            Main(path, @namespace, propertyName, propertyValue);
        } finally { }
    }
}
