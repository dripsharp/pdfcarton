// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Rendering;

public class TestPDFToImage {
  private static readonly global::Microsoft.Extensions.Logging.ILogger LOG;

  public TestPDFToImage() {}

  private static global::DripSharp.PdfCarton.Drawing.Bitmap createEmptyDiffImage(int minWidth,
    int minHeight, int maxWidth, int maxHeight) {
    global::DripSharp.PdfCarton.Drawing.Bitmap bim3
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(maxWidth, maxHeight,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_RGB);
    global::DripSharp.PdfCarton.Drawing.Graphics2D graphics
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(bim3);
    if (((minWidth != maxWidth) || (minHeight != maxHeight))) {
      graphics.SetColor((global::DripSharp.PdfCarton.Drawing.RgbColor)global::SkiaSharp.SKColors.Black);
      graphics.FillRect(0, 0, maxWidth, maxHeight);
    }
    graphics.SetColor(global::DripSharp.PdfCarton.Drawing.RgbColor.White);
    graphics.FillRect(0, 0, minWidth, minHeight);
    graphics.Dispose();
    return bim3;
  }

  private static global::DripSharp.PdfCarton.Drawing.Bitmap diffImages(global::DripSharp.PdfCarton.Drawing.Bitmap bim1,
    global::DripSharp.PdfCarton.Drawing.Bitmap bim2) {
    int minWidth
      = global::System.Math.Min(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim1),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim2));
    int minHeight
      = global::System.Math.Min(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim1),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim2));
    int maxWidth
      = global::System.Math.Max(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim1),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim2));
    int maxHeight
      = global::System.Math.Max(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim1),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim2));
    global::DripSharp.PdfCarton.Drawing.Bitmap bim3 = default!;
    if (((minWidth != maxWidth) || (minHeight != maxHeight))) {
      bim3 = global::DripSharp.PdfCarton.Rendering.TestPDFToImage.createEmptyDiffImage(minWidth,
        minHeight, maxWidth, maxHeight);
    }
    for (int x = 0; (x < minWidth); ++x) {
      for (int y = 0; (y < minHeight); ++y) {
        int rgb1 = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(bim1, x, y);
        int rgb2 = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(bim2, x, y);
        if (((rgb1 != rgb2) && (((global::System.Math.Abs(unchecked(((rgb1 & 255)
          - (rgb2 & 255)))) > 3)
          || (global::System.Math.Abs(unchecked((((rgb1 >> unchecked((int)(8))) & 255)
          - ((rgb2 >> unchecked((int)(8))) & 255)))) > 3))
          || (global::System.Math.Abs(unchecked((((rgb1 >> unchecked((int)(16))) & 255)
          - ((rgb2 >> unchecked((int)(16))) & 255)))) > 3)))) {
          if ((bim3! == default!)) {
            bim3
              = global::DripSharp.PdfCarton.Rendering.TestPDFToImage.createEmptyDiffImage(minWidth,
              minHeight, maxWidth, maxHeight);
          }
          int r = global::System.Math.Abs(unchecked(((rgb1 & 255) - (rgb2 & 255))));
          int g = global::System.Math.Abs(unchecked(((rgb1 & 65280) - (rgb2 & 65280))));
          int b = global::System.Math.Abs(unchecked(((rgb1 & 16711680) - (rgb2 & 16711680))));
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.SetRgb(bim3!, x, y, unchecked((16777215
            - ((r | g) | b))));
        } else {
          if ((bim3! != default!)) {
            global::DripSharp.PdfCarton.Drawing.DrawingHelpers.SetRgb(bim3!, x, y,
              global::DripSharp.PdfCarton.Tests.Support.ColorRgb(global::DripSharp.PdfCarton.Drawing.RgbColor.White));
          }
        }
      }
    }
    return bim3!;
  }

  [global::DripSharp.Runtime.JavaFileBoundary]
  public static bool DoTestFile(global::System.IO.FileInfo file, string inDir, string outDir) {
    return __JavaFile_DoTestFile(global::DripSharp.Runtime.JavaFileBridge.Import<global::DripSharp.Runtime.JavaFile>(file),
      inDir, outDir);
  }

  internal static bool __JavaFile_DoTestFile(global::DripSharp.Runtime.JavaFile file, string inDir,
    string outDir) {
    bool failed = false;
    global::Microsoft.Extensions.Logging.LoggerExtensions.LogInformation(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
      global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat("Opening: ",
      file.Name)));
    global::DripSharp.Runtime.JavaCompat.OpenFileOutput(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(file.Name, ".parseerror")))).Dispose();
    try { {
        global::DripSharp.PdfCarton.PdModel.PDDocument document
          = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
          "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
          new object[] { (global::DripSharp.Runtime.JavaFile)file });
        global::System.Exception __dripsharpPrimary_171_25_0 = null!;
        try {
          int numPages = document.GetNumberOfPages();
          if ((numPages < 1)) {
            failed = true;
            global::Microsoft.Extensions.Logging.LoggerExtensions.LogError(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
              global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat("file ",
              file.Name), " has < 1 page")));
          } else {
            global::DripSharp.Runtime.JavaCompat.FileDelete(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              global::DripSharp.Runtime.JavaCompat.Concat(file.Name, ".parseerror"))));
            global::DripSharp.PdfCarton.Tests.Support.DeleteOnExit(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              global::DripSharp.Runtime.JavaCompat.Concat(file.Name, ".parseerror"))));
          }
          global::Microsoft.Extensions.Logging.LoggerExtensions.LogInformation(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
            global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat("Rendering: ",
            file.Name)));
          global::DripSharp.PdfCarton.Rendering.PDFRenderer renderer
            = new global::DripSharp.PdfCarton.Rendering.PDFRenderer(document);
          for (int i = 0; (i < numPages); i++) {
            string fileName
              = global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(file.Name,
              "-"), unchecked((i + 1))), ".png");
            global::DripSharp.Runtime.JavaCompat.OpenFileOutput(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              global::DripSharp.Runtime.JavaCompat.Concat(fileName, ".rendererror")))).Dispose();
            global::DripSharp.PdfCarton.Drawing.Bitmap image
              = renderer.RenderImageWithDPI(i, (float)(96));
            global::DripSharp.Runtime.JavaCompat.FileDelete(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              global::DripSharp.Runtime.JavaCompat.Concat(fileName, ".rendererror"))));
            global::DripSharp.PdfCarton.Tests.Support.DeleteOnExit(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              global::DripSharp.Runtime.JavaCompat.Concat(fileName, ".rendererror"))));
            global::Microsoft.Extensions.Logging.LoggerExtensions.LogInformation(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
              global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat("Writing: ",
              fileName)));
            global::DripSharp.Runtime.JavaCompat.OpenFileOutput(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              global::DripSharp.Runtime.JavaCompat.Concat(fileName, ".writeerror")))).Dispose();
            bool writeSuccess = global::DripSharp.PdfCarton.Tests.Support.WriteImage(image,
              global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PNG"),
              global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", fileName)));
            if (writeSuccess) {
              global::DripSharp.Runtime.JavaCompat.FileDelete(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
                outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
                global::DripSharp.Runtime.JavaCompat.Concat(fileName, ".writeerror"))));
              global::DripSharp.PdfCarton.Tests.Support.DeleteOnExit(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
                outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
                global::DripSharp.Runtime.JavaCompat.Concat(fileName, ".writeerror"))));
            }
          }
          global::DripSharp.Runtime.JavaCompat.OpenFileOutput(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.Runtime.JavaCompat.Concat(file.Name, ".saveerror")))).Dispose();
          global::DripSharp.Runtime.JavaFile tmpFile
            = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.Runtime.JavaCompat.createTempFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            "pdfbox"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", ".pdf")));
          document.SetAllSecurityToBeRemoved(true);
          global::DripSharp.Runtime.JavaFileBridge.Call(document, "Save",
            new global::System.Type[] { typeof(global::System.IO.FileInfo) },
            new object[] { (global::DripSharp.Runtime.JavaFile)tmpFile });
          global::DripSharp.Runtime.JavaCompat.FileDelete(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.Runtime.JavaCompat.Concat(file.Name, ".saveerror"))));
          global::DripSharp.PdfCarton.Tests.Support.DeleteOnExit(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.Runtime.JavaCompat.Concat(file.Name, ".saveerror"))));
          global::DripSharp.Runtime.JavaCompat.OpenFileOutput(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.Runtime.JavaCompat.Concat(file.Name, ".reloaderror")))).Dispose();
          global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
            "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
            new object[] { (global::DripSharp.Runtime.JavaFile)tmpFile }).Dispose();
          global::DripSharp.Runtime.JavaCompat.FileDelete(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.Runtime.JavaCompat.Concat(file.Name, ".reloaderror"))));
          global::DripSharp.PdfCarton.Tests.Support.DeleteOnExit(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.Runtime.JavaCompat.Concat(file.Name, ".reloaderror"))));
          global::DripSharp.Runtime.JavaCompat.FileDelete(tmpFile);
          global::DripSharp.PdfCarton.Tests.Support.DeleteOnExit(tmpFile);
        } catch (global::System.Exception __dripsharpCaught_171_25_0) {
          __dripsharpPrimary_171_25_0 = __dripsharpCaught_171_25_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(document, __dripsharpPrimary_171_25_0);
        }
      }
    } catch (global::System.IO.IOException) {
      failed = true;
      global::Microsoft.Extensions.Logging.LoggerExtensions.LogError(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
        global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat("Error converting file ",
        file.Name)));
      throw;
    }
    global::Microsoft.Extensions.Logging.LoggerExtensions.LogInformation(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
      global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat("Comparing: ",
      file.Name)));
    try {
      global::DripSharp.Runtime.JavaCompat.FileDelete(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.Runtime.JavaCompat.Concat(file.Name, ".cmperror"))));
      global::DripSharp.Runtime.JavaFile[] outFiles
        = global::DripSharp.PdfCarton.Tests.Support.ListFiles(global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        outDir)), (dir, name) => {
          return ((global::DripSharp.Runtime.JavaCompat.StringEndsWith(name,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", ".png"))
          && global::DripSharp.Runtime.JavaCompat.StringStartsWith(name,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", file.Name), 0))
          && !global::DripSharp.Runtime.JavaCompat.StringEndsWith(name,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", ".png-diff.png")));
        });
      if ((outFiles.Length == 0)) {
        failed = true;
        global::Microsoft.Extensions.Logging.LoggerExtensions.LogWarning(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
          global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat("*** TEST FAILURE *** Output missing for file: ",
          file.Name)));
      }
      foreach (global::DripSharp.Runtime.JavaFile outFile in outFiles) {
        global::DripSharp.Runtime.JavaCompat.FileDelete(global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.FileGetAbsolutePath(outFile),
          "-diff.png"))));
        global::DripSharp.Runtime.JavaFile inFile
          = global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(inDir,
          '/'), outFile.Name)));
        if (!global::System.IO.File.Exists(inFile.FullName)) {
          failed = true;
          global::Microsoft.Extensions.Logging.LoggerExtensions.LogWarning(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
            global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat("*** TEST FAILURE *** Input missing for file: ",
            inFile.Name)));
        } else {
          if (!(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.filesAreIdentical(outFile,
            inFile))) {
            global::DripSharp.PdfCarton.Drawing.Bitmap bim3
              = global::DripSharp.PdfCarton.Rendering.TestPDFToImage.diffImages(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(inFile),
              global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(outFile));
            if ((bim3 != default!)) {
              failed = true;
              global::Microsoft.Extensions.Logging.LoggerExtensions.LogWarning(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
                global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat("*** TEST FAILURE *** Input and output not identical for file: ",
                inFile.Name)));
              global::DripSharp.PdfCarton.Tests.Support.WriteImage(bim3,
                global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
                global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
                global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.FileGetAbsolutePath(outFile),
                "-diff.png"))));
              global::DripSharp.PdfCarton.Tests.Support.ErrorStream.WriteLine(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
                global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat("Files differ: ",
                global::DripSharp.Runtime.JavaCompat.FileGetAbsolutePath(inFile)), "\n"),
                "              "),
                global::DripSharp.Runtime.JavaCompat.FileGetAbsolutePath(outFile))));
            } else {
              global::Microsoft.Extensions.Logging.LoggerExtensions.LogInformation(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
                global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat("*** TEST OK *** for file: ",
                inFile.Name)));
              global::Microsoft.Extensions.Logging.LoggerExtensions.LogInformation(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
                global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat("Deleting: ",
                outFile.Name)));
              global::DripSharp.Runtime.JavaCompat.FileDelete(outFile);
              global::DripSharp.PdfCarton.Tests.Support.DeleteOnExit(outFile);
            }
          } else {
            global::Microsoft.Extensions.Logging.LoggerExtensions.LogInformation(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
              global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat("*** TEST OK *** for file: ",
              inFile.Name)));
            global::Microsoft.Extensions.Logging.LoggerExtensions.LogInformation(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
              global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat("Deleting: ",
              outFile.Name)));
            global::DripSharp.Runtime.JavaCompat.FileDelete(outFile);
            global::DripSharp.PdfCarton.Tests.Support.DeleteOnExit(outFile);
          }
        }
      }
    } catch (global::System.Exception e) when (e is not global::System.TypeInitializationException) {
      global::DripSharp.Runtime.JavaCompat.OpenFileOutput(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        outDir), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.Runtime.JavaCompat.Concat(file.Name, ".cmperror")))).Dispose();
      failed = true;
      global::Microsoft.Extensions.Logging.LoggerExtensions.LogError(global::DripSharp.PdfCarton.Rendering.TestPDFToImage.LOG,
        (global::System.Exception)e,
        global::DripSharp.Runtime.JavaCompat.StringValueOf(global::DripSharp.Runtime.JavaCompat.Concat("Error comparing file output for ",
        file.Name)));
    }
    return !failed;
  }

  private static bool filesAreIdentical(global::DripSharp.Runtime.JavaFile left,
    global::DripSharp.Runtime.JavaFile right) {
    if (((((left != default!) && (right != default!))
      && global::System.IO.File.Exists(left.FullName))
      && global::System.IO.File.Exists(right.FullName))) {
      if ((left.Length != right.Length)) {
        return false;
      }
      global::System.IO.Stream lin = global::DripSharp.Runtime.JavaCompat.OpenFileInput(left);
      global::System.IO.Stream rin = global::DripSharp.Runtime.JavaCompat.OpenFileInput(right);
      try {
        byte[] lbuffer = new byte[4096];
        byte[] rbuffer = new byte[lbuffer.Length];
        int lcount;
        while (((lcount = global::DripSharp.Runtime.JavaCompat.InputStreamRead(lin,
          lbuffer)) > 0)) {
          int bytesRead = 0;
          int rcount;
          while (((rcount = global::DripSharp.Runtime.JavaCompat.InputStreamRead(rin, rbuffer,
            bytesRead, unchecked((lcount - bytesRead)))) > 0)) {
            bytesRead += rcount;
          }
          for (int byteIndex = 0; (byteIndex < lcount); byteIndex++) {
            if (((int)((sbyte)(lbuffer[byteIndex])) != (int)((sbyte)(rbuffer[byteIndex])))) {
              return false;
            }
          }
        }
      } finally {
        lin.Dispose();
        rin.Dispose();
      }
      return true;
    } else {
      return false;
    }
  }

  static TestPDFToImage() {
    LOG = global::Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance;
  }
}
