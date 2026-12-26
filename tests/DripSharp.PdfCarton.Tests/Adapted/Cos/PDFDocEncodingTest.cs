// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Cos;

public class PDFDocEncodingTest {
    internal static readonly IList<string> deviations;

    static PDFDocEncodingTest() {
        deviations = new List<string>();
        {
            deviations.Add(JavaCompat.StringValueOf('\u02D8'));
            deviations.Add(JavaCompat.StringValueOf('\u02C7'));
            deviations.Add(JavaCompat.StringValueOf('\u02C6'));
            deviations.Add(JavaCompat.StringValueOf('\u02D9'));
            deviations.Add(JavaCompat.StringValueOf('\u02DD'));
            deviations.Add(JavaCompat.StringValueOf('\u02DB'));
            deviations.Add(JavaCompat.StringValueOf('\u02DA'));
            deviations.Add(JavaCompat.StringValueOf('\u02DC'));
            deviations.Add(JavaCompat.StringValueOf('\u2022'));
            deviations.Add(JavaCompat.StringValueOf('\u2020'));
            deviations.Add(JavaCompat.StringValueOf('\u2021'));
            deviations.Add(JavaCompat.StringValueOf('\u2026'));
            deviations.Add(JavaCompat.StringValueOf('\u2014'));
            deviations.Add(JavaCompat.StringValueOf('\u2013'));
            deviations.Add(JavaCompat.StringValueOf('\u0192'));
            deviations.Add(JavaCompat.StringValueOf('\u2044'));
            deviations.Add(JavaCompat.StringValueOf('\u2039'));
            deviations.Add(JavaCompat.StringValueOf('\u203A'));
            deviations.Add(JavaCompat.StringValueOf('\u2212'));
            deviations.Add(JavaCompat.StringValueOf('\u2030'));
            deviations.Add(JavaCompat.StringValueOf('\u201E'));
            deviations.Add(JavaCompat.StringValueOf('\u201C'));
            deviations.Add(JavaCompat.StringValueOf('\u201D'));
            deviations.Add(JavaCompat.StringValueOf('\u2018'));
            deviations.Add(JavaCompat.StringValueOf('\u2019'));
            deviations.Add(JavaCompat.StringValueOf('\u201A'));
            deviations.Add(JavaCompat.StringValueOf('\u2122'));
            deviations.Add(JavaCompat.StringValueOf('\uFB01'));
            deviations.Add(JavaCompat.StringValueOf('\uFB02'));
            deviations.Add(JavaCompat.StringValueOf('\u0141'));
            deviations.Add(JavaCompat.StringValueOf('\u0152'));
            deviations.Add(JavaCompat.StringValueOf('\u0160'));
            deviations.Add(JavaCompat.StringValueOf('\u0178'));
            deviations.Add(JavaCompat.StringValueOf('\u017D'));
            deviations.Add(JavaCompat.StringValueOf('\u0131'));
            deviations.Add(JavaCompat.StringValueOf('\u0142'));
            deviations.Add(JavaCompat.StringValueOf('\u0153'));
            deviations.Add(JavaCompat.StringValueOf('\u0161'));
            deviations.Add(JavaCompat.StringValueOf('\u017E'));
            deviations.Add(JavaCompat.StringValueOf('\u20AC'));
        }
    }

    internal virtual void TestDeviations() {
        JavaCompat.ForEach(
            deviations,
            (deviation) => {
                var cosString = new COSString(Support.TestPath("pdfbox", deviation));
                JavaAssertions.Equal(cosString.String, deviation, null);
            }
        );
    }

    internal virtual void TestPDFBox3864() {
        for (int i = 0; i < 256; i++) {
            var hex = JavaCompat.JavaStringFormat("FEFF%04X", i);
            var cs1 = COSString.ParseHex(Support.TestPath("pdfbox", hex));
            var cs2 = new COSString(Support.TestPath("pdfbox", cs1.String));
            JavaAssertions.Equal(cs1, cs2, null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_2171874884_e7819a5a296abd68() {
        try {
            TestDeviations();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724551438_4b0ff6401e41acb5() {
        try {
            TestPDFBox3864();
        } finally { }
    }
}
