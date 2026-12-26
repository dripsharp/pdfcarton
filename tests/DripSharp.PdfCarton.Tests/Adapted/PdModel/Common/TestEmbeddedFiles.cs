// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Common;

public class TestEmbeddedFiles {
    internal virtual void TestNullEmbeddedFile() {
        PDEmbeddedFile embeddedFile = null;
        bool ok = false;
        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestEmbeddedFiles),
                    Support.TestPath("pdfbox", "null_PDComplexFileSpecification.pdf")
                )
            )
        )) {
            var catalog = doc.DocumentCatalog;
            var names = catalog.Names;
            JavaAssertions.Equal(2, names.EmbeddedFiles.Names.Count, "expected two files");
            var embeddedFiles = names.EmbeddedFiles;
            var spec = JavaCompat.MapGet(embeddedFiles.Names, "non-existent-file.docx");
            if (spec != null) {
                embeddedFile = spec.EmbeddedFile;
                ok = true;
            }
            spec = JavaCompat.MapGet(embeddedFiles.Names, "My first attachment");
            JavaAssertions.NotNull(spec, "one attachment actually exists");
            JavaAssertions.Equal(17660, spec.EmbeddedFile.Length, "existing file length");
            spec = JavaCompat.MapGet(embeddedFiles.Names, "non-existent-file.docx");
            JavaAssertions.NotNull(spec, null);
            JavaAssertions.Null(spec.File, null);
            JavaAssertions.Null(spec.EmbeddedFile, null);
        }
        JavaAssertions.True(ok, "Was able to get file without exception");
        JavaAssertions.Null(embeddedFile, "EmbeddedFile was correctly null");
    }

    internal virtual void TestOSSpecificAttachments() {
        PDEmbeddedFile nonOSFile = null;
        PDEmbeddedFile macFile = null;
        PDEmbeddedFile dosFile = null;
        PDEmbeddedFile unixFile = null;

        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestEmbeddedFiles),
                    Support.TestPath("pdfbox", "testPDF_multiFormatEmbFiles.pdf")
                )
            )
        )) {
            var catalog = doc.DocumentCatalog;
            var names = catalog.Names;
            var treeNode = names.EmbeddedFiles;
            var kids = treeNode.Kids;
            foreach (var kid in kids) {
                var tmpNames = kid.Names;
                ICOSObjectable obj = JavaCompat.MapGet(tmpNames, "My first attachment");
                var spec = (PDComplexFileSpecification)obj;
                nonOSFile = spec.EmbeddedFile;
                macFile = spec.EmbeddedFileMac;
                dosFile = spec.EmbeddedFileDos;
                unixFile = spec.EmbeddedFileUnix;
            }
            JavaAssertions.True(
                ByteArrayContainsLC("non os specific", nonOSFile.ToByteArray(), "ISO-8859-1"),
                "non os specific"
            );
            JavaAssertions.True(
                ByteArrayContainsLC("mac embedded", macFile.ToByteArray(), "ISO-8859-1"),
                "mac"
            );
            JavaAssertions.True(
                ByteArrayContainsLC("dos embedded", dosFile.ToByteArray(), "ISO-8859-1"),
                "dos"
            );
            JavaAssertions.True(
                ByteArrayContainsLC("unix embedded", unixFile.ToByteArray(), "ISO-8859-1"),
                "unix"
            );
        }
    }

    bool ByteArrayContainsLC(string target, byte[] bytes, string encoding) {
        var s = JavaCompat.NewString(
            bytes,
            Support.EncodingByName(Support.TestPath("pdfbox", encoding))
        );
        return s.ToLowerInvariant().Contains(target);
    }

    [Xunit.Fact]
    public void __Upstream_2480888575_6bda6ce6ab9c48be() {
        try {
            TestNullEmbeddedFile();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2998267208_cda1ba278f64e219() {
        try {
            TestOSSpecificAttachments();
        } finally { }
    }
}
