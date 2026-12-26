// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public class PDImageXObjectTest {
  internal virtual void TestCreateFromFileByExtension() {
    this.TestCompareCreatedFileByExtensionWithCreatedByCCITTFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ccittg4.tif"));
    this.TestCompareCreatedFileByExtensionWithCreatedByJPEGFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "jpeg.jpg"));
    this.TestCompareCreatedFileByExtensionWithCreatedByJPEGFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "jpegcmyk.jpg"));
    this.TestCompareCreatedFileByExtensionWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "gif.gif"));
    this.TestCompareCreatedFileByExtensionWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "gif-1bit-transparent.gif"));
    this.TestCompareCreatedFileByExtensionWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "png_indexed_8bit_alpha.png"));
    this.TestCompareCreatedFileByExtensionWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "png.png"));
    this.TestCompareCreatedFileByExtensionWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "lzw.tif"));
  }

  internal virtual void TestCreateFromFile() {
    this.TestCompareCreatedFileWithCreatedByCCITTFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ccittg4.tif"));
    this.TestCompareCreatedFileWithCreatedByJPEGFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "jpeg.jpg"));
    this.TestCompareCreatedFileWithCreatedByJPEGFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "jpegcmyk.jpg"));
    this.TestCompareCreatedFileWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "gif.gif"));
    this.TestCompareCreatedFileWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "gif-1bit-transparent.gif"));
    this.TestCompareCreatedFileWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "png_indexed_8bit_alpha.png"));
    this.TestCompareCreatedFileWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "png.png"));
    this.TestCompareCreatedFileWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "lzw.tif"));
  }

  internal virtual void TestCreateFromFileByContent() {
    this.TestCompareCreateByContentWithCreatedByCCITTFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ccittg4.tif"));
    this.TestCompareCreatedByContentWithCreatedByJPEGFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "jpeg.jpg"));
    this.TestCompareCreatedByContentWithCreatedByJPEGFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "jpegcmyk.jpg"));
    this.TestCompareCreatedByContentWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "gif.gif"));
    this.TestCompareCreatedByContentWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "gif-1bit-transparent.gif"));
    this.TestCompareCreatedByContentWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "png_indexed_8bit_alpha.png"));
    this.TestCompareCreatedByContentWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "png.png"));
    this.TestCompareCreatedByContentWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "lzw.tif"));
  }

  internal virtual void TestCreateFromByteArray() {
    this.TestCompareCreatedFromByteArrayWithCreatedByCCITTFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ccittg4.tif"));
    this.TestCompareCreatedFromByteArrayWithCreatedByJPEGFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "jpeg.jpg"));
    this.TestCompareCreatedFromByteArrayWithCreatedByJPEGFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "jpegcmyk.jpg"));
    this.TestCompareCreatedFromByteArrayWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "gif.gif"));
    this.TestCompareCreatedFromByteArrayWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "gif-1bit-transparent.gif"));
    this.TestCompareCreatedFromByteArrayWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "png_indexed_8bit_alpha.png"));
    this.TestCompareCreatedFromByteArrayWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "png.png"));
    this.TestCompareCreatedFromByteArrayWithCreatedByLosslessFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "lzw.tif"));
  }

  internal virtual void TestCreateFromByteArrayWithCustomFactory() {
    this.TestCompareCreatedFromByteArrayWithCreatedByCustomFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "gif.gif"));
    this.TestCompareCreatedFromByteArrayWithCreatedByCustomFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "gif-1bit-transparent.gif"));
    this.TestCompareCreatedFromByteArrayWithCreatedByCustomFactory(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "lzw.tif"));
  }

  private void TestCompareCreatedFileByExtensionWithCreatedByLosslessFactory(string filename) { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_150_25_0 = null!;
      try {
        global::System.IO.Stream @is
          = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename));
        global::System.Exception __dripsharpPrimary_151_26_0 = null!;
        try {
          global::DripSharp.Runtime.JavaFile file
            = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename)));
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject image
            = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject>(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject),
            "CreateFromFileByExtension",
            new global::System.Type[] { typeof(global::System.IO.FileInfo),
              typeof(global::DripSharp.PdfCarton.PdModel.PDDocument) },
            new object[] { (global::DripSharp.Runtime.JavaFile)file,
              (global::DripSharp.PdfCarton.PdModel.PDDocument)doc });
          global::DripSharp.PdfCarton.Drawing.Bitmap bim
            = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(@is);
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject expectedImage
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(doc,
            bim);
          global::DripSharp.Testing.JavaAssertions.Equal(expectedImage.GetSuffix(),
            image.GetSuffix(), null);
          this.CheckIdentARGB(image.GetImage(), expectedImage.GetImage());
        } catch (global::System.Exception __dripsharpCaught_151_26_0) {
          __dripsharpPrimary_151_26_0 = __dripsharpCaught_151_26_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_151_26_0);
        }
      } catch (global::System.Exception __dripsharpCaught_150_25_0) {
        __dripsharpPrimary_150_25_0 = __dripsharpCaught_150_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_150_25_0);
      }
    }
  }

  private void TestCompareCreatedFileByExtensionWithCreatedByCCITTFactory(string filename) { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_167_25_0 = null!;
      try {
        global::DripSharp.Runtime.JavaFile file
          = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename)));
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject image
          = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject>(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject),
          "CreateFromFileByExtension",
          new global::System.Type[] { typeof(global::System.IO.FileInfo),
            typeof(global::DripSharp.PdfCarton.PdModel.PDDocument) },
          new object[] { (global::DripSharp.Runtime.JavaFile)file,
            (global::DripSharp.PdfCarton.PdModel.PDDocument)doc });
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject expectedImage
          = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject>(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.CCITTFactory),
          "CreateFromFile",
          new global::System.Type[] { typeof(global::DripSharp.PdfCarton.PdModel.PDDocument),
            typeof(global::System.IO.FileInfo) },
          new object[] { (global::DripSharp.PdfCarton.PdModel.PDDocument)doc,
            (global::DripSharp.Runtime.JavaFile)file });
        global::DripSharp.Testing.JavaAssertions.Equal(expectedImage.GetSuffix(), image.GetSuffix(),
          null);
        this.CheckIdentARGB(image.GetImage(), expectedImage.GetImage());
      } catch (global::System.Exception __dripsharpCaught_167_25_0) {
        __dripsharpPrimary_167_25_0 = __dripsharpCaught_167_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_167_25_0);
      }
    }
  }

  private void TestCompareCreatedFileByExtensionWithCreatedByJPEGFactory(string filename) {
    global::DripSharp.Runtime.JavaFile file
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename))); {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_183_25_0 = null!;
      try {
        global::System.IO.Stream @is = global::DripSharp.Runtime.JavaCompat.OpenFileInput(file);
        global::System.Exception __dripsharpPrimary_184_26_0 = null!;
        try {
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject image
            = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject>(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject),
            "CreateFromFileByExtension",
            new global::System.Type[] { typeof(global::System.IO.FileInfo),
              typeof(global::DripSharp.PdfCarton.PdModel.PDDocument) },
            new object[] { (global::DripSharp.Runtime.JavaFile)file,
              (global::DripSharp.PdfCarton.PdModel.PDDocument)doc });
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject expectedImage
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromStream(doc,
            @is);
          global::DripSharp.Testing.JavaAssertions.Equal(expectedImage.GetSuffix(),
            image.GetSuffix(), null);
          this.CheckIdentARGB(image.GetImage(), expectedImage.GetImage());
        } catch (global::System.Exception __dripsharpCaught_184_26_0) {
          __dripsharpPrimary_184_26_0 = __dripsharpCaught_184_26_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_184_26_0);
        }
      } catch (global::System.Exception __dripsharpCaught_183_25_0) {
        __dripsharpPrimary_183_25_0 = __dripsharpCaught_183_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_183_25_0);
      }
    }
  }

  private void TestCompareCreatedFileWithCreatedByLosslessFactory(string filename) { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_198_25_0 = null!;
      try {
        global::System.IO.Stream @is
          = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename));
        global::System.Exception __dripsharpPrimary_199_26_0 = null!;
        try {
          global::DripSharp.Runtime.JavaFile file
            = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename)));
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject image
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject.CreateFromFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.Runtime.JavaCompat.FileGetAbsolutePath(file)), doc);
          global::DripSharp.PdfCarton.Drawing.Bitmap bim
            = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(@is);
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject expectedImage
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(doc,
            bim);
          global::DripSharp.Testing.JavaAssertions.Equal(expectedImage.GetSuffix(),
            image.GetSuffix(), null);
          this.CheckIdentARGB(image.GetImage(), expectedImage.GetImage());
        } catch (global::System.Exception __dripsharpCaught_199_26_0) {
          __dripsharpPrimary_199_26_0 = __dripsharpCaught_199_26_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_199_26_0);
        }
      } catch (global::System.Exception __dripsharpCaught_198_25_0) {
        __dripsharpPrimary_198_25_0 = __dripsharpCaught_198_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_198_25_0);
      }
    }
  }

  private void TestCompareCreatedFileWithCreatedByCCITTFactory(string filename) { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_215_25_0 = null!;
      try {
        global::DripSharp.Runtime.JavaFile file
          = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename)));
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject image
          = global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject.CreateFromFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.Runtime.JavaCompat.FileGetAbsolutePath(file)), doc);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject expectedImage
          = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject>(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.CCITTFactory),
          "CreateFromFile",
          new global::System.Type[] { typeof(global::DripSharp.PdfCarton.PdModel.PDDocument),
            typeof(global::System.IO.FileInfo) },
          new object[] { (global::DripSharp.PdfCarton.PdModel.PDDocument)doc,
            (global::DripSharp.Runtime.JavaFile)file });
        global::DripSharp.Testing.JavaAssertions.Equal(expectedImage.GetSuffix(), image.GetSuffix(),
          null);
        this.CheckIdentARGB(image.GetImage(), expectedImage.GetImage());
      } catch (global::System.Exception __dripsharpCaught_215_25_0) {
        __dripsharpPrimary_215_25_0 = __dripsharpCaught_215_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_215_25_0);
      }
    }
  }

  private void TestCompareCreatedFileWithCreatedByJPEGFactory(string filename) {
    global::DripSharp.Runtime.JavaFile file
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename))); {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_231_25_0 = null!;
      try {
        global::System.IO.Stream @is = global::DripSharp.Runtime.JavaCompat.OpenFileInput(file);
        global::System.Exception __dripsharpPrimary_232_26_0 = null!;
        try {
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject image
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject.CreateFromFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.Runtime.JavaCompat.FileGetAbsolutePath(file)), doc);
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject expectedImage
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromStream(doc,
            @is);
          global::DripSharp.Testing.JavaAssertions.Equal(expectedImage.GetSuffix(),
            image.GetSuffix(), null);
          this.CheckIdentARGB(image.GetImage(), expectedImage.GetImage());
        } catch (global::System.Exception __dripsharpCaught_232_26_0) {
          __dripsharpPrimary_232_26_0 = __dripsharpCaught_232_26_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_232_26_0);
        }
      } catch (global::System.Exception __dripsharpCaught_231_25_0) {
        __dripsharpPrimary_231_25_0 = __dripsharpCaught_231_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_231_25_0);
      }
    }
  }

  private void TestCompareCreatedByContentWithCreatedByLosslessFactory(string filename) { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_246_25_0 = null!;
      try {
        global::System.IO.Stream @is
          = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename));
        global::System.Exception __dripsharpPrimary_247_26_0 = null!;
        try {
          global::DripSharp.Runtime.JavaFile file
            = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename)));
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject image
            = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject>(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject),
            "CreateFromFileByContent",
            new global::System.Type[] { typeof(global::System.IO.FileInfo),
              typeof(global::DripSharp.PdfCarton.PdModel.PDDocument) },
            new object[] { (global::DripSharp.Runtime.JavaFile)file,
              (global::DripSharp.PdfCarton.PdModel.PDDocument)doc });
          global::DripSharp.PdfCarton.Drawing.Bitmap bim
            = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(@is);
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject expectedImage
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(doc,
            bim);
          global::DripSharp.Testing.JavaAssertions.Equal(expectedImage.GetSuffix(),
            image.GetSuffix(), null);
          this.CheckIdentARGB(image.GetImage(), expectedImage.GetImage());
        } catch (global::System.Exception __dripsharpCaught_247_26_0) {
          __dripsharpPrimary_247_26_0 = __dripsharpCaught_247_26_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_247_26_0);
        }
      } catch (global::System.Exception __dripsharpCaught_246_25_0) {
        __dripsharpPrimary_246_25_0 = __dripsharpCaught_246_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_246_25_0);
      }
    }
  }

  private void TestCompareCreateByContentWithCreatedByCCITTFactory(string filename) { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_263_25_0 = null!;
      try {
        global::DripSharp.Runtime.JavaFile file
          = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename)));
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject image
          = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject>(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject),
          "CreateFromFileByContent", new global::System.Type[] { typeof(global::System.IO.FileInfo),
            typeof(global::DripSharp.PdfCarton.PdModel.PDDocument) },
          new object[] { (global::DripSharp.Runtime.JavaFile)file,
            (global::DripSharp.PdfCarton.PdModel.PDDocument)doc });
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject expectedImage
          = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject>(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.CCITTFactory),
          "CreateFromFile",
          new global::System.Type[] { typeof(global::DripSharp.PdfCarton.PdModel.PDDocument),
            typeof(global::System.IO.FileInfo) },
          new object[] { (global::DripSharp.PdfCarton.PdModel.PDDocument)doc,
            (global::DripSharp.Runtime.JavaFile)file });
        global::DripSharp.Testing.JavaAssertions.Equal(expectedImage.GetSuffix(), image.GetSuffix(),
          null);
        this.CheckIdentARGB(image.GetImage(), expectedImage.GetImage());
      } catch (global::System.Exception __dripsharpCaught_263_25_0) {
        __dripsharpPrimary_263_25_0 = __dripsharpCaught_263_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_263_25_0);
      }
    }
  }

  private void TestCompareCreatedByContentWithCreatedByJPEGFactory(string filename) {
    global::DripSharp.Runtime.JavaFile file
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename))); {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_279_25_0 = null!;
      try {
        global::System.IO.Stream @is = global::DripSharp.Runtime.JavaCompat.OpenFileInput(file);
        global::System.Exception __dripsharpPrimary_280_26_0 = null!;
        try {
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject image
            = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject>(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject),
            "CreateFromFileByContent",
            new global::System.Type[] { typeof(global::System.IO.FileInfo),
              typeof(global::DripSharp.PdfCarton.PdModel.PDDocument) },
            new object[] { (global::DripSharp.Runtime.JavaFile)file,
              (global::DripSharp.PdfCarton.PdModel.PDDocument)doc });
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject expectedImage
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromStream(doc,
            @is);
          global::DripSharp.Testing.JavaAssertions.Equal(expectedImage.GetSuffix(),
            image.GetSuffix(), null);
          this.CheckIdentARGB(image.GetImage(), expectedImage.GetImage());
        } catch (global::System.Exception __dripsharpCaught_280_26_0) {
          __dripsharpPrimary_280_26_0 = __dripsharpCaught_280_26_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_280_26_0);
        }
      } catch (global::System.Exception __dripsharpCaught_279_25_0) {
        __dripsharpPrimary_279_25_0 = __dripsharpCaught_279_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_279_25_0);
      }
    }
  }

  private void TestCompareCreatedFromByteArrayWithCreatedByLosslessFactory(string filename) {
    global::DripSharp.Runtime.JavaFile file
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename))); {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_298_25_0 = null!;
      try {
        global::System.IO.Stream is1
          = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename));
        global::System.Exception __dripsharpPrimary_299_25_0 = null!;
        try {
          global::System.IO.Stream is2 = global::DripSharp.Runtime.JavaCompat.OpenFileInput(file);
          global::System.Exception __dripsharpPrimary_300_25_0 = null!;
          try {
            byte[] byteArray = global::DripSharp.PdfCarton.IO.IOUtils.ToByteArray(is2);
            global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject image
              = global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject.CreateFromByteArray(doc,
              byteArray, (string)default!);
            global::DripSharp.PdfCarton.Drawing.Bitmap bim
              = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(is1);
            global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject expectedImage
              = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(doc,
              bim);
            global::DripSharp.Testing.JavaAssertions.Equal(expectedImage.GetSuffix(),
              image.GetSuffix(), null);
            this.CheckIdentARGB(image.GetImage(), expectedImage.GetImage());
          } catch (global::System.Exception __dripsharpCaught_300_25_0) {
            __dripsharpPrimary_300_25_0 = __dripsharpCaught_300_25_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(is2, __dripsharpPrimary_300_25_0);
          }
        } catch (global::System.Exception __dripsharpCaught_299_25_0) {
          __dripsharpPrimary_299_25_0 = __dripsharpCaught_299_25_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(is1, __dripsharpPrimary_299_25_0);
        }
      } catch (global::System.Exception __dripsharpCaught_298_25_0) {
        __dripsharpPrimary_298_25_0 = __dripsharpCaught_298_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_298_25_0);
      }
    }
  }

  private void TestCompareCreatedFromByteArrayWithCreatedByCCITTFactory(string filename) {
    global::DripSharp.Runtime.JavaFile file
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename))); {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_317_25_0 = null!;
      try {
        global::System.IO.Stream @is = global::DripSharp.Runtime.JavaCompat.OpenFileInput(file);
        global::System.Exception __dripsharpPrimary_318_25_0 = null!;
        try {
          byte[] byteArray = global::DripSharp.PdfCarton.IO.IOUtils.ToByteArray(@is);
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject image
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject.CreateFromByteArray(doc,
            byteArray, (string)default!);
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject expectedImage
            = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject>(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.CCITTFactory),
            "CreateFromFile",
            new global::System.Type[] { typeof(global::DripSharp.PdfCarton.PdModel.PDDocument),
              typeof(global::System.IO.FileInfo) },
            new object[] { (global::DripSharp.PdfCarton.PdModel.PDDocument)doc,
              (global::DripSharp.Runtime.JavaFile)file });
          global::DripSharp.Testing.JavaAssertions.Equal(expectedImage.GetSuffix(),
            image.GetSuffix(), null);
          this.CheckIdentARGB(image.GetImage(), expectedImage.GetImage());
        } catch (global::System.Exception __dripsharpCaught_318_25_0) {
          __dripsharpPrimary_318_25_0 = __dripsharpCaught_318_25_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_318_25_0);
        }
      } catch (global::System.Exception __dripsharpCaught_317_25_0) {
        __dripsharpPrimary_317_25_0 = __dripsharpCaught_317_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_317_25_0);
      }
    }
  }

  private void TestCompareCreatedFromByteArrayWithCreatedByJPEGFactory(string filename) {
    global::DripSharp.Runtime.JavaFile file
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename))); {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_334_25_0 = null!;
      try {
        global::System.IO.Stream is1 = global::DripSharp.Runtime.JavaCompat.OpenFileInput(file);
        global::System.Exception __dripsharpPrimary_335_25_0 = null!;
        try {
          global::System.IO.Stream is2 = global::DripSharp.Runtime.JavaCompat.OpenFileInput(file);
          global::System.Exception __dripsharpPrimary_336_25_0 = null!;
          try {
            byte[] byteArray = global::DripSharp.PdfCarton.IO.IOUtils.ToByteArray(is1);
            global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject image
              = global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject.CreateFromByteArray(doc,
              byteArray, (string)default!);
            global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject expectedImage
              = global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromStream(doc,
              is2);
            global::DripSharp.Testing.JavaAssertions.Equal(expectedImage.GetSuffix(),
              image.GetSuffix(), null);
            this.CheckIdentARGB(image.GetImage(), expectedImage.GetImage());
          } catch (global::System.Exception __dripsharpCaught_336_25_0) {
            __dripsharpPrimary_336_25_0 = __dripsharpCaught_336_25_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(is2, __dripsharpPrimary_336_25_0);
          }
        } catch (global::System.Exception __dripsharpCaught_335_25_0) {
          __dripsharpPrimary_335_25_0 = __dripsharpCaught_335_25_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(is1, __dripsharpPrimary_335_25_0);
        }
      } catch (global::System.Exception __dripsharpCaught_334_25_0) {
        __dripsharpPrimary_334_25_0 = __dripsharpCaught_334_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_334_25_0);
      }
    }
  }

  private void TestCompareCreatedFromByteArrayWithCreatedByCustomFactory(string filename) {
    global::DripSharp.Runtime.JavaFile file
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObjectTest),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename))); {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_352_25_0 = null!;
      try {
        global::System.IO.Stream @is = global::DripSharp.Runtime.JavaCompat.OpenFileInput(file);
        global::System.Exception __dripsharpPrimary_353_25_0 = null!;
        try {
          byte[] byteArray = global::DripSharp.PdfCarton.IO.IOUtils.ToByteArray(@is);
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.CustomFactory customFactory
            = new global::DripSharp.PdfCarton.PdModel.Graphics.Image.__CustomFactoryFunctionalAdapter(this.AlphaFlattenedJPEGFactory);
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject image
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject.CreateFromByteArray(doc,
            byteArray, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename),
            customFactory);
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject expectedImage
            = this.AlphaFlattenedJPEGFactory(doc, byteArray);
          global::DripSharp.Testing.JavaAssertions.Equal(expectedImage.GetSuffix(),
            image.GetSuffix(), null);
          this.CheckIdentARGB(image.GetImage(), expectedImage.GetImage());
        } catch (global::System.Exception __dripsharpCaught_353_25_0) {
          __dripsharpPrimary_353_25_0 = __dripsharpCaught_353_25_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_353_25_0);
        }
      } catch (global::System.Exception __dripsharpCaught_352_25_0) {
        __dripsharpPrimary_352_25_0 = __dripsharpCaught_352_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_352_25_0);
      }
    }
  }

  private void CheckIdentARGB(global::DripSharp.PdfCarton.Drawing.Bitmap expectedImage,
    global::DripSharp.PdfCarton.Drawing.Bitmap actualImage) {
    string errMsg = "";
    int w = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(expectedImage);
    int h = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(expectedImage);
    global::DripSharp.Testing.JavaAssertions.Equal(w,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(actualImage), null);
    global::DripSharp.Testing.JavaAssertions.Equal(h,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(actualImage), null);
    for (int y = 0; (y < h); ++y) {
      for (int x = 0; (x < w); ++x) {
        if ((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(expectedImage, x, y)
          != global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(actualImage, x, y))) {
          errMsg
            = global::DripSharp.Runtime.JavaCompat.JavaStringFormat(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            "(%d,%d) %06X != %06X"), x, y,
            global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(expectedImage, x, y),
            global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(actualImage, x, y));
        }
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(expectedImage,
          x, y), global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(actualImage, x, y),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", errMsg));
      }
    }
  }

  private global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject AlphaFlattenedJPEGFactory(global::DripSharp.PdfCarton.PdModel.PDDocument document,
    byte[] byteArray) {
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(byteArray);
    global::DripSharp.PdfCarton.Drawing.Bitmap bim
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(bais);
    if (global::DripSharp.PdfCarton.Tests.Support.IsAlphaPremultiplied(bim)) {
      global::DripSharp.PdfCarton.Drawing.ColorModel colorModel
        = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorModel(bim);
      global::DripSharp.PdfCarton.Drawing.Raster raster
        = global::DripSharp.PdfCarton.Tests.Support.CopyImageData(bim,
        (global::DripSharp.PdfCarton.Drawing.Raster)default!);
      bim = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateImage(colorModel, raster, false,
        (global::DripSharp.Runtime.JavaHashtable<object, object>)default!);
    }
    global::DripSharp.PdfCarton.Drawing.Bitmap flattened
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_RGB);
    global::DripSharp.PdfCarton.Drawing.Graphics2D g
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(flattened);
    g.SetComposite(global::DripSharp.PdfCarton.Drawing.AlphaComposite.GetInstance(global::DripSharp.PdfCarton.Drawing.AlphaComposite.SRC_OVER,
      1f));
    g.SetColor(global::DripSharp.PdfCarton.Drawing.RgbColor.White);
    g.FillRect(0, 0, global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(flattened),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(flattened));
    g.DrawImage(bim, 0, 0, (object)default!);
    g.Dispose();
    return global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromImage(document,
      flattened);
  }

  [Xunit.Fact]
  public void __Upstream_2113068057_a7a5fa15a4429c2c() {
    try {
      this.TestCreateFromByteArray();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0136517146_c9f83d829632aab8() {
    try {
      this.TestCreateFromByteArrayWithCustomFactory();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0572493460_b323f1a5fc8526da() {
    try {
      this.TestCreateFromFile();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3069720558_4bda8b8f5f50d7fe() {
    try {
      this.TestCreateFromFileByContent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3448444532_463c31aa5f3b341b() {
    try {
      this.TestCreateFromFileByExtension();
    } finally {
    }
  }
}
