// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Buffers.Binary;
using System.Text;
using DripSharp.PdfCarton.Cos;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;
using static DripSharp.PdfCarton.Tests.CollidingFontKeyTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>Files whose object numbers and generations all have the same hash in Java.</summary>
public sealed class CollidingObjectKeyTests {
    [Fact]
    public void KeysWithTheSameJavaHashHaveDifferentHashes() {
        var keys = Keys(10_000);

        // Two of so many random hashes are the same in one of 86 runs, and 10 are practically never.
        Assert.InRange(keys.Select(key => key.GetHashCode()).Distinct().Count(), 9_990, 10_000);
        Assert.All(
            keys,
            key => Assert.Equal(
                key.GetHashCode(),
                new COSObjectKey(key.Number, key.Generation, 7).GetHashCode()
            )
        );
    }

    [Fact]
    public void ObjectsWithTheSameJavaHashLoadInLinearTime() {
        var keys = Keys(150_000);
        var pdf = Pdf(keys);

        Within(() => {
            using var document = Loader.LoadPDF(pdf);
            Assert.Equal(1, document.NumberOfPages);
            Assert.Equal(keys, document.Document.XrefTable.Keys.Skip(3));
            for (var i = 0; i < keys.Length; i += 1000) {
                var number = document.Document.GetObjectFromPool(keys[i]).GetObject();
                Assert.Equal(i, Assert.IsType<COSInteger>(number).IntValue);
            }
        });
    }

    /// <summary>The numbers have ten digits at most, as those of objects in a file.</summary>
    static COSObjectKey[] Keys(int count) {
        COSObjectKey[] keys = [
            .. Enumerable
                .Range(1, count)
                .Select(i => new COSObjectKey((long)i << 16 | (long)(i >> 16), i & 0xffff)),
        ];
        Assert.Equal(
            0,
            Assert.Single(
                keys.Select(key => (int)(key.InternalHash ^ key.InternalHash >>> 32)).Distinct()
            )
        );
        return keys;
    }

    /// <summary>A page, and an object with its index for each key.</summary>
    static byte[] Pdf(COSObjectKey[] keys) {
        using var pdf = new MemoryStream();
        using var entries = new MemoryStream();
        var index = new StringBuilder("1 3");
        void Write(string text) => pdf.Write(Bytes(text));
        void WriteObject(long number, int generation, string body) {
            var entry = new byte[7];
            entry[0] = 1;
            BinaryPrimitives.WriteInt32BigEndian(entry.AsSpan(1), (int)pdf.Position);
            BinaryPrimitives.WriteUInt16BigEndian(entry.AsSpan(5), (ushort)generation);
            entries.Write(entry);
            Write($"{number} {generation} obj\n{body}\nendobj\n");
        }

        Write("%PDF-1.7\n");
        WriteObject(1, 0, "<</Type/Catalog/Pages 2 0 R>>");
        WriteObject(2, 0, "<</Type/Pages/Kids[3 0 R]/Count 1>>");
        WriteObject(3, 0, "<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>");
        for (var i = 0; i < keys.Length; i++) {
            WriteObject(keys[i].Number, keys[i].Generation, $"{i}");
            index.Append($" {keys[i].Number} 1");
        }
        var section = pdf.Position;
        Write("4 0 obj\n");
        pdf.Write(
            Stream($"/Type/XRef/Size 5/Root 1 0 R/W[1 4 2]/Index[{index}]", entries.ToArray())
        );
        Write($"\nendobj\nstartxref\n{section}\n%%EOF");
        return pdf.ToArray();
    }
}
