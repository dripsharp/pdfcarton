// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using DripSharp.PdfCarton;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Text;
using SkiaSharp;

/// <summary>
/// Runs the same operations on each PDF as CorpusOracle.java does, and compares
/// each page with the one Java drew. See corpus.clj. Arguments: list of PDFs (id,
/// path, id of the PDF whose Java page to compare with), rows to write, folder with
/// Java's pages, seconds allowed for each PDF, folder for pictures of differing pages.
/// </summary>
static class Program {
    // A pixel counts as clearly different when any channel is off by more than this.
    const int ClearlyDifferent = 48;

    static readonly object Gate = new();
    static StreamWriter rows = null!;
    static string current = "";
    static long deadline;

    static int Main(string[] args) {
        rows = new StreamWriter(args[1]) { AutoFlush = true };
        var allowed = long.Parse(args[3], CultureInfo.InvariantCulture) * Stopwatch.Frequency;
        deadline = Stopwatch.GetTimestamp() + allowed;
        new Thread(StopWhenLate) { IsBackground = true }.Start();
        foreach (var line in File.ReadAllLines(args[0])) {
            var fields = line.Split('\t');
            Volatile.Write(ref deadline, Stopwatch.GetTimestamp() + allowed);
            current = fields[0];
            Row("start", "");
            Check(
                fields[1],
                Path.Combine(args[2], fields[2] + ".png"),
                Path.Combine(args[4], fields[0] + ".png")
            );
            Row("end", "");
        }
        return 0;
    }

    static void StopWhenLate() {
        while (Stopwatch.GetTimestamp() < Volatile.Read(ref deadline)) {
            Thread.Sleep(200);
        }
        Row("timeout", "");
        Process.GetCurrentProcess().Kill();
    }

    static void Check(string file, string javaPicture, string picture) {
        PDDocument? loaded = null;
        Attempt(
            "load",
            () => {
                loaded = Loader.LoadPDF(new FileInfo(file));
                return "ok";
            }
        );
        if (loaded == null) {
            return;
        }
        try {
            using var document = loaded;
            Attempt(
                "info",
                () => {
                    var info = document.DocumentInformation;
                    var form = document.DocumentCatalog.GetAcroForm(null!);
                    var fields = 0;
                    if (form != null) {
                        foreach (var _ in form.FieldTree) {
                            fields++;
                        }
                    }
                    return document.NumberOfPages
                        + " pages, version "
                        + document.Version.ToString("F1", CultureInfo.InvariantCulture)
                        + (document.IsEncrypted ? ", encrypted, " : ", ")
                        + fields
                        + " fields, "
                        + Hash(
                            (info.Title ?? "null")
                                + "\n"
                                + (info.Author ?? "null")
                                + "\n"
                                + (info.Producer ?? "null")
                        );
                }
            );
            Attempt(
                "text",
                () => {
                    var stripper = new PDFTextStripper();
                    stripper.LineSeparator = "\n";
                    stripper.PageEnd = "\n";
                    stripper.EndPage = 50;
                    var text = stripper.GetText(document);
                    return text.Length + " chars, " + Hash(text);
                }
            );
            Attempt(
                "render",
                () => {
                    using var image =
                        new PDFRenderer(document).RenderImageWithDPI(0, 72).ToSKBitmap();
                    ComparePages(image, javaPicture, picture);
                    return image.Width + "x" + image.Height;
                }
            );
            Attempt(
                "save",
                () => {
                    var saved = new MemoryStream();
                    document.Save(saved);
                    using var again = Loader.LoadPDF(saved.ToArray());
                    return again.NumberOfPages + " pages";
                }
            );
        } catch (Exception) {
            Row("close", "error");
        }
    }

    /// <summary>
    /// Writes the share of clearly different pixels, and for pages with more than
    /// a few a picture: Java, .NET, and where they differ.
    /// </summary>
    static void ComparePages(SKBitmap dotnet, string javaPicture, string picture) {
        if (!File.Exists(javaPicture)) {
            return;
        }
        using var java = SKBitmap.Decode(javaPicture);
        if (java.Width != dotnet.Width || java.Height != dotnet.Height) {
            return;
        }
        int width = java.Width, height = java.Height;
        SKColor[] expected = java.Pixels, actual = dotnet.Pixels;
        var different = 0;
        var errors = new byte[expected.Length];
        for (var i = 0; i < expected.Length; i++) {
            SKColor a = expected[i], b = actual[i];
            errors[i] = (byte)
                Math.Max(
                    Math.Abs(a.Red - b.Red),
                    Math.Max(Math.Abs(a.Green - b.Green), Math.Abs(a.Blue - b.Blue))
                );
            if (errors[i] > ClearlyDifferent) {
                different++;
            }
        }
        var share = different / (double)expected.Length;
        Row("pixels", share.ToString("F5", CultureInfo.InvariantCulture));
        if (share < 0.005) {
            return;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(picture)!);
        using var difference = new SKBitmap(new SKImageInfo(width, height, SKColorType.Bgra8888));
        var colors = new SKColor[errors.Length];
        for (var i = 0; i < errors.Length; i++) {
            var light = (byte)(255 - Math.Min(255, errors[i] * 4));
            colors[i] = new SKColor(255, light, light);
        }
        difference.Pixels = colors;
        using var all = new SKBitmap(new SKImageInfo(width * 3, height, SKColorType.Bgra8888));
        using (var canvas = new SKCanvas(all)) {
            canvas.DrawBitmap(java, 0, 0, SKSamplingOptions.Default);
            canvas.DrawBitmap(dotnet, width, 0, SKSamplingOptions.Default);
            canvas.DrawBitmap(difference, 2 * width, 0, SKSamplingOptions.Default);
        }
        using var output = File.Create(picture);
        all.Encode(output, SKEncodedImageFormat.Png, 100);
    }

    static void Attempt(string operation, Func<string> action) {
        string value;
        try {
            value = action();
        } catch (Exception error) {
            value = "error";
            var at = Regex.Match(error.StackTrace ?? "", @"at (?!System\.)\S+").Value;
            Row(
                operation + "-error",
                Regex.Replace(error.GetType().Name + ": " + error.Message + " " + at, @"\s+", " ")
            );
        }
        Row(operation, value);
    }

    // UTF-16, so unpaired surrogates count too.
    static string Hash(string text) => Convert
        .ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(text.AsSpan())), 0, 8)
        .ToLowerInvariant();

    static void Row(string operation, string value) {
        lock (Gate)
            rows.WriteLine(current + "\t" + operation + "\t" + value);
    }
}
