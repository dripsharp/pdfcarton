// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Buffers.Binary;
using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.Fonts.Cff;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.MultiPdf;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;
using DripSharp.PdfCarton.PdModel.Fdf;
using DripSharp.PdfCarton.PdModel.Fixup;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.PdfCarton.Preflight;
using DripSharp.PdfCarton.Preflight.Content;
using DripSharp.PdfCarton.Preflight.Font.Util;
using DripSharp.PdfCarton.Preflight.Parser;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Text;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Small PDFs that would keep a computer busy for minutes to centuries: numbers that
/// are far too large, objects that contain themselves, and objects that use the next
/// one twice, which use the next one twice, and so on.
/// AttackFileTests has the ones that ask for too much memory.
/// </summary>
public sealed class HostileFileTests : IDisposable {
    // Each of these takes a second or two at most. This leaves room for a slow machine.
    const int Seconds = 60;

    const string Font = "/Font<</F<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>>>";
    const string Form = "/Type/XObject/Subtype/Form/BBox[0 0 100 100]";

    public void Dispose() {
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;
        PdfCartonSettings.MaxPageCharacters = PdfCartonSettings.DefaultMaxPageCharacters;
        PdfCartonSettings.MaxImagePixels = PdfCartonSettings.DefaultMaxImagePixels;
    }

    // Without a time limit, so these do not depend on it.
    [Theory]
    [InlineData("mesh of type 6 with no bits")]
    [InlineData("mesh of type 7 with no bits")]
    [InlineData("optional content that contains itself")]
    [InlineData("sampled function of 1000x1000x1000")]
    [InlineData("widths for two billion characters")]
    [InlineData("character map with 1.3 billion entries")]
    [InlineData("annotation with forms used twice")]
    [InlineData("objects used twice")]
    [InlineData("array that contains itself")]
    public void EveryStepEnds(string attack) {
        PdfCartonSettings.MaxPageTime = null;
        var pdf = Build(attack);
        Assert.InRange(pdf.Length, 1, 1 << 20);

        Within(
            Seconds,
            () => {
                using var document = Load(pdf);
                TryRead(() => new PDFTextStripper().GetText(document));
                TryRead(() => new PDFRenderer(document).RenderImage(0));
                document.Save(new MemoryStream());
                using var again = Load(pdf);
                again.Save(new MemoryStream(), CompressParameters.NoCompression);
            }
        );
    }

    [Theory]
    [InlineData("forms used twice", true)]
    [InlineData("transparency groups used twice", false)]
    [InlineData("glyphs that draw the next font twice", false)]
    [InlineData("clips with thousands of crossings", false)]
    [InlineData("optional content used twice", false)]
    [InlineData("optional content expressions used twice", false)]
    [InlineData("mesh with corners a billion points away", false)]
    [InlineData("a million fills of the page", false)]
    [InlineData("function of 26 values", false)]
    public void APageEndsWhenItsTimeIsUp(string attack, bool hasText) {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(0.2);
        var pdf = Build(attack);
        Assert.InRange(pdf.Length, 1, 1 << 20);

        Within(
            Seconds,
            () => {
                using var document = Load(pdf);
                var error =
                    Assert.ThrowsAny<IOException>(() => new PDFRenderer(document).RenderImage(0));
                Assert.Equal(
                    "Page took longer than the limit of 0.2 seconds; raise PdfCartonSettings.MaxPageTime to allow it.",
                    error.Message
                );
                if (hasText) {
                    Assert.Equal(
                        error.Message,
                        Assert
                            .ThrowsAny<IOException>(() => new PDFTextStripper().GetText(document))
                            .Message
                    );
                }
            }
        );
    }

    [Fact]
    public void EveryPageGetsTheWholeTime() {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(0.5);
        using var slow = Load(Build("forms used twice"));
        using var quick = Load(
            Pdf("/MediaBox[0 0 100 100]", "4 0 R", Stream("", Bytes("1 0 0 rg 0 0 100 100 re f")))
        );
        var renderer = new PDFRenderer(quick);

        Assert.ThrowsAny<IOException>(() => new PDFRenderer(slow).RenderImage(0));
        for (var watch = Stopwatch.StartNew(); watch.ElapsedMilliseconds < 700; ) {
            using var page = renderer.RenderImage(0).ToSKBitmap();
            Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
        }
    }

    /// <summary>
    /// A zigzag of 300,000 lines that each cross all 160,000 subscanlines of a mask one
    /// pixel wide. The time must be looked at while they add their crossings, not only
    /// between the bands of rows, which here have 5,461 rows each.
    /// </summary>
    [Fact]
    public void AFillOfManyLongLinesEndsWhenTheTimeOfThePageIsUp() {
        const int lines = 300_000;
        const int height = 20_000;
        var types = new byte[lines + 2];
        var points = new SKPoint[lines + 1];
        for (var index = 0; index <= lines; index++) {
            types[index] = index == 0 ? Path2D.MoveSegment : Path2D.LineSegment;
            points[index] =
                new SKPoint((index + 0.5f) / (lines + 1), index % 2 == 0 ? -1 : height + 1);
        }
        types[lines + 1] = Path2D.CloseSegment;
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(0.5);

        // Without a look at the time inside a band, the first band alone takes far longer.
        Within(
            15,
            () => {
                using var budget = PageBudget.Begin();
                Assert.Throws<PageLimitException>(() => AntialiasedFill.Mask(
                    types,
                    types.Length,
                    points,
                    true,
                    new SKRectI(0, 0, 1, height)
                ));
            }
        );
    }

    [Theory]
    [InlineData("BT /F 9 Tf (abcde) Tj (fghij) Tj ET", 10)]
    [InlineData("BT /F 9 Tf /Span <</ActualText(abcdefghijkl)>> BDC (a) Tj EMC ET", 13)]
    public void TheCharactersOfAPageAreLimited(string contents, int characters) {
        using var document = Load(
            Pdf($"/MediaBox[0 0 100 100]/Resources<<{Font}>>", "4 0 R", Stream("", Bytes(contents)))
        );

        PdfCartonSettings.MaxPageCharacters = characters;
        Assert.StartsWith("abcde", new PDFTextStripper().GetText(document));
        PdfCartonSettings.MaxPageCharacters = characters - 1;
        var error = Assert.ThrowsAny<IOException>(() => new PDFTextStripper().GetText(document));
        Assert.Contains("PdfCartonSettings.MaxPageCharacters", error.Message);
        PdfCartonSettings.MaxPageCharacters = null;
        Assert.StartsWith("abcde", new PDFTextStripper().GetText(document));
    }

    // Every operator that PDF does not have was kept until the process ended.
    [Theory]
    [InlineData("x")]
    [InlineData("n")]
    [InlineData("t")]
    [InlineData("f")]
    [InlineData("B")]
    public void UnknownOperatorsGoWithTheirFile(string start) {
        // From two letters on, as short operators are looked up in another way.
        var names = Enumerable
            .Range(0, 2000)
            .Select(number =>
                start + string.Concat($"{number}".Select(digit => (char)(digit + 'a' - '0')))
            )
            .ToArray();

        var operators = ReadOperators(Contents(string.Join(' ', names)));

        Assert.Equal(names, operators.Select(found => found.Name));
        GC.Collect();
        Assert.DoesNotContain(operators, found => found.Operator.IsAlive);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static List<(string Name, WeakReference Operator)> ReadOperators(byte[] pdf) {
        var stripper = new UnknownOperators();
        using var document = Load(pdf);
        stripper.GetText(document);
        return stripper.Found;
    }

    sealed class UnknownOperators : PDFTextStripper {
        public readonly List<(string Name, WeakReference Operator)> Found = [];

        protected internal override void UnsupportedOperator(
            Operator @operator,
            IList<COSBase> operands
        ) => this.Found.Add((@operator.Name, new WeakReference(@operator)));
    }

    // Each stream without an end was searched for up to the end of the file. Loading reads
    // them all if there is no cross-reference table, and else the walk does, in the order of /Kids.
    [Theory]
    [InlineData("no table", 200_000, 0)]
    [InlineData("first to last", 30_000, 30_000)]
    [InlineData("last to first", 30_000, 30_000)]
    [InlineData("last to first, from each half in turn", 30_000, 30_000)]
    public void StreamsWithoutAnEndLoadInLinearTime(string order, int count, int found) {
        var pages = Enumerable.Range(3, count).ToArray();
        // Fewer pages with more data take as long to search, and less memory. Every e could be an end.
        var data = new string('e', order == "no table" ? 0 : 400);
        var bodies = pages.Select(page => $"<</Type/Page>>stream\n{data}").ToArray();
        if (order != "no table") {
            // The streams of the first half end here, and those of the second one nowhere.
            bodies[count / 2 - 1] += "\nendstream\nendobj\n";
        }
        var kids = order switch {
            "no table" or "first to last" => pages,
            "last to first" => pages.Reverse(),
            _ => Enumerable
                .Range(1, count / 2)
                .SelectMany(back => new[] { pages[count / 2 - back], pages[count - back] }),
        };
        var pdf = StreamsPdf(string.Concat(kids.Select(page => $"{page} 0 R ")), bodies);
        if (order == "no table") {
            pdf = pdf[..pdf.AsSpan().LastIndexOf("xref\n0 "u8)];
        }

        Within(
            Seconds,
            () => {
                using var document = Load(pdf);
                Assert.Equal(found, document.Pages.Count());
            }
        );
    }

    // What was found for one stream is used for others, which must not change their lengths.
    [Fact]
    public void TheLengthOfAStreamDoesNotDependOnTheOrderOfReading() {
        const int count = 60;
        string[] starts = ["", "\0binary", "text, long enough", "\r\n", "e", "ends"];
        string[] ends = [
            "\nendstream\nendobj\n",
            "\r\nendstream\nendobj\n",
            "\rendobj\n",
            "endendstream\nendobj\n",
            "\n\nendobj\n",
        ];
        var random = new Random(44);
        var bodies = Enumerable
            .Range(0, count)
            .Select(index =>
                $"<<{(index % 2 == 0 ? "/Length 7" : "")}>>stream\n{starts[index % starts.Length]}"
                    + string.Concat(Enumerable.Repeat("send \r\n", random.Next(700)))
                    // Nothing ends the last ones.
                    + (index % 8 == 7 && index < 50 ? ends[index / 8 % ends.Length] : "")
            )
            .ToArray();
        var pdf = StreamsPdf("", bodies);
        var keys = Enumerable.Range(3, count).ToArray();
        // Each from a document of its own, so that nothing was found before.
        var expected =
            keys.ToDictionary(key => key, key => ReadLengths(() => Load(pdf), [key])[key]);
        Assert.Contains(expected.Values, length => length > 20_000);
        Assert.Contains(null, expected.Values);

        Assert.Equal(expected, ReadLengths(() => Load(pdf), keys));
        Assert.Equal(expected, ReadLengths(() => Load(pdf), keys.Reverse()));
        for (var i = 0; i < 50; i++) {
            Assert.Equal(
                expected,
                ReadLengths(() => Load(pdf), keys.OrderBy(_ => random.Next()).ToArray())
            );
        }
    }

    // A file is read up to the end of a page of 4096 bytes at a time, so the first read of a
    // stream can be too short to tell whether the line end before endstream is part of it.
    [Fact]
    public void TheLengthOfAStreamAtTheEndOfAPageOfAFileDoesNotDependOnTheOrderOfReading() {
        // Binary data, so the line end after it is not part of it.
        var data = "\n\0" + new string('x', 12_000);
        var pdf = StreamsPdfAt([(0, "x"), (4095, $"{data}\nendstream\nendobj\n")]);

        FromFile(
            pdf,
            file => {
                Assert.Equal(data.Length, ReadLengths(() => Loader.LoadPDF(file), [4])[4]);
                Assert.Equal(data.Length, ReadLengths(() => Loader.LoadPDF(file), [3, 4])[4]);
            }
        );
        Assert.Equal(data.Length, ReadLengths(() => Load(pdf), [3, 4])[4]);
    }

    // The other sources cannot make the views that streams need.
    [Theory]
    [InlineData("array")]
    [InlineData("stream")]
    [InlineData("file")]
    [InlineData("mapped file")]
    public void TheLengthOfAStreamDoesNotDependOnTheOrderOfReadingWithAnySource(string source) {
        int[] offsets = [2046, 2047, 2048, 4084, 4085, 4086, 4094, 4095, 0];
        string[] starts = [
            "\n\0",
            "\0",
            "text, long enough",
            "\n\ntext, long enough",
            "\r\ntext, long enough",
        ];
        var random = new Random(44);
        foreach (var end in new[] { "\n", "\r\n", "\r" }) {
            var streams = starts
                .SelectMany(start => offsets.Select(offset => {
                    // Every page of the file that is in the data ends in \r\n.
                    var lines = string.Concat(Enumerable.Repeat("\r\n", 2100));
                    return (offset, data: start + lines[((offset + start.Length) % 2)..]);
                }))
                .ToArray();
            streams[^1].data += $"{new string('x', 9_000)}{end}endstream\nendobj\n";
            var pdf = StreamsPdfAt(streams);
            var keys = Enumerable.Range(3, streams.Length).ToArray();

            FromFile(
                pdf,
                file => {
                    PDDocument Open() => Loader.LoadPDF(source switch {
                        "array" => new RandomAccessReadBuffer(pdf),
                        "stream" => new RandomAccessReadBuffer(new MemoryStream(pdf)),
                        "file" => new RandomAccessReadBufferedFile(file),
                        _ => new RandomAccessReadMemoryMappedFile(file),
                    });
                    // Each from a document of its own, so that nothing was found before.
                    var expected =
                        keys.ToDictionary(key => key, key => ReadLengths(Open, [key])[key]);
                    Assert.DoesNotContain(null, expected.Values);

                    Assert.Equal(expected, ReadLengths(Open, keys));
                    Assert.Equal(expected, ReadLengths(Open, keys.Reverse()));
                    for (var i = 0; i < 5; i++) {
                        Assert.Equal(
                            expected,
                            ReadLengths(Open, keys.OrderBy(_ => random.Next()).ToArray())
                        );
                    }
                }
            );
        }
    }

    static void FromFile(byte[] pdf, Action<FileInfo> action) {
        var path = Path.GetTempFileName();
        try {
            File.WriteAllBytes(path, pdf);
            action(new FileInfo(path));
        } finally {
            File.Delete(path);
        }
    }

    /// <summary>Like StreamsPdf, with the data of each stream at an offset in a page of 4096 bytes.</summary>
    static byte[] StreamsPdfAt((int Offset, string Data)[] streams) {
        var bodies = new string[streams.Length];
        var position = StreamsPdf("", bodies).AsSpan().IndexOf("3 0 obj"u8);
        for (var i = 0; i < bodies.Length; i++) {
            var start = position + $"{i + 3} 0 obj<<>>stream\n".Length;
            var padding = (streams[i].Offset - start % 4096 + 4096) % 4096;
            bodies[i] = $"<<{new string(' ', padding)}>>stream\n{streams[i].Data}";
            position = start + padding + streams[i].Data.Length;
        }
        return StreamsPdf("", bodies);
    }

    // The length of each stream, or null if it cannot be read.
    static Dictionary<int, long?> ReadLengths(Func<PDDocument> load, IEnumerable<int> keys) {
        using var document = load();
        return keys.ToDictionary(
            key => key,
            key => (document.Document.GetObjectFromPool(new COSObjectKey(key, 0)).GetObject()
                    as COSStream
                )?.LengthInSource
        );
    }

    /// <summary>A PDF with a valid table. The bodies are numbered from 3, and nothing is added to end them.</summary>
    static byte[] StreamsPdf(string kids, string[] bodies) {
        var pdf = new StringBuilder("%PDF-1.7\n");
        var entries = new StringBuilder("0000000000 65535 f \n");
        var number = 0;
        foreach (var body in (string[])
            [
                "<</Type/Catalog/Pages 2 0 R>>\nendobj\n",
                $"<</Type/Pages/Count {bodies.Length}/Kids[{kids}]>>\nendobj\n",
                .. bodies,
            ]
        ) {
            entries.Append($"{pdf.Length:D10} 00000 n \n");
            pdf.Append($"{++number} 0 obj").Append(body);
        }
        var table = pdf.Length;
        pdf.Append($"xref\n0 {number + 1}\n{entries}");
        pdf.Append($"trailer\n<</Size {number + 1}/Root 1 0 R>>\nstartxref\n{table}\n%%EOF");
        return Bytes(pdf.ToString());
    }

    // The whole file was searched again for each wrong offset of a cross-reference section.
    [Fact]
    public void ManyWrongPrevOffsetsLoadInLinearTime() {
        const int count = 40_000;
        var pdf = new StringBuilder("%PDF-1.7\n%");
        // Each of these words makes a search look back for the start of its object.
        pdf.Insert(pdf.Length, "/XRef", count).Append('\n');
        var objects = new[] {
            "<</Type/Catalog/Pages 2 0 R>>",
            "<</Type/Pages/Kids[3 0 R]/Count 1>>",
            "<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>",
        };
        var entries = "0000000000 65535 f \n";
        for (var i = 0; i < objects.Length; i++) {
            entries += $"{pdf.Length:D10} 00000 n \n";
            pdf.Append($"{i + 1} 0 obj\n{objects[i]}\nendobj\n");
        }
        var first = pdf.Length;
        for (var i = 0; i < count; i++) {
            const string section = "xref\n0 0\ntrailer\n<</Prev {0:D10}>>\n";
            var next = pdf.Length + string.Format(section, 0).Length;
            // One byte past the start of the next section.
            pdf.AppendFormat(section, next + 1);
        }
        pdf.Append($"xref\n0 4\n{entries}trailer\n<</Size 4/Root 1 0 R>>\nstartxref\n{first}\n%%EOF");

        Within(
            Seconds,
            () => {
                using var document = Load(Bytes(pdf.ToString()));
                Assert.Equal(1, document.NumberOfPages);
                Assert.Equal(3, document.Document.XrefTable.Count);
            }
        );
    }

    // Every section parsed the stream again: 2 million free entries, which compress to 8 KB.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SectionsThatShareAnXRefStmLoadInLinearTime(bool differentSpacesBeforeIt) {
        const int count = 5000;
        const int free = 2_000_000;
        using var pdf = new MemoryStream();
        var offsets = new List<long>();
        pdf.Write(Bytes("%PDF-1.7\n"));
        foreach (var body in new[] {
            "<</Type/Catalog/Pages 2 0 R>>",
            "<</Type/Pages/Kids[3 0 R]/Count 1>>",
            "<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>",
        }) {
            offsets.Add(pdf.Position);
            pdf.Write(Bytes($"{offsets.Count} 0 obj\n{body}\nendobj\n"));
        }
        pdf.Write(Bytes(new string(' ', count)));
        var stream = pdf.Position;
        // Only the stream lists the page.
        var rows = new byte[4 * (1 + free)];
        rows[0] = 1;
        BinaryPrimitives.WriteUInt16BigEndian(rows.AsSpan(1), (ushort)offsets[2]);
        using var data = new MemoryStream();
        using (var zlib = new ZLibStream(data, CompressionLevel.SmallestSize, leaveOpen: true))
            zlib.Write(rows);
        pdf.Write([
            .. Bytes("4 0 obj\n"),
            .. Stream(
                $"/Type/XRef/Size {10 + free}/Index[3 1 10 {free}]/W[1 2 1]/Filter/FlateDecode",
                data.ToArray()
            ),
            .. Bytes("\nendobj\n"),
        ]);
        var first = pdf.Position;
        for (var i = 0; i < count; i++) {
            const string section = "xref\n0 0\ntrailer\n<</XRefStm {0:D10}/Prev {1:D10}>>\n";
            var next = pdf.Position + string.Format(section, 0, 0).Length;
            var offset = differentSpacesBeforeIt ? stream - i : stream;
            pdf.Write(Bytes(string.Format(section, offset, next)));
        }
        pdf.Write(
            Bytes(
                "xref\n0 3\n0000000000 65535 f \n"
                    + $"{offsets[0]:D10} 00000 n \n{offsets[1]:D10} 00000 n \n"
                    + $"trailer\n<</Size 5/Root 1 0 R>>\nstartxref\n{first}\n%%EOF"
            )
        );
        Assert.InRange(pdf.Length, 1, 400_000);

        Within(
            Seconds,
            () => {
                using var document = Load(pdf.ToArray());
                Assert.Equal(1, document.NumberOfPages);
                Assert.Equal(9, document.GetPage(0).MediaBox.Width);
                Assert.Equal(3, document.Document.XrefTable.Count);
            }
        );
    }

    // Any names of these pairs have the same Java hash, read forwards or backwards. Each key was
    // compared with all before it.
    [Theory]
    [InlineData("Aa", "BB")]
    [InlineData("aA", "BB")]
    public void KeysWithTheSameJavaHashLoadInLinearTime(string zero, string one) {
        const int bits = 18;
        var names = Enumerable
            .Range(0, 1 << bits)
            .Select(number => string.Concat(
                Enumerable.Range(0, bits).Select(bit => (number >> bit & 1) == 0 ? zero : one)
            ))
            .ToArray();
        var pdf = Numbered([
            Bytes("<</Type/Catalog/Pages 2 0 R/PieceInfo 3 0 R>>"),
            Bytes("<</Type/Pages/Kids[]/Count 0>>"),
            Bytes($"<<{string.Concat(names.Select((name, number) => $"/{name} {number}"))}>>"),
        ]);

        Within(
            Seconds,
            () => {
                using var document = Load(pdf);
                var keys = document.DocumentCatalog.COSObject.GetCOSDictionary(
                    COSName.GetPDFName("PieceInfo")
                );
                Assert.Equal(names, keys.KeySet().Select(key => key.Value));
                Assert.Equal(names.Length - 1, keys.GetInt(names[^1]));
            }
        );
    }

    // Without a table every object is read first. The trailer then passed its state on to each
    // of them with a call inside the call for the one before.
    [Theory]
    [InlineData("[{0}]")]
    [InlineData("<</A {0}>>")]
    public void ALongChainOfObjectsLoadsWithoutATable(string link) {
        const int count = 100_000;
        var pdf = Bytes(
            "%PDF-1.7\n1 0 obj<</Type/Catalog/Pages 2 0 R/X 4 0 R>>endobj\n"
                + "2 0 obj<</Type/Pages/Kids[3 0 R]/Count 1>>endobj\n"
                + "3 0 obj<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>endobj\n"
                + string.Concat(
                    Enumerable
                        .Range(4, count)
                        .Select(number =>
                            $"{number} 0 obj{link.Replace("{0}", $"{number + 1} 0 R")}endobj\n"
                        )
                )
                + $"{4 + count} 0 obj[]endobj\n"
        );

        Within(
            Seconds,
            () => {
                using var document = Load(pdf);
                Assert.Equal(1, document.NumberOfPages);
                var last = document.Document.GetObjectFromPool(new COSObjectKey(4 + count, 0));
                var array = Assert.IsType<COSArray>(last.GetObject());
                Assert.Same(document.Document.DocumentState, array.UpdateState.OriginDocumentState);
                Assert.False(array.IsNeedToBeUpdated);
            }
        );
    }

    [Fact]
    public void ALongChainOfNewObjectsIsMarkedForSaving() {
        var last = new COSArray();
        var first = last;
        for (var i = 0; i < 100_000; i++) {
            var next = new COSArray();
            next.Add(new COSObject(first));
            first = next;
        }
        using var document = new PDDocument();

        Within(
            Seconds,
            () => document.DocumentCatalog.COSObject.SetItem(COSName.GetPDFName("X"), first)
        );

        Assert.True(last.IsNeedToBeUpdated);
    }

    [Fact]
    public void ACrossReferenceStreamWithEmptyEntriesEnds() {
        var start =
            "%PDF-1.7\n1 0 obj<</Type/Catalog/Pages 2 0 R>>endobj 2 0 obj<</Type/Pages/Kids[]/Count 0>>endobj\n";
        byte[] pdf = [
            .. Bytes(start + "3 0 obj "),
            .. Stream(
                "/Type/XRef/Size 2000000000/Index[0 2000000000]/W[0 0 0]/Root 1 0 R",
                new byte[30]
            ),
            .. Bytes($"\nendobj\nstartxref\n{start.Length}\n%%EOF"),
        ];

        Within(Seconds, () => TryRead(() => Load(pdf).Dispose()));
    }

    // A row of 0 bytes was full before anything was read, so rows were written without an end.
    [Theory]
    [InlineData("/Columns 0")]
    [InlineData("/Colors 0")]
    [InlineData("/BitsPerComponent 0")]
    [InlineData("/Columns -1/Colors 3/BitsPerComponent 4")]
    [InlineData("/Colors -1/Columns -9/BitsPerComponent 16")]
    [InlineData("/BitsPerComponent 3")]
    // 2^32 + 8 bits, which is 8 as an int.
    [InlineData("/Colors 8/BitsPerComponent 1/Columns 536870913", "Stream decodes to more than")]
    public void PredictorsWithoutAUsableRowAreRefused(
        string row,
        string message = "Invalid predictor parameters"
    ) {
        void Refused(Action read) =>
            Assert.StartsWith(message, Assert.ThrowsAny<IOException>(read).Message);

        var data = "0 0 99 99 re f"u8.ToArray();
        foreach (var filter in new[] { "FlateDecode", "LZWDecode" }) {
            foreach (var predictor in new[] { 2, 12 }) {
                using var encoded = new MemoryStream();
                FilterFactory.Instance
                    .GetFilter(filter)
                    .Encode(new MemoryStream(data), encoded, new COSDictionary());
                // Page contents with one filter that is not in an array are drawn without their predictor.
                byte[] Encoded(string entries) => Stream(
                    $"{entries}/Filter[/{filter}]/DecodeParms[<</Predictor {predictor}{row}>>]",
                    encoded.ToArray()
                );

                var start =
                    "%PDF-1.7\n1 0 obj<</Type/Catalog/Pages 2 0 R>>endobj 2 0 obj<</Type/Pages/Kids[]/Count 0>>endobj\n";
                byte[] table = [
                    .. Bytes(start + "3 0 obj "),
                    .. Encoded("/Type/XRef/Size 4/W[1 2 1]/Root 1 0 R"),
                    .. Bytes($"\nendobj\nstartxref\n{start.Length}\n%%EOF"),
                ];

                Within(
                    Seconds,
                    () => {
                        using var source = new RandomAccessReadBuffer(table);
                        Refused(() => new PDFParser(source).Parse(false).Dispose());
                        // Without strictness the table is rebuilt, like any other damaged one.
                        using var rebuilt = Load(table);
                        Assert.Equal(0, rebuilt.NumberOfPages);

                        using var document =
                            Load(Pdf("/MediaBox[0 0 100 100]", "4 0 R", Encoded("")));
                        var contents = document.GetPage(0).COSObject.GetCOSStream(COSName.Contents);
                        Refused(() => contents.CreateInputStream());
                        // The contents are left out.
                        Assert.Equal("", new PDFTextStripper().GetText(document).Trim());
                        using var page = new PDFRenderer(document).RenderImage(0).ToSKBitmap();
                        Assert.Equal(SKColors.White, page.GetPixel(50, 50));
                    }
                );
            }
        }
    }

    [Theory]
    [InlineData(1, "0<</S/D>>2000000000<</S/D>>")]
    [InlineData(40, "0<</S/D>>")]
    public void PageLabelsAreReadForPagesThatExist(int depth, string labels) {
        var tree = Doubled(
            depth,
            4,
            next => Bytes(
                next == 0
                    ? $"<</Limits[0 0]/Nums[{labels}]>>"
                    : $"<</Limits[0 0]/Kids[{next} 0 R {next} 0 R]>>"
            )
        );

        Within(
            Seconds,
            () => {
                using var document = Load(Pdf("/MediaBox[0 0 9 9]/PieceInfo 4 0 R", "null", tree));
                var catalog = document.DocumentCatalog;
                catalog.COSObject.SetItem(
                    COSName.PageLabels,
                    document
                        .GetPage(0)
                        .COSObject.GetDictionaryObject(COSName.GetPDFName("PieceInfo"))
                );
                Assert.Equal(["1"], catalog.PageLabels.GetLabelsByPageIndices());
            }
        );
    }

    // Counting a page in the nodes above it followed their parents for ever.
    [Theory]
    [InlineData("4 0 R", "add", 2)]
    [InlineData("4 0 R", "remove", 0)]
    [InlineData("4 0 R", "remove page", 0)]
    [InlineData("4 0 R", "insert before", 2)]
    [InlineData("4 0 R", "insert after", 2)]
    [InlineData("2 0 R", "add", 2)]
    [InlineData("2 0 R", "remove", 0)]
    [InlineData("3 0 R", "add", 2)]
    [InlineData("3 0 R", "remove", 0)]
    public void PagesAreCountedOnceWhenTheirParentsAreACycle(
        string parent,
        string change,
        int pages
    ) {
        var pdf = Numbered([
            Bytes("<</Type/Catalog/Pages 2 0 R>>"),
            Bytes($"<</Type/Pages/Kids[3 0 R]/Count 1/Parent {parent}>>"),
            Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]>>"),
            Bytes("<</Type/Pages/Count 1/Parent 2 0 R>>"),
        ]);

        Within(
            Seconds,
            () => {
                using var document = Load(pdf);
                var tree = document.Pages;
                var page = document.GetPage(0);
                var above = tree.COSObject.GetCOSDictionary(COSName.Parent);
                switch (change) {
                    case "add":
                        document.AddPage(new PDPage());
                        break;
                    case "remove":
                        document.RemovePage(0);
                        break;
                    case "remove page":
                        document.RemovePage(page);
                        break;
                    case "insert before":
                        tree.InsertBefore(new PDPage(), page);
                        break;
                    case "insert after":
                        tree.InsertAfter(new PDPage(), page);
                        break;
                }

                Assert.Equal(pages, document.NumberOfPages);
                Assert.Equal(pages, tree.Count());
                if (parent == "4 0 R") {
                    Assert.Equal(pages, above.GetInt(COSName.Count));
                }
                using var saved = new MemoryStream();
                document.Save(saved);
                using var again = Load(saved.ToArray());
                Assert.Equal(pages, again.NumberOfPages);
            }
        );
    }

    // Looking for the root of the page tree followed the parents for ever.
    [Theory]
    [InlineData("4 0 R", "null")]
    [InlineData("5 0 R", "<</Parent 4 0 R>>")]
    [InlineData("5 0 R", "<</Type/Pages/Kids[4 0 R]/Count 1/Parent 5 0 R>>")]
    public void ADestinationWhoseParentsAreACycleHasNoPageNumber(string parent, string next) {
        var pdf = Numbered([
            Bytes("<</Type/Catalog/Pages 2 0 R/OpenAction[4 0 R/Fit]>>"),
            Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"),
            Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]>>"),
            Bytes($"<</Type/Page/Parent {parent}>>"),
            Bytes(next),
        ]);

        Within(Seconds, () => Assert.Equal(-1, OpenedPage(pdf)));
    }

    // Each node of the page tree lists the next one twice, so a page was looked for 2^depth times.
    // The pages of the last node still count as often as they are listed, as they do for GetPage.
    [Theory]
    [InlineData(3, true, 8)]
    [InlineData(20, true, 1 << 20)]
    [InlineData(60, true, -1)]
    [InlineData(100, true, -1)]
    [InlineData(100, false, -1)]
    public void APageIsFoundInNodesThatAreListedTwice(int depth, bool listed, int index) {
        // The nodes are 5 and up. The last of them has the one page 3.
        var pdf = Numbered([
            Bytes("<</Type/Catalog/Pages 2 0 R/OpenAction[4 0 R/Fit]>>"),
            Bytes($"<</Type/Pages/Kids[5 0 R {(listed ? "4 0 R" : "")}]/Count {(1L << Math.Min(depth, 20)) + 1}>>"),
            Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]>>"),
            Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]>>"),
            .. Enumerable
                .Range(0, depth)
                .Select(i => Bytes(
                    $"<</Type/Pages/Kids[{6 + i} 0 R {6 + i} 0 R]/Count {1L << Math.Min(depth - i, 20)}/Parent 2 0 R>>"
                )),
            Bytes("<</Type/Pages/Kids[3 0 R]/Count 1/Parent 2 0 R>>"),
        ]);

        Within(
            Seconds,
            () => {
                Assert.Equal(index, OpenedPage(pdf));
                if (index >= 0) {
                    using var document = Load(pdf);
                    var page = document.GetPage(index);
                    Assert.Equal(index, document.Pages.IndexOf(page));
                }
            }
        );
    }

    // Many nodes that share one array of kids, and a node that lists itself.
    [Fact]
    public void APageIsFoundAfterNodesThatShareTheirKids() {
        const int count = 5_000;
        var pdf = Numbered([
            Bytes("<</Type/Catalog/Pages 2 0 R/OpenAction[4 0 R/Fit]>>"),
            Bytes($"<</Type/Pages/Kids[{Repeat("<</Type/Pages/Kids 5 0 R/Count 5000>>", count)}2 0 R 4 0 R]/Count 1>>"),
            Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]>>"),
            Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]>>"),
            Bytes($"[{Repeat("3 0 R ", count)}]"),
        ]);

        Within(Seconds, () => Assert.Equal(count * count, OpenedPage(pdf)));
    }

    static int OpenedPage(byte[] pdf) {
        using var document = Load(pdf);
        var destination = Assert.IsAssignableFrom<PDPageDestination>(document.DocumentCatalog.OpenAction);
        return destination.RetrievePageNumber();
    }

    // Looking for the root of the structure tree followed the parents for ever.
    [Theory]
    [InlineData("5 0 R", "null", "P")]
    [InlineData("6 0 R", "<</Type/StructElem/S/Div/P 5 0 R/K 5 0 R>>", "P")]
    [InlineData("6 0 R", "<</Type/StructElem/S/Div/P 6 0 R/K 5 0 R>>", "P")]
    [InlineData("6 0 R", "<</Type/StructElem/S/Div/P 4 0 R/K 5 0 R>>", "H1")]
    public void AStructureElementWhoseParentsAreACycleHasItsOwnType(
        string parent,
        string next,
        string type
    ) {
        var pdf = Numbered([
            Bytes("<</Type/Catalog/Pages 2 0 R/StructTreeRoot 4 0 R>>"),
            Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"),
            Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]>>"),
            Bytes("<</Type/StructTreeRoot/K 5 0 R/RoleMap<</P/H1>>>>"),
            Bytes($"<</Type/StructElem/S/P/P {parent}>>"),
            Bytes(next),
        ]);

        Within(
            Seconds,
            () => {
                using var document = Load(pdf);
                var kid = Assert.Single(document.DocumentCatalog.StructureTreeRoot.Kids);
                Assert.Equal(type, Assert.IsType<PDStructureElement>(kid).StandardStructureType);
            }
        );
    }

    // Subroutine n calls n + 1 twice, 60 times over.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GlyphProgramsEnd(bool type2) {
        const int depth = 60;
        // One byte holds -107 to 107. Type 2 adds a bias of 107 to the numbers of subroutines.
        byte Number(int value) => (byte)(value + 139 - (type2 ? 107 : 0));
        var subroutines = Enumerable
            .Range(1, depth)
            .Select(next => next == depth
                ? [11]
                : new[] { Number(next), (byte)10, Number(next), (byte)10, (byte)11 }
            )
            .ToArray();
        byte[] glyph = [Number(0), 10, 14];

        Within(
            Seconds,
            () => TryRead(() => {
                if (type2) {
                    new Type2CharStringParser("X").Parse(glyph, [], subroutines, "a");
                } else {
                    new Type1CharStringParser("X").Parse(glyph, subroutines.ToList(), "a");
                }
            })
        );
    }

    // One font whose glyphs take long must not hold up the others.
    [Fact]
    public void AGlyphIsDrawnWhileAnotherFontDrawsOne() {
        var other = new Type1CharString(new Glyphs(() => throw new IOException()), "Y", "B", []);
        var drawn = false;
        var glyph = new Type1CharString(
            new Glyphs(() => {
                Within(Seconds, () => drawn = other.Path.IsEmpty);
                return other;
            }),
            "X",
            "A",
            [0, 0, 0, 65, 65, CharStringCommand.GetInstance(12, 6)]
        );
        Assert.True(glyph.Path.IsEmpty);
        Assert.True(drawn);
    }

    sealed class Glyphs(Func<Type1CharString> get) : IType1CharStringReader {
        public Type1CharString GetType1CharString(string name) => get();
    }

    // Glyph 0 is a contour with the given number of points. Each of the others is the one before it,
    // so many times. A font of 5000 glyphs or more keeps none of them, so it reads them all again.
    [Theory]
    [InlineData(60, 1, 2, 3)]
    [InlineData(60, 1, 5000, 3)]
    [InlineData(60, 2, 2, 3)]
    [InlineData(60, 2, 5000, 3)]
    [InlineData(16, 2, 2, 3)]
    [InlineData(16, 2, 5000, 3)]
    [InlineData(16, 1, 5000, 65536)]
    [InlineData(8, 2, 2, 60000)]
    [InlineData(3, 5000, 5000, 0)]
    public void GlyphsMadeOfOtherGlyphsEnd(int depth, int copies, int glyphs, int points) {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(20);
        var font = CompositeGlyphs(depth, copies, glyphs, points);
        // The last glyph is all of them at once. Drawing them from the first on lets the font keep them.
        var last = $"{depth:X4}";
        var all = string.Concat(Enumerable.Range(0, depth + 1).Select(glyph => $"{glyph:X4}"));

        Within(
            Seconds,
            () => {
                foreach (var text in (string[])[last, all]) {
                    foreach (var simple in (bool[])[false, true]) {
                        using var document =
                            Load(TrueTypePage(font, text, 1, simple, "1 0 0 rg 0 0 10 10 re f"));
                        new PDFTextStripper().GetText(document);
                        using var page = new PDFRenderer(document).RenderImage(0).ToSKBitmap();
                        Assert.Equal(SKColors.Red, page.GetPixel(5, 95));
                    }
                }
            }
        );
    }

    [Fact]
    public void AGlyphOverALimitIsLeftOut() {
        static GlyphData Last(int depth, int copies, int points) => new TTFParser(true)
            .Parse(new RandomAccessReadBuffer(CompositeGlyphs(depth, copies, 5000, points)))
            .Glyph.GetGlyph(depth);

        Assert.Equal(3, Last(16, 1, 3).Description.PointCount);
        Assert.Equal(0, Last(17, 1, 3).Description.PointCount);
        Assert.Equal(65536, Last(1, 2, 32768).Description.PointCount);
        Assert.ThrowsAny<IOException>(() => Last(1, 2, 32769));
        Assert.Equal(4096 * 3, Last(1, 4096, 3).Description.PointCount);
        Assert.ThrowsAny<IOException>(() => Last(1, 4097, 3));
    }

    // Each level moves the one before it by one more, and draws it a second time.
    [Theory]
    [InlineData(2)]
    [InlineData(5000)]
    public void GlyphsMadeOfOtherGlyphsKeepTheirPoints(int glyphs) {
        var bytes = CompositeGlyphs(2, 2, glyphs, 3);
        var font = new TTFParser(true).Parse(new RandomAccessReadBuffer(bytes));

        var glyph = font.Glyph.GetGlyph(2).Description;

        Assert.Equal(12, glyph.PointCount);
        Assert.Equal(4, glyph.ContourCount);
        Assert.Equal([2, 5, 8, 11], Enumerable.Range(0, 4).Select(glyph.GetEndPtOfContours));
        int[] x = [0, 500, 250];
        int[] y = [0, 0, 500];
        int[] moved = [0, 1, 1, 2];
        for (var i = 0; i < 12; i++) {
            Assert.Equal(x[i % 3] + moved[i / 3], glyph.GetXCoordinate(i));
            Assert.Equal(y[i % 3] - moved[i / 3], glyph.GetYCoordinate(i));
            Assert.Equal(1, glyph.GetFlags(i));
        }
        Assert.Equal(0, glyph.GetXCoordinate(12));

        foreach (var simple in (bool[])[false, true]) {
            using var document = Load(TrueTypePage(bytes, "0002", 40, simple, ""));
            using var page = new PDFRenderer(document).RenderImage(0).ToSKBitmap();
            Assert.Equal(SKColors.Black, page.GetPixel(20, 45));
        }
    }

    // Every group maps the same codes. The font is used if its cmap can be read, and left out if not.
    [Theory]
    [InlineData(4, 32767)]
    [InlineData(12, 87000)]
    [InlineData(13, 87000)]
    public void CmapsWhoseGroupsOverlapEnd(int format, int groups) {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(10);
        var font = TrueTypeFont(65535, Cmap(1, true, OverlappingCmap(format, groups)));

        Within(
            Seconds,
            () => {
                using var document =
                    Load(TrueTypePage(font, "0041", 10, false, "1 0 0 rg 0 0 10 10 re f"));
                new PDFTextStripper().GetText(document);
                using var page = new PDFRenderer(document).RenderImage(0).ToSKBitmap();
                Assert.Equal(SKColors.Red, page.GetPixel(5, 95));
            }
        );
    }

    // Most of these codes repeat. The different ones alone are within the limit.
    [Theory]
    [InlineData(2, 4000, false)]
    [InlineData(2, 4000, true)]
    [InlineData(8, 65536, false)]
    [InlineData(8, 65536, true)]
    public void AFontWhoseCmapMapsTooManyCodesIsReplaced(int format, int groups, bool simple) {
        PdfCartonSettings.MaxPageTime = null;

        AssertReplaced(OverlappingCmap(format, groups), simple);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AFontWhoseCmapHasAGlyphPastTheLastOneIsReplaced(bool simple) =>
        AssertReplaced(CmapGroups8(('A', 'A', 65535)), simple);

    [Fact]
    public void ACmapOfFormat8MayUseTheLastGlyphButNotTheNext() {
        Assert.Equal(65534, ReadCmap(CmapGroups8(('A', 'B', 65533))).GetGlyphId('B'));
        var error = Assert.Throws<IOException>(() => ReadCmap(CmapGroups8(('A', 'B', 65534))));
        Assert.Equal("CMap contains an invalid glyph index", error.Message);
    }

    static void AssertReplaced(byte[] subtable, bool simple) {
        var font = TrueTypeFont(65535, Cmap(1, true, subtable));
        Within(
            Seconds,
            () => {
                using var document =
                    Load(TrueTypePage(font, "0041", 10, simple, "1 0 0 rg 0 0 10 10 re f"));
                var loaded = document.GetPage(0).Resources.GetFont(COSName.GetPDFName("F"));
                Assert.True(loaded.IsDamaged);
                Assert.False(loaded.IsEmbedded);
                new PDFTextStripper().GetText(document);
                using var page = new PDFRenderer(document).RenderImage(0).ToSKBitmap();
                Assert.Equal(SKColors.Red, page.GetPixel(5, 95));
            }
        );
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(8)]
    [InlineData(12)]
    [InlineData(13)]
    public void ReadingACmapEndsWhenTheTimeOfThePageIsUp(int format) {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        using var budget = PageBudget.Begin();
        Thread.Sleep(100);

        Assert.Throws<PageLimitException>(() => ReadCmap(OverlappingCmap(format, 2)));
    }

    /// <summary>
    /// The mapper loads its own font in the initializer of a static field. If that fails once, no later
    /// document can use it. The test makes a mapper of its own, so that a failure stays in the test.
    /// </summary>
    [Fact]
    public void TheFontsOfTheMapperLoadWhenTheTimeOfThePageIsUp() {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        using var budget = PageBudget.Begin();
        Thread.Sleep(100);

        Assert.NotNull(new FontMapperImpl());
        Assert.Throws<PageLimitException>(PageBudget.Check);
    }

    [Fact]
    public void ASystemFontLoadsWhenTheTimeOfThePageIsUp() {
        var info = new FileSystemFontProvider.FSFontInfo(
            new FileInfo(
                Support.TestPath("fontbox", "src/test/resources/ttf/LiberationSans-Regular.ttf")
            ),
            FontFormat.Ttf,
            "LiberationSans",
            null,
            0,
            0,
            0,
            0,
            0,
            null,
            new FileSystemFontProvider(new FontCache()),
            "",
            0
        );
        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        using var budget = PageBudget.Begin();
        Thread.Sleep(100);

        Assert.Equal("LiberationSans", info.Font?.Name);
        Assert.Throws<PageLimitException>(PageBudget.Check);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AFontIsNotReplacedBecauseTheTimeOfThePageIsUp(bool simple) {
        var font = TrueTypeFont(100, Cmap(1, true, CmapGroups(12, (0, 99, 0))));
        using var document = Load(TrueTypePage(font, "0041", 10, simple, ""));
        var resources = document.GetPage(0).Resources;
        var name = COSName.GetPDFName("F");
        // If the font were replaced, the mapper must not be used for the first time after the time is up.
        _ = FontMappers.Instance;

        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        using (PageBudget.Begin()) {
            Thread.Sleep(100);
            Assert.Throws<PageLimitException>(() => resources.GetFont(name));
        }
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;

        var loaded = resources.GetFont(name);
        Assert.True(loaded.IsEmbedded);
        Assert.False(loaded.IsDamaged);
    }

    [Fact]
    public void ACmapMapsNoMoreCodesThanUnicodeHas() {
        // 17 times 65535 codes is just below the limit.
        Assert.Equal('A', ReadCmap(CmapSegments(17)).GetGlyphId('A'));
        Assert.Throws<LimitExceededException>(() => ReadCmap(CmapSegments(18)));
        foreach (var format in (int[])[2, 8]) {
            Assert.Equal('A', ReadCmap(OverlappingCmap(format, 17)).GetGlyphId('A'));
            Assert.Throws<LimitExceededException>(() => ReadCmap(OverlappingCmap(format, 18)));
        }
        foreach (var format in (int[])[12, 13]) {
            var subtable = CmapGroups(format);
            BinaryPrimitives.WriteInt32BigEndian(subtable.AsSpan(12), 0x110001);
            Assert.Throws<LimitExceededException>(() => ReadCmap(subtable));
        }
    }

    static byte[] OverlappingCmap(int format, int groups) => format switch {
        2 => CmapSubheaders(groups),
        4 => CmapSegments(groups),
        8 => CmapGroups8([.. Enumerable.Repeat((0, 65534, 0), groups)]),
        _ => CmapGroups(format, [.. Enumerable.Repeat((0, 0x10FFFF, 0), groups)]),
    };

    /// <summary>A cmap subtable of format 2. Each subheader maps 65535 codes to the glyphs 0 to 65534.</summary>
    static byte[] CmapSubheaders(int count) => [
        .. Words(2, 0, 0),
        .. new byte[2 * 255],
        .. Words(8 * (count - 1)),
        // The offset is from its own place to the glyphs, which follow the last subheader.
        .. Enumerable.Range(0, count).SelectMany(i => Words(0, 65535, 0, 8 * (count - 1 - i) + 2)),
        .. Words([.. Enumerable.Range(0, 65535)]),
    ];

    /// <summary>A cmap subtable of format 8 whose codes all have 16 bits.</summary>
    static byte[] CmapGroups8(params (int First, int Last, int Glyph)[] groups) => [
        .. Words(8, 0),
        .. BigEndian32(0, 0),
        .. new byte[8192],
        .. BigEndian32(groups.Length),
        .. groups.SelectMany(group => BigEndian32(group.First, group.Last, group.Glyph)),
    ];

    static CmapSubtable ReadCmap(byte[] subtable) => new TTFParser(true)
        .Parse(new RandomAccessReadBuffer(TrueTypeFont(65535, Cmap(1, true, subtable))))
        .Cmap.Cmaps.Single();

    /// <summary>A TrueType font whose maxp table allows any depth. Copy n of a glyph is moved by (n, -n).</summary>
    static byte[] CompositeGlyphs(
        int depth,
        int copies,
        int minimumGlyphs,
        int points,
        params (string Tag, byte[] Data)[] others
    ) {
        var count = Math.Max(depth + 1, minimumGlyphs);
        using var glyphs = new MemoryStream();
        var offsets = new List<int> { 0 };
        if (points == 3) {
            glyphs.Write([
                .. Words(1, 0, 0, 500, 500, 2, 0),
                1,
                1,
                1,
                .. Words(0, 500, -250, 0, 0, 500),
                0,
            ]);
        } else if (points > 0) {
            // Two contours, as a single one that ends at point 65535 is taken for an empty glyph.
            // Points that are where the last one was take no bytes, and one flag stands for 256 of them.
            glyphs.Write(Words(2, 0, 0, 500, 500, 0, points - 1, 0));
            for (var left = points; left > 0; left -= 256) {
                glyphs.Write([1 | 8 | 16 | 32, (byte)(Math.Min(left, 256) - 1)]);
            }
        }
        for (var glyph = 1; glyph <= count; glyph++) {
            glyphs.Write(new byte[glyphs.Length % 2]);
            offsets.Add((int)glyphs.Length);
            if (glyph <= depth) {
                glyphs.Write(Words(-1, 0, 0, 500, 500));
                for (var copy = 0; copy < copies; copy++) {
                    // The offsets are x and y, in one byte each, and more components follow.
                    glyphs.Write(Words(2 | (copy < copies - 1 ? 32 : 0), glyph - 1));
                    glyphs.Write([(byte)(copy % 100), (byte)-(copy % 100)]);
                }
            }
        }
        (string Tag, byte[] Data)[] tables = [
            ("glyf", glyphs.ToArray()),
            (
                "head",
                [
                    // Version, magic number and flags, units per em, dates and box, format of loca.
                    .. Words(1, 0, 0, 0, 0, 0, 0x5f0f, 0x3cf5, 0, 1000),
                    .. new byte[20],
                    .. Words(1000, 1000, 0, 8, 2, 1, 0),
                ]
            ),
            ("hhea", Words(1, 0, 800, -200, 0, 1000, 0, 0, 1000, 1, 0, 0, 0, 0, 0, 0, 0, 1)),
            ("hmtx", Words(1000, 0)),
            ("loca", Words([.. offsets.SelectMany(offset => (int[])[offset >> 16, offset])])),
            ("maxp", Words(1, 0, count, 100, 10, 100, 10, 1, 0, 0, 0, 0, 0, 0, 65535, 65535)),
            .. others,
        ];
        using var font = new MemoryStream();
        font.Write(Words(1, 0, tables.Length, 0, 0, 0));
        var position = 12 + 16 * tables.Length;
        foreach (var (tag, data) in tables) {
            font.Write([
                .. Bytes(tag),
                .. Words(0, 0, position >> 16, position, data.Length >> 16, data.Length),
            ]);
            position += (data.Length + 3) / 4 * 4;
        }
        foreach (var (_, data) in tables) {
            font.Write([.. data, .. new byte[(4 - data.Length % 4) % 4]]);
        }
        return font.ToArray();
    }

    static byte[] Words(params int[] values) => [
        .. values.SelectMany(value => (byte[])[(byte)(value >> 8), (byte)value]),
    ];

    static byte[] Repeated(int value, int count) => Words([.. Enumerable.Repeat(value, count)]);

    // Many records of the table that substitutes glyphs lead to the same data. Without the limits these
    // take from 400 MB up, which a failure can still use without harm to the computer.
    [Theory]
    [InlineData("scripts and languages")]
    [InlineData("languages inside each other")]
    [InlineData("features")]
    [InlineData("features inside each other")]
    [InlineData("features with the same lookup")]
    [InlineData("lookups with single glyphs")]
    [InlineData("lookups with a list of glyphs")]
    [InlineData("lookups with an extension")]
    [InlineData("lookups with sequences")]
    [InlineData("lookups with alternates")]
    [InlineData("lookups with ligatures")]
    [InlineData("lookups with ranges")]
    public void SharedSubstitutionTablesStayWithinMemory(string attack) {
        const int glyphs = 20000;
        // Every number is 65535, so it is the count of any table that begins in it.
        var full = Repeated(65535, 70000);
        var shared = attack switch {
            "scripts and languages" => Gsub(Scripts(40, 40, 0, full), Features(1, 0, FirstLookup)),
            "languages inside each other" => Gsub(
                Scripts(1, 1600, 2, full),
                Features(1, 0, FirstLookup)
            ),
            "features" => Gsub(AllFeatures(1600), Features(1600, 0, full)),
            "features inside each other" => Gsub(AllFeatures(1600), Features(1600, 2, full)),
            "features with the same lookup" => Gsub(
                AllFeatures(50),
                Features(50, 6, [.. Enumerable.Repeat(FirstLookup, 50).SelectMany(table => table)]),
                Lookups(1, 1, [.. Words(1, 6, 1), .. Words(2, 1, 0, 65535, 0)])
            ),
            "lookups with single glyphs" => WithLookups(
                1,
                1600,
                [.. Words(1, 6, 1), .. Words(1, 65535), .. full]
            ),
            "lookups with a list of glyphs" => WithLookups(
                1,
                3000,
                [.. Words(2, 6 + 2 * glyphs, glyphs), .. Repeated(7, glyphs), .. Coverage(glyphs)]
            ),
            "lookups with an extension" => WithLookups(
                7,
                1600,
                [.. Words(1, 1, 0, 8), .. Words(1, 6, 1), .. Words(1, 65535), .. full]
            ),
            "lookups with sequences" => WithLookups(2, 1, Sets(1600, full)),
            "lookups with alternates" => WithLookups(3, 1, Sets(1600, full)),
            "lookups with ligatures" => WithLookups(
                4,
                1,
                Sets(1600, [.. Words(5000), .. Repeated(2 + 2 * 5000, 5000), .. Words(7, 1)])
            ),
            "lookups with ranges" => WithLookups(
                1,
                1,
                [
                    .. Words(1, 6, 1),
                    .. Words(2, 1600),
                    .. Enumerable.Repeat(Words(0, 65535, 0), 1600).SelectMany(range => range),
                ]
            ),
            _ => throw new ArgumentException(attack),
        };
        var bytes = CompositeGlyphs(0, 0, 1, 3, ("GSUB", shared));
        Assert.InRange(bytes.Length, 1, 1 << 18);

        Within(
            Seconds,
            () => {
                var allocated = Allocated(() => {
                    var font = new TTFParser(true).Parse(new RandomAccessReadBuffer(bytes));
                    Assert.True(font.Gsub.Initialized);
                    // The rest of the font is of use.
                    Assert.Equal(3, font.Glyph.GetGlyph(0).Description.PointCount);
                    Assert.Equal(1, font.Gsub.GetSubstitution(1, ["zzzz"], []));
                });
                Assert.InRange(allocated, 0, 150L << 20);

                using var document = Load(TrueTypePage(bytes, "0000", 40, false, ""));
                new PDFTextStripper().GetText(document);
                using var page = new PDFRenderer(document).RenderImage(0).ToSKBitmap();
                Assert.Equal(SKColors.Black, page.GetPixel(20, 45));
            }
        );
    }

    // Both features have the same tag. The last language decides, although its table was read before.
    [Theory]
    [InlineData(0, 1, 0)]
    [InlineData(1, 0, 1)]
    [InlineData(0, 0, 1)]
    [InlineData(1, 1, 1)]
    public void LanguagesThatShareATableKeepTheirOrder(params int[] languages) {
        // The offsets are those of two tables with one feature each.
        var scripts = Words([
            1,
            0x6c61,
            0x746e,
            8,
            0,
            languages.Length,
            .. languages.SelectMany((table, i) =>
                (int[])[0x4141, 0x4141 + i, 4 + 6 * languages.Length + 8 * table]
            ),
            0,
            65535,
            1,
            0,
            0,
            65535,
            1,
            1,
        ]);
        var features = Words(2, 0x6c69, 0x6761, 14, 0x6c69, 0x6761, 20, 0, 1, 0, 0, 1, 1);
        // Two lookups that add 10 and 20 to glyph 5, and share the list with that glyph.
        var lookups = Words([2, 6, 14, 1, 0, 1, 16, 1, 0, 1, 14, 1, 12, 10, 1, 6, 20, 1, 1, 5]);
        var bytes = CompositeGlyphs(0, 0, 1, 3, ("GSUB", Gsub(scripts, features, lookups)));

        var data = new TTFParser(true).Parse(new RandomAccessReadBuffer(bytes)).GsubData;

        Assert.Equal(["liga"], data.SupportedFeatures);
        Assert.Equal(15 + 10 * languages[^1], data.GetFeature("liga").GetReplacementForGlyphs([5]));
    }

    // Records can name the same bytes, or bytes that overlap, or have nothing but their numbers.
    [Theory]
    [InlineData("the same bytes", 2000)]
    [InlineData("bytes that overlap", 2000)]
    [InlineData("no bytes", 65535)]
    public void NamesThatShareBytesStayWithinMemory(string attack, int records) {
        const int storage = 65535;
        var names = Names(
            new byte[storage],
            [
                .. Enumerable
                    .Range(0, records)
                    .Select(i => attack switch {
                            "the same bytes" => (1, 0, 0, 1, storage, 0),
                            "bytes that overlap" => (1, 0, i, 1, storage - i, i),
                            _ => (i, i, i, i, 0, 0),
                        }
                    ),
            ]
        );
        var bytes = CompositeGlyphs(0, 0, 1, 3, ("name", names));
        var normal =
            CompositeGlyphs(0, 0, 1, 3, ("name", Names(new byte[storage], (1, 0, 0, 1, 9, 0))));

        Within(
            Seconds,
            () => {
                Extract(normal);
                var usual = Allocated(() => Extract(normal));
                var allocated = Allocated(() => Extract(bytes));
                Assert.InRange(allocated, 0, usual + (32L << 20));

                var font = new TTFParser(true).Parse(new RandomAccessReadBuffer(bytes));
                Assert.Equal(records, font.Naming.NameRecords.Count);
                // The rest of the font is of use.
                Assert.Equal(3, font.Glyph.GetGlyph(0).Description.PointCount);
            }
        );

        static void Extract(byte[] font) {
            using var document = Load(TrueTypePage(font, "0000", 40, false, ""));
            new PDFTextStripper().GetText(document);
        }
    }

    [Fact]
    public void NamesThatShareBytesAreAllRead() {
        // A byte order mark and the letter A. Only some platforms look for the mark.
        var bytes = CompositeGlyphs(
            0,
            0,
            1,
            3,
            (
                "name",
                Names(
                    [0xfe, 0xff, 0, 0x41],
                    (0, 3, 0, 1, 4, 0),
                    (3, 1, 1033, 1, 4, 0),
                    (2, 1, 0, 1, 4, 0),
                    (1, 0, 0, 1, 4, 0),
                    (1, 0, 0, 6, 1, 3),
                    (1, 0, 0, 2, 2, 2)
                )
            )
        );

        var naming = new TTFParser(true).Parse(new RandomAccessReadBuffer(bytes)).Naming;

        Assert.Equal(
            ["A", "A", "\ufeffA", "\u00fe\u00ff\0A", "A", "\0A"],
            naming.NameRecords.Select(record => record.String)
        );
        Assert.Equal("A", naming.FontFamily);
        Assert.Equal("A", naming.PostScriptName);
    }

    /// <summary>A name table with these bytes for its strings.</summary>
    static byte[] Names(
        byte[] storage,
        params (
            int Platform,
            int Encoding,
            int Language,
            int Name,
            int Length,
            int Offset
        )[] records
    ) => [
        .. Words(0, records.Length, 6 + 12 * records.Length),
        .. records.SelectMany(record => Words(
            record.Platform,
            record.Encoding,
            record.Language,
            record.Name,
            record.Length,
            record.Offset
        )),
        .. storage,
    ];

    /// <summary>A feature with only the first lookup.</summary>
    static readonly byte[] FirstLookup = Words(0, 1, 0);

    /// <summary>The offsets have 16 bits, so the longest list is the last.</summary>
    static byte[] Gsub(params byte[][] scriptsFeaturesAndLookups) {
        var offsets = new int[3];
        var position = 10;
        foreach (var i in Enumerable
            .Range(0, scriptsFeaturesAndLookups.Length)
            .OrderBy(i => scriptsFeaturesAndLookups[i].Length)
        ) {
            offsets[i] = position;
            position += scriptsFeaturesAndLookups[i].Length;
        }
        return [
            .. Words([1, 0, .. offsets]),
            .. scriptsFeaturesAndLookups.OrderBy(list => list.Length).SelectMany(list => list),
        ];
    }

    static byte[] WithLookups(int type, int subtables, byte[] subtable) =>
        Gsub(AllFeatures(1), Features(1, 0, FirstLookup), Lookups(type, subtables, subtable));

    /// <summary>Records with a tag and an offset. Each leads to so many bytes after the one before it.</summary>
    static byte[] Records(string first, int count, int offset, int step) => [
        .. Enumerable
            .Range(0, count)
            .SelectMany(i =>
                (byte[])[.. Bytes(i == 0 ? first : $"{i:x4}"), .. Words(offset + step * i)]
            ),
    ];

    /// <summary>All scripts share one table with the languages.</summary>
    static byte[] Scripts(int count, int languages, int step, byte[] tables) => [
        .. Words(count),
        .. Records("latn", count, 2 + 6 * count, 0),
        .. Words(0, languages),
        .. Records("0000", languages, 4 + 6 * languages, step),
        .. tables,
    ];

    static byte[] AllFeatures(int count) =>
        Scripts(1, 1, 0, Words([0, 65535, count, .. Enumerable.Range(0, count)]));

    static byte[] Features(int count, int step, byte[] tables) => [
        .. Words(count),
        .. Records("0000", count, 2 + 6 * count, step),
        .. tables,
    ];

    /// <summary>One lookup whose subtables are all the same.</summary>
    static byte[] Lookups(int type, int subtables, byte[] subtable) => [
        .. Words(1, 4, type, 0, subtables),
        .. Repeated(6 + 2 * subtables, subtables),
        .. subtable,
    ];

    static byte[] Coverage(int count) => Words([1, count, .. Enumerable.Range(0, count)]);

    /// <summary>A subtable that has the same set for each of the glyphs.</summary>
    static byte[] Sets(int count, byte[] set) => [
        .. Words(1, 6 + 2 * count, count),
        .. Repeated(6 + 2 * count + 4 + 2 * count, count),
        .. Coverage(count),
        .. set,
    ];

    /// <summary>
    /// A page with the text in the font, given as two bytes for each glyph, and then the other contents.
    /// A simple font has no cmap to find its glyphs with, so its characters are named after their numbers.
    /// </summary>
    static byte[] TrueTypePage(byte[] font, string text, int size, bool simple, string contents) =>
        Page(
            $"BT /F {size} Tf 10 50 Td <{(simple ? string.Concat(text.Chunk(4).Select(code => new string(code, 2, 2))) : text)}> Tj ET {contents}",
            "/Font<</F 4 0 R>>",
            Bytes(
                "<</Type/Font/BaseFont/X"
                    + (simple
                            ? "/Subtype/TrueType/FirstChar 0/LastChar 0/Widths[1000]/Encoding<</Differences[0"
                                + string.Concat(
                                    Enumerable.Range(0, 100).Select(glyph => $"/g{glyph}")
                                )
                                + "]>>/FontDescriptor 5 0 R>>"
                            : "/Subtype/Type0/Encoding/Identity-H/DescendantFonts[<</Type/Font/Subtype/CIDFontType2"
                                + "/BaseFont/X/CIDSystemInfo<</Registry(Adobe)/Ordering(Identity)/Supplement 0>>"
                                + "/CIDToGIDMap/Identity/FontDescriptor 5 0 R>>]>>"
                    )
            ),
            Bytes("<</Type/FontDescriptor/FontName/X/Flags 32/FontFile2 6 0 R>>"),
            Stream($"/Length1 {font.Length}", font)
        );

    // The fonts, or the font dictionaries of a CID font, name the same data of 1 MB, or data that overlaps.
    [Theory]
    [InlineData("fonts", 400)]
    [InlineData("font dictionaries", 400)]
    [InlineData("private dictionaries", 400)]
    [InlineData("large private dictionary", 20)]
    public void CffDataThatIsSharedStaysWithinMemory(string shared, int count) {
        var normal = CffPage(shared, 1);
        var pdf = CffPage(shared, count);

        Within(
            Seconds,
            () => {
                Extract(normal);
                var usual = Allocated(() => Extract(normal));
                var allocated = Allocated(() => Extract(pdf));
                Assert.InRange(allocated, 0, usual + (8L << 20));

                using var document = Load(pdf);
                var font = document.GetPage(0).Resources.GetFont(COSName.GetPDFName("F"));
                Assert.True(font.IsEmbedded);
                Assert.False(font.IsDamaged);
                // The glyph is a square, drawn by a subroutine.
                using var page = new PDFRenderer(document).RenderImage(0).ToSKBitmap();
                Assert.Equal(SKColors.Black, page.GetPixel(20, 45));
            }
        );
    }

    [Theory]
    [InlineData("overlapping subroutines", 400)]
    [InlineData("overlapping private dictionaries", 20)]
    public void CffDataThatOverlapsTooMuchIsRefused(string overlapping, int count) {
        var bytes = SharedCff(overlapping, count);

        Within(
            Seconds,
            () => {
                var allocated = Allocated(() => Assert.Throws<IOException>(() =>
                    new CFFParser().ParseFirst(new RandomAccessReadBuffer(bytes))
                ));
                Assert.InRange(allocated, 0, 400L << 20);

                // The text does not need the glyphs.
                Extract(CffPage(overlapping, count));
            }
        );
    }

    [Fact]
    public void AllFontsOfACffFileShareTheirData() {
        const int count = 400;
        var bytes = SharedCff("fonts", count);
        IList<CFFFont> fonts = [];

        var allocated =
            Allocated(() => fonts = new CFFParser().Parse(new RandomAccessReadBuffer(bytes)));

        Assert.InRange(allocated, 0, 32L << 20);
        Assert.Equal(count, fonts.Count);
        Assert.All(
            fonts,
            font => {
                Assert.Same(fonts[0].CharStringBytes[0], font.CharStringBytes[0]);
                Assert.Equal(fonts[0].GetPath("A").SegmentCount, font.GetPath("A").SegmentCount);
            }
        );
    }

    static void Extract(byte[] pdf) {
        using var document = Load(pdf);
        Assert.Equal("A", new PDFTextStripper().GetText(document).Trim());
    }

    static byte[] CffPage(string attack, int count) {
        var simple = attack == "fonts";
        const string descriptor = "/FontDescriptor 5 0 R";
        return Page(
            $"BT /F 40 Tf 10 50 Td <{(simple ? "41" : "0000")}> Tj ET",
            "/Font<</F 4 0 R>>",
            Bytes(
                "<</Type/Font/BaseFont/X"
                    + (simple
                            ? $"/Subtype/Type1/FirstChar 65/LastChar 65/Widths[1000]{descriptor}>>"
                            : "/Subtype/Type0/Encoding/Identity-H/ToUnicode 7 0 R/DescendantFonts[<</Type/Font"
                                + "/Subtype/CIDFontType0/BaseFont/X/CIDSystemInfo<</Registry(Adobe)"
                                + $"/Ordering(Identity)/Supplement 0>>{descriptor}>>]>>"
                    )
            ),
            Bytes("<</Type/FontDescriptor/FontName/X/Flags 32/FontFile3 6 0 R>>"),
            Stream($"/Subtype/{(simple ? "Type1C" : "CIDFontType0C")}", SharedCff(attack, count)),
            Stream(
                "",
                Bytes("1 begincodespacerange <0000> <ffff> endcodespacerange 1 beginbfchar <0000> <0041> endbfchar")
            )
        );
    }

    /// <summary>
    /// A CFF file with this many fonts, or one CID font with this many font dictionaries. They share a
    /// glyph and a subroutine that draws it, each in an INDEX with 1 MB more, unless the attack says otherwise.
    /// </summary>
    static byte[] SharedCff(string attack, int count) {
        const int size = 1 << 20;
        const int privateLength = 6;
        const int headerLength = 11;
        var simple = attack == "fonts";
        var fonts = simple ? count : 1;
        byte[] start = [1, 0, 4, 4, .. Index([.. Enumerable.Repeat("X"u8.ToArray(), fonts)])];
        // The offsets always take five bytes, so the length does not depend on them.
        var privates = start.Length + Index(Tops(0, 0, 0, 0)).Length + 4;
        var overlappingSubrs = attack == "overlapping subroutines";
        var largePrivate =
            attack == "large private dictionary" || attack == "overlapping private dictionaries";
        // Numbers for the operator BlueValues, and then the place of the subroutines.
        byte[] privateDicts = largePrivate
            ? [.. Enumerable.Repeat((byte)139, size), 6, .. Offset(size + 1 + privateLength), 19]
            : [
                .. Enumerable
                    .Range(0, count)
                    .SelectMany(i => (byte[])
                            [
                                .. Offset(
                                    (count - i) * privateLength
                                        + (overlappingSubrs ? i * headerLength : 0)
                                ),
                                19,
                            ]
                    ),
            ];
        var subrs = privates + privateDicts.Length;
        // A square of 500 units, and return.
        byte[] square = [
            139,
            139,
            21,
            28,
            1,
            244,
            139,
            5,
            139,
            28,
            1,
            244,
            5,
            28,
            254,
            12,
            139,
            5,
            11,
        ];
        byte[] subrData = overlappingSubrs
            ? [
                .. Enumerable
                    .Range(0, count)
                    .SelectMany(i => (byte[])
                            [
                                .. Words(1),
                                4,
                                .. Words(0, 1),
                                .. Number(1 + (count - 1 - i) * headerLength + size),
                            ]
                    ),
                .. new byte[size],
            ]
            : Index(square, new byte[size]);
        var charStrings = subrs + subrData.Length;
        // Calls the first subroutine and ends the glyph.
        var glyphs = Index([32, 10, 14], new byte[size]);
        var fdSelect = charStrings + glyphs.Length;
        byte[] select = [3, .. Words(1, 0), 0, .. Words(2)];
        var fdArray = fdSelect + select.Length;
        var dicts = Enumerable
            .Range(0, count)
            .Select(i => attack switch {
                    "private dictionaries" or "overlapping subroutines" => Private(
                        privateLength,
                        privates + i * privateLength
                    ),
                    "overlapping private dictionaries" => Private(
                        privateDicts.Length - privateLength - i,
                        privates + i
                    ),
                    "large private dictionary" => Private(privateDicts.Length, privates),
                    _ => Private(privateLength, privates),
                }
            )
            .ToArray();
        return [
            .. start,
            .. Index(Tops(privates, charStrings, fdSelect, fdArray)),
            0,
            0, // no strings
            0,
            0, // no global subroutines
            .. privateDicts,
            .. subrData,
            .. glyphs,
            .. select,
            .. Index(dicts),
        ];

        byte[][] Tops(int privates, int charStrings, int fdSelect, int fdArray) => [
            .. Enumerable.Repeat<byte[]>(
                simple
                    ? [.. Offset(charStrings), 17, .. Private(privateLength, privates)]
                    : [
                        // ROS with two standard strings
                        .. (byte[])[140, 140, 139, 12, 30],
                        .. Offset(charStrings),
                        17,
                        .. Offset(fdSelect),
                        12,
                        37,
                        .. Offset(fdArray),
                        12,
                        36,
                    ],
                fonts
            ),
        ];

        static byte[] Private(int length, int position) => [
            .. Offset(length),
            .. Offset(position),
            18,
        ];

        static byte[] Offset(int value) => [29, .. Number(value)];

        static byte[] Number(int value) => Words(value >> 16, value);

        static byte[] Index(params byte[][] items) {
            var offset = 1;
            return [
                .. Words(items.Length),
                4,
                .. Number(offset),
                .. items.SelectMany(item => Number(offset += item.Length)),
                .. items.SelectMany(item => item),
            ];
        }
    }

    // The page leads to these, so they are copied along with it.
    [Theory]
    [InlineData("objects used twice")]
    [InlineData("arrays used twice")]
    [InlineData("array that contains itself")]
    [InlineData("streams inside each other", true)]
    [InlineData("structure tree with arrays used twice")]
    [InlineData("structure tree with an array that contains itself")]
    // It has 2,000 pages and 30,000 structure elements, which are all in the first part.
    [InlineData("structure tree of a file with many pages", false, 3_000_000)]
    public void MergedAndSplitFilesStaySmall(
        string attack,
        bool refused = false,
        int maxLength = 100_000
    ) {
        var pdf = Build(attack);

        void Write(Action<Stream> write) {
            using var output = new MemoryStream();
            if (refused) {
                var error = Assert.ThrowsAny<IOException>(() => write(output));
                Assert.Contains("lie inside each other", error.Message);
            } else {
                write(output);
            }
            Assert.InRange(output.Length, refused ? 0 : 1, maxLength);
        }

        Within(
            Seconds,
            () => {
                foreach (var mode in Enum.GetValues<DocumentMergeMode>()) {
                    Write(merged => {
                        var merger = new PDFMergerUtility { DocumentMergeMode = mode };
                        merger.AddSource(new RandomAccessReadBuffer(pdf));
                        merger.AddSource(new RandomAccessReadBuffer(pdf));
                        merger.DestinationStream = merged;
                        merger.MergeDocuments(null!);
                    });
                }

                using var document = Load(pdf);
                foreach (var part in new Splitter().Split(document)) {
                    Write(part.Save);
                    part.Dispose();
                }

                foreach (var compression in new[] {
                    CompressParameters.DefaultCompression,
                    CompressParameters.NoCompression,
                }) {
                    using var whole = Load(pdf);
                    Write(saved => whole.Save(saved, compression));
                    using var input = new RandomAccessReadBuffer(pdf);
                    using var preflight = (PreflightDocument)new PreflightParser(input).Parse();
                    Write(saved => preflight.Save(saved, compression));
                }
            }
        );
    }

    // As in a damaged file with a PDF attached, whose objects are found by searching for them.
    [Fact]
    public void AFewStreamsInsideEachOtherAreCopied() {
        var pdf = StreamsInsideEachOther(3);
        using var document = Load(pdf);
        using var saved = new MemoryStream();
        document.Save(saved);
        using var merged = new MemoryStream();
        var merger = new PDFMergerUtility { DestinationStream = merged };
        merger.AddSource(new RandomAccessReadBuffer(pdf));
        merger.MergeDocuments(null!);

        foreach (var copy in new[] { saved, merged }) {
            using var again = Load(copy.ToArray());
            var streams = StreamsOf(again);
            Assert.Equal(3, streams.Length);
            Assert.Equal(StreamsOf(document), streams);
            Assert.Equal("x", streams[2]);
        }
    }

    // Reading the streams does not add up like copying them.
    [Fact]
    public void ManyStreamsInsideEachOtherCanBeRead() {
        using var document = Load(StreamsInsideEachOther(100));
        var streams = StreamsOf(document);
        Assert.Equal(100, streams.Length);
        Assert.Equal("x", streams[99]);
    }

    static string[] StreamsOf(PDDocument document) {
        var array = document
            .GetPage(0)
            .COSObject.GetCOSDictionary(COSName.GetPDFName("PieceInfo"))
            .GetCOSArray(COSName.A);
        return [
            .. Enumerable
                .Range(0, array.Count)
                .Select(i => ((COSStream)array.GetObject(i)).ToTextString()),
        ];
    }

    // The data of each stream is the whole of the next object, and that of the last is x.
    static byte[] StreamsInsideEachOther(int count) {
        const string tail = "\nendstream\nendobj\n";
        var heads = new string[count];
        var length = 1;
        for (var i = count - 1; i >= 0; i--) {
            heads[i] = $"{4 + i} 0 obj\n<</Length {length}>>\nstream\n";
            length += heads[i].Length + tail.Length;
        }
        var references = string.Concat(Enumerable.Range(4, count).Select(i => $"{i} 0 R "));
        string[] objects = [
            "1 0 obj\n<</Type/Catalog/Pages 2 0 R>>\nendobj\n",
            "2 0 obj\n<</Type/Pages/Kids[3 0 R]/Count 1>>\nendobj\n",
            $"3 0 obj\n<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]/PieceInfo<</A[{references}]>>>>\nendobj\n",
            .. heads,
        ];
        var pdf = new StringBuilder("%PDF-1.7\n");
        var table = new StringBuilder($"xref\n0 {objects.Length + 1}\n0000000000 65535 f \n");
        foreach (var item in objects) {
            table.Append(CultureInfo.InvariantCulture, $"{pdf.Length:D10} 00000 n \n");
            pdf.Append(item);
        }
        pdf.Append('x').Insert(pdf.Length, tail, count);
        var start = pdf.Length;
        return Bytes(
            $"{pdf}{table}trailer\n<</Size {objects.Length + 1}/Root 1 0 R>>\nstartxref\n{start}\n%%EOF"
        );
    }

    [Fact]
    public void EachPartHasTheStructureElementsOfItsPages() {
        // The parts are written and read again.
        using var document = Load(
            Numbered([
                Bytes("<</Type/Catalog/Pages 2 0 R/StructTreeRoot 5 0 R>>"),
                Bytes("<</Type/Pages/Kids[3 0 R 4 0 R]/Count 2>>"),
                Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]/StructParents 0>>"),
                Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]/StructParents 1>>"),
                Bytes(
                    "<</Type/StructTreeRoot/K 6 0 R/ParentTree<</Nums[0[7 0 R]1[8 0 R]]>>"
                        + "/IDTree<</Names[(a)7 0 R(b)8 0 R]>>/RoleMap<</A/P/B/P/C/P>>>>"
                ),
                Bytes("<</S/Document/P 5 0 R/K[[7 0 R]8 0 R]>>"),
                Bytes("<</S/A/ID(a)/P 6 0 R/Pg 3 0 R/K[<</Type/MCR/MCID 0>>]>>"),
                Bytes("<</S/B/ID(b)/P 6 0 R/Pg 4 0 R/K[<</Type/MCR/MCID 0>>]>>"),
            ])
        );
        var parts = new Splitter().Split(document);
        Assert.Equal(2, parts.Count);
        foreach (var (part, name) in parts.Zip(["A", "B"])) {
            using var saved = new MemoryStream();
            part.Save(saved);
            part.Dispose();
            using var again = Load(saved.ToArray());
            var root = again.DocumentCatalog.StructureTreeRoot;
            var kids = ((COSDictionary)root.K).GetCOSArray(COSName.K);
            Assert.Equal(1, kids.Count);
            var kid = kids.GetObject(0);
            var element = (COSDictionary)(kid is COSArray array ? array.GetObject(0) : kid);
            Assert.Equal(name, element.GetNameAsString(COSName.S));
            Assert.Same(again.GetPage(0).COSObject, element.GetCOSDictionary(COSName.Pg));
            var content = element.GetCOSArray(COSName.K);
            Assert.Equal(0, ((COSDictionary)content.GetObject(0)).GetInt(COSName.Mcid));
            Assert.Equal([name.ToLowerInvariant()], root.IDTree.Names.Keys);
            Assert.Same(element, root.IDTree.Names.Values.Single().COSObject);
            Assert.Contains(name, root.RoleMap.Keys);
            Assert.Equal([again.GetPage(0).StructParents], root.ParentTree.Numbers.Keys);
        }
    }

    // 101 levels are one too many. 20,000 overflowed the stack, which ends the test run.
    [Theory]
    [InlineData(101)]
    [InlineData(20_000)]
    public void XmlWithTooManyElementsInsideEachOtherIsRefused(int depth) {
        foreach (var element in new[] { "a", "rdf:Description" }) {
            var xmp = Xmp(element, depth);
            Assert.Contains(
                "more than 100 elements",
                Assert.Throws<XmpParsingException>(() => new DomXmpParser().Parse(xmp)).Message
            );

            using var input = new RandomAccessReadBuffer(PdfWithMetadata(xmp));
            using var document = (PreflightDocument)new PreflightParser(input).Parse();
            var result = document.Validate();
            Assert.False(result.IsValid);
            Assert.Contains(
                result.ErrorsList,
                error => error.ErrorCode == PreflightConstants.ErrorMetadataFormat
                    && error.Details.Contains("more than 100 elements")
            );
        }

        using var xfdf = new MemoryStream(Xfdf(depth));
        Assert.Contains(
            "more than 100 elements",
            Assert.Throws<IOException>(() => Loader.LoadXFDF(xfdf)).Message
        );

        var form = new COSStream();
        using (var output = form.CreateOutputStream()) {
            output.Write(Nested("", "a", depth, ""));
        }
        Assert.Contains(
            "more than 100 elements",
            Assert.Throws<IOException>(() => new PDXFAResource(form).Document).Message
        );
    }

    [Fact]
    public void XmlWithAHundredElementsInsideEachOtherIsRead() {
        Assert.NotNull(new DomXmpParser().Parse(Xmp("rdf:Description", 100)).DublinCoreSchema);

        using var input = new MemoryStream(Xfdf(100));
        using var xfdf = Loader.LoadXFDF(input);
        var levels = 0;
        for (var fields = xfdf.Catalog.FDF.Fields; fields != null; fields = fields[0].Kids) {
            levels++;
        }
        Assert.Equal(98, levels); // without <xfdf> and <fields>
    }

    // The text of an annotation's stamp is XML of its own. Only that annotation is left out.
    [Fact]
    public void AStampWhoseXmlNestsTooDeeplyIsLeftOut() {
        var stamp = Convert.ToBase64String(Nested("", "DICT", 101, ""));
        using var input = new MemoryStream(
            Bytes(
                "<xfdf><annots>"
                    + $"<stamp page=\"0\" rect=\"0,0,9,9\"><appearance>{stamp}</appearance></stamp>"
                    + "<square page=\"0\" rect=\"0,0,9,9\"/></annots></xfdf>"
            )
        );
        using var xfdf = Loader.LoadXFDF(input);
        Assert.IsType<FDFAnnotationSquare>(Assert.Single(xfdf.Catalog.FDF.Annotations));
    }

    // A document that was built in code can nest deeper than one that was read.
    [Fact]
    public void WritingDeeplyNestedXmlDoesNotEndTheProcess() {
        var document = new XmlDocument();
        var root = document.CreateElement("a");
        for (var level = 1; level < 100_000; level++) {
            var parent = document.CreateElement("a");
            parent.AppendChild(root);
            root = parent;
        }
        document.AppendChild(root);

        // As in RegressionTests: a larger stack could hold all the levels.
        Exception? thrown = null;
        var thread = new Thread(
            () => thrown = Record.Exception(() =>
                    JavaCompat.XmlTransform(new XmlWriterSettings(), document, new MemoryStream())
                ),
            maxStackSize: 1024 * 1024
        );
        thread.Start();
        thread.Join();

        Assert.IsType<InsufficientExecutionStackException>(thrown);
    }

    // Each of these took at least 3 seconds, mostly because the nodes before a child were walked to
    // find it. The time grew with the square of the count, or with its cube.
    [Theory]
    [InlineData(20_000, "", "<rdf:Description rdf:about=''/>", "")]
    [InlineData(12_000, "", "<rdf:Description rdf:about=''/>\n", "")]
    [InlineData(20_000, "<rdf:Description>", "<dc:format>x</dc:format>", "</rdf:Description>")]
    [InlineData(
        25_000,
        "<rdf:Description><dc:creator><rdf:Seq>",
        "<rdf:li>x</rdf:li>",
        "</rdf:Seq></dc:creator></rdf:Description>"
    )]
    [InlineData(
        2_500,
        "<rdf:Description><dc:creator><rdf:Seq><rdf:li>x</rdf:li>",
        "<!----> ",
        "</rdf:Seq></dc:creator></rdf:Description>"
    )]
    [InlineData(
        10_000,
        "<rdf:Description>",
        "<pdfaExtension:schemas><rdf:Bag/></pdfaExtension:schemas>",
        "<dc:format>x</dc:format></rdf:Description>"
    )]
    public void ManySiblingsInXmpAreReadInLinearTime(
        int count,
        string start,
        string sibling,
        string end
    ) {
        var xmp = XmpWith(start + string.Concat(Enumerable.Repeat(sibling, count)) + end);
        Within(2, () => new DomXmpParser().Parse(xmp));
    }

    [Theory]
    [InlineData(8_000, "<fields>", "<field name='a'><value>v</value></field>\n", "</fields>")]
    [InlineData(25_000, "<fields><field name='a'>", "<field name='b'/>", "</field></fields>")]
    [InlineData(30_000, "<fields><field name='a'><value>", "x<!---->", "</value></field></fields>")]
    [InlineData(
        32_000,
        "<annots><square page='0' rect='0,0,9,9'><contents-richtext>",
        "<p/>",
        "</contents-richtext></square></annots>"
    )]
    [InlineData(32_000, "", "<a/>", "")]
    public void ManySiblingsInXfdfAreReadInLinearTime(
        int count,
        string start,
        string sibling,
        string end
    ) {
        var xfdf = Bytes($"<xfdf>{start}{string.Concat(Enumerable.Repeat(sibling, count))}{end}</xfdf>");
        Within(2, () => Loader.LoadXFDF(new MemoryStream(xfdf)).Dispose());
    }

    [Theory]
    [InlineData("<ARRAY KEY='A'>", "</ARRAY>")]
    [InlineData("<DICT KEY='A'>", "</DICT>")]
    [InlineData("", "")]
    public void ManySiblingsInAStampAreReadInLinearTime(string start, string end) {
        var numbers = string.Concat(Enumerable.Repeat("<INT KEY='B' VAL='1'/>", 25_000));
        var stamp = Convert.ToBase64String(
            Bytes($"<DICT KEY='AP'><STREAM KEY='N'>{start}{numbers}{end}</STREAM></DICT>")
        );
        var xfdf = Bytes(
            $"<xfdf><annots><stamp page='0' rect='0,0,9,9'><appearance>{stamp}</appearance>"
                + "</stamp></annots></xfdf>"
        );
        Within(
            2,
            () => {
                using var document = Loader.LoadXFDF(new MemoryStream(xfdf));
                Assert.Single(document.Catalog.FDF.Annotations);
            }
        );
    }

    // All attributes were sorted again for each one.
    [Fact]
    public void ManyAttributesAreReadInLinearTime() {
        var attributes = string.Concat(Enumerable.Range(0, 999).Select(i => $" rdf:a{i}=''"));
        var xmp = XmpWith(string.Concat(Enumerable.Repeat($"<rdf:Description{attributes}/>", 40)));
        Within(2, () => new DomXmpParser().Parse(xmp));

        attributes = string.Concat(Enumerable.Range(0, 1000).Select(i => $" a{i}=''"));
        var xfdf = Bytes(
            "<xfdf><annots><square page='0' rect='0,0,9,9'><contents-richtext>"
                + string.Concat(Enumerable.Repeat($"<p{attributes}/>", 80))
                + "</contents-richtext></square></annots></xfdf>"
        );
        Within(
            2,
            () => {
                using var document = Loader.LoadXFDF(new MemoryStream(xfdf));
                var text = Assert.Single(document.Catalog.FDF.Annotations).RichContents;
                Assert.StartsWith("<p a0=\"\" a1=\"\" a10=\"\" a100=\"\" a101=\"\"", text);
            }
        );
    }

    // XmlDocument itself takes too long for these.
    [Theory]
    [InlineData("more than 1000 attributes", 1000)]
    [InlineData("more than 1000 CDATA sections and texts in a row", 1000)]
    [InlineData("more than 1000 namespaces", 996)] // and the 4 of XmpWith
    [InlineData("more than 1000 nodes outside the root element", 996)] // and <?xpacket?>, the root
    public void XmlWithTooManyNodesOfAKindIsRefused(string message, int most) {
        Within(
            5,
            () => {
                Assert.Null(
                    Record.Exception(() => new DomXmpParser().Parse(XmpWithMany(message, most)))
                );
                foreach (var count in new[] { most + 1, 20_000 }) {
                    var xmp = XmpWithMany(message, count);
                    Assert.Contains(
                        message,
                        Assert
                            .Throws<XmpParsingException>(() => new DomXmpParser().Parse(xmp))
                            .Message
                    );

                    using var input = new RandomAccessReadBuffer(PdfWithMetadata(xmp));
                    using var document = (PreflightDocument)new PreflightParser(input).Parse();
                    Assert.Contains(
                        document.Validate().ErrorsList,
                        error => error.ErrorCode == PreflightConstants.ErrorMetadataFormat
                            && error.Details.Contains(message)
                    );
                }
            }
        );
    }

    [Theory]
    [InlineData("more than 1000 attributes")]
    [InlineData("more than 1000 CDATA sections and texts in a row")]
    [InlineData("more than 1000 nodes outside the root element")]
    public void XfdfWithTooManyNodesOfAKindIsRefused(string message) {
        Within(
            5,
            () => {
                using (Loader.LoadXFDF(new MemoryStream(XfdfWithMany(message, 990)))) { }
                foreach (var count in new[] { 1001, 20_000 }) {
                    using var input = new MemoryStream(XfdfWithMany(message, count));
                    Assert.Contains(
                        message,
                        Assert.Throws<IOException>(() => Loader.LoadXFDF(input)).Message
                    );
                }
            }
        );
    }

    // As in Java, where a comment that is ignored does not split the text around it.
    [Fact]
    public void XmpKeepsTheTextAroundCommentsAndTheOrderOfElements() {
        var schema = new DomXmpParser()
            .Parse(
                XmpWith(
                    "<rdf:Description>\n<dc:format>x<!--c--> <!--c-->y</dc:format>\n<dc:creator> <rdf:Seq>"
                        + "\n<rdf:li>a</rdf:li> <!--c-->\n<rdf:li> b </rdf:li><rdf:li><![CDATA[c]]> </rdf:li>"
                        + "\n</rdf:Seq> </dc:creator>\n</rdf:Description>"
                )
            )
            .DublinCoreSchema;
        Assert.Equal("x y", schema.Format);
        Assert.Equal(["a", " b ", "c"], schema.Creators);
    }

    static byte[] XmpWithMany(string message, int count) {
        string Repeat(Func<int, string> part) =>
            string.Concat(Enumerable.Range(0, count).Select(part));

        if (message.Contains("attributes")) {
            return XmpWith($"<rdf:Description{Repeat(i => $" rdf:a{i}=''")}/>");
        }
        if (message.Contains("CDATA")) {
            return XmpWith(
                "<rdf:Description><dc:format>"
                    + Repeat(_ => "<![CDATA[x]]>")
                    + "</dc:format></rdf:Description>"
            );
        }
        // Each element declares one, so that none has too many attributes.
        return message.Contains("namespaces")
            ? XmpWith(Repeat(i => $"<rdf:Description xmlns:a='{i}'/>"))
            : XmpWith("", Repeat(_ => "<?a?>\n"));
    }

    static byte[] XfdfWithMany(string message, int count) {
        string Repeat(Func<int, string> part) =>
            string.Concat(Enumerable.Range(0, count).Select(part));

        return Bytes(
            message.Contains("attributes")
                ? $"<xfdf{Repeat(i => $" a{i}=''")}/>"
                : message.Contains("CDATA")
                    ? "<xfdf><fields><field name='a'><value>"
                        + Repeat(_ => "<![CDATA[x]]>")
                        + "</value></field></fields></xfdf>"
                    : Repeat(_ => "<!---->\n") + "<xfdf/>"
        );
    }

    static byte[] XmpWith(string descriptions, string beforeRoot = "") => Bytes(
        "<?xpacket begin=\"\" id=\"W5M0MpCehiHzreSzNTczkc9d\"?>"
            + beforeRoot
            // Blank text is only removed below elements with more than one child.
            + "<x:xmpmeta xmlns:x=\"adobe:ns:meta/\">\n"
            + "<rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\""
            + " xmlns:dc=\"http://purl.org/dc/elements/1.1/\""
            + " xmlns:pdfaExtension=\"http://www.aiim.org/pdfa/ns/extension/\">\n"
            + descriptions
            + "</rdf:RDF>\n</x:xmpmeta><?xpacket end=\"w\"?>"
    );

    /// <summary>XML with so many levels, including those of the start.</summary>
    static byte[] Nested(string start, string element, int depth, string end) {
        var levels = depth - Regex.Count(start, "<[a-z]");
        return Bytes(
            start
                + string.Concat(Enumerable.Repeat($"<{element}>", levels))
                + string.Concat(Enumerable.Repeat($"</{element}>", levels))
                + end
        );
    }

    static byte[] Xfdf(int depth) => Nested("<xfdf><fields>", "field", depth, "</fields></xfdf>");

    static byte[] Xmp(string element, int depth) => Nested(
        "<?xpacket begin=\"\" id=\"W5M0MpCehiHzreSzNTczkc9d\"?><x:xmpmeta xmlns:x=\"adobe:ns:meta/\">"
            + "<rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\">"
            + "<rdf:Description rdf:about=\"\" xmlns:dc=\"http://purl.org/dc/elements/1.1/\">"
            + "<dc:creator><rdf:Seq><rdf:li>",
        element,
        depth,
        "</rdf:li></rdf:Seq></dc:creator></rdf:Description></rdf:RDF></x:xmpmeta><?xpacket end=\"w\"?>"
    );

    static byte[] PdfWithMetadata(byte[] xmp) => Numbered([
        Bytes("<</Type/Catalog/Pages 2 0 R/Metadata 4 0 R>>"),
        Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"),
        Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]/Resources<<>>>>"),
        Stream("/Type/Metadata/Subtype/XML", xmp),
    ]);

    // Each stream asked for the next one's data before it decoded its own.
    [Theory]
    [InlineData(4)]
    [InlineData(5, 4)]
    [InlineData(5, 6, 4)]
    public void Jbig2GlobalsThatNeedThemselvesAreRefused(params int[] globals) {
        const string image = "/Subtype/Image/Width 1/Height 1/ColorSpace/DeviceGray/BitsPerComponent 1";
        byte[][] streams = [.. globals.Select(next => Jbig2(image, next))];

        Within(
            Seconds,
            () => {
                using var contents = Load(Pdf("/MediaBox[0 0 100 100]", "4 0 R", streams));
                var stream = contents.GetPage(0).COSObject.GetCOSStream(COSName.Contents);
                var error = Assert.ThrowsAny<IOException>(() => stream.CreateInputStream());
                Assert.Equal("JBIG2Globals stream is itself JBIG2 encoded", error.Message);
                // The contents are left out.
                Assert.Equal("", new PDFTextStripper().GetText(contents).Trim());

                // The image is left out and the rest of the page is drawn.
                using var drawn = Load(
                    Page(
                        "q 100 0 0 100 0 0 cm /X Do Q 1 0 0 rg 0 0 100 100 re f",
                        "/XObject<</X 4 0 R>>",
                        streams
                    )
                );
                using var page = new PDFRenderer(drawn).RenderImage(0).ToSKBitmap();
                Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
            }
        );
    }

    // The page tree is in object stream 4, so it is decoded while the file loads.
    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    public void AnObjectStreamWhoseJbig2GlobalsNeedItIsRefused(int globals) {
        using var pdf = new MemoryStream();
        var offsets = new List<long>();
        pdf.Write(Bytes("%PDF-1.7\n"));
        foreach (var (number, body) in new[] {
            (1, Bytes("<</Type/Catalog/Pages 2 0 R>>")),
            (4, Jbig2("/Type/ObjStm/N 1/First 4", globals)),
            (5, Jbig2("", 4)),
        }) {
            offsets.Add(pdf.Position);
            pdf.Write([.. Bytes($"{number} 0 obj\n"), .. body, .. Bytes("\nendobj\n")]);
        }
        var table = pdf.Position;
        byte[] Row(int type, long value) => [(byte)type, (byte)(value >> 8), (byte)value, 0];
        pdf.Write([
            .. Bytes("3 0 obj\n"),
            .. Stream(
                "/Type/XRef/Size 6/W[1 2 1]/Root 1 0 R",
                [
                    .. Row(0, 0),
                    .. Row(1, offsets[0]),
                    .. Row(2, 4),
                    .. Row(1, table),
                    .. Row(1, offsets[1]),
                    .. Row(1, offsets[2]),
                ]
            ),
            .. Bytes($"\nendobj\nstartxref\n{table}\n%%EOF"),
        ]);

        Within(Seconds, () => Assert.ThrowsAny<IOException>(() => Load(pdf.ToArray()).Dispose()));
    }

    // Object 4 is said to be in object stream 5, which is said to be in object stream 6, and so on.
    [Theory]
    [InlineData(5_000)]
    [InlineData(50_000)]
    public void ObjectStreamsInObjectStreamsAreRefused(int count) {
        byte[] Chain(int pages, int info) {
            using var pdf = new MemoryStream();
            var offsets = new List<long>();
            pdf.Write(Bytes("%PDF-1.7\n"));
            foreach (var body in new[] {
                $"<</Type/Catalog/Pages {pages} 0 R/PieceInfo {info} 0 R>>",
                "<</Type/Pages/Kids[]/Count 0>>",
            }) {
                offsets.Add(pdf.Position);
                pdf.Write(Bytes($"{offsets.Count} 0 obj\n{body}\nendobj\n"));
            }
            offsets.Add(pdf.Position);
            using var rows = new MemoryStream();
            void Row(int type, long value) =>
                rows.Write([(byte)type, (byte)(value >> 16), (byte)(value >> 8), (byte)value, 0]);
            Row(0, 0);
            offsets.ForEach(offset => Row(1, offset));
            for (var number = 4; number < 4 + count; number++) {
                Row(2, number + 1);
            }
            pdf.Write([
                .. Bytes("3 0 obj\n"),
                .. Stream($"/Type/XRef/Size {4 + count}/W[1 3 1]/Root 1 0 R", rows.ToArray()),
                .. Bytes($"\nendobj\nstartxref\n{offsets[2]}\n%%EOF"),
            ]);
            return pdf.ToArray();
        }

        Within(
            Seconds,
            () => {
                Assert.ThrowsAny<IOException>(() => Load(Chain(pages: 4, info: 2)).Dispose());

                // The chained objects are left out.
                using var document = Load(Chain(pages: 2, info: 4));
                Assert.Null(
                    document.DocumentCatalog.COSObject.GetDictionaryObject(COSName.GetPDFName("PieceInfo"))
                );
            }
        );
    }

    // The length of the catalog is object 4, a stream whose length is object 5, and so on.
    [Theory]
    [InlineData(2_000)]
    [InlineData(100_000)]
    public void StreamsWhoseLengthIsTheNextStreamAreRefused(int count) {
        var pdf = Numbered([
            Bytes("<</Type/Catalog/Pages 2 0 R/Length 4 0 R>>\nstream\nx\nendstream"),
            Bytes("<</Type/Pages/Kids[]/Count 0>>"),
            Bytes("null"),
            .. Enumerable
                .Range(5, count)
                .Select(next => Bytes($"<</Length {next} 0 R>>\nstream\nx\nendstream")),
            Bytes("1"),
        ]);

        Within(Seconds, () => Assert.ThrowsAny<IOException>(() => Load(pdf).Dispose()));
    }

    // The pages are object 4, in object stream 5. An entry of that one is object 6, in
    // object stream 7, and so on.
    [Theory]
    [InlineData("Length")]
    [InlineData("N")]
    [InlineData("First")]
    [InlineData("Filter")]
    public void ObjectStreamsThatNeedTheNextOneEnd(string entry) {
        const int First = 10;
        const int Length = 50;
        byte[] Chain(int count) {
            var values = new Dictionary<string, string> {
                ["Length"] = $"{Length}",
                ["N"] = "1",
                ["First"] = $"{First}",
                ["Filter"] = "[]",
            };
            var value = values[entry];
            var bodies = new List<byte[]?> {
                Bytes("<</Type/Catalog/Pages 4 0 R>>"),
                Bytes("null"),
                Bytes("null"),
            };
            for (var i = 0; i < count; i++) {
                var number = bodies.Count + 1;
                values[entry] = i < count - 1 ? $"{number + 2} 0 R" : value;
                var held = i == 0 ? "<</Type/Pages/Kids[]/Count 0>>" : value;
                bodies.Add(null);
                bodies.Add(
                    Bytes(
                        $"<</Type/ObjStm{string.Concat(values.Select(pair => $"/{pair.Key} {pair.Value}"))}>>\nstream\n"
                            + $"{number} 0".PadRight(First)
                            + held.PadRight(Length - First)
                            + "\nendstream"
                    )
                );
            }
            return Numbered(bodies);
        }

        Within(
            Seconds,
            () => {
                using (var document = Load(Chain(5))) {
                    Assert.Equal(
                        COSName.Pages,
                        document.DocumentCatalog.COSObject
                            .GetCOSDictionary(COSName.Pages)
                            ?.GetCOSName(COSName.Type)
                    );
                }
                foreach (var count in new[] { 2_000, 20_000 }) {
                    if (entry == "Filter") {
                        // A filter that cannot be read counts as none, which is right here.
                        Load(Chain(count)).Dispose();
                    } else {
                        Assert.ThrowsAny<IOException>(() => Load(Chain(count)).Dispose());
                    }
                }
            }
        );
    }

    // Objects 5 and up are said to be in object stream 4. It was decoded again for each one that
    // it does not hold, and for each one if it cannot be parsed.
    [Theory]
    [InlineData("(held)", true)]
    [InlineData("(held)", false)]
    [InlineData("trux", true)]
    [InlineData("trux", false)]
    public void AnObjectStreamIsDecodedOnceForTheObjectsItDoesNotHold(string held, bool lenient) {
        const int count = 4_000;
        const int size = 4_000_000;
        var references =
            string.Concat(Enumerable.Range(5, count).Select(number => $"{number} 0 R "));
        using var pdf = new MemoryStream();
        using var rows = new MemoryStream();
        void Row(int type, long value) =>
            rows.Write([(byte)type, (byte)(value >> 8), (byte)value, 0]);
        pdf.Write(Bytes("%PDF-1.7\n"));
        Row(0, 0);
        foreach (var (number, body) in new[] {
            (1, Bytes($"<</Type/Catalog/Pages 2 0 R/PieceInfo[{references}]>>")),
            (2, Bytes("<</Type/Pages/Kids[]/Count 0>>")),
            (3, Bytes("null")),
            (4, Deflated("8 0 " + held.PadLeft(size), "/Type/ObjStm/N 1/First 4")),
        }) {
            Row(1, pdf.Position);
            pdf.Write([.. Bytes($"{number} 0 obj\n"), .. body, .. Bytes("\nendobj\n")]);
        }
        for (var i = 0; i < count; i++) {
            Row(2, 4);
        }
        var table = pdf.Position;
        pdf.Write([
            .. Bytes($"{5 + count} 0 obj\n"),
            .. Stream($"/Type/XRef/Size {5 + count}/W[1 2 1]/Root 1 0 R", rows.ToArray()),
            .. Bytes($"\nendobj\nstartxref\n{table}\n%%EOF"),
        ]);
        Assert.InRange(pdf.Length, 1, 100_000);

        Within(
            Seconds,
            () => {
                using var document =
                    new PDFParser(new RandomAccessReadBuffer(pdf.ToArray())).Parse(lenient);
                var objects =
                    document.DocumentCatalog.COSObject.GetCOSArray(COSName.GetPDFName("PieceInfo"));
                // Object 8 comes after others that are not there.
                for (var i = 0; i < count; i++) {
                    if (i == 3 && held == "(held)") {
                        Assert.Equal("held", Assert.IsType<COSString>(objects.GetObject(i)).String);
                    } else {
                        Assert.Null(objects.GetObject(i));
                    }
                }
                document.Save(new MemoryStream(), CompressParameters.NoCompression);
            }
        );
    }

    [Theory]
    [InlineData(1, "[3 0 R]", typeof(IOException))]
    [InlineData(1, "[3 0 R <</Type/Pages/Count 1/Kids[]>>]", typeof(IOException))]
    [InlineData(1, "[3 0 R 2 0 R]", typeof(IOException))]
    [InlineData(1, "[3 0 R<</Type/Font>>]", typeof(IOException))]
    [InlineData(3, "[3 0 R]", typeof(ArgumentOutOfRangeException))]
    [InlineData(-1, "[3 0 R]", typeof(ArgumentOutOfRangeException))]
    public void APageThatIsNotFoundDoesNotHideTheOthers(int index, string kids, Type error) {
        using var document = Loader.LoadPDF(
            Numbered([
                Bytes("<</Type/Catalog/Pages 2 0 R>>"),
                Bytes($"<</Type/Pages/Kids{kids}/Count 3>>"),
                Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>"),
            ])
        );
        var pages = document.Pages;
        var first = pages.Get(0).COSObject;

        Assert.Throws(error, () => pages.Get(index));
        Assert.Same(first, pages.Get(0).COSObject);
        Assert.Throws(error, () => pages.Remove(index));
        Assert.Same(first, pages.Get(0).COSObject);
        // The renderer keeps its page tree.
        var renderer = new PDFRenderer(document);
        Assert.Throws(error, () => renderer.RenderImage(index));
        Assert.Equal(9, renderer.RenderImage(0).Width);
        Assert.Equal(3, pages.Count);
        pages.Remove(0);
        Assert.Equal(2, pages.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("/Parent 1 0 R")] // which has no /Kids
    public void APageWithoutAParentIsNotRemoved(string parent) {
        using var document = Loader.LoadPDF(
            Numbered([
                Bytes("<</Type/Catalog/Pages 2 0 R>>"),
                Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"),
                Bytes($"<</Type/Page{parent}/MediaBox[0 0 9 9]>>"),
            ])
        );

        Assert.Throws<IOException>(() => document.RemovePage(0));
        Assert.NotNull(document.GetPage(0));
    }

    [Fact]
    public void APageThatIsNestedTooDeeplyDoesNotHideTheOthers() {
        static COSDictionary Parent(int count, params COSDictionary[] nodes) {
            var kids = new COSArray();
            foreach (var node in nodes) {
                kids.Add(node);
            }
            var parent = new COSDictionary();
            parent.SetItem(COSName.Type, COSName.Pages);
            parent.SetItem(COSName.Kids, kids);
            parent.SetInt(COSName.Count, count);
            return parent;
        }
        var nested = new PDPage().COSObject;
        for (var level = 0; level < 10_000; level++) {
            nested = Parent(1, nested);
        }
        var first = new PDPage().COSObject;
        var pages = new PDPageTree(Parent(2, first, nested));

        Exception? thrown = null;
        var thread = new Thread(
            () => thrown = Record.Exception(() => pages.Get(1)),
            maxStackSize: 256 * 1024
        );
        thread.Start();
        thread.Join();

        Assert.IsType<InsufficientExecutionStackException>(thrown);
        Assert.Same(first, pages.Get(0).COSObject);
    }

    /// <summary>
    /// A PDF of the given objects, numbered from 1, and a cross-reference stream.
    /// An object without a body is in the object stream that comes next.
    /// </summary>
    internal static byte[] Numbered(IReadOnlyList<byte[]?> bodies) {
        using var pdf = new MemoryStream();
        using var rows = new MemoryStream();
        void Row(int type, long value) =>
            rows.Write([(byte)type, (byte)(value >> 16), (byte)(value >> 8), (byte)value, 0]);
        pdf.Write(Bytes("%PDF-1.7\n"));
        Row(0, 0);
        for (var number = 1; number <= bodies.Count; number++) {
            if (bodies[number - 1] is { } body) {
                Row(1, pdf.Position);
                pdf.Write([.. Bytes($"{number} 0 obj\n"), .. body, .. Bytes("\nendobj\n")]);
            } else {
                Row(2, number + 1);
            }
        }
        var table = pdf.Position;
        pdf.Write([
            .. Bytes($"{bodies.Count + 1} 0 obj\n"),
            .. Stream($"/Type/XRef/Size {bodies.Count + 1}/W[1 3 1]/Root 1 0 R", rows.ToArray()),
            .. Bytes($"\nendobj\nstartxref\n{table}\n%%EOF"),
        ]);
        return pdf.ToArray();
    }

    static byte[] Jbig2(string entries, int globals) => Stream(
        $"{entries}/Filter/JBIG2Decode/DecodeParms<</JBIG2Globals {globals} 0 R>>",
        new byte[4]
    );

    // A box whose length is not positive was read again and again, or sent the reader back to
    // an earlier one. The boxes of the first group are in the header, the others follow it.
    [Theory]
    [InlineData("free 0", "")]
    [InlineData("free 8, free 0, free 8", "")]
    [InlineData("free -22", "")]
    [InlineData("free 8, free -8", "")]
    [InlineData("free 7", "")]
    [InlineData("free 1000000", "")]
    [InlineData("", "free -8")]
    [InlineData("", "free 8, free -8")]
    [InlineData("", "jp2c 8, free -8")]
    [InlineData("", "free 7")]
    [InlineData("", "free 1000000")]
    public void Jpeg2000BoxesThatDoNotLeadToTheNextAreRefused(string header, string others) {
        var data = Jp2(Boxes(header), Boxes(others));

        Within(
            Seconds,
            () => {
                PdfCartonSettings.MaxPageTime = null;
                using var contents =
                    Load(Pdf("/MediaBox[0 0 100 100]", "4 0 R", Stream("/Filter/JPXDecode", data)));
                var stream = contents.GetPage(0).COSObject.GetCOSStream(COSName.Contents);
                var error = Assert.ThrowsAny<IOException>(() => stream.CreateInputStream());
                Assert.Contains("JPEG 2000 box", error.GetBaseException().Message);
                Assert.Equal("", new PDFTextStripper().GetText(contents).Trim());

                // The image is left out and the rest of the page is drawn.
                Assert.Equal(SKColors.Red, DrawnUnderRed(data));
            }
        );
    }

    // What the header says about the resolution is not needed to decode the image.
    [Theory]
    [InlineData("free 0")]
    [InlineData("free -8")]
    [InlineData("free 8, free -8")]
    public void AJpeg2000ResolutionWithSuchABoxIsPassedOver(string boxes) {
        var data = Jp2(Box("res ", Boxes(boxes)), []);

        Within(
            Seconds,
            () => {
                PdfCartonSettings.MaxPageTime = null;
                Assert.Equal(16, ImageCodecs.Decode("JPX", data).Width);
            }
        );
    }

    // The forms of a length that are valid: any box may precede the codestream, whose length can be left out.
    [Fact]
    public void Jpeg2000BoxesThatLeadToTheNextAreRead() {
        var data = Jp2(Boxes("free 8, free 24"), Boxes("free 8, free 24"));
        Assert.Equal(16, ImageCodecs.Decode("JPX", data).Width);

        var codestream = data.AsSpan().LastIndexOf("jp2c"u8) - 4;
        data.AsSpan(codestream, 4).Clear();
        Assert.Equal(16, ImageCodecs.Decode("JPX", data).Width);
    }

    // The lengths and counts in these were allocated before anything was read, up to 8 GB.
    [Theory]
    [InlineData("file type of 788529172", "JPEG 2000 box at 12")]
    [InlineData("file type of 2147483647", "JPEG 2000 box at 12")]
    [InlineData("file type of -20", "JPEG 2000 box at 12")]
    [InlineData("file type of 12", "JPEG 2000 box at 12")]
    [InlineData("box jp2i", "JPEG 2000 box")]
    [InlineData("box xml ", "JPEG 2000 box")]
    [InlineData("box uuid", "JPEG 2000 box")]
    [InlineData("box uinf", "JPEG 2000 box")]
    [InlineData("box jpr ", "JPEG 2000 box")]
    [InlineData("box lbl ", "JPEG 2000 box")]
    [InlineData("box asoc", "JPEG 2000 box")]
    [InlineData("box dtbl", "JPEG 2000 box")]
    [InlineData("box ftbl", "JPEG 2000 box")]
    [InlineData("box cref", "JPEG 2000 box")]
    [InlineData("box jpch", "JPEG 2000 box")]
    [InlineData("box jplh", "JPEG 2000 box")]
    [InlineData("palette of 65535", "JPEG 2000 palette of 65535 entries")]
    [InlineData("profile of 700000000", "ICC profile of 700000000 bytes")]
    [InlineData("profile of -1", "ICC profile of -1 bytes")]
    [InlineData("curv of 200000000", "ICC tag states 200000000 items")]
    [InlineData("curv of 3", "ICC tag states 3 items")]
    [InlineData("curv of -1", "ICC tag states -1 items")]
    [InlineData("vruc of 200000000", "ICC tag states 200000000 items")]
    [InlineData("desc of 700000000", "ICC tag states 699999999 items")]
    [InlineData("desc of 0", "ICC text states a size of 0")]
    public void LengthsInJpeg2000FilesAreCheckedBeforeTheyAreAllocated(
        string attack,
        string message
    ) {
        var words = attack.Split(" of ");
        var number = words.Length == 2 ? int.Parse(words[1], CultureInfo.InvariantCulture) : 0;
        byte[] Number() {
            var bytes = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(bytes, number);
            return bytes;
        }
        byte[] data;
        switch (words[0]) {
            case "file type":
                data = Jp2([], []);
                Number().CopyTo(data, 12);
                break;
            case "palette":
                data = Jp2(Box("pclr", [255, 255, 255, 7]), []);
                break;
            case "profile":
                data = Jp2(Box("colr", [2, 0, 0, .. Number(), .. new byte[200]]), []);
                break;
            case "curv" or "vruc" or "desc":
                // The last tag of the profile, with room for two entries of a curve
                data = Jp2(
                    IccBox(("rTRC", [.. Bytes(words[0]), 0, 0, 0, 0, .. Number(), 0, 0, 0, 0])),
                    []
                );
                break;
            default:
                data = Jp2([], Boxes($"{attack["box ".Length..].Replace(' ', '_')} 2000000000"));
                data.AsSpan().Replace((byte)'_', (byte)' ');
                break;
        }

        var allocated = Allocated(() => {
            var error = Assert.ThrowsAny<IOException>(() => ImageCodecs.Decode("JPX", data));
            Assert.Contains(message, error.Message);
        });

        Assert.InRange(allocated, 0, 500_000);
        // The image is left out and the rest of the page is drawn.
        Assert.Equal(SKColors.Red, DrawnUnderRed(data));
    }

    // The address in a box with information about a UUID is not needed to decode the image.
    [Theory]
    [InlineData(2_000_000_000)]
    [InlineData(-8)]
    public void AJpeg2000AddressWithSuchALengthIsPassedOver(int length) {
        var data = Jp2([], Box("uinf", [.. Box("url ", new byte[8]), .. new byte[8]]));
        BinaryPrimitives.WriteInt32BigEndian(
            data.AsSpan(data.AsSpan().IndexOf("url "u8) - 4),
            length
        );

        Assert.InRange(
            Allocated(() => Assert.Equal(16, ImageCodecs.Decode("JPX", data).Width)),
            0,
            5_000_000
        );
    }

    // Each tag had a copy of its curve or text, though all can be the same one: 10 to 20 GB for these.
    [Theory]
    [InlineData("curv")]
    [InlineData("desc")]
    [InlineData("text")]
    public void TagsOfAnIccProfileThatShareTheirDataStayWithinMemory(string type) {
        const int count = 20_000, size = 500_000;
        var data = Jp2(
            IccBox([
                .. Enumerable.Range(0, count).Select(i => ($"{i:x4}", Array.Empty<byte>())),
                (
                    "last",
                    [
                        .. Bytes(type),
                        0,
                        0,
                        0,
                        0,
                        .. type == "text" ? [] : new byte[] { 0, 3, 0xd0, 0x90 },
                        .. Enumerable.Repeat((byte)'a', size),
                        0,
                    ]
                ),
            ]),
            []
        );
        Assert.InRange(data.Length, 1, 1_000_000);

        Within(
            Seconds,
            () => {
                PdfCartonSettings.MaxPageTime = null;
                // It has none of the tags that the decoder needs.
                var allocated = Allocated(() =>
                    Assert.ThrowsAny<IOException>(() => ImageCodecs.Decode("JPX", data))
                );
                Assert.InRange(allocated, 0, 30_000_000);
            }
        );
    }

    // A curve of the two ends is a straight line, as is one with an exponent of 1.
    [Fact]
    public void CurvesOfAnIccProfileInAJpeg2000FileAreRead() {
        var line = Decoded([0, 0, 0, 2, 0, 0, 255, 255]);
        Assert.Equal(Decoded([0, 0, 0, 1, 1, 0, 0, 0]), line);
        Assert.NotEqual(Decoded([0, 0, 0, 1, 2, 0, 0, 0]), line);

        static int[] Decoded(byte[] entries) {
            byte[] curve = [.. Bytes("curv"), 0, 0, 0, 0, .. entries];
            static byte[] Xyz(byte x, byte y, byte z) => [
                .. Bytes("XYZ "),
                0,
                0,
                0,
                0,
                0,
                0,
                x,
                0,
                0,
                0,
                y,
                0,
                0,
                0,
                z,
                0,
            ];
            var image = ImageCodecs.Decode(
                "JPX",
                Jp2(
                    IccBox(
                        ("rXYZ", Xyz(0x6f, 0x38, 0x03)),
                        ("gXYZ", Xyz(0x62, 0xb7, 0x18)),
                        ("bXYZ", Xyz(0x24, 0x0f, 0xb6)),
                        ("rTRC", curve),
                        ("gTRC", curve),
                        ("bTRC", curve)
                    ),
                    []
                )
            );
            var raster = Drawing.DrawingHelpers.GetRaster(image);
            return raster.GetPixels(0, 0, 16, 16, (int[]?)null);
        }
    }

    /// <summary>A header box with an ICC profile of the given tags. Those without data have that of the next.</summary>
    static byte[] IccBox(params (string Name, byte[] Data)[] tags) {
        using var table = new MemoryStream();
        using var contents = new MemoryStream();
        void Write(int value) {
            var bytes = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(bytes, value);
            table.Write(bytes);
        }
        Write(tags.Length);
        foreach (var (name, data) in tags) {
            table.Write(Bytes(name));
            Write(132 + 12 * tags.Length + (int)contents.Length);
            Write(data.Length);
            contents.Write(data);
        }
        var header = new byte[128];
        BinaryPrimitives.WriteInt32BigEndian(header, 128 + (int)(table.Length + contents.Length));
        Bytes("scnrRGB XYZ ").CopyTo(header, 12);
        Bytes("acsp").CopyTo(header, 36);
        return Box("colr", [2, 0, 0, .. header, .. table.ToArray(), .. contents.ToArray()]);
    }

    static SKColor DrawnUnderRed(byte[] jpx) {
        using var document = Load(
            Page(
                "q 100 0 0 100 0 0 cm /X Do Q 1 0 0 rg 0 0 100 100 re f",
                "/XObject<</X 4 0 R>>",
                Stream("/Subtype/Image/Width 16/Height 16/Filter/JPXDecode", jpx)
            )
        );
        using var page = new PDFRenderer(document).RenderImage(0).ToSKBitmap();
        return page.GetPixel(50, 50);
    }

    /// <summary>A 16x16 image with more boxes at the end of its header, and between that and the codestream.</summary>
    static byte[] Jp2(byte[] header, byte[] others) => [
        .. Box("jP  ", [0x0d, 0x0a, 0x87, 0x0a]),
        .. Box("ftyp", Bytes("jp2 \0\0\0\0jp2 ")),
        .. Box(
            "jp2h",
            [
                .. Box("colr", [1, 0, 0, 0, 0, 0, 16]),
                .. Box("ihdr", [0, 0, 0, 16, 0, 0, 0, 16, 0, 3, 7, 7, 0, 0]),
                .. header,
            ]
        ),
        .. others,
        .. Box("jp2c", DecodeFilterBitmapLifetimeTests.Jpx(16, 16, alpha: false, codestream: true)),
    ];

    /// <summary>Boxes given as "type length, type length". Those that state more than 8 bytes and up to 100 have them.</summary>
    static byte[] Boxes(string boxes) => [
        .. boxes
            .Split(", ", StringSplitOptions.RemoveEmptyEntries)
            .Select(box => box.Split(' '))
            .SelectMany(box => {
                var length = int.Parse(box[1], CultureInfo.InvariantCulture);
                var data = new byte[length is > 8 and <= 100 ? length : 8];
                BinaryPrimitives.WriteInt32BigEndian(data, length);
                Bytes(box[0]).CopyTo(data, 4);
                return data;
            }),
    ];

    static byte[] Box(string type, byte[] content) {
        var data = new byte[8 + content.Length];
        BinaryPrimitives.WriteInt32BigEndian(data, data.Length);
        Bytes(type).CopyTo(data, 4);
        content.CopyTo(data, 8);
        return data;
    }

    // Finding out whether an object was queued went through all queued ones.
    [Fact]
    public void ManyObjectsAreSavedInLinearTime() {
        const int count = 150_000;
        var pdf = Pdf(
            "/MediaBox[0 0 9 9]/PieceInfo 4 0 R",
            "null",
            [
                Bytes(
                    "["
                        + string.Concat(
                            Enumerable.Range(5, count).Select(number => $"{number} 0 R ")
                        )
                        + "]"
                ),
                .. Enumerable.Repeat(Bytes("<<>>"), count),
            ]
        );

        Within(
            Seconds,
            () => {
                using var document = Load(pdf);
                document.Save(new MemoryStream(), CompressParameters.NoCompression);
            }
        );
    }

    // Each number that no object has got an entry in the table: 333 bytes became 100 MB.
    [Theory]
    [InlineData(1, 100_000)]
    [InlineData(1, 2_000_000_000)]
    [InlineData(100, 1_000)]
    public void UnusedObjectNumbersDoNotFillTheSavedFile(int pages, long step) {
        var pdf = PagesNumbered(pages, step);

        Within(
            Seconds,
            () => {
                var saved = SaveWithoutCompression(pdf);
                Assert.InRange(saved.Length, 1, 2 * pdf.Length);
                using var again = Load(saved);
                Assert.Equal(pages, again.NumberOfPages);
                // The catalog, the page tree and the pages get the numbers after the last one.
                Assert.Equal(
                    pages * step + 2 + pages,
                    again.GetPage(pages - 1).COSObject.Key.Number
                );
            }
        );
    }

    // New objects get the numbers after the highest one. One of 11 digits cannot be read again.
    [Fact]
    public void ADocumentWithoutNumbersForNewObjectsIsNotSaved() {
        using var document = Load(PagesNumbered(1, 9_999_999_999));
        CompressParameters[] both = [
            CompressParameters.NoCompression,
            CompressParameters.DefaultCompression,
        ];
        foreach (var compression in both) {
            for (var attempt = 0; attempt < 2; attempt++) {
                var error = Assert.Throws<IOException>(() =>
                    document.Save(new MemoryStream(), compression)
                );
                Assert.Contains("no numbers left", error.Message);
            }
        }

        // This adds a table, which needs no number.
        using var unchanged = Load(PagesNumbered(1, 9_999_999_999));
        using var saved = new MemoryStream();
        unchanged.SaveIncremental(saved);
        using var again = Load(saved.ToArray());
        Assert.Equal(1, again.NumberOfPages);
    }

    // As Java PDFBox does, since the table of a new file should be in one piece.
    [Fact]
    public void AFewUnusedObjectNumbersAreFreeInTheSavedFile() {
        var saved = Encoding.Latin1.GetString(SaveWithoutCompression(PagesNumbered(2, 5)));
        var table = saved[saved.IndexOf("xref\n", StringComparison.Ordinal)..].Split('\n');
        Assert.Equal("0 15", table[1]);
        Assert.Equal(
            Enumerable.Range(1, 11).Select(next => $"{next % 11:D10} 65535 f\r"),
            table[2..13]
        );
        Assert.All(table[13..17], entry => Assert.EndsWith(" 00000 n\r", entry));
        Assert.Equal("trailer", table[17]);
    }

    static byte[] SaveWithoutCompression(byte[] pdf) {
        using var document = Load(pdf);
        using var saved = new MemoryStream();
        document.Save(saved, CompressParameters.NoCompression);
        return saved.ToArray();
    }

    // The object numbers of the pages are step, two times step, and so on.
    static byte[] PagesNumbered(int count, long step) {
        var pages = Enumerable.Range(1, count).Select(i => i * step).ToArray();
        var kids = string.Join(' ', pages.Select(number => $"{number} 0 R"));
        var pdf = new StringBuilder("%PDF-1.7\n");
        var table = new StringBuilder("xref\n0 1\n0000000000 65535 f \n");
        void Add(long number, string body) {
            table.Append(CultureInfo.InvariantCulture, $"{number} 1\n{pdf.Length:D10} 00000 n \n");
            pdf.Append(CultureInfo.InvariantCulture, $"{number} 0 obj\n{body}\nendobj\n");
        }
        Add(1, "<</Type/Catalog/Pages 2 0 R>>");
        Add(2, $"<</Type/Pages/Kids[{kids}]/Count {count}>>");
        foreach (var number in pages) {
            Add(number, "<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>");
        }
        var start = pdf.Length;
        return Bytes(
            $"{pdf}{table}trailer\n<</Size {pages[^1] + 1}/Root 1 0 R>>\nstartxref\n{start}\n%%EOF"
        );
    }

    // Looking for the field of a widget followed its parents for ever.
    [Theory]
    [InlineData("<</T(a)/FT/Tx/Parent 4 0 R>>", "null")]
    [InlineData("<</T(a)/FT/Tx/Parent 5 0 R>>", "<</T(b)/FT/Tx/Parent 4 0 R>>")]
    public void WidgetsWhoseParentsAreACycleHaveNoField(string parent, string next) {
        var pdf = FormPage(
            [Widget(4), Widget(5), Widget(6), Widget(6)],
            Bytes(parent),
            Bytes(next),
            Bytes("<</T(c)/FT/Tx/DA(/Helv 9 Tf)/V(x)>>")
        );

        Within(
            Seconds,
            () => {
                using (var document = Load(pdf)) {
                    AssertDrawsFreeText(document);
                }
                using (var document = Load(pdf)) {
                    AssertHasTheField(document);
                    AssertDrawsFreeText(document);
                }

                using var merged = new MemoryStream();
                var merger = new PDFMergerUtility();
                merger.AddSource(new RandomAccessReadBuffer(pdf));
                merger.AddSource(new RandomAccessReadBuffer(pdf));
                merger.DestinationStream = merged;
                merger.MergeDocuments(null!);
                using var both = Load(merged.ToArray());
                Assert.Equal(2, both.NumberOfPages);
                Assert.Equal(2, both.DocumentCatalog.AcroForm.Fields.Count);
                AssertDrawsFreeText(both);
            }
        );

        static void AssertHasTheField(PDDocument document) => Assert.Equal(
            ["c"],
            document.DocumentCatalog.AcroForm.Fields.Select(field => field.FullyQualifiedName)
        );

        static void AssertDrawsFreeText(PDDocument document) {
            for (var i = 0; i < document.NumberOfPages; i++) {
                using var page = new PDFRenderer(document).RenderImage(i).ToSKBitmap();
                Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
            }
        }
    }

    // The parents were followed again for each widget.
    [Fact]
    public void WidgetsThatShareALongChainOfParentsAreReadInLinearTime() {
        const int count = 60_000;
        var pdf = FormPage(
            Enumerable.Repeat(Widget(4), count),
            Doubled(
                count,
                4,
                next => Bytes(next == 0 ? "<</T(a)/FT/Tx>>" : $"<</Parent {next} 0 R>>")
            )
        );

        Within(
            Seconds,
            () => {
                using var document = Load(pdf);
                Assert.Equal(
                    "a",
                    Assert.Single(document.DocumentCatalog.AcroForm.Fields).FullyQualifiedName
                );
            }
        );
    }

    // For each field of the second file, all fields of the first were read again.
    [Theory]
    [InlineData("fields")]
    [InlineData("fields of one parent")]
    [InlineData("parents that share their kids")]
    public void FormsWithManyFieldsAreMergedInLinearTime(string attack) {
        const int count = 16_000;
        var pdf = attack switch {
            "fields" => FormFile(Fields(count, "")),
            "fields of one parent" => FormFile(
                $"{Fields(count / 2, "")}<</T(p)/Kids[{Fields(count / 2, "")}]>>"
            ),
            _ => FormFile(Fields(count / 16, "/Kids 5 0 R"), Bytes($"[{Fields(count / 16, "")}]")),
        };

        Within(
            Seconds,
            () => {
                using var merged = Merge(pdf, pdf);
                var names = merged.DocumentCatalog.AcroForm.Fields
                    .Select(field => field.PartialName)
                    .ToList();
                Assert.Equal(names.Count, names.Distinct().Count());
                Assert.Equal(
                    names.Count / 2,
                    names.Count(name => name.StartsWith("dummyFieldName", StringComparison.Ordinal))
                );
            }
        );
    }

    // The full names of the nested fields are 600 million characters together.
    [Fact]
    public void MergingFormsDoesNotBuildTheLongNamesOfNestedFields() {
        const int depth = 200;
        var nested = FormFile(
            "6 0 R",
            [
                Bytes($"({Repeat("n", 30_000)})"),
                .. Enumerable
                    .Range(1, depth)
                    .Select(i => Bytes($"<</FT/Tx/T 5 0 R{(i < depth ? $"/Kids[{i + 6} 0 R]" : "")}>>")),
            ]
        );

        Within(
            Seconds,
            () => {
                using var merged = Merge(nested, FormFile(Fields(500, "")));
                Assert.Equal(501, merged.DocumentCatalog.AcroForm.Fields.Count);
            }
        );
    }

    // Each field lists the next one twice, or all fields list the same kids.
    [Theory]
    [InlineData("fields that list the next one twice", 1)]
    [InlineData("parents that share their kids", 2_000)]
    [InlineData("fields that share their widgets", 2_000)]
    [InlineData("a field listed over and over", 1)]
    public void PreflightLooksAtEachFieldOnce(string attack, int widgets) {
        const int count = 2_000;
        var pdf = attack switch {
            "fields that list the next one twice" => FormFile(
                "5 0 R",
                Doubled(
                    40,
                    5,
                    next => Bytes(next == 0 ? "<</T(a)/FT/Tx>>" : $"<</T(a)/Kids[{next} 0 R {next} 0 R]>>")
                )
            ),
            "parents that share their kids" => FormFile(
                Fields(count, "/Kids 5 0 R"),
                Bytes($"[{Fields(count, "")}]")
            ),
            "fields that share their widgets" => FormFile(
                Fields(count, "/Kids 5 0 R"),
                Bytes($"[{Repeat("<</Subtype/Widget>>", count)}]")
            ),
            _ => FormFile(
                Repeat("5 0 R ", count),
                Bytes($"<</T(p)/Kids[{Repeat("6 0 R ", count)}]>>"),
                Bytes("<</T(a)/FT/Tx>>")
            ),
        };

        Within(
            Seconds,
            () => {
                var result = PreflightForm(pdf, 100_000);
                Assert.False(result.IsValid);
                // PDFBox looks at each widget of a field twice.
                Assert.Equal(
                    2 * widgets,
                    result.ErrorsList.Count(error => error.Details.Contains("lacks an appearance"))
                );
            }
        );
    }

    // The first two ran out of stack. The last two are odd, but PDFBox has nothing against them.
    [Theory]
    [InlineData("5 0 R", "<</T(a)/Kids[6 0 R]>>", "<</T(b)/Kids[5 0 R]>>", false)]
    [InlineData("5 0 R", "<</T(a)/Kids 7 0 R>>", "<</T(b)/Kids 7 0 R>>", false)]
    [InlineData("5 0 R 6 0 R", "<</T(a)/Kids[8 0 R]>>", "<</T(b)/Kids[8 0 R]>>", true)]
    [InlineData("5 0 R", "<</T(a)/Kids[5 0 R 6 0 R]>>", "<</T(b)/Kids[8 0 R]>>", true)]
    public void PreflightReportsAFieldBelowItself(
        string fields,
        string first,
        string second,
        bool isAllowed
    ) {
        var pdf = FormFile(
            fields,
            Bytes(first),
            Bytes(second),
            Bytes("[5 0 R 6 0 R]"),
            Bytes("<</T(c)/FT/Tx/Type/Annot/Subtype/Widget/Rect[0 0 9 9]/F 4/AP<</N 9 0 R>>>>"),
            Stream(Form + "/Resources<<>>", [])
        );
        Within(
            Seconds,
            () => {
                // The parser always reports the header of these files.
                var errors = PreflightForm(pdf, 100).ErrorsList
                    .Where(error => error.ErrorCode != PreflightConstants.ErrorSyntaxHeader)
                    .ToList();
                if (isAllowed) {
                    Assert.Empty(errors);
                } else {
                    var error = Assert.Single(errors);
                    Assert.Contains("own descendants", error.Details);
                    Assert.False(error.IsWarning);
                }
            }
        );
    }

    // The form has 6 errors for each of the 10 fields, and the header of the file has one.
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(60)]
    [InlineData(61)]
    [InlineData(62)]
    public void PreflightKeepsNoMoreErrorsThanTheLimit(int limit) {
        var result = PreflightForm(FormFile(Fields(10, "")), limit);

        Assert.False(result.IsValid);
        Assert.Equal(Math.Min(limit, 61), result.ErrorsList.Count);
        Assert.Equal(
            limit is > 0 and < 61 ? 1 : 0,
            result.ErrorsList.Count(error => error.Details.Contains($"Over {limit} errors"))
        );
    }

    // The parser finds these errors, before there is a document to add them to.
    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    [InlineData(1_000)]
    public void PreflightKeepsNoMoreErrorsOfTheParserThanTheLimit(int limit) {
        var pdf =
            FormFile("", [.. Enumerable.Repeat(Bytes("<</Length 1>>\nstream\nabcendstream"), 50)]);
        var result = PreflightForm(pdf, limit);

        Assert.False(result.IsValid);
        Assert.InRange(result.ErrorsList.Count, Math.Min(limit, 50), limit);
        Assert.Equal(
            limit == 10,
            result.ErrorsList.Any(error => error.Details.Contains("Over 10 errors"))
        );
    }

    [Theory]
    [InlineData(4, true)]
    [InlineData(100, false)]
    public void PreflightSkipsTheOtherPagesOnceThereAreTooManyErrors(int limit, bool skips) {
        using var document = new PDDocument();
        for (var i = 0; i < 3; i++) {
            var page = new PDPage();
            var annotations = new COSArray();
            for (var j = 0; j < 5; j++) {
                var movie = new COSDictionary();
                movie.SetName(COSName.Subtype, "Movie");
                annotations.Add(movie);
            }
            page.COSObject.SetItem(COSName.Annots, annotations);
            document.AddPage(page);
        }
        using var saved = new MemoryStream();
        document.Save(saved, CompressParameters.NoCompression);

        var configuration = PreflightConfiguration.CreatePdfA1BConfiguration();
        configuration.MaxErrors = limit;
        var result = Preflight(saved.ToArray(), configuration);

        Assert.False(result.IsValid);
        Assert.Equal(skips, result.ErrorsList.All(error => error.PageNumber is null or 0));
        Assert.Equal(
            skips,
            result.ErrorsList[^1].Details.Contains("page tree validation process aborted")
        );
        Assert.InRange(result.ErrorsList.Count, 1, limit);
    }

    // Each Type 3 font has an error for each name of an invalid font in the resources they share.
    [Fact]
    public void PreflightLimitsTheErrorsOfType3Fonts() {
        const int fonts = 5;
        const int names = 100;
        const int limit = 20;
        var type3 = "<</Type/Font/Subtype/Type3/FontBBox[0 0 9 9]/FontMatrix[1 0 0 1 0 0]/FirstChar 97/LastChar 97"
            + "/Widths[0]/Encoding<</Type/Encoding/Differences[97/a]>>/CharProcs<<>>/Resources 5 0 R>>";
        var pdf = Pdf(
            $"/MediaBox[0 0 9 9]/Resources<</Font<<{string.Concat(Enumerable.Range(0, fonts).Select(i => $"/F{i} {i + 7} 0 R"))}>>>>",
            "4 0 R",
            [
                Stream("", Bytes("BT /F0 1 Tf (a) Tj ET")),
                Bytes($"<</Font<<{string.Concat(Enumerable.Range(0, names).Select(i => $"/G{i} 6 0 R"))}>>>>"),
                Bytes("<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>"),
                .. Enumerable.Repeat(Bytes(type3), fonts),
            ]
        );
        var configuration = PreflightConfiguration.CreatePdfA1BConfiguration();
        configuration.MaxErrors = limit;
        using var input = new RandomAccessReadBuffer(pdf);
        using var document =
            (PreflightDocument)new PreflightParser(input).Parse(Format.PdfA1b, configuration);
        var result = document.Validate();

        Assert.False(result.IsValid);
        Assert.InRange(result.ErrorsList.Count, 1, limit);
        var containers = document.GetPage(0).Resources.COSObject.GetCOSDictionary(COSName.Font);
        var kept = containers
            .KeySet()
            .Select(name => document.Context.GetFontContainer(containers.GetCOSDictionary(name)))
            .Select(container => {
                Assert.False(container.IsValid);
                return container.AllErrors.Count(error => error.Details.Contains("invalid font"));
            })
            .Sum();
        Assert.InRange(kept, fonts, limit + fonts);
    }

    [Fact]
    public void ErrorsThatAreLeftOutStillCount() {
        var configuration = new PreflightConfiguration { MaxErrors = 3 };
        var result = new ValidationResult(true, configuration);
        static ValidationResult.ValidationError Error(string details, bool isWarning) =>
            new("1", details) { IsWarning = isWarning };

        for (var i = 0; i < 5; i++) {
            result.AddError(Error($"warning {i}", true));
        }
        Assert.True(result.IsValid);
        Assert.All(result.ErrorsList, error => Assert.True(error.IsWarning));

        result.AddError(Error("error", false));
        Assert.False(result.IsValid);
        Assert.False(result.ErrorsList[^1].IsWarning);
        Assert.Equal(3, result.ErrorsList.Count);
        Assert.Equal(6, result.ErrorCount);

        var merged = new ValidationResult(true, configuration);
        merged.MergeResult(result);
        merged.AddError(Error("another", false));
        Assert.False(merged.IsValid);
        Assert.Equal(3, merged.ErrorsList.Count);
        Assert.Equal(7, merged.ErrorCount);
        Assert.Contains("warning 1", merged.ErrorsList[1].Details);
        Assert.Contains("Over 3 errors", merged.ErrorsList[2].Details);
    }

    /// <summary>What preflight says about the form alone, as these files are not PDF/A otherwise.</summary>
    static ValidationResult PreflightForm(byte[] pdf, int maxErrors) {
        var configuration = PreflightConfiguration.CreatePdfA1BConfiguration();
        foreach (var name in configuration.ProcessNames.ToArray()) {
            if (name != PreflightConfiguration.AcroFormProcess) {
                configuration.RemoveProcess(name);
            }
        }
        configuration.MaxErrors = maxErrors;
        return Preflight(pdf, configuration);
    }

    static ValidationResult Preflight(byte[] pdf, PreflightConfiguration configuration) {
        using var input = new RandomAccessReadBuffer(pdf);
        using var document =
            (PreflightDocument)new PreflightParser(input).Parse(Format.PdfA1b, configuration);
        return document.Validate();
    }

    // A nested field can have the full name of a top field if a name has a period or is missing.
    [Theory]
    [InlineData("<</FT/Tx/T(a)>>", "<</FT/Tx/T(a)>><</FT/Tx/T(b)>>", "a|dummyFieldName1|b")]
    [InlineData("<</FT/Tx/T(b)>>", "<</FT/Tx/T(a)>><</FT/Tx/T(a)>>", "b|a|dummyFieldName1")]
    [InlineData(
        "<</T(a)/Kids[<</FT/Tx/T(b)>>]>>",
        "<</FT/Tx/T(b)>><</FT/Tx/T(a.b)>>",
        "a|b|dummyFieldName1"
    )]
    [InlineData(
        "<</Kids[<</FT/Tx/T(b)>>]>>",
        "<</FT/Tx/T(b)>><</FT/Tx>>",
        "|dummyFieldName1|dummyFieldName2"
    )]
    [InlineData(
        "<</T(a)/Kids[<</FT/Tx/T()>>]>>",
        "<</FT/Tx/T(a.)>><</FT/Tx/T()>>",
        "a|dummyFieldName1|"
    )]
    [InlineData(
        "<</T(p)/Kids[<</FT/Tx/T(dummyFieldName7)>>]>>",
        "<</FT/Tx/T(p)>>",
        "p|dummyFieldName8"
    )]
    [InlineData(
        "<</FT/Tx/T(a)>>",
        "<</FT/Tx/T(a)>><</FT/Tx/T(dummyFieldName1)>>",
        "a|dummyFieldName1|dummyFieldName2"
    )]
    [InlineData(
        "<</FT/Tx/T(b)>>",
        "<</T(a)/Kids[<</FT/Tx/T(b)>>]>><</FT/Tx/T(a.b)>>",
        "b|a|dummyFieldName1"
    )]
    [InlineData("<</T(a)>>", "<</FT/Tx/T(a)>>", "a")]
    public void MergedFormsRenameOnlyFieldsWhoseFullNameIsUsed(
        string first,
        string second,
        string expected
    ) {
        using var merged = Merge(FormFile(first), FormFile(second));
        Assert.Equal(
            expected,
            string.Join(
                '|',
                merged.DocumentCatalog.AcroForm.Fields.Select(field => field.PartialName)
            )
        );
    }

    // The default fixup rebuilds the fields and generates their appearances, with no page to limit it.
    [Theory]
    [InlineData("/DA(/Helv 9 Tf 0 g)")]
    [InlineData("")]
    public void DrawingFreeTextLeavesTheFormAlone(string appearance) {
        using var document =
            Load(FormPage([Widget(4)], [Bytes("<</T(a)/FT/Tx/DA(/Helv 9 Tf)/V(x)>>")], appearance));
        using var page = new PDFRenderer(document).RenderImage(0).ToSKBitmap();
        Assert.Equal(SKColors.Red, page.GetPixel(50, 50));

        var form = document.DocumentCatalog.GetAcroForm((IPDDocumentFixup)null!);
        Assert.True(form.NeedAppearances);
        Assert.Empty(form.Fields);
        Assert.Equal("a", Assert.Single(document.DocumentCatalog.AcroForm.Fields).PartialName);
    }

    // Each line measured the whole rest of the word again, and copied it, for each font size, and then
    // looked for itself among the lines before it. The box shows only the start of the value.
    [Theory]
    [InlineData(0, 90)]
    [InlineData(2, 90)]
    [InlineData(4, 90)]
    [InlineData(0, 14_000_000)]
    public void AFieldWithOneLongWordIsLaidOutInLinearTime(int alignment, int height) {
        using var document =
            LoadField(new string('a', 1_000_000), $"/Q {alignment}/Rect[0 0 20 {height}]");
        Within(
            Seconds,
            () => {
                var form = document.DocumentCatalog.AcroForm;
                Assert.False(form.NeedAppearances);
                var field = (PDTextField)Assert.Single(form.Fields);
                Assert.Equal(1_000_000, field.Value.Length);
                Assert.Equal(100_000, Shown(field).Sum(text => text.Length));
            }
        );
    }

    [Theory]
    [InlineData("aaaaaaaaaaaaaaaa", "aaaaa aaaaa aaaaa a")]
    [InlineData("b aaaaaaaaaaa c", "b_ aaaaa aaaaa a_ c")]
    [InlineData("aaaaaaaaaa b", "aaaaa aaaaa _ b")]
    [InlineData("WWWW", "WWW W")]
    public void ALongWordIsSplitWhereTheLineIsFull(string value, string shown) {
        // The text has a width of 23 points: 5 times 4.448 for a, or 3 times 7.552 for W.
        using var document = LoadField(value, "/DA(/Helv 8 Tf)/Rect[0 0 27 90]");
        var field = (PDTextField)Assert.Single(document.DocumentCatalog.AcroForm.Fields);
        Assert.Equal(shown.Split(' ').Select(text => text.Replace('_', ' ')), Shown(field));
    }

    [Fact]
    public void LayingOutAFieldStopsWhenTheTimeOfThePageIsUp() {
        using var document = LoadField("x", "/Rect[0 0 20 14000000]");
        var field = Assert.Single(document.DocumentCatalog.AcroForm.Fields);
        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        Within(
            Seconds,
            () => {
                using var budget = PageBudget.Begin();
                Assert.Contains(
                    "MaxPageTime",
                    Assert
                        .ThrowsAny<IOException>(() => field.SetValue(new string('a', 100_000)))
                        .Message
                );
            }
        );
    }

    // The appearances were generated again on each access if one of them could not be.
    [Fact]
    public void TheDefaultFixupIsAppliedOnceToAForm() {
        using var document = LoadField("x", "/Rect[0 0 20 90]");
        var catalog = document.DocumentCatalog;
        var fields =
            catalog.COSObject.GetCOSDictionary(COSName.AcroForm).GetCOSArray(COSName.Fields);
        var widget = (COSDictionary)fields.GetObject(0);
        var broken = new COSDictionary(widget);
        broken.SetString(COSName.Da, "/Missing 9 Tf");
        fields.Add(broken);

        var form = catalog.AcroForm;
        Assert.True(form.NeedAppearances);
        Assert.True(widget.ContainsKey(COSName.Ap));
        widget.RemoveItem(COSName.Ap);
        Assert.Same(form, catalog.AcroForm);
        Assert.False(widget.ContainsKey(COSName.Ap));

        // Another form gets it too, however it came into the document.
        catalog.COSObject.SetItem(COSName.AcroForm, new COSDictionary(form.COSObject));
        Assert.NotSame(form, catalog.AcroForm);
        Assert.True(widget.ContainsKey(COSName.Ap));
        widget.RemoveItem(COSName.Ap);
        catalog.AcroForm = form;
        Assert.NotNull(catalog.AcroForm);
        Assert.True(widget.ContainsKey(COSName.Ap));
        catalog.COSObject.RemoveItem(COSName.AcroForm);
        Assert.Null(catalog.AcroForm);
    }

    /// <summary>A page with a text field of several lines that has no appearance yet.</summary>
    static PDDocument LoadField(string value, string entries) {
        var document = Load(
            Pdf(
                "/MediaBox[0 0 100 100]/Annots[4 0 R]",
                "null",
                Bytes($"<</Type/Annot/Subtype/Widget/FT/Tx/Ff 4096/T(a)/V({value}){entries}>>")
            )
        );
        var fields = new COSArray();
        fields.Add(document.GetPage(0).COSObject.GetCOSArray(COSName.Annots).GetObject(0));
        var form = new COSDictionary();
        form.SetBoolean(COSName.NeedAppearances, true);
        form.SetItem(COSName.Fields, fields);
        document.DocumentCatalog.COSObject.SetItem(COSName.AcroForm, form);
        return document;
    }

    /// <summary>The strings in the appearance of a field.</summary>
    static List<string> Shown(PDTextField field) => [
        .. new PDFStreamParser(field.Widgets[0].GetNormalAppearanceStream())
            .Parse()
            .OfType<COSString>()
            .Select(text => text.String),
    ];

    static string Fields(int count, string entries) =>
        string.Concat(Enumerable.Range(0, count).Select(i => $"<</FT/Tx/T(f{i}){entries}>>"));

    static byte[] FormFile(string fields, params byte[][] objects) => Numbered([
        Bytes("<</Type/Catalog/Pages 2 0 R/AcroForm 4 0 R>>"),
        Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"),
        Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>"),
        Bytes($"<</Fields[{fields}]>>"),
        .. objects,
    ]);

    static PDDocument Merge(params byte[][] files) {
        var merger = new PDFMergerUtility();
        foreach (var file in files) {
            merger.AddSource(new RandomAccessReadBuffer(file));
        }
        using var merged = new MemoryStream();
        merger.DestinationStream = merged;
        merger.MergeDocuments(null!);
        return Load(merged.ToArray());
    }

    static string Widget(int parent) =>
        $"<</Type/Annot/Subtype/Widget/Rect[0 0 9 9]/Parent {parent} 0 R>>";

    static byte[] FormPage(IEnumerable<string> widgets, params byte[][] objects) =>
        FormPage(widgets, objects, "/DA(/Helv 9 Tf 0 g)");

    /// <summary>A form without fields, and a page with the widgets and red free text that has no appearance.</summary>
    static byte[] FormPage(IEnumerable<string> widgets, byte[][] objects, string appearance) {
        using var document = Load(
            Pdf(
                $"/MediaBox[0 0 100 100]/Annots[{string.Concat(widgets)}<</Type/Annot/Subtype/FreeText"
                    + $"/Rect[20 20 80 80]/C[1 0 0]/Contents(x){appearance}>>]",
                "null",
                objects
            )
        );
        var form = new COSDictionary();
        form.SetBoolean(COSName.NeedAppearances, true);
        form.SetItem(COSName.Fields, new COSArray());
        form.SetItem(COSName.Dr, new COSDictionary());
        document.DocumentCatalog.COSObject.SetItem(COSName.AcroForm, form);
        using var saved = new MemoryStream();
        document.Save(saved);
        return saved.ToArray();
    }

    // Each /Crypt copied the 20 MB of the image again. There is no time limit, so this does not depend on it.
    [Fact]
    public void ARepeatedFilterOfAnInlineImageIsAppliedOnce() {
        PdfCartonSettings.MaxPageTime = null;
        var pdf = InlineImagePage($"/Fl{Repeat("/Crypt", 50_000)}", Zlib(new byte[20_000_000]));
        Assert.InRange(pdf.Length, 1, 100_000);

        Within(
            Seconds,
            () => {
                using var page = RenderPage(pdf);
                Assert.Equal(SKColors.Black, page.GetPixel(50, 50));
                Assert.Equal(SKColors.Blue, page.GetPixel(5, 95));
            }
        );
    }

    [Fact]
    public void AFilterAfterARepeatedOneKeepsItsParameters() {
        var parameters = InlineImage("/Crypt", "/Crypt", "/Fl");
        var predictor = new COSDictionary();
        predictor.SetInt(COSName.Predictor, 2);
        predictor.SetInt(COSName.Columns, 3);
        var all = new COSArray();
        all.Add(COSNull.Null);
        all.Add(COSNull.Null);
        all.Add(predictor);
        parameters.SetItem(COSName.Dp, all);

        var image = new PDInlineImage(parameters, Zlib([1, 1, 1]), null);

        Assert.Equal([1, 2, 3], image.Data);
        using var decoded = new MemoryStream();
        image.CreateInputStream(Array.Empty<string>()).CopyTo(decoded);
        Assert.Equal([1, 2, 3], decoded.ToArray());
    }

    // PDF allows these filters only in image XObjects.
    [Theory]
    [InlineData("JBIG2Decode")]
    [InlineData("JPXDecode")]
    public void OnlyAnInlineImageWithAFilterForOtherImagesIsLeftOut(string filter) {
        // Images of one pixel that are not damaged.
        var data = filter == "JBIG2Decode"
            ? Convert.FromHexString("0000000030000100000013" + "00000001000000010000000000000000000000")
            : CoreJ2K.J2kImage.ToBytes(
                new CoreJ2K.Util.InterleavedImageSource(1, 1, 1, 8, new bool[1], [new int[1]])
            );

        var error = Assert.Throws<LimitExceededException>(() =>
            new PDInlineImage(InlineImage($"/{filter}"), data, null)
        );
        Assert.Contains(filter, error.Message);
        using var page = RenderPage(InlineImagePage($"/{filter}", data));
        Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
        // What comes after the image is drawn.
        Assert.Equal(SKColors.Blue, page.GetPixel(5, 95));
    }

    [Fact]
    public void DecodingAnInlineImageEndsWhenTheTimeOfThePageIsUp() {
        var image = new PDInlineImage(InlineImage("/Crypt"), [1], null);
        var large = Zlib(new byte[90_000_000]);
        // One filter alone takes longer than this.
        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(20);
        using var budget = PageBudget.Begin();
        Assert.Throws<PageLimitException>(() => new PDInlineImage(InlineImage("/Fl"), large, null));

        Assert.Throws<PageLimitException>(() =>
            new PDInlineImage(InlineImage("/Crypt"), [1], null)
        );
        Assert.Throws<PageLimitException>(() => image.CreateInputStream(Array.Empty<string>()));
    }

    static COSDictionary InlineImage(params string[] filters) {
        var names = new COSArray();
        foreach (var filter in filters) {
            names.Add(COSName.GetPDFName(filter[1..]));
        }
        var parameters = new COSDictionary();
        parameters.SetItem(COSName.F, names);
        return parameters;
    }

    /// <summary>A red page with a gray image on it, and then a blue corner.</summary>
    static byte[] InlineImagePage(string filters, byte[] data) => Contents(
        "1 0 0 rg 0 0 100 100 re f q 100 0 0 100 0 0 cm BI /W 1 /H 1 /CS /G /BPC 8 /F ["
            + $"{filters}] ID {Encoding.Latin1.GetString(data)}\nEI Q 0 0 1 rg 0 0 10 10 re f"
    );

    static byte[] Zlib(byte[] data) {
        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.Optimal, leaveOpen: true))
            zlib.Write(data);
        return compressed.ToArray();
    }

    static byte[] Build(string attack) {
        switch (attack) {
            case "mesh of type 6 with no bits" or "mesh of type 7 with no bits":
                return Mesh(attack[13] - '0', 0, "0 100 0 100", new byte[300]);
            case "mesh with corners a billion points away":
                return Mesh(
                    4,
                    8,
                    "-1000000000 1000000000 -1000000000 1000000000",
                    [
                        .. Enumerable
                            .Range(0, 3000)
                            .Select(i => i % 4 == 0 ? (byte)0 : (byte)(i * 7919 >> 3)),
                    ]
                );
            case "optional content that contains itself":
                return Marked("<</Type/OCMD/OCGs[4 0 R]>>");
            case "optional content used twice":
                return Marked(
                    "<</Type/OCMD/OCGs[5 0 R]>>",
                    Doubled(
                        60,
                        5,
                        next => Bytes(
                            next == 0
                                ? "<</Type/OCG/Name(x)>>"
                                : $"<</Type/OCMD/OCGs[{next} 0 R {next} 0 R]>>"
                        )
                    )
                );
            case "optional content expressions used twice":
                return Marked(
                    "<</Type/OCMD/VE 5 0 R>>",
                    Doubled(
                        60,
                        5,
                        next => Bytes(next == 0 ? "[/And]" : $"[/And {next} 0 R {next} 0 R]")
                    )
                );
            case "sampled function of 1000x1000x1000":
                return Page(
                    "/C cs .5 .5 .5 scn 0 0 100 100 re f",
                    "/ColorSpace<</C[/DeviceN[/a/b/c]/DeviceGray 4 0 R]>>",
                    Stream(
                        "/FunctionType 0/Domain[0 1 0 1 0 1]/Range[0 1]/Size[1000 1000 1000]/BitsPerSample 8",
                        new byte[100]
                    )
                );
            case "function of 26 values":
                return Page(
                    $"/C cs {Repeat(".5 ", 26)}scn 0 0 100 100 re f",
                    $"/ColorSpace<</C[/DeviceN[{string.Concat(Enumerable.Range(0, 26).Select(i => $"/c{i}"))}]/DeviceGray 4 0 R]>>",
                    Stream(
                        $"/FunctionType 0/Domain[{Repeat("0 1 ", 26)}]/Range[0 1]/Size[{Repeat("2 ", 26)}]/BitsPerSample 1",
                        new byte[100]
                    )
                );
            case "widths for two billion characters":
                return Composite("/W[0 2000000000 500]", "/Identity-H");
            case "character map with 1.3 billion entries":
                return Composite(
                    "",
                    "/Identity-H/ToUnicode 5 0 R",
                    Deflated(
                        "/CIDInit /ProcSet findresource begin begincmap "
                            + "1 begincodespacerange <0000> <FFFF> endcodespacerange "
                            + Repeat("1 beginbfrange <0000> <FFFF> <0041> endbfrange ", 20_000)
                            + "endcmap end"
                    )
                );
            case "forms used twice":
                return Page(
                    "/X Do",
                    "/XObject<</X 4 0 R>>",
                    Doubled(
                        40,
                        4,
                        next => next == 0
                            ? Stream(Form, Bytes("0 0 9 9 re f"))
                            : Stream(
                                $"{Form}/Resources<</XObject<</X {next} 0 R>>>>",
                                Bytes("/X Do /X Do")
                            )
                    )
                );
            case "transparency groups used twice":
                return Page(
                    "/X Do",
                    "/XObject<</X 4 0 R>>",
                    Doubled(
                        40,
                        4,
                        next => next == 0
                            ? Stream(Form + "/Group<</S/Transparency>>", Bytes("0 0 9 9 re f"))
                            : Stream(
                                $"{Form}/Group<</S/Transparency>>/Resources<</XObject<</X {next} 0 R>>>>",
                                Bytes("/X Do /X Do")
                            )
                    )
                );
            case "annotation with forms used twice":
                // An annotation that stays upright on a turned page is searched for transparency first.
                return Pdf(
                    "/MediaBox[0 0 100 100]/Rotate 90/Annots[<</Subtype/Square/F 16/Rect[0 0 100 100]/AP<</N 4 0 R>>>>]",
                    "null",
                    Doubled(
                        60,
                        4,
                        next => Stream(
                            next == 0
                                ? Form
                                : $"{Form}/Resources<</XObject<</X {next} 0 R/Y {next} 0 R>>>>",
                            Bytes("0 0 9 9 re f")
                        )
                    )
                );
            case "glyphs that draw the next font twice":
                return Page(
                    "BT /F 9 Tf (aa) Tj ET",
                    "/Font<</F 4 0 R>>",
                    [
                        .. Enumerable
                            .Range(0, 30)
                            .SelectMany(i => (byte[][])
                                    [
                                        Bytes(
                                            "<</Type/Font/Subtype/Type3/FontBBox[0 0 1000 1000]/FontMatrix[.001 0 0 .001 0 0]/FirstChar 97/LastChar 97"
                                                + $"/Widths[1000]/Encoding<</Differences[97/a]>>/CharProcs<</a {5 + 2 * i} 0 R>>/Resources<<"
                                                + (i == 29 ? "" : $"/Font<</F {6 + 2 * i} 0 R>>")
                                                + ">>>>"
                                        ),
                                        Stream(
                                            "",
                                            Bytes(
                                                "1000 0 d0 "
                                                    + (i == 29
                                                            ? "0 0 9 9 re f"
                                                            : "BT /F 9 Tf (aa) Tj ET"
                                                    )
                                            )
                                        ),
                                    ]
                            ),
                    ]
                );
            case "clips with thousands of crossings":
                return Contents(
                    Repeat(
                            "0 0 m "
                                + string.Concat(
                                    Enumerable
                                        .Range(0, 2000)
                                        .Select(i => $"{i * 7919 % 100} {i * 104729 % 100} l ")
                                )
                                + "h W n ",
                            10
                        ) + "0 0 100 100 re f"
                );
            case "a million fills of the page":
                return Contents(Repeat("0 0 100 100 re f ", 1_000_000));
            case "objects used twice":
                return Pdf(
                    "/MediaBox[0 0 100 100]/PieceInfo 4 0 R",
                    "null",
                    Doubled(
                        60,
                        4,
                        next => Bytes(
                            next == 0
                                ? "<<>>"
                                : $"<</Kids[{next} 0 R {next} 0 R]/A {next} 0 R/B {next} 0 R>>"
                        )
                    )
                );
            case "arrays used twice":
                return Pdf(
                    "/MediaBox[0 0 100 100]/PieceInfo<</A 4 0 R>>",
                    "null",
                    Doubled(60, 4, next => Bytes(next == 0 ? "[]" : $"[{next} 0 R {next} 0 R]"))
                );
            case "streams inside each other":
                return StreamsInsideEachOther(100);
            case "array that contains itself":
                return Pdf(
                    "/MediaBox[0 0 100 100]/PieceInfo<</A 4 0 R>>",
                    "null",
                    Bytes("[4 0 R[4 0 R]]")
                );
            case "structure tree with arrays used twice":
                return Structured(
                    1,
                    Doubled(
                        60,
                        5,
                        next => Bytes(next == 0 ? "[<</S/P/Pg 4 0 R/K 0>>]" : $"[{next} 0 R {next} 0 R]")
                    )
                );
            case "structure tree with an array that contains itself":
                return Structured(1, Bytes("[<</S/P/Pg 4 0 R/K 0>>5 0 R[5 0 R]]"));
            case "structure tree of a file with many pages":
                return Structured(2_000, Bytes($"[{Repeat("<</S/P/Pg 4 0 R>>", 30_000)}]"));
            default:
                throw new ArgumentOutOfRangeException(nameof(attack));
        }
    }

    /// <summary>
    /// A PDF with a structure tree. Its pages are numbered from 4, and the objects from there on.
    /// The first one is the /K entry of the root.
    /// </summary>
    static byte[] Structured(int pages, params byte[][] objects) => Numbered([
        Bytes("<</Type/Catalog/Pages 2 0 R/StructTreeRoot 3 0 R>>"),
        Bytes(
            $"<</Type/Pages/Count {pages}/Kids["
                + string.Concat(Enumerable.Range(4, pages).Select(number => $"{number} 0 R "))
                + "]>>"
        ),
        Bytes($"<</Type/StructTreeRoot/K {4 + pages} 0 R>>"),
        .. Enumerable.Repeat(Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>"), pages),
        .. objects,
    ]);

    /// <summary>So many objects from the given number on, each made with the number of the next, or 0 for the last.</summary>
    static byte[][] Doubled(int count, int first, Func<int, byte[]> make) => [
        .. Enumerable.Range(1, count).Select(i => make(i == count ? 0 : first + i)),
    ];

    static byte[] Page(string contents, string resources, params byte[][] objects) => Pdf(
        $"/MediaBox[0 0 100 100]/Resources<<{resources}>>",
        $"{4 + objects.Length} 0 R",
        [.. objects, Deflated(contents)]
    );

    static byte[] Contents(string contents) => Page(contents, "");

    static byte[] Mesh(int type, int bits, string decode, byte[] data) => Page(
        "/S sh",
        "/Shading<</S 4 0 R>>",
        Stream(
            $"/ShadingType {type}/VerticesPerRow 2/ColorSpace/DeviceGray/BitsPerCoordinate {bits}/BitsPerComponent {bits}"
                + $"/BitsPerFlag {bits}/Decode[{decode} 0 1]",
            data
        )
    );

    static byte[] Marked(string properties, params byte[][] objects) => Page(
        "/OC /P BDC 0 0 99 99 re f EMC",
        "/Properties<</P 4 0 R>>",
        [Bytes(properties), .. objects]
    );

    static byte[] Composite(string widths, string encoding, params byte[][] objects) => Page(
        "BT /F 9 Tf <0041> Tj ET",
        "/Font<</F 4 0 R>>",
        [
            Bytes(
                $"<</Type/Font/Subtype/Type0/BaseFont/X/Encoding{encoding}/DescendantFonts[<</Type/Font/Subtype/CIDFontType2"
                    + "/BaseFont/X/CIDSystemInfo<</Registry(Adobe)/Ordering(Identity)/Supplement 0>>"
                    + $"/FontDescriptor<</Type/FontDescriptor/FontName/X/Flags 4>>{widths}>>]>>"
            ),
            .. objects,
        ]
    );

    static byte[] Deflated(string text, string entries = "") =>
        Stream($"{entries}/Filter/FlateDecode", Zlib(Bytes(text)));

    static string Repeat(string text, int count) => string.Concat(Enumerable.Repeat(text, count));

    const int JbigSide = 5_600;

    // Each image is limited to 32 million pixels, and 134 million may be decoded for it.
    [Theory]
    [InlineData(
        "a halftone with a grid of 2^31-1 by 2^31-1",
        "JBIG2 image has an unsupported size"
    )]
    [InlineData("a grid without columns", "JBIG2 image needs more work")]
    [InlineData("halftones with a large grid", "JBIG2 image needs more work")]
    [InlineData("regions without data", "JBIG2 image needs more work")]
    [InlineData("refinements without data", "JBIG2 image needs more work")]
    [InlineData("regions without columns", "JBIG2 image needs more work")]
    [InlineData("a long symbol drawn many times", "JBIG2 image needs more work")]
    public void Jbig2WorkIsLimitedOutsideAPage(string attack, string message) {
        PdfCartonSettings.MaxImagePixels = 32_000_000;
        PdfCartonSettings.MaxPageTime = null;
        var data = Jbig2Work(attack);
        Assert.InRange(data.Length, 1, 10_000);

        Within(
            Seconds,
            () => {
                var error = Assert.ThrowsAny<IOException>(() => DecodeJbig2(data));
                Assert.StartsWith(message, error.InnerException!.Message);

                using var document = Load(Jbig2Page(data));
                var image = Jbig2Image(document);
                Assert.ThrowsAny<IOException>(() => image.Image);
                // The page leaves the image out and keeps what was drawn before it.
                using var page = new PDFRenderer(document).RenderImage(0).ToSKBitmap();
                Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
            }
        );
    }

    static byte[] Jbig2Work(string attack) {
        byte[] Halftone(int columns, int rows) => [
            .. Jbig2Region(1, 1),
            1,
            .. BigEndian32(columns, rows, 0, 0),
            .. new byte[4],
        ];
        // Template 3 with the usual pixel, and nothing after it.
        byte[] Generic(int width, int height) => [.. Jbig2Region(width, height), 6, 2, 0xff];
        const int symbolHeight = 13_000;
        // Fax codes for white rows, one bit each.
        var white = Bits(new string('1', symbolHeight));
        IEnumerable<byte> Repeat(int count, int type, int[] referred, byte[] segment) =>
            Enumerable.Range(2, count).SelectMany(i => Jbig2Segment(i, type, referred, segment));
        return [
            .. Jbig2Start(),
            .. attack switch {
                "a halftone with a grid of 2^31-1 by 2^31-1" => Repeat(
                    1,
                    22,
                    [1],
                    Halftone(int.MaxValue, int.MaxValue)
                ),
                "a grid without columns" => Repeat(1, 22, [1], Halftone(0, int.MaxValue)),
                "halftones with a large grid" => Repeat(10, 22, [1], Halftone(JbigSide, JbigSide)),
                "regions without data" => Repeat(10, 38, [], Generic(JbigSide, JbigSide)),
                "refinements without data" => Repeat(
                    10,
                    42,
                    [],
                    [.. Jbig2Region(JbigSide, JbigSide), 1]
                ),
                "regions without columns" => Repeat(1, 38, [], Generic(0, int.MaxValue)),
                "a long symbol drawn many times" => [
                    .. Jbig2Segment(
                        2,
                        0,
                        [],
                        [
                            .. (byte[])[0, 1],
                            .. BigEndian32(1, 1),
                            .. Bits($"11111{Binary(symbolHeight - 76, 32)} 10 111111 110{Binary(white.Length - 272, 16)}"),
                            .. white,
                            .. Bits("00000 00001"),
                        ]
                    ),
                    // Huffman-coded. After the length of the only code, all numbers are zeros.
                    .. Jbig2Segment(
                        3,
                        6,
                        [2],
                        [
                            .. Jbig2Region(1, symbolHeight),
                            .. (byte[])[0, 0x11, 0, 0],
                            .. BigEndian32(12_000),
                            1,
                            .. new byte[17 + 6_100],
                        ]
                    ),
                ],
                _ => throw new ArgumentOutOfRangeException(nameof(attack)),
            },
        ];
    }

    static PDImageXObject Jbig2Image(PDDocument document) =>
        (PDImageXObject)document.GetPage(0).Resources.GetXObject(COSName.GetPDFName("I"));

    // The grid in an inline image of a Type 3 glyph, which preflight reads without a page.
    [Fact]
    public void PreflightEndsForAnEndlessJbig2Grid() {
        var pdf = Pdf(
            "/MediaBox[0 0 100 100]/Resources<</Font<</F 5 0 R>>>>",
            "4 0 R",
            Stream("", Bytes("BT /F 12 Tf 10 10 Td (a) Tj ET")),
            Bytes(
                "<</Type/Font/Subtype/Type3/FontBBox[0 0 1000 1000]/FontMatrix[.001 0 0 .001 0 0]/FirstChar 97/LastChar 97"
                    + "/Widths[1000]/Encoding<</Type/Encoding/Differences[97/a]>>/CharProcs<</a 6 0 R>>/Resources<<>>>>"
            ),
            Stream(
                "",
                [
                    .. Bytes("1000 0 d0\nBI /W 1 /H 1 /BPC 1 /IM true /F /JBIG2Decode ID "),
                    .. Jbig2Work("a halftone with a grid of 2^31-1 by 2^31-1"),
                    .. Bytes("\nEI\n"),
                ]
            )
        );

        Within(
            Seconds,
            () => {
                using var input = new RandomAccessReadBuffer(pdf);
                using var document = (PreflightDocument)new PreflightParser(input).Parse();
                Assert.Contains(
                    document.Validate().ErrorsList,
                    error => error.Details.Contains("CharProcs references an element which can't be read")
                );
            }
        );
    }

    // Looking for the type of the field of an annotation followed its parents for ever.
    [Theory]
    [InlineData("/Subtype/Text/Parent 4 0 R", "null", true)]
    [InlineData("/Subtype/Widget/Parent 4 0 R", "null", true)]
    [InlineData("/Subtype/Widget/Parent 5 0 R", "<</Parent 4 0 R>>", true)]
    [InlineData("/Subtype/Widget/Parent 5 0 R", "<</Parent 5 0 R>>", true)]
    [InlineData("/Subtype/Widget/Parent 5 0 R", "<<>>", false)]
    [InlineData("/Subtype/Widget/Parent 5 0 R", "<</FT/Tx/Parent 4 0 R>>", false)]
    public void PreflightReportsAnAnnotationWhoseParentsAreACycle(
        string annotation,
        string parent,
        bool cycle
    ) {
        // The appearance has an operator that does not exist, to show that it is still checked.
        var pdf = Pdf(
            "/MediaBox[0 0 100 100]/Resources<<>>/Annots[4 0 R]",
            "7 0 R",
            Bytes($"<</Type/Annot{annotation}/Rect[0 0 9 9]/F 4/Contents(x)/AP<</N 6 0 R>>>>"),
            Bytes(parent),
            Stream("/Type/XObject/Subtype/Form/BBox[0 0 9 9]/Resources<<>>", Bytes("wrong")),
            Stream("", [])
        );

        Within(
            Seconds,
            () => {
                using var input = new RandomAccessReadBuffer(pdf);
                using var document = (PreflightDocument)new PreflightParser(input).Parse();
                var result = document.Validate();
                Assert.False(result.IsValid);
                Assert.Equal(
                    cycle ? 1 : 0,
                    result.ErrorsList.Count(error => error.ErrorCode
                            == PreflightConstants.ErrorSyntaxDictInvalid
                        && error.Details.Contains("The Parent entries of an Annotation are a cycle")
                    )
                );
                Assert.Contains(result.ErrorsList, error => error.Details.Contains("wrong"));
            }
        );
    }

    // The parents were followed again for each annotation, here 1.2 billion steps.
    [Fact]
    public void PreflightFollowsALongChainOfParentsOnce() {
        const int annotations = 20_000;
        const int parents = 60_000;
        var pdf = Pdf(
            $"/MediaBox[0 0 100 100]/Resources<<>>/Annots[{string.Concat(Enumerable.Repeat("6 0 R ", annotations))}]",
            "4 0 R",
            [
                Stream("", []),
                Stream("/Type/XObject/Subtype/Form/BBox[0 0 9 9]/Resources<<>>", []),
                Bytes("<</Type/Annot/Subtype/Widget/Rect[0 0 9 9]/F 4/AP<</N 5 0 R>>/Parent 7 0 R>>"),
                .. Enumerable
                    .Range(8, parents - 1)
                    .Select(next => Bytes($"<</Parent {next} 0 R>>")),
                // A button, whose appearance must not be a stream.
                Bytes("<</FT/Btn>>"),
            ]
        );

        Within(
            20,
            () => {
                // Each annotation is an error, and all of them are counted here.
                var configuration = PreflightConfiguration.CreatePdfA1BConfiguration();
                configuration.MaxErrors = 10 * annotations;
                Assert.Equal(
                    annotations,
                    Preflight(pdf, configuration).ErrorsList.Count(error =>
                        error.Details.Contains("The N Appearance of a Btn widget")
                    )
                );
            }
        );
    }

    // Each level has two items with the same children, so there are 2^60 ways to the last one.
    [Theory]
    [InlineData("")]
    [InlineData("/A<</S/URI/URI(a)>>/Dest[3 0 R/Fit]")]
    public void PreflightValidatesSharedOutlineItemsOnce(string lastItem) {
        const int levels = 60;
        var items = Enumerable
            .Range(0, levels)
            .SelectMany(level => {
                var first = 5 + 2 * level;
                var more = level + 1 < levels
                    ? $"/First {first + 2} 0 R/Last {first + 3} 0 R/Count 2"
                    : "";
                return (string[])
                    [
                        $"<</Title(a)/Next {first + 1} 0 R{more}>>",
                        $"<</Title(b)/Prev {first} 0 R{more}{(more == "" ? lastItem : "")}>>",
                    ];
            });

        var errors = OutlineErrors(["<</Type/Outlines/First 5 0 R/Last 6 0 R/Count 2>>", .. items]);

        if (lastItem == "") {
            Assert.Empty(errors);
        } else {
            Assert.Contains("Dest entry isn't permitted", Assert.Single(errors));
        }
    }

    // The children of the three items are 8, 9 and 10, then 9 and 10, then only 10. The last item says
    // that its last child is 9. Where the levels start and end is checked for each of them.
    [Fact]
    public void PreflightChecksTheEndsOfOutlineLevelsThatShareItems() {
        var errors = OutlineErrors(
            "<</Type/Outlines/First 5 0 R/Last 7 0 R/Count 3>>",
            "<</Title(a)/Next 6 0 R/First 8 0 R/Last 10 0 R/Count 3>>",
            "<</Title(b)/Prev 5 0 R/Next 7 0 R/First 9 0 R/Last 10 0 R/Count 2>>",
            "<</Title(c)/Prev 6 0 R/First 10 0 R/Last 9 0 R/Count 1>>",
            "<</Title(d)/Next 9 0 R>>",
            "<</Title(e)/Prev 8 0 R/Next 10 0 R>>",
            "<</Title(f)/Prev 9 0 R/A<</S/URI/URI(a)>>/Dest[3 0 R/Fit]>>"
        );

        Assert.Collection(
            errors,
            error => Assert.Contains("Dest entry isn't permitted", error),
            error => Assert.Contains("/Prev of first object COSObject{9 0 R}", error),
            error => Assert.Contains("/Prev of first object COSObject{10 0 R}", error),
            error => Assert.Contains("isn't the expected /Last: COSObject{9 0 R}", error)
        );
    }

    [Theory]
    [InlineData(5, "")]
    [InlineData(6, "")]
    [InlineData(5, "/Next 7 0 R")]
    public void PreflightReportsAnOutlineItemInsideItself(int child, string next) {
        var errors = OutlineErrors(
            "<</Type/Outlines/First 5 0 R/Last 5 0 R/Count 1>>",
            $"<</Title(a)/First {child} 0 R/Last {child} 0 R/Count 1{next}>>",
            "<</Title(b)/First 5 0 R/Last 5 0 R/Count 1>>",
            "<</Title(c)/Prev 5 0 R>>"
        );

        Assert.Contains("COSObject{5 0 R} is among its own descendants", errors[0]);
        // The rest is still validated: 7 is after what should be the last item.
        Assert.Equal(next == "" ? 1 : 2, errors.Count);
    }

    /// <summary>What preflight says of an outline. The objects are numbered from 4, which is the outline.</summary>
    static List<string> OutlineErrors(params string[] objects) {
        var pdf = Pdf("/MediaBox[0 0 9 9]", "null", [.. objects.Select(Bytes)]);
        var errors = new List<string>();
        Within(
            Seconds,
            () => {
                using var input = new RandomAccessReadBuffer(pdf);
                using var document = (PreflightDocument)new PreflightParser(input).Parse();
                document.DocumentCatalog.COSObject.SetItem(
                    COSName.Outlines,
                    document.Document.GetObjectFromPool(new COSObjectKey(4, 0))
                );
                errors.AddRange(
                    document
                        .Validate()
                        .ErrorsList.Where(error =>
                            error.ErrorCode == PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid
                        )
                        .Select(error => error.Details)
                );
            }
        );
        return errors;
    }

    // Copying the page for each of these took 11 GB in all.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AJbig2PageOfUnknownHeightGrowsInFewSteps(bool black) {
        const int stripes = 1_000;
        const int rows = 22_000;
        byte[] data = [
            .. Jbig2Segment(
                0,
                48,
                [],
                [.. BigEndian32(8, -1, 0, 0), (byte)(black ? 4 : 0), 0x80, 0]
            ),
            .. Enumerable
                .Range(1, stripes)
                .SelectMany(i => Jbig2Segment(i, 50, [], BigEndian32(i * rows - 1))),
        ];

        byte[] decoded = [];
        var allocated = Allocated(() => decoded = DecodeJbig2(data));

        // No rows are left over, and all have the colour of the page. In a PDF, 1 is white.
        Assert.Equal(stripes * rows, decoded.Length);
        Assert.Equal(-1, decoded.AsSpan().IndexOfAnyExcept((byte)(black ? 0 : 0xff)));
        Assert.InRange(allocated, 0, 500_000_000);
    }

    [Fact]
    public void Jbig2SegmentsEndWhenTheTimeOfThePageIsUp() {
        // An empty page and a comment, which take no work.
        byte[] data = [
            .. Jbig2Segment(0, 48, [], [.. BigEndian32(1, 1, 0, 0), 0, 0, 0]),
            .. Jbig2Segment(1, 62, [], []),
        ];
        Assert.Single(DecodeJbig2(data));
        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        using var budget = PageBudget.Begin();
        Thread.Sleep(100);

        Assert.Throws<PageLimitException>(() => DecodeJbig2(data));
    }

    [Fact]
    public void AnImageThatIsReadDirectlyHasTheTimeOfAPage() {
        byte[] data = [
            .. Jbig2Start(),
            .. Jbig2Segment(2, 38, [], [.. Jbig2Region(JbigSide, JbigSide), 6, 2, 0xff]),
        ];
        using var document = Load(Jbig2Page(data));
        var image = Jbig2Image(document);
        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        Assert.Throws<PageLimitException>(() => image.Image);

        // The time is not that of a page any more, and nothing was kept of the first try.
        PageBudget.Check();
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;
        Assert.NotNull(image.Image);
    }

    // Each of these is SlowForm or draws it. None of them is the content of a page.
    [Theory]
    [InlineData("form", "Unable to check the XObject ContentStream : ")]
    [InlineData("tiling pattern", "Unable to check the Pattern ContentStream : ")]
    [InlineData("glyph", "")]
    [InlineData("appearance of an annotation", "")]
    [InlineData("appearance of a field", "")]
    public void PreflightEndsWhenTheTimeOfThePageIsUp(string slow, string where) {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(0.2);
        const string forms = "/XObject<</F 5 0 R>>";
        // Without resources of its own, the pattern uses those of the page, whose forms come later.
        var page = slow switch {
            "form" => $"/Resources<<{forms}>>",
            "tiling pattern" => $"/Resources<</Pattern<</P 4 0 R>>{forms}>>",
            "glyph" => "/Resources<</Font<</T 4 0 R>>>>",
            "appearance of an annotation" => "/Annots[4 0 R]",
            _ => "",
        };
        var catalog = slow == "appearance of a field" ? "/AcroForm<</Fields[4 0 R]>>" : "";
        var fourth = slow switch {
            "tiling pattern" => SlowPattern,
            "glyph" => Bytes(
                "<</Type/Font/Subtype/Type3/FontBBox[0 0 1 1]/FontMatrix[1 0 0 1 0 0]/FirstChar 65"
                    + "/LastChar 65/Widths[1]/CharProcs<</A 6 0 R>>/Encoding<</Differences[65/A]>>>>"
            ),
            _ => Bytes("<</Type/Annot/Subtype/Widget/FT/Tx/T(a)/F 4/Rect[0 0 9 9]/AP<</N 5 0 R>>>>"),
        };
        var pdf = Numbered([
            Bytes($"<</Type/Catalog/Pages 2 0 R{catalog}>>"),
            Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"),
            Bytes($"<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]{page}>>"),
            fourth,
            SlowForm(5),
            Stream("/Resources<</XObject<</F 5 0 R>>>>", Bytes("1 0 d0 /F Do")),
        ]);

        Within(
            Seconds,
            () => {
                var errors = PreflightErrors(pdf);
                Assert.Contains(errors, error => error.Details.Contains(where + TimeIsUp));
                // This one is there even if what caught the exception did not report it.
                Assert.Single(
                    errors,
                    error => error.ErrorCode == PreflightConstants.ErrorUnknownError
                        && error.Cause is PageLimitException
                );
            }
        );
    }

    [Theory]
    [InlineData("form")]
    [InlineData("tiling pattern")]
    [InlineData("glyph")]
    public void ContentValidatedOnItsOwnHasTheTimeOfAPage(string slow) {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(0.2);
        var pdf = Pdf(
            "/MediaBox[0 0 9 9]/Resources<</XObject<</F 5 0 R>>>>",
            "6 0 R",
            SlowPattern,
            SlowForm(5),
            Stream("/Resources<</XObject<</F 5 0 R>>>>", Bytes("1 0 d0 /F Do"))
        );

        Within(
            Seconds,
            () => {
                using var document =
                    (PreflightDocument)new PreflightParser(new RandomAccessReadBuffer(pdf)).Parse();
                var page = document.GetPage(0);
                COSStream Object(int number) =>
                    (COSStream)
                        document.Document
                            .GetObjectFromPool(new COSObjectKey(number, 0))
                            .GetObject();
                var content = new PreflightContentStream(document.Context, page);
                var error = Assert.ThrowsAny<IOException>(() => {
                    switch (slow) {
                        case "form":
                            content.ValidateXObjContentStream(new PDFormXObject(Object(5)));
                            break;
                        case "tiling pattern":
                            content.ValidatePatternContentStream(new PDTilingPattern(Object(4)));
                            break;
                        default:
                            var glyph = new PDType3CharProc(
                                new PDType3Font(new COSDictionary()),
                                Object(6)
                            );
                            new PreflightType3Stream(
                                document.Context,
                                page,
                                glyph
                            ).ShowType3Character(glyph);
                            break;
                    }
                });
                Assert.Contains(TimeIsUp, error.Message);
                // The time is not that of a page any more.
                PageBudget.Check();
            }
        );
    }

    /// <summary>Each form is validated on its own too. If each had the whole time, this would take 20 seconds.</summary>
    [Fact]
    public void TheFormsOfAPageShareItsTimeInPreflight() {
        const int count = 40;
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(1);
        var pdf = Pdf(
            "/MediaBox[0 0 9 9]/Resources<</XObject<</F 4 0 R>>>>",
            "null",
            Doubled(
                count,
                4,
                next =>
                    Stream($"{Form}/Resources<</XObject<</F {next} 0 R>>>>", Bytes("/F Do /F Do"))
            )
        );

        Within(
            10,
            () => Assert.Contains(PreflightErrors(pdf), error => error.Details.Contains(TimeIsUp))
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PreflightGoesOnWithTheNextPageAfterAFormThatFails(bool slow) {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(0.2);
        var damaged = Stream(Form + "/Filter/None", []);
        const string page = "<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]/Resources 5 0 R";
        var pdf = Numbered([
            Bytes("<</Type/Catalog/Pages 2 0 R>>"),
            Bytes("<</Type/Pages/Kids[3 0 R 4 0 R]/Count 2>>"),
            Bytes($"{page}>>"),
            Bytes($"{page}/Contents 9 0 R>>"),
            Bytes("<</XObject<</F 6 0 R/G 7 0 R/H 8 0 R>>>>"),
            slow ? SlowForm(6) : damaged,
            damaged,
            Stream(Form, Bytes("unknown")),
            Stream("", Bytes("different")),
        ]);

        Within(
            Seconds,
            () => {
                var errors = PreflightErrors(pdf);
                Assert.Contains(
                    errors,
                    error => error.PageNumber == 0
                        && error.Details.Contains("Unable to check the XObject ContentStream")
                );
                // The last form is validated, on the second page if the first one had no time for it.
                Assert.Single(
                    errors,
                    error => error.PageNumber == (slow ? 1 : 0)
                        && error.Details.Contains("\"unknown\" isn't supported")
                );
                Assert.Single(
                    errors,
                    error => error.PageNumber == 1
                        && error.Details.Contains("\"different\" isn't supported")
                );
                Assert.DoesNotContain(
                    errors,
                    error => error.Details.Contains("PDResources recursion")
                );
            }
        );
    }

    // Without the fix, this takes the time of the page.
    [Fact]
    public void SharedTilingPatternsAreValidatedOnceForAPage() {
        const int count = 40;
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(5);
        var pdf = PagesWith(
            ["/Pattern<</A 5 0 R>>", "/Pattern<</A 5 0 R/B 5 0 R>>"],
            Doubled(
                count,
                5,
                next => next == 0
                    ? Tiling("", "unknown")
                    : Tiling($"/Pattern<</A {next} 0 R/B {next} 0 R>>", "0 0 m")
            )
        );

        Within(
            Seconds,
            () => {
                var errors = PreflightErrors(pdf);
                Assert.DoesNotContain(errors, error => error.Details.Contains(TimeIsUp));
                Assert.Equal([0, 1], PagesOf(errors, "\"unknown\" isn't supported"));
            }
        );
    }

    [Theory]
    [InlineData("/ExtGState 5 0 R", "SoftMask must be null or None")]
    [InlineData("/ExtGState<</G 6 0 R>>", "SoftMask must be null or None", 3)]
    [InlineData("/Shading<</S 7 0 R>>", "DestOutputProfile is missing")]
    public void SharedGraphicsStatesAndShadingsAreValidatedOnceForAPage(
        string shared,
        string message,
        int times = 1
    ) {
        // The second has a dictionary of graphics states for each pattern. Only the state is shared.
        var pdf = PagesWith(
            ["/Pattern<</A 8 0 R/B 9 0 R/C 10 0 R>>", "/Pattern<</C 10 0 R/B 9 0 R/A 8 0 R>>"],
            Bytes("<</G 6 0 R>>"),
            Bytes("<</Type/ExtGState/SMask/Bad>>"),
            Bytes("<</ShadingType 2/ColorSpace/DeviceRGB/Coords[0 0 1 1]>>"),
            Tiling(shared, "0 0 m"),
            Tiling(shared, "0 0 m"),
            Tiling(shared, "0 0 m")
        );

        Assert.Equal(
            [.. Enumerable.Repeat<int?>(0, times), .. Enumerable.Repeat<int?>(1, times)],
            PagesOf(PreflightErrors(pdf), message)
        );
    }

    /// <summary>The same pattern or shading is valid where DeviceRGB has a default color space, and only there.</summary>
    [Theory]
    [InlineData("/Pattern<</S 7 0 R>>", true)]
    [InlineData("/Pattern<</S 7 0 R>>", false)]
    [InlineData("/Shading<</S 8 0 R>>", true)]
    [InlineData("/Shading<</S 8 0 R>>", false)]
    public void ASharedPatternIsValidatedForTheDefaultColorSpacesOfEachUse(
        string shared,
        bool validFirst
    ) {
        const string defaults = "/ColorSpace<</DefaultRGB[/CalRGB<</WhitePoint[1 1 1]>>]>>";
        var pdf = PagesWith(
            ["/Pattern<</A 5 0 R/B 6 0 R>>"],
            Tiling(shared + (validFirst ? defaults : ""), "0 0 m"),
            Tiling(shared + (validFirst ? "" : defaults), "0 0 m"),
            Tiling("", "/DeviceRGB cs"),
            Bytes("<</ShadingType 2/ColorSpace/DeviceRGB/Coords[0 0 1 1]>>")
        );

        Assert.Equal([0], PagesOf(PreflightErrors(pdf), "DestOutputProfile is missing"));
    }

    [Fact]
    public void TilingPatternsThatLeadToThemselvesAreStillReported() {
        var pdf = PagesWith(
            ["/Pattern<</A 5 0 R>>"],
            Tiling("/Pattern<</B 6 0 R>>", "0 0 m"),
            Tiling("/Pattern<</A 5 0 R>>", "0 0 m")
        );

        Assert.Equal([0], PagesOf(PreflightErrors(pdf), "PDResources recursion"));
    }

    /// <summary>A stack overflow would end the process, unlike this exception.</summary>
    [Fact]
    public void ALongChainOfTilingPatternsDoesNotOverflowTheStack() {
        var pdf = PagesWith(
            ["/Pattern<</A 5 0 R>>"],
            Doubled(3000, 5, next => Tiling(next == 0 ? "" : $"/Pattern<</A {next} 0 R>>", "0 0 m"))
        );

        Within(
            Seconds,
            () => {
                var error = Record.Exception(() => PreflightErrors(pdf));
                Assert.True(error is null or InsufficientExecutionStackException, $"{error}");
            }
        );
    }

    [Fact]
    public void ATilingPatternThatFailsIsNotTakenAsValidated() {
        const string where = "Unable to check the Pattern ContentStream";
        var damaged = Stream(TilingEntries("") + "/Filter/None", []);
        var pdf = PagesWith(
            ["/Pattern<</A 5 0 R/B 6 0 R>>", "/Pattern<</A 7 0 R>>"],
            Tiling("/Pattern<</P 7 0 R>>", "0 0 m"),
            Tiling("/Pattern<</P 7 0 R>>", "0 0 m"),
            damaged
        );

        Assert.Equal([0, 0, 1], PagesOf(PreflightErrors(pdf), where));
    }

    [Fact]
    public void ATilingPatternThatAPageHadNoTimeForIsValidatedOnTheNext() {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(0.2);
        var pdf = PagesWith(
            ["/Pattern<</A 5 0 R>>", "/Pattern<</B 6 0 R>>"],
            // Its resources, with the second pattern, come before its content.
            Tiling("/Pattern<</A 8 0 R/B 6 0 R>>/XObject<</F 7 0 R>>", "/F Do"),
            Tiling("", "unknown"),
            SlowForm(7),
            Tiling("/XObject<</F 7 0 R>>", "/F Do")
        );

        Within(
            Seconds,
            () => {
                var errors = PreflightErrors(pdf);
                Assert.Contains(0, PagesOf(errors, TimeIsUp));
                Assert.Equal([1], PagesOf(errors, "\"unknown\" isn't supported"));
            }
        );
    }

    static string TilingEntries(string resources) =>
        "/PatternType 1/PaintType 1/TilingType 1/BBox[0 0 9 9]/XStep 9/YStep 9"
            + $"/Resources<<{resources}>>";

    static byte[] Tiling(string resources, string content) =>
        Stream(TilingEntries(resources), Bytes(content));

    /// <summary>One or two pages with these resources. The other objects are numbered from 5.</summary>
    static byte[] PagesWith(string[] resources, params byte[][] objects) {
        byte[] Page(string entries) =>
            Bytes($"<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]/Resources<<{entries}>>>>");
        return Numbered([
            Bytes("<</Type/Catalog/Pages 2 0 R>>"),
            Bytes($"<</Type/Pages/Kids[3 0 R{(resources.Length > 1 ? " 4 0 R" : "")}]/Count {resources.Length}>>"),
            Page(resources[0]),
            resources.Length > 1 ? Page(resources[1]) : Bytes("null"),
            .. objects,
        ]);
    }

    static int?[] PagesOf(IEnumerable<ValidationResult.ValidationError> errors, string message) => [
        .. errors.Where(error => error.Details.Contains(message)).Select(error => error.PageNumber),
    ];

    const string TimeIsUp = "Page took longer than the limit of";

    /// <summary>Draws itself twice, up to 50 levels deep.</summary>
    static byte[] SlowForm(int number) =>
        Stream($"{Form}/Resources<</XObject<</F {number} 0 R>>>>", Bytes("/F Do /F Do"));

    static byte[] SlowPattern => Stream(
        "/PatternType 1/PaintType 1/TilingType 1/BBox[0 0 9 9]/XStep 9/YStep 9",
        Bytes("/F Do")
    );

    static IList<ValidationResult.ValidationError> PreflightErrors(byte[] pdf) {
        using var document =
            (PreflightDocument)new PreflightParser(new RandomAccessReadBuffer(pdf)).Parse();
        return document.Validate().ErrorsList;
    }

    static PDDocument Load(byte[] pdf) => Loader.LoadPDF(pdf);

    /// <summary>
    /// Refusing the file is fine: with an IOException, like for any other damage, or because it nests too deeply.
    /// </summary>
    static void TryRead(Action action) {
        try {
            action();
        } catch (Exception error)
            when (error is IOException or InsufficientExecutionStackException) { }
    }

    /// <summary>Fails if the action takes longer. It may never end, so its thread is left behind.</summary>
    static void Within(int seconds, Action action) {
        ExceptionDispatchInfo? error = null;
        var thread = new Thread(() => {
            try {
                action();
            } catch (Exception exception) {
                error = ExceptionDispatchInfo.Capture(exception);
            }
        }) {
            IsBackground = true,
        };
        thread.Start();
        Assert.True(
            thread.Join(TimeSpan.FromSeconds(seconds)),
            $"Still running after {seconds} seconds."
        );
        error?.Throw();
    }
}

[CollectionDefinition(nameof(NameLifetimeCollection), DisableParallelization = true)]
public sealed class NameLifetimeCollection { }

/// <summary>Not run beside other tests, as they use the same heap.</summary>
[Collection(nameof(NameLifetimeCollection))]
public sealed class NameLifetimeTests {
    // Each name takes more than 100 bytes. They were all kept until the process ended.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NamesGoWithTheirFile(bool inContent) {
        const int count = 1_000_000;
        Read(File(10, inContent), 10, inContent);
        var pdf = File(count, inContent);
        var start = Heap();

        var (open, openNames) = Read(pdf, count, inContent);

        // The heap at the start can hold buffers of the shared array pool, which go at any later
        // collection. They could hide names that are kept, so those are counted too.
        var end = Heap();
        var keptNames = LiveNames();
        Assert.True(keptNames <= 1024, $"{keptNames:N0} names were kept");
        Assert.True(end - start < 4 << 20, $"{end - start:N0} bytes were kept");
        // The names were there: those of a content stream only one at a time.
        if (!inContent) {
            Assert.Equal(count, openNames);
            Assert.True(open - end > 100 << 20, $"{open - end:N0} bytes were freed");
        }
        GC.KeepAlive(pdf);
    }

    // The names used lately are alive until then, so some tables are still large and watched.
    [Theory]
    [InlineData(20_000, 0)]
    [InlineData(20_000, 20_000)]
    public void NamesDoNotKeepACollectibleLoadContextAlive(int before, int after) {
        var context = UseInCollectibleContext(before, after);
        for (var i = 0; i < 20 && context.IsAlive; i++) {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        Assert.False(context.IsAlive);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static WeakReference UseInCollectibleContext(int before, int after) {
        var context = new ProductContext();
        var product = context.LoadFromAssemblyName(typeof(Loader).Assembly.GetName());
        Assert.NotSame(typeof(Loader).Assembly, product);
        var load = product
            .GetType(typeof(Loader).FullName!, true)!
            .GetMethod(nameof(Loader.LoadPDF), [typeof(byte[])])!;
        LoadAndDispose(load, before);
        context.Unload();
        if (after > 0) {
            // Code of the context may still run.
            LoadAndDispose(load, after);
        }
        return new WeakReference(context);
    }

    // Leaves nothing of the document on the stack of the caller.
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void LoadAndDispose(MethodInfo load, int count) =>
        ((IDisposable)load.Invoke(null, [File(count, false)])!).Dispose();

    // The handles are not memory of the heap, and stay until they are freed.
    [Theory]
    [InlineData(10)]
    [InlineData(1000)]
    public void ATableThatIsNotUsedFreesItsHandles(int count) {
        var slots = SlotsOfAnUnusedTable(count);
        Heap();
        foreach (var slot in slots) {
            var name = slot!.GetType().GetField("Name", Fields)!.GetValue(slot)!;
            Assert.False(((GCHandle)name).IsAllocated);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static Array SlotsOfAnUnusedTable(int count) {
        var table = new WeakNames();
        for (var i = 0; i < count; i++) {
            table.GetOrAdd(Bytes($"Unused{i}"), i);
        }
        return (Array)typeof(WeakNames).GetField("slots", Fields)!.GetValue(table)!;
    }

    const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;

    /// <summary>Has its own copy of all of the product.</summary>
    sealed class ProductContext() : AssemblyLoadContext("names", isCollectible: true) {
        protected override Assembly? Load(AssemblyName name) {
            var path = Path.Combine(AppContext.BaseDirectory, $"{name.Name}.dll");
            return name.Name!.StartsWith("DripSharp.", StringComparison.Ordinal)
                ? LoadFromAssemblyPath(path)
                : null;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static (long Heap, int Names) Read(byte[] pdf, int count, bool inContent) {
        using var document = Loader.LoadPDF(pdf);
        if (inContent) {
            Assert.Equal("", new PDFTextStripper().GetText(document).Trim());
            return default;
        }
        var names = document.DocumentCatalog.COSObject.GetCOSArray(COSName.GetPDFName("Names"));
        Assert.Equal(count, names.Count);
        var heap = Heap();
        var live = LiveNames();
        GC.KeepAlive(names);
        return (heap, live);
    }

    /// <summary>How many of the names that <see cref="File"/> writes are not collected.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int LiveNames() {
        var tables = (WeakNames[])
            typeof(COSName)
                .GetField("fileNames", BindingFlags.Static | BindingFlags.NonPublic)!
                .GetValue(null)!;
        var live = 0;
        foreach (var table in tables) {
            // A finalizer can free handles at any time, under this lock.
            lock (typeof(WeakNames).GetField("gate", Fields)!.GetValue(table)!) {
                var slots = (Array)typeof(WeakNames).GetField("slots", Fields)!.GetValue(table)!;
                var handle = slots.GetType().GetElementType()!.GetField("Name", Fields)!;
                foreach (var slot in slots) {
                    var name = (GCHandle)handle.GetValue(slot)!;
                    if (name.IsAllocated
                        && name.Target is COSName known
                        && known.Value.StartsWith("Kept", StringComparison.Ordinal)
                    ) {
                        live++;
                    }
                }
            }
        }
        return live;
    }

    // Long strings are not interpolated here, nor joined from a sequence: the buffers for that
    // would stay in the shared array pool.
    static byte[] File(int count, bool inContent) {
        var text = new StringBuilder();
        for (var number = 0; number < count; number++) {
            text.Append("/Kept")
                .Append(number.ToString("x", CultureInfo.InvariantCulture))
                .Append(' ');
        }
        var names = text.ToString();
        return inContent
            ? Pdf("/MediaBox[0 0 100 100]", "4 0 R", Stream("", Bytes(names + "n")))
            : HostileFileTests.Numbered([
                Bytes("<</Type/Catalog/Pages 2 0 R/Names[" + names + "]>>"),
                Bytes("<</Type/Pages/Kids[]/Count 0>>"),
            ]);
    }

    static long Heap() {
        for (var i = 0; i < 3; i++) {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        return GC.GetTotalMemory(forceFullCollection: true);
    }
}
