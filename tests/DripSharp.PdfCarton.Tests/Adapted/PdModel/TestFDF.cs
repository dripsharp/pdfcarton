// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel;

public class TestFDF {
    internal virtual void TestLoad2() {
        CheckFields(Support.TestPath("pdfbox", "/org/apache/pdfbox/pdfparser/withcatalog.fdf"));
        CheckFields(Support.TestPath("pdfbox", "/org/apache/pdfbox/pdfparser/nocatalog.fdf"));
    }

    internal virtual void TestPDFBox5894() {
        using (var fdf = Loader.LoadFDF(
            Support.TestFile(Support.TestPath("pdfbox", "target/pdfs/PDFBOX-5894.fdf"))
        )) {
            var objectsByType = fdf.Document.GetObjectsByType(COSName.Annot);
            JavaAssertions.Equal(4, objectsByType.Count, null);
            foreach (var obj in objectsByType) {
                var @base = obj.GetObject();
                JavaAssertions.Equal(
                    COSName.Annot,
                    ((COSDictionary)@base).GetDictionaryObject(COSName.Type),
                    null
                );
            }
        }
    }

    void CheckFields(string name) {
        using (var fdf = Loader.LoadFDF(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(typeof(TestFDF), Support.TestPath("pdfbox", name))
            )
        )) {
            fdf.SaveXFDF(
                new StreamWriter(new JavaByteArrayOutputStream(), Encoding.UTF8, 1024, false)
            );
            var fields = fdf.Catalog.FDF.Fields;
            JavaAssertions.Equal(2, fields.Count, null);
            JavaAssertions.Equal("Field1", fields[0].PartialFieldName, null);
            JavaAssertions.Equal("Field2", fields[1].PartialFieldName, null);
            JavaAssertions.Equal("Test1", fields[0].Value, null);
            JavaAssertions.Equal("Test2", fields[1].Value, null);
            using (var pdf = Loader.LoadPDF(
                JavaCompat.NewJavaFile(
                    Support.ResourceUri(
                        typeof(TestFDF),
                        Support.TestPath(
                            "pdfbox",
                            "/org/apache/pdfbox/pdfparser/SimpleForm2Fields.pdf"
                        )
                    )
                )
            )) {
                var acroForm = pdf.DocumentCatalog.AcroForm;
                acroForm.ImportFDF(fdf);
                JavaAssertions.Equal("Test1", acroForm.GetField("Field1").ValueAsString, null);
                JavaAssertions.Equal("Test2", acroForm.GetField("Field2").ValueAsString, null);
            }
        }
    }

    [Xunit.Fact]
    public void __Upstream_0949661338_c35e7bd329b2edc7() {
        try {
            TestLoad2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724611113_e3ae5e885cc81e41() {
        try {
            TestPDFBox5894();
        } finally { }
    }
}
