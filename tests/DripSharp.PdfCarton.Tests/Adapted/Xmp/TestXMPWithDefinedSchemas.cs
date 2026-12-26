// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Xmp;

public class TestXMPWithDefinedSchemas {
    internal static IEnumerable<string> InitializeParameters() {
        return JavaCompat.StreamOf(
            "/validxmp/override_ns.rdf",
            "/validxmp/ghost2.xmp",
            "/validxmp/history2.rdf",
            "/validxmp/Notepad++_A1b.xmp",
            "/validxmp/metadata.rdf",
            "/validxmp/PDFBOX-6099.xmp"
        );
    }

    [Theory]
    [MemberData(nameof(MainData))]
    public void Main(string path) {
        using (var @is =
            Support.ResourceStream(((object)this).GetType(), Support.TestPath("xmpbox", path))
        ) {
            var builder = new DomXmpParser();
            var rxmp = builder.Parse(@is);
            JavaAssertions.False(rxmp.AllSchemas.Count == 0, null);
        }
    }

    public static IEnumerable<object[]> MainData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] { Support.TheoryArgument<string>(row[0]) };
        }
    }
}
