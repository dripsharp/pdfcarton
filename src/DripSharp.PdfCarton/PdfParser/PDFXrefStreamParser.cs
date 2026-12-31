// Mechanically translated from: org/apache/pdfbox/pdfparser/PDFXrefStreamParser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Filters;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdfParser;

public class PDFXrefStreamParser : BaseParser {
    readonly int[] w;

    ObjectNumbers objectNumbers;

    public PDFXrefStreamParser(COSStream stream, COSDocument document)
        : this(stream, document, (DecodeBudget)null) { }

    internal PDFXrefStreamParser(COSStream stream, COSDocument document, DecodeBudget budget)
        : base(stream.CreateView(budget)) {
        this.w = new int[3];
        this.objectNumbers = null;

        this.Document = document;
        try {
            InitParserValues(stream);
        } catch (IOException) {
            Dispose();
            throw;
        }
    }

    void InitParserValues(COSStream stream) {
        var wArray = stream.GetCOSArray(COSName.W);
        if (wArray == null) {
            throw new IOException("/W array is missing in Xref stream");
        }
        if (wArray.Count != 3) {
            throw new IOException(
                $"Wrong number of values for /W array in XRef: {JavaCompat.ArrayToString(this.w)}"
            );
        }
        for (int i = 0; i < 3; i++) {
            this.w[i] = wArray.GetInt(i, 0);
        }
        if (this.w[0] < 0 || this.w[1] < 0 || this.w[2] < 0) {
            throw new IOException($"Incorrect /W array in XRef: {JavaCompat.ArrayToString(this.w)}");
        }
        // Entries of no bytes would never use up the data.
        var entryLength = (long)this.w[0] + this.w[1] + this.w[2];
        if (entryLength > 20 || entryLength == 0) {
            throw new IOException($"Incorrect /W array in XRef: {JavaCompat.ArrayToString(this.w)}");
        }
        var indexArray = stream.GetCOSArray(COSName.Index);
        if (indexArray == null) {
            indexArray = new COSArray();
            indexArray.Add(COSInteger.Zero);
            indexArray.Add(COSInteger.Get(stream.GetInt(COSName.Size, 0)));
        }
        if (indexArray.Count == 0 || (indexArray.Count % 2) == 1) {
            throw new IOException(
                $"Wrong number of values for /Index array in XRef: {JavaCompat.ArrayToString(this.w)}"
            );
        }
        this.objectNumbers = new ObjectNumbers(indexArray);
    }

    void Dispose() {
        if (base.Source != null) {
            base.Source.Dispose();
        }
        base.Document = null;
        this.objectNumbers = null;
    }

    public virtual void Parse(XrefTrailerResolver resolver) {
        try {
            ParseEntries(resolver);
        } finally {
            Dispose();
        }
    }

    void ParseEntries(XrefTrailerResolver resolver) {
        var currLine = new byte[(this.w[0] + this.w[1] + this.w[2])];
        while (!IsEOF && this.objectNumbers.HasNext) {
            ReadNextValue(currLine);
            var objID = JavaCompat.UnboxObject<long>(this.objectNumbers.Next());
            int type = this.w[0] == 0 ? 1 : (int)ParseValue(currLine, 0, this.w[0]);
            if (type == 0) {
                continue;
            }
            if (this.w[1] == 0) {
                throw new IOException("Xref stream has no offsets for its objects");
            }
            // The entries compress to almost nothing, and each takes hundreds of bytes in memory.
            if (--resolver.StreamEntriesLeft < 0) {
                throw new IOException("Xref streams list more objects than the file can hold");
            }
            var offset = ParseValue(currLine, this.w[0], this.w[1]);
            var thirdValue = ParseValue(currLine, this.w[0] + this.w[1], this.w[2]);
            if (type == 1) {
                if (offset < 0 || !IsObjectKey(objID, thirdValue)) {
                    throw new IOException(
                        $"Xref stream has a wrong entry for object {objID}: offset {offset}, generation {thirdValue}"
                    );
                }
                resolver.SetXRef(new COSObjectKey(objID, (int)thirdValue), offset);
            } else {
                if (!IsObjectKey(objID, 0) || !IsObjectKey(offset, 0)) {
                    throw new IOException(
                        $"Xref stream has a wrong entry for object {objID}: in object stream {offset}"
                    );
                }
                resolver.SetXRef(new COSObjectKey(objID, 0, (int)thirdValue), -offset);
            }
        }
    }

    void ReadNextValue(byte[] value) {
        var remainingBytes = value.Length;
        int amountRead;
        while ((amountRead = base.Source.Read(value, value.Length - remainingBytes, remainingBytes)) > 0) {
            remainingBytes -= amountRead;
        }
    }

    long ParseValue(byte[] data, int start, int length) {
        long value = 0;
        for (int i = 0; i < length; i++) {
            value += ((long)data[i + start] & 255) << ((length - i - 1) * 8);
        }
        return value;
    }

    internal class ObjectNumbers : IJavaIterator<long> {
        internal readonly long[] start = null;

        internal readonly long[] end = null;

        internal int currentRange = 0;

        internal long currentEnd = 0;

        internal long currentNumber = 0;

        internal ObjectNumbers(COSArray indexArray) {
            this.start = new long[(indexArray.Count / 2)];
            this.end = new long[this.start.Length];
            int counter = 0;
            var indexIter = indexArray.Iterator();
            while (indexIter.HasNext) {
                var @base = indexIter.Next();
                if (@base is not COSInteger) {
                    throw new IOException("Xref stream must have integer in /Index array");
                }
                var startValue = ((COSInteger)@base).LongValue;
                if (!indexIter.HasNext) {
                    break;
                }
                @base = indexIter.Next();
                if (@base is not COSInteger) {
                    throw new IOException("Xref stream must have integer in /Index array");
                }
                var sizeValue = ((COSInteger)@base).LongValue;
                this.start[counter] = startValue;
                this.end[counter] = startValue + sizeValue;
                counter++;
            }
            this.currentNumber = this.start[0];
            this.currentEnd = this.end[0];
        }

        public virtual bool HasNext {
            get {
                if (this.start.Length == 1) {
                    return this.currentNumber < this.currentEnd;
                }
                return this.currentRange < this.start.Length - 1 || this.currentNumber < this.currentEnd;
            }
        }

        public virtual long Next() {
            if (this.currentNumber < this.currentEnd) {
                return this.currentNumber++;
            }
            if (this.currentRange >= this.start.Length - 1) {
                throw new InvalidOperationException();
            }
            this.currentNumber = this.start[++this.currentRange];
            this.currentEnd = this.end[this.currentRange];
            return this.currentNumber++;
        }

        public void Remove() {
            throw new NotSupportedException("Iterator removal is not supported.");
        }
    }
}
