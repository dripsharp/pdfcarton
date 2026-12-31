// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Buffers.Binary;
using System.IO.Compression;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Files whose cross-reference streams lie inside each other, so that each section has a stream
/// of its own, but almost all of the data is the same. They count how often it is read.
/// </summary>
public sealed class XrefStreamOverlapTests {
    const int Sections = 100;

    // These entries compress to 8 KB.
    const int Free = 2_000_000;

    // "4 0 obj<< 4 0 obj<< /Type/XRef": what is before the name is skipped, from each of them.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void HeadersBeforeOneXRefStmReadItOnce(bool lenient) {
        const string header = "4 0 obj<< ";
        var file = new HostileFile();
        var streams = file.Position;
        for (var i = 0; i < Sections; i++) {
            file.Write(header);
        }
        file.WriteStream(
            $"/Type/XRef/Size {10 + Free}/Index[3 1 10 {Free}]/W[1 2 1]",
            Compressed(file.EntriesWithThePage())
        );
        file.WriteHybridSections(i => streams + i * header.Length, listThePage: false);

        file.AssertLoads(lenient, mostReads: 1);
    }

    // Each has a /Prev of its own, and a comment that hides the headers after it.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void HeadersBeforeOneStreamReadItOnceForAllSections(bool lenient) {
        const string header = " 4 0 obj<</Prev {0:D10} %";
        var length = string.Format(header, 0).Length;
        var file = new HostileFile();
        var streams = file.Position + 1;
        for (var i = 1; i <= Sections; i++) {
            file.Write(string.Format(header, i < Sections ? streams + i * length : 0));
        }
        file.Write("\n");
        file.WriteStream(
            $"/Type/XRef/Size {10 + Free}/Root 1 0 R/Index[1 3 10 {Free}]/W[1 2 1]",
            Compressed(file.EntriesWithAllObjects())
        );
        file.Write($"startxref\n{streams}\n%%EOF");

        file.AssertLoads(lenient, mostReads: 1);
    }

    // The data of each stream starts with the header of the next one, not compressed, and goes
    // on with the data of that one. Neither the headers nor the data start in the same place.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StreamsInsideEachOtherShareOneLimit(bool lenient) {
        var data = Compressed(new byte[4 * Free]);
        var offsetsFromEnd = new int[Sections];
        for (var i = 0; i < Sections; i++) {
            byte[] stream = [
                .. Bytes($"\n4 0 obj\n<</Type/XRef/Size 10/Index[9 1]/W[1 2 1]/Filter/FlateDecode/Length {data.Length}>>stream\n"),
                .. data,
            ];
            offsetsFromEnd[i] = stream.Length - 1;
            if (i == Sections - 1) {
                data = stream;
                break;
            }
            // The next stored block takes this header and the two bytes that start its data.
            var stored = stream.Length - data.Length + 2;
            var block = new byte[5];
            BinaryPrimitives.WriteUInt16LittleEndian(block.AsSpan(1), (ushort)stored);
            BinaryPrimitives.WriteUInt16LittleEndian(block.AsSpan(3), (ushort)~stored);
            data = [0x78, 0x01, .. block, .. stream];
        }
        var file = new HostileFile();
        file.WriteData(data);
        var end = file.Position;
        file.Write("\nendstream\nendobj\n");
        file.WriteHybridSections(i => end - offsetsFromEnd[i], listThePage: true);

        // Each is 8 MB, and all of them together can be 100 MB.
        if (lenient) {
            file.AssertLoads(lenient, mostReads: 13);
        } else {
            Assert.Throws<LimitExceededException>(() => file.Load(lenient));
            Assert.InRange(file.Reads, 1, 13);
        }
    }

    static byte[] Compressed(byte[] data) {
        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.SmallestSize, leaveOpen: true))
            zlib.Write(data);
        return compressed.ToArray();
    }

    /// <summary>A page of 9 by 9, and what the test adds.</summary>
    sealed class HostileFile {
        readonly MemoryStream pdf = new();
        readonly List<long> offsets = [];
        long endOfData;

        internal HostileFile() {
            Write("%PDF-1.7\n");
            foreach (var body in new[] {
                "<</Type/Catalog/Pages 2 0 R>>",
                "<</Type/Pages/Kids[3 0 R]/Count 1>>",
                "<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>",
            }) {
                offsets.Add(Position);
                Write($"{offsets.Count} 0 obj\n{body}\nendobj\n");
            }
            Write("\n");
        }

        internal long Position => pdf.Position;

        /// <summary>How often the end of the shared data was read.</summary>
        internal int Reads { get; private set; }

        internal void Write(string text) => pdf.Write(Bytes(text));

        internal void WriteData(byte[] data) {
            pdf.Write(data);
            // Not the checksum, which is not read.
            endOfData = Position - 6;
        }

        /// <summary>The rest of a dictionary, and the data.</summary>
        internal void WriteStream(string entries, byte[] data) {
            Write($"{entries}/Filter/FlateDecode/Length {data.Length}>>stream\n");
            WriteData(data);
            Write("\nendstream\nendobj\n");
        }

        internal byte[] EntriesWithThePage() => Entries(offsets[2]);

        internal byte[] EntriesWithAllObjects() => Entries([.. offsets]);

        static byte[] Entries(params long[] used) {
            var rows = new byte[4 * (used.Length + Free)];
            for (var i = 0; i < used.Length; i++) {
                rows[4 * i] = 1;
                BinaryPrimitives.WriteUInt16BigEndian(rows.AsSpan(4 * i + 1), (ushort)used[i]);
            }
            return rows;
        }

        /// <summary>The newest section comes first. The last one lists the objects.</summary>
        internal void WriteHybridSections(Func<int, long> xrefStm, bool listThePage) {
            const string section = "xref\n0 0\ntrailer\n<</XRefStm {0:D10}/Prev {1:D10}>>\n";
            var first = Position;
            for (var i = 0; i < Sections; i++) {
                var next = Position + string.Format(section, 0, 0).Length;
                Write(string.Format(section, xrefStm(i), next));
            }
            var listed = listThePage ? 3 : 2;
            Write($"xref\n0 {listed + 1}\n0000000000 65535 f \n");
            foreach (var offset in offsets.Take(listed)) {
                Write($"{offset:D10} 00000 n \n");
            }
            Write($"trailer\n<</Size 5/Root 1 0 R>>\nstartxref\n{first}\n%%EOF");
        }

        internal PDDocument Load(bool lenient) {
            Reads = 0;
            var data = pdf.ToArray();
            var streams = new StreamSource(data, endOfData, () => Reads++);
            return new PDFParser(new SeparateStreams(data, streams)).Parse(lenient);
        }

        internal void AssertLoads(bool lenient, int mostReads) {
            Assert.InRange(pdf.Length, 1, 50_000);
            using var document = Load(lenient);
            Assert.Equal(1, document.NumberOfPages);
            Assert.Equal(9, document.GetPage(0).MediaBox.Width);
            Assert.InRange(Reads, 1, mostReads);
        }
    }

    /// <summary>
    /// Has the data of streams read from another source. The parser also reads the end of the
    /// file, and searches in it, which does not count.
    /// </summary>
    sealed class SeparateStreams(byte[] data, StreamSource streams) : RandomAccessReadBuffer(data) {
        public override RandomAccessReadView CreateView(long startPosition, long streamLength) =>
            new(streams, startPosition, streamLength);
    }

    /// <summary>Tells when the byte at the position is read.</summary>
    sealed class StreamSource(byte[] data, long position, Action wasRead)
        : RandomAccessReadBuffer(data) {
        public override int Read() {
            if (Position == position) {
                wasRead();
            }
            return base.Read();
        }

        public override int Read(byte[] buffer, int offset, int length) {
            var start = Position;
            var read = base.Read(buffer, offset, length);
            if (start <= position && position < start + read) {
                wasRead();
            }
            return read;
        }
    }
}
