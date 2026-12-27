// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdfParser;

public class PDFObjectStreamParserTest {
    [Fact]
    public void TestOffsetParsing() {
        var stream = new COSStream();
        stream.SetItem(COSName.N, COSInteger.Two);
        stream.SetItem(COSName.First, COSInteger.Get(8));
        var outputStream = stream.CreateOutputStream();
        JavaCompat.OutputStreamWrite(
            outputStream,
            JavaCompat.StringGetBytes("4 0 6 5 true false", Encoding.UTF8)
        );
        outputStream.Dispose();
        var objectStreamParser = new PDFObjectStreamParser(stream, (COSDocument)null);
        var objectNumbers = objectStreamParser.ReadObjectNumbers();
        JavaAssertions.Equal(2, objectNumbers.Count, null);
        JavaAssertions.Equal(0, JavaCompat.MapGetNullable(objectNumbers, 4L), null);
        JavaAssertions.Equal(5, JavaCompat.MapGetNullable(objectNumbers, 6L), null);
        objectStreamParser = new PDFObjectStreamParser(stream, (COSDocument)null);
        JavaAssertions.Equal(COSBoolean.True, objectStreamParser.ParseObject(4), null);
        objectStreamParser = new PDFObjectStreamParser(stream, (COSDocument)null);
        JavaAssertions.Equal(COSBoolean.False, objectStreamParser.ParseObject(6), null);
    }

    [Fact]
    public void TestParseAllObjects() {
        var stream = new COSStream();
        stream.SetItem(COSName.N, COSInteger.Two);
        stream.SetItem(COSName.First, COSInteger.Get(8));
        var outputStream = stream.CreateOutputStream();
        JavaCompat.OutputStreamWrite(
            outputStream,
            JavaCompat.StringGetBytes("6 0 4 5 true false", Encoding.UTF8)
        );
        outputStream.Dispose();
        var objectStreamParser = new PDFObjectStreamParser(stream, (COSDocument)null);
        var objectNumbers = objectStreamParser.ParseAllObjects();
        JavaAssertions.Equal(2, objectNumbers.Count, null);
        JavaAssertions.Equal(
            COSBoolean.True,
            JavaCompat.MapGet(objectNumbers, new COSObjectKey(6, 0)),
            null
        );
        JavaAssertions.Equal(
            COSBoolean.False,
            JavaCompat.MapGet(objectNumbers, new COSObjectKey(4, 0)),
            null
        );
    }

    [Fact]
    public void TestParseAllObjectsIndexed() {
        var stream = new COSStream();
        stream.SetItem(COSName.N, COSInteger.Three);
        stream.SetItem(COSName.First, COSInteger.Get(13));
        var outputStream = stream.CreateOutputStream();
        JavaCompat.OutputStreamWrite(
            outputStream,
            JavaCompat.StringGetBytes("6 0 4 5 4 11 true false true", Encoding.UTF8)
        );
        outputStream.Dispose();
        var cosDoc = new COSDocument();
        var xrefTable = cosDoc.XrefTable;
        xrefTable[new COSObjectKey(6, 0, 0)] = -1L;
        xrefTable[new COSObjectKey(4, 0, 2)] = -1L;
        var objectStreamParser = new PDFObjectStreamParser(stream, cosDoc);
        var objectNumbers = objectStreamParser.ParseAllObjects();
        JavaAssertions.Equal(2, objectNumbers.Count, null);
        JavaAssertions.Equal(
            COSBoolean.True,
            JavaCompat.MapGet(objectNumbers, new COSObjectKey(6, 0)),
            null
        );
        JavaAssertions.Equal(
            COSBoolean.True,
            JavaCompat.MapGet(objectNumbers, new COSObjectKey(4, 0)),
            null
        );
        JavaCompat.MapRemove(xrefTable, new COSObjectKey(4, 0));
        xrefTable[new COSObjectKey(4, 0, 1)] = -1L;
        objectStreamParser = new PDFObjectStreamParser(stream, cosDoc);
        objectNumbers = objectStreamParser.ParseAllObjects();
        JavaAssertions.Equal(2, objectNumbers.Count, null);
        JavaAssertions.Equal(
            COSBoolean.True,
            JavaCompat.MapGet(objectNumbers, new COSObjectKey(6, 0)),
            null
        );
        JavaAssertions.Equal(
            COSBoolean.False,
            JavaCompat.MapGet(objectNumbers, new COSObjectKey(4, 0)),
            null
        );
    }

    [Fact]
    public void TestParseAllObjectsSkipMalformedIndex() {
        var stream = new COSStream();
        stream.SetItem(COSName.N, COSInteger.Three);
        stream.SetItem(COSName.First, COSInteger.Get(13));
        var outputStream = stream.CreateOutputStream();
        JavaCompat.OutputStreamWrite(
            outputStream,
            JavaCompat.StringGetBytes("6 0 4 5 5 11 true false true", Encoding.UTF8)
        );
        outputStream.Dispose();
        var cosDoc = new COSDocument();
        var xrefTable = cosDoc.XrefTable;
        xrefTable[new COSObjectKey(6, 0, 10)] = -1L;
        xrefTable[new COSObjectKey(4, 0, 11)] = -1L;
        xrefTable[new COSObjectKey(5, 0, 12)] = -1L;
        var objectStreamParser = new PDFObjectStreamParser(stream, cosDoc);
        var objectNumbers = objectStreamParser.ParseAllObjects();
        JavaAssertions.Equal(3, objectNumbers.Count, null);
        JavaAssertions.Equal(
            COSBoolean.True,
            JavaCompat.MapGet(objectNumbers, new COSObjectKey(6, 0)),
            null
        );
        JavaAssertions.Equal(
            COSBoolean.False,
            JavaCompat.MapGet(objectNumbers, new COSObjectKey(4, 0)),
            null
        );
        JavaAssertions.Equal(
            COSBoolean.True,
            JavaCompat.MapGet(objectNumbers, new COSObjectKey(5, 0)),
            null
        );
    }

    [Fact]
    public void TestParseAllObjectsUseMalformedIndex() {
        var stream = new COSStream();
        stream.SetItem(COSName.N, COSInteger.Three);
        stream.SetItem(COSName.First, COSInteger.Get(13));
        var outputStream = stream.CreateOutputStream();
        JavaCompat.OutputStreamWrite(
            outputStream,
            JavaCompat.StringGetBytes("6 0 4 5 4 11 true false true", Encoding.UTF8)
        );
        outputStream.Dispose();
        var cosDoc = new COSDocument();
        var xrefTable = cosDoc.XrefTable;
        xrefTable[new COSObjectKey(6, 0, 10)] = -1L;
        xrefTable[new COSObjectKey(4, 0, 11)] = -1L;
        var objectStreamParser = new PDFObjectStreamParser(stream, cosDoc);
        var objectNumbers = objectStreamParser.ParseAllObjects();
        JavaAssertions.Equal(0, objectNumbers.Count, null);
    }
}
