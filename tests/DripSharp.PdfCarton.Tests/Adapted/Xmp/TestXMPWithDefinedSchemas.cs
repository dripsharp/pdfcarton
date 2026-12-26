// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;
using DripSharp.Testing;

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

    internal virtual void Main(string path) {
        using (var @is =
            Support.ResourceStream(((object)this).GetType(), Support.TestPath("xmpbox", path))
        ) {
            var builder = new DomXmpParser();
            var rxmp = builder.Parse(@is);
            JavaAssertions.False(rxmp.AllSchemas.Count == 0, null);
        }
    }

    public static IEnumerable<object[]> __Data_6c42939554f6a5bd() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] { Support.TheoryArgument<string>(row[0]) };
        }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_6c42939554f6a5bd))]
    public void __Upstream_2150827449_f696888c0556024d(string path) {
        try {
            Main(path);
        } finally { }
    }
}
