// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Fixup;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Cos;

public class TestCOSName {
    static readonly JavaFile TARGETPDFDIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/pdfs"));

    internal virtual void PDFBox4076() {
        string special = "\u4E2D\u56FD\u4F60\u597D!";
        var baos = new JavaByteArrayOutputStream();
        using (var document = new PDDocument()) {
            var page = new PDPage();
            document.AddPage(page);
            document.DocumentCatalog.COSObject.SetString(
                COSName.GetPDFName(Support.TestPath("pdfbox", special)),
                Support.TestPath("pdfbox", special)
            );
            document.Save(baos);
        }

        using (var document = Loader.LoadPDF(baos.ToArray())) {
            var catalogDict = document.DocumentCatalog.COSObject;
            JavaAssertions.True(catalogDict.ContainsKey(Support.TestPath("pdfbox", special)), null);
            JavaAssertions.Equal(
                special,
                catalogDict.GetString(Support.TestPath("pdfbox", special)),
                null
            );
        }
    }

    internal virtual void PDFBox6178() {
        var baos = new JavaByteArrayOutputStream();
        using (var document = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "PDFBOX-6178.pdf"))
        )) {
            var field =
                document.DocumentCatalog.GetAcroForm((IPDDocumentFixup)null).GetField("Geschlecht");
            field.SetValue("m\u00E4nnlich");
            JavaCompat.ForEach(
                field.Widgets[0].Appearance.NormalAppearance.COSObject.KeySet(),
                (k) => {
                    try {
                        k.WritePDF(baos);
                    } catch (IOException) { }
                }
            );
            var writtenKeys = JavaCompat.NewString(baos.ToArray(), Support.EncodingByName("UTF-8"));
            JavaAssertions.True(
                writtenKeys.Contains("/m#E4nnlich"),
                Support.TestPath("pdfbox", "Output should be /m#e4nnlich (with 0xE4 as hex escape)")
            );
        }
    }

    internal virtual void NameWithASCII_NUL() {
        var baos = new JavaByteArrayOutputStream();
        using (var document = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-6178-1.pdf")
            )
        )) {
            var field =
                document.DocumentCatalog.GetAcroForm((IPDDocumentFixup)null).GetField("Geschlecht");
            JavaCompat.ForEach(
                field.Widgets[0].Appearance.NormalAppearance.COSObject.KeySet(),
                (k) => {
                    try {
                        k.WritePDF(baos);
                    } catch (IOException) { }
                }
            );
            var writtenKeys = JavaCompat.NewString(baos.ToArray(), Support.EncodingByName("UTF-8"));
            JavaAssertions.True(
                writtenKeys.Contains("/m#00nnlich"),
                Support.TestPath("pdfbox", "Output should be /m#00nnlich (with 0xE4 as hex escape)")
            );
        }
    }

    [Xunit.Fact]
    public void __Upstream_2201260646_9b55e498b0b807d3() {
        try {
            NameWithASCII_NUL();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0137081204_e2df5f6375fce32a() {
        try {
            PDFBox4076();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0137141749_bd4989541d527e82() {
        try {
            PDFBox6178();
        } finally { }
    }
}
