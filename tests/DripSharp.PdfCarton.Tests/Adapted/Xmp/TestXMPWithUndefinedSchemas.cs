// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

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

    [Theory]
    [MemberData(nameof(MainData))]
    public void Main(string path, string @namespace, string propertyName, string propertyValue) {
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

    public static IEnumerable<object[]> MainData() {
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
}
