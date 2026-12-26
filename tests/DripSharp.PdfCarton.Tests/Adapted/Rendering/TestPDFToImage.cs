// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using SkiaSharp;

namespace DripSharp.PdfCarton.Rendering;

public class TestPDFToImage {
    static readonly ILogger LOG = NullLogger.Instance;

    public TestPDFToImage() { }

    static Bitmap CreateEmptyDiffImage(int minWidth, int minHeight, int maxWidth, int maxHeight) {
        var bim3 = DrawingHelpers.CreateBitmap(maxWidth, maxHeight, DrawingHelpers.TYPE_INT_RGB);
        var graphics = DrawingHelpers.CreateGraphics(bim3);
        if (minWidth != maxWidth || minHeight != maxHeight) {
            graphics.Color = (RgbColor)SKColors.Black;
            graphics.FillRect(0, 0, maxWidth, maxHeight);
        }
        graphics.Color = RgbColor.White;
        graphics.FillRect(0, 0, minWidth, minHeight);
        graphics.Dispose();
        return bim3;
    }

    static Bitmap DiffImages(Bitmap bim1, Bitmap bim2) {
        var minWidth =
            Math.Min(DrawingHelpers.GetImageWidth(bim1), DrawingHelpers.GetImageWidth(bim2));
        var minHeight =
            Math.Min(DrawingHelpers.GetImageHeight(bim1), DrawingHelpers.GetImageHeight(bim2));
        var maxWidth =
            Math.Max(DrawingHelpers.GetImageWidth(bim1), DrawingHelpers.GetImageWidth(bim2));
        var maxHeight =
            Math.Max(DrawingHelpers.GetImageHeight(bim1), DrawingHelpers.GetImageHeight(bim2));
        Bitmap bim3 = null;
        if (minWidth != maxWidth || minHeight != maxHeight) {
            bim3 = CreateEmptyDiffImage(minWidth, minHeight, maxWidth, maxHeight);
        }
        for (int x = 0; x < minWidth; ++x) {
            for (int y = 0; y < minHeight; ++y) {
                var rgb1 = DrawingHelpers.GetRgb(bim1, x, y);
                var rgb2 = DrawingHelpers.GetRgb(bim2, x, y);
                if (rgb1 != rgb2
                    && (Math.Abs((rgb1 & 255) - (rgb2 & 255)) > 3
                        || Math.Abs(((rgb1 >> 8) & 255) - ((rgb2 >> 8) & 255)) > 3
                        || Math.Abs(((rgb1 >> 16) & 255) - ((rgb2 >> 16) & 255)) > 3
                    )
                ) {
                    if (bim3 == null) {
                        bim3 = CreateEmptyDiffImage(minWidth, minHeight, maxWidth, maxHeight);
                    }
                    var r = Math.Abs((rgb1 & 255) - (rgb2 & 255));
                    var g = Math.Abs((rgb1 & 65280) - (rgb2 & 65280));
                    var b = Math.Abs((rgb1 & 16711680) - (rgb2 & 16711680));
                    DrawingHelpers.SetRgb(bim3, x, y, 16777215 - ((r | g) | b));
                } else {
                    if (bim3 != null) {
                        DrawingHelpers.SetRgb(bim3, x, y, Support.ColorRgb(RgbColor.White));
                    }
                }
            }
        }
        return bim3;
    }

    public static bool DoTestFile(FileInfo file, string inDir, string outDir) {
        bool failed = false;
        LOG.LogInformation("Opening: {FileName}", file.Name);
        JavaCompat
            .OpenFileOutput(
                JavaCompat.NewJavaFile(
                    Support.TestPath("pdfbox", outDir),
                    Support.TestPath("pdfbox", $"{file.Name}.parseerror")
                )
            )
            .Dispose();
        try {
            using (var document = Loader.LoadPDF(file)) {
                var numPages = document.NumberOfPages;
                if (numPages < 1) {
                    failed = true;
                    LOG.LogError("file {FileName} has < 1 page", file.Name);
                } else {
                    JavaCompat.FileDelete(
                        JavaCompat.NewJavaFile(
                            Support.TestPath("pdfbox", outDir),
                            Support.TestPath("pdfbox", $"{file.Name}.parseerror")
                        )
                    );
                    Support.DeleteOnExit(
                        JavaCompat.NewJavaFile(
                            Support.TestPath("pdfbox", outDir),
                            Support.TestPath("pdfbox", $"{file.Name}.parseerror")
                        )
                    );
                }
                LOG.LogInformation("Rendering: {FileName}", file.Name);
                var renderer = new PDFRenderer(document);
                for (int i = 0; i < numPages; i++) {
                    var fileName = $"{file.Name}-{i + 1}.png";
                    JavaCompat
                        .OpenFileOutput(
                            JavaCompat.NewJavaFile(
                                Support.TestPath("pdfbox", outDir),
                                Support.TestPath("pdfbox", $"{fileName}.rendererror")
                            )
                        )
                        .Dispose();
                    var image = renderer.RenderImageWithDPI(i, 96);
                    JavaCompat.FileDelete(
                        JavaCompat.NewJavaFile(
                            Support.TestPath("pdfbox", outDir),
                            Support.TestPath("pdfbox", $"{fileName}.rendererror")
                        )
                    );
                    Support.DeleteOnExit(
                        JavaCompat.NewJavaFile(
                            Support.TestPath("pdfbox", outDir),
                            Support.TestPath("pdfbox", $"{fileName}.rendererror")
                        )
                    );
                    LOG.LogInformation("Writing: {FileName}", fileName);
                    JavaCompat
                        .OpenFileOutput(
                            JavaCompat.NewJavaFile(
                                Support.TestPath("pdfbox", outDir),
                                Support.TestPath("pdfbox", $"{fileName}.writeerror")
                            )
                        )
                        .Dispose();
                    var writeSuccess = Support.WriteImage(
                        image,
                        "PNG",
                        JavaCompat.NewJavaFile(
                            Support.TestPath("pdfbox", outDir),
                            Support.TestPath("pdfbox", fileName)
                        )
                    );
                    if (writeSuccess) {
                        JavaCompat.FileDelete(
                            JavaCompat.NewJavaFile(
                                Support.TestPath("pdfbox", outDir),
                                Support.TestPath("pdfbox", $"{fileName}.writeerror")
                            )
                        );
                        Support.DeleteOnExit(
                            JavaCompat.NewJavaFile(
                                Support.TestPath("pdfbox", outDir),
                                Support.TestPath("pdfbox", $"{fileName}.writeerror")
                            )
                        );
                    }
                }
                JavaCompat
                    .OpenFileOutput(
                        JavaCompat.NewJavaFile(
                            Support.TestPath("pdfbox", outDir),
                            Support.TestPath("pdfbox", $"{file.Name}.saveerror")
                        )
                    )
                    .Dispose();
                var tmpFile = JavaCompat.NewJavaFile(
                    JavaCompat.createTempFile("pdfbox", Support.TestPath("pdfbox", ".pdf"))
                );
                document.IsAllSecurityToBeRemoved = true;
                document.Save(tmpFile);
                JavaCompat.FileDelete(
                    JavaCompat.NewJavaFile(
                        Support.TestPath("pdfbox", outDir),
                        Support.TestPath("pdfbox", $"{file.Name}.saveerror")
                    )
                );
                Support.DeleteOnExit(
                    JavaCompat.NewJavaFile(
                        Support.TestPath("pdfbox", outDir),
                        Support.TestPath("pdfbox", $"{file.Name}.saveerror")
                    )
                );
                JavaCompat
                    .OpenFileOutput(
                        JavaCompat.NewJavaFile(
                            Support.TestPath("pdfbox", outDir),
                            Support.TestPath("pdfbox", $"{file.Name}.reloaderror")
                        )
                    )
                    .Dispose();
                Loader.LoadPDF(tmpFile).Dispose();
                JavaCompat.FileDelete(
                    JavaCompat.NewJavaFile(
                        Support.TestPath("pdfbox", outDir),
                        Support.TestPath("pdfbox", $"{file.Name}.reloaderror")
                    )
                );
                Support.DeleteOnExit(
                    JavaCompat.NewJavaFile(
                        Support.TestPath("pdfbox", outDir),
                        Support.TestPath("pdfbox", $"{file.Name}.reloaderror")
                    )
                );
                JavaCompat.FileDelete(tmpFile);
                Support.DeleteOnExit(tmpFile);
            }
        } catch (IOException) {
            failed = true;
            LOG.LogError("Error converting file {FileName}", file.Name);
            throw;
        }
        LOG.LogInformation("Comparing: {FileName}", file.Name);
        try {
            JavaCompat.FileDelete(
                JavaCompat.NewJavaFile(
                    Support.TestPath("pdfbox", outDir),
                    Support.TestPath("pdfbox", $"{file.Name}.cmperror")
                )
            );
            var outFiles = Support.ListFiles(
                Support.TestFile(Support.TestPath("pdfbox", outDir)),
                (dir, name) => {
                    return name.EndsWith(
                            Support.TestPath("pdfbox", ".png"),
                            StringComparison.Ordinal
                        )
                        && JavaCompat.StringStartsWith(
                            name,
                            Support.TestPath("pdfbox", file.Name),
                            0
                        )
                        && !name.EndsWith(
                            Support.TestPath("pdfbox", ".png-diff.png"),
                            StringComparison.Ordinal
                        );
                }
            );
            if (outFiles.Length == 0) {
                failed = true;
                LOG.LogWarning(
                    "*** TEST FAILURE *** Output missing for file: {FileName}",
                    file.Name
                );
            }
            foreach (var outFile in outFiles) {
                JavaCompat.FileDelete(
                    Support.TestFile(
                        Support.TestPath(
                            "pdfbox",
                            $"{JavaCompat.FileGetAbsolutePath(outFile)}-diff.png"
                        )
                    )
                );
                var inFile =
                    Support.TestFile(Support.TestPath("pdfbox", $"{inDir}/{outFile.Name}"));
                if (!File.Exists(inFile.FullName)) {
                    failed = true;
                    LOG.LogWarning(
                        "*** TEST FAILURE *** Input missing for file: {InFileName}",
                        inFile.Name
                    );
                } else {
                    if (!FilesAreIdentical(outFile, inFile)) {
                        var bim3 = DiffImages(
                            DrawingHelpers.ReadImage(inFile),
                            DrawingHelpers.ReadImage(outFile)
                        );
                        if (bim3 != null) {
                            failed = true;
                            LOG.LogWarning(
                                "*** TEST FAILURE *** Input and output not identical for file: {InFileName}",
                                inFile.Name
                            );
                            Support.WriteImage(
                                bim3,
                                "png",
                                Support.TestFile(
                                    Support.TestPath(
                                        "pdfbox",
                                        $"{JavaCompat.FileGetAbsolutePath(outFile)}-diff.png"
                                    )
                                )
                            );
                            Support.ErrorStream.WriteLine(
                                Support.TestPath(
                                    "pdfbox",
                                    $"Files differ: {JavaCompat.FileGetAbsolutePath(inFile)}\n              {JavaCompat.FileGetAbsolutePath(outFile)}"
                                )
                            );
                        } else {
                            LOG.LogInformation(
                                "*** TEST OK *** for file: {InFileName}",
                                inFile.Name
                            );
                            LOG.LogInformation("Deleting: {OutFileName}", outFile.Name);
                            JavaCompat.FileDelete(outFile);
                            Support.DeleteOnExit(outFile);
                        }
                    } else {
                        LOG.LogInformation("*** TEST OK *** for file: {InFileName}", inFile.Name);
                        LOG.LogInformation("Deleting: {OutFileName}", outFile.Name);
                        JavaCompat.FileDelete(outFile);
                        Support.DeleteOnExit(outFile);
                    }
                }
            }
        } catch (Exception e) when (e is not TypeInitializationException) {
            JavaCompat
                .OpenFileOutput(
                    JavaCompat.NewJavaFile(
                        Support.TestPath("pdfbox", outDir),
                        Support.TestPath("pdfbox", $"{file.Name}.cmperror")
                    )
                )
                .Dispose();
            failed = true;
            LOG.LogError(e, "Error comparing file output for {FileName}", file.Name);
        }
        return !failed;
    }

    static bool FilesAreIdentical(JavaFile left, JavaFile right) {
        if (left != null && right != null && File.Exists(left.FullName) && File.Exists(right.FullName)) {
            if (left.Length != right.Length) {
                return false;
            }
            var lin = JavaCompat.OpenFileInput(left);
            var rin = JavaCompat.OpenFileInput(right);
            try {
                var lbuffer = new byte[4096];
                var rbuffer = new byte[lbuffer.Length];
                int lcount;
                while ((lcount = JavaCompat.InputStreamRead(lin, lbuffer)) > 0) {
                    int bytesRead = 0;
                    int rcount;
                    while ((rcount = JavaCompat.InputStreamRead(
                                rin,
                                rbuffer,
                                bytesRead,
                                lcount - bytesRead
                            )
                        ) > 0
                    ) {
                        bytesRead += rcount;
                    }
                    for (int byteIndex = 0; byteIndex < lcount; byteIndex++) {
                        if ((sbyte)lbuffer[byteIndex] != (sbyte)rbuffer[byteIndex]) {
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
}
