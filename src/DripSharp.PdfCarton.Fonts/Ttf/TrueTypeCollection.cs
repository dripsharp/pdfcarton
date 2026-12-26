// Mechanically translated from: org/apache/fontbox/ttf/TrueTypeCollection.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.IO;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class TrueTypeCollection : IDisposable {
    readonly TTFDataStream stream = null;

    readonly int numFonts = default;

    readonly long[] fontOffsets = null;

    public TrueTypeCollection(FileInfo file)
        : this(CreateBufferedDataStream(new RandomAccessReadBufferedFile(file), true)) { }

    public TrueTypeCollection(Stream stream)
        : this(CreateBufferedDataStream(new RandomAccessReadBuffer(stream), false)) { }

    TrueTypeCollection(TTFDataStream stream) {
        this.stream = stream;
        var tag = stream.ReadTag();
        if (tag != "ttcf") {
            throw new IOException("Missing TTC header");
        }
        var version = stream.Read32Fixed();
        this.numFonts = (int)stream.ReadUnsignedInt();
        if (this.numFonts <= 0 || this.numFonts > 1024) {
            throw new IOException($"Invalid number of fonts {this.numFonts}");
        }
        this.fontOffsets = new long[this.numFonts];
        for (int i = 0; i < this.numFonts; i++) {
            this.fontOffsets[i] = stream.ReadUnsignedInt();
        }
        if (version >= 2) {
            var ulDsigTag = stream.ReadUnsignedShort();
            var ulDsigLength = stream.ReadUnsignedShort();
            var ulDsigOffset = stream.ReadUnsignedShort();
        }
    }

    static TTFDataStream CreateBufferedDataStream(
        IRandomAccessRead randomAccessRead,
        bool closeAfterReading
    ) {
        try {
            return new RandomAccessReadDataStream(randomAccessRead);
        } finally {
            if (closeAfterReading) {
                IOUtils.CloseQuietly(randomAccessRead);
            }
        }
    }

    public virtual void ProcessAllFonts(TrueTypeFontProcessor trueTypeFontProcessor) {
        for (int i = 0; i < this.numFonts; i++) {
            var font = GetFontAtIndex(i);
            trueTypeFontProcessor(font);
        }
    }

    public static void ProcessAllFontHeaders(
        FileInfo ttcFile,
        TrueTypeFontHeadersProcessor trueTypeFontProcessor
    ) {
        using (IRandomAccessRead read = new RandomAccessReadBufferedFile(ttcFile))
        using (TTFDataStream stream = new RandomAccessReadUnbufferedDataStream(read))
        using (var ttc = new TrueTypeCollection(stream)) {
            for (int i = 0; i < ttc.numFonts; i++) {
                var parser = ttc.CreateFontParserAtIndexAndSeek(i);
                var headers = parser.ParseTableHeaders(new TTCDataStream(ttc.stream));
                trueTypeFontProcessor(headers);
            }
        }
    }

    TrueTypeFont GetFontAtIndex(int idx) {
        var parser = CreateFontParserAtIndexAndSeek(idx);
        return parser.Parse(new TTCDataStream(this.stream));
    }

    TTFParser CreateFontParserAtIndexAndSeek(int idx) {
        this.stream.Seek(this.fontOffsets[idx]);
        TTFParser parser;
        if (this.stream.ReadTag() == "OTTO") {
            parser = new OTFParser(false);
        } else {
            parser = new TTFParser(false);
        }
        this.stream.Seek(this.fontOffsets[idx]);
        return parser;
    }

    public virtual TrueTypeFont GetFontByName(string name) {
        for (int i = 0; i < this.numFonts; i++) {
            var font = GetFontAtIndex(i);
            if (font.Name == name) {
                return font;
            }
        }
        return null;
    }

    public delegate void TrueTypeFontProcessor(TrueTypeFont ttf);

    public delegate void TrueTypeFontHeadersProcessor(FontHeaders fontHeaders);

    public virtual void Dispose() {
        this.stream.Dispose();
    }
}
