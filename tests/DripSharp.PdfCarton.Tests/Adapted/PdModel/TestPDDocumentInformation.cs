// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel;

public class TestPDDocumentInformation {
    [Fact]
    public void TestMetadataExtraction() {
        using (var doc = Loader.LoadPDF(
            Support.TestFile(Support.TestPath("pdfbox", "src/test/resources/input/hello3.pdf"))
        )) {
            var info = doc.DocumentInformation;
            JavaAssertions.Equal("Brian Carrier", info.Author, "Wrong author");
            JavaAssertions.NotNull(info.CreationDate, "Wrong creationDate");
            JavaAssertions.Equal("Acrobat PDFMaker 8.1 for Word", info.Creator, "Wrong creator");
            JavaAssertions.Null(info.Keywords, "Wrong keywords");
            JavaAssertions.NotNull(info.ModificationDate, "Wrong modificationDate");
            JavaAssertions.Equal(
                "Acrobat Distiller 8.1.0 (Windows)",
                info.Producer,
                "Wrong producer"
            );
            JavaAssertions.Null(info.Subject, "Wrong subject");
            JavaAssertions.Null(info.Trapped, "Wrong trapped");
            var expectedMetadataKeys = JavaCompat.AsList(
                "CreationDate",
                "Author",
                "Creator",
                "Producer",
                "ModDate",
                "Company",
                "SourceModified",
                "Title"
            );
            JavaAssertions.Equal(
                expectedMetadataKeys.Count,
                info.MetadataKeys.Count,
                "Wrong metadata key count"
            );
            JavaCompat.ForEach(
                expectedMetadataKeys,
                (key) => JavaAssertions.True(
                    info.MetadataKeys.Contains(key),
                    Support.TestPath("pdfbox", $"Missing metadata key:{key}")
                )
            );
            JavaAssertions.Equal(
                "Basis Technology Corp.",
                info.GetCustomMetadataValue("Company"),
                "Wrong company"
            );
            JavaAssertions.Equal(
                "D:20080819181502",
                info.GetCustomMetadataValue("SourceModified"),
                "Wrong sourceModified"
            );
        }
    }

    [Fact]
    public void TestPDFBox3068() {
        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPDDocumentInformation),
                    Support.TestPath("pdfbox", "PDFBOX-3068.pdf")
                )
            )
        )) {
            var documentInformation = doc.DocumentInformation;
            JavaAssertions.Equal("Title", documentInformation.Title, null);
        }
    }
}
