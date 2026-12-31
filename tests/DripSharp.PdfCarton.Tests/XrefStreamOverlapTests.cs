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

    // The last section, or the only one, names the damaged stream as its /XRefStm, which can be
    // done without, and as its /Prev, which cannot. The pages are only found by searching.
    [Theory]
    [InlineData(Damage.NoEntryLength, 1)]
    [InlineData(Damage.NoEntryLength, Sections)]
    [InlineData(Damage.TooManyEntries, 1)]
    [InlineData(Damage.TooManyEntries, Sections)]
    [InlineData(Damage.TooMuchData, 1)]
    [InlineData(Damage.TooMuchData, Sections)]
    public void ADamagedStreamIsReadOnceAndThenSearchedFor(Damage damage, int sections) {
        const string header = "4 0 obj<< ";
        var file = new HostileFile(pagesInObjectStream: true);
        var streams = file.Position;
        for (var i = 0; i < sections; i++) {
            file.Write(header);
        }
        // Each entry is for an object in stream 5. The other data is 128 zeros for each two bytes.
        byte[] repeated = damage == Damage.TooMuchData ? [129, 0] : [2, 0, 5, 0];
        var data = new byte[repeated.Length * Free];
        for (var i = 0; i < data.Length; i++) {
            data[i] = repeated[i % repeated.Length];
        }
        var width = damage == Damage.NoEntryLength ? "" : "/W[1 2 1]";
        file.WriteStream(
            $"/Type/XRef/Size {10 + Free}/Index[10 {Free}]{width}",
            Compressed(data),
            damage == Damage.TooMuchData ? "[/FlateDecode/RunLengthDecode]" : "/FlateDecode"
        );
        var first = file.Position;
        long XRefStm(int section) => streams + section * header.Length;
        file.WriteEmptySections(sections - 1, XRefStm);
        file.WriteLastSection([1, 5], first, $"/XRefStm {XRefStm(sections - 1)}/Prev {streams}");

        file.AssertLoads(lenient: true, mostReads: 1);
    }

    public enum Damage {
        NoEntryLength,
        TooManyEntries,
        TooMuchData,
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
        readonly SortedDictionary<int, long> offsets = [];
        long endOfData;

        internal HostileFile(bool pagesInObjectStream = false) {
            const string pages = "<</Type/Pages/Kids[3 0 R]/Count 1>>";
            const string page = "<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>";
            Write("%PDF-1.7\n");
            WriteObject(1, "<</Type/Catalog/Pages 2 0 R>>");
            if (pagesInObjectStream) {
                var numbers = $"2 0 3 {pages.Length} ";
                var data = numbers + pages + page;
                WriteObject(
                    5,
                    $"<</Type/ObjStm/N 2/First {numbers.Length}/Length {data.Length}>>stream\n{data}\nendstream"
                );
            } else {
                WriteObject(2, pages);
                WriteObject(3, page);
            }
            Write("\n");
        }

        void WriteObject(int number, string body) {
            offsets.Add(number, Position);
            Write($"{number} 0 obj\n{body}\nendobj\n");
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
        internal void WriteStream(string entries, byte[] data, string filter = "/FlateDecode") {
            Write($"{entries}/Filter{filter}/Length {data.Length}>>stream\n");
            WriteData(data);
            Write("\nendstream\nendobj\n");
        }

        internal byte[] EntriesWithThePage() => Entries(offsets[3]);

        internal byte[] EntriesWithAllObjects() => Entries([.. offsets.Values]);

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
            var first = Position;
            WriteEmptySections(Sections, xrefStm);
            WriteLastSection(listThePage ? [1, 2, 3] : [1, 2], first, "");
        }

        /// <summary>Each continues with what is written after it.</summary>
        internal void WriteEmptySections(int count, Func<int, long> xrefStm) {
            const string section = "xref\n0 0\ntrailer\n<</XRefStm {0:D10}/Prev {1:D10}>>\n";
            for (var i = 0; i < count; i++) {
                var next = Position + string.Format(section, 0, 0).Length;
                Write(string.Format(section, xrefStm(i), next));
            }
        }

        internal void WriteLastSection(int[] listed, long first, string trailerEntries) {
            Write("xref\n0 1\n0000000000 65535 f \n");
            foreach (var number in listed) {
                Write($"{number} 1\n{offsets[number]:D10} 00000 n \n");
            }
            Write($"trailer\n<</Size 6/Root 1 0 R{trailerEntries}>>\nstartxref\n{first}\n%%EOF");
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
