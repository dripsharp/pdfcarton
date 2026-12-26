// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Common;

public class TestEmbeddedFiles {
  internal virtual void TestNullEmbeddedFile() {
    global::DripSharp.PdfCarton.PdModel.Common.FileSpecification.PDEmbeddedFile embeddedFile
      = default!;
    bool ok = false; {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.PdfCarton.Loader.LoadPDF(global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer.CreateBufferFromStream(global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Common.TestEmbeddedFiles),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "null_PDComplexFileSpecification.pdf"))));
      global::System.Exception __dripsharpPrimary_46_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDDocumentCatalog catalog = doc.DocumentCatalog;
        global::DripSharp.PdfCarton.PdModel.PDDocumentNameDictionary names = catalog.Names;
        global::DripSharp.Testing.JavaAssertions.Equal(2,
          global::DripSharp.Runtime.JavaCompat.MapCount(names.EmbeddedFiles.Names),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "expected two files"));
        global::DripSharp.PdfCarton.PdModel.PDEmbeddedFilesNameTreeNode embeddedFiles
          = names.EmbeddedFiles;
        global::DripSharp.PdfCarton.PdModel.Common.FileSpecification.PDComplexFileSpecification spec
          = global::DripSharp.Runtime.JavaCompat.MapGet(embeddedFiles.Names,
          "non-existent-file.docx");
        if ((spec != default!)) {
          embeddedFile = spec.EmbeddedFile;
          ok = true;
        }
        spec = global::DripSharp.Runtime.JavaCompat.MapGet(embeddedFiles.Names,
          "My first attachment");
        global::DripSharp.Testing.JavaAssertions.NotNull(spec,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "one attachment actually exists"));
        global::DripSharp.Testing.JavaAssertions.Equal(17660, spec.EmbeddedFile.Length,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "existing file length"));
        spec = global::DripSharp.Runtime.JavaCompat.MapGet(embeddedFiles.Names,
          "non-existent-file.docx");
        global::DripSharp.Testing.JavaAssertions.NotNull(spec, null);
        global::DripSharp.Testing.JavaAssertions.Null(spec.File, null);
        global::DripSharp.Testing.JavaAssertions.Null(spec.EmbeddedFile, null);
      } catch (global::System.Exception __dripsharpCaught_46_25_0) {
        __dripsharpPrimary_46_25_0 = __dripsharpCaught_46_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_46_25_0);
      }
    }
    global::DripSharp.Testing.JavaAssertions.True(ok,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "Was able to get file without exception"));
    global::DripSharp.Testing.JavaAssertions.Null(embeddedFile!,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "EmbeddedFile was correctly null"));
  }

  internal virtual void TestOSSpecificAttachments() {
    global::DripSharp.PdfCarton.PdModel.Common.FileSpecification.PDEmbeddedFile nonOSFile
      = default!;
    global::DripSharp.PdfCarton.PdModel.Common.FileSpecification.PDEmbeddedFile macFile = default!;
    global::DripSharp.PdfCarton.PdModel.Common.FileSpecification.PDEmbeddedFile dosFile = default!;
    global::DripSharp.PdfCarton.PdModel.Common.FileSpecification.PDEmbeddedFile unixFile = default!;
    {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.PdfCarton.Loader.LoadPDF(global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer.CreateBufferFromStream(global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Common.TestEmbeddedFiles),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "testPDF_multiFormatEmbFiles.pdf"))));
      global::System.Exception __dripsharpPrimary_83_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDDocumentCatalog catalog = doc.DocumentCatalog;
        global::DripSharp.PdfCarton.PdModel.PDDocumentNameDictionary names = catalog.Names;
        global::DripSharp.PdfCarton.PdModel.PDEmbeddedFilesNameTreeNode treeNode
          = names.EmbeddedFiles;
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Common.PDNameTreeNode<global::DripSharp.PdfCarton.PdModel.Common.FileSpecification.PDComplexFileSpecification>> kids
          = treeNode.Kids;
        foreach (global::DripSharp.PdfCarton.PdModel.Common.PDNameTreeNode<global::DripSharp.PdfCarton.PdModel.Common.FileSpecification.PDComplexFileSpecification> kid in kids) {
          global::System.Collections.Generic.IDictionary<string,
            global::DripSharp.PdfCarton.PdModel.Common.FileSpecification.PDComplexFileSpecification> tmpNames
            = kid.Names;
          global::DripSharp.PdfCarton.PdModel.Common.COSObjectable obj
            = global::DripSharp.Runtime.JavaCompat.MapGet(tmpNames, "My first attachment");
          global::DripSharp.PdfCarton.PdModel.Common.FileSpecification.PDComplexFileSpecification spec
            = (global::DripSharp.PdfCarton.PdModel.Common.FileSpecification.PDComplexFileSpecification)(obj!);
          nonOSFile = spec.EmbeddedFile;
          macFile = spec.EmbeddedFileMac;
          dosFile = spec.EmbeddedFileDos;
          unixFile = spec.EmbeddedFileUnix;
        }
        global::DripSharp.Testing.JavaAssertions.True(this.ByteArrayContainsLC(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "non os specific"), nonOSFile!.ToByteArray(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "ISO-8859-1")),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "non os specific"));
        global::DripSharp.Testing.JavaAssertions.True(this.ByteArrayContainsLC(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "mac embedded"), macFile!.ToByteArray(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "ISO-8859-1")),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "mac"));
        global::DripSharp.Testing.JavaAssertions.True(this.ByteArrayContainsLC(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "dos embedded"), dosFile!.ToByteArray(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "ISO-8859-1")),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "dos"));
        global::DripSharp.Testing.JavaAssertions.True(this.ByteArrayContainsLC(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "unix embedded"), unixFile!.ToByteArray(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "ISO-8859-1")),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "unix"));
      } catch (global::System.Exception __dripsharpCaught_83_25_0) {
        __dripsharpPrimary_83_25_0 = __dripsharpCaught_83_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_83_25_0);
      }
    }
  }

  private bool ByteArrayContainsLC(string target, byte[] bytes, string encoding) {
    string s = global::DripSharp.Runtime.JavaCompat.NewString(bytes,
      global::DripSharp.PdfCarton.Tests.Support.EncodingByName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      encoding)));
    return global::DripSharp.Runtime.JavaCompat.StringContains(s.ToLowerInvariant(), target);
  }

  [Xunit.Fact]
  public void __Upstream_2480888575_6bda6ce6ab9c48be() {
    try {
      this.TestNullEmbeddedFile();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2998267208_cda1ba278f64e219() {
    try {
      this.TestOSSpecificAttachments();
    } finally {
    }
  }
}
