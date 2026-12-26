// Mechanically translated from: org/apache/pdfbox/filter/FlateFilterDecoderStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Filters;

public sealed class FlateFilterDecoderStream : FilterInputStream {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(FlateFilterDecoderStream));

    bool isEOF;

    int currentDataIndex;

    int bytesDecoded;

    readonly byte[] buffer;

    readonly byte[] decodedData;

    readonly JavaInflater inflater;

    public FlateFilterDecoderStream(Stream inputStream) : base(inputStream) {
        this.isEOF = false;
        this.currentDataIndex = 0;
        this.bytesDecoded = 0;
        this.buffer = new byte[2048];
        this.decodedData = new byte[4096];
        this.inflater = new JavaInflater(true);

        JavaCompat.InputStreamRead(@in);
        JavaCompat.InputStreamRead(@in);
    }

    bool Fetch() {
        this.currentDataIndex = 0;
        if (this.isEOF || this.inflater.Finished()) {
            this.isEOF = true;
            this.bytesDecoded = 0;
            return false;
        }
        if (this.inflater.NeedsInput()) {
            var bytesRead = JavaCompat.InputStreamRead(@in, this.buffer);
            if (bytesRead > -1) {
                this.inflater.SetInput(this.buffer, 0, bytesRead);
            } else {
                this.isEOF = true;
                return false;
            }
        }
        try {
            if (this.bytesDecoded > 0) {
                JavaCompat.Fill(this.decodedData, 0, this.bytesDecoded, (byte)0);
            }
            this.bytesDecoded = this.inflater.Inflate(this.decodedData);
        } catch (InvalidDataException exception) {
            this.isEOF = true;
            int countZeros = 0;
            for (int i = 0; i < this.decodedData.Length; i++) {
                if (this.decodedData[i] == 0) {
                    countZeros++;
                } else {
                    countZeros = 0;
                }
            }
            this.bytesDecoded = this.decodedData.Length - countZeros;
            LOG.LogWarning(
                "FlateFilter: premature end of stream due to a DataFormatException = {Message}",
                exception.Message
            );
            return this.bytesDecoded > 0;
        }
        return true;
    }

    internal override int Read() {
        if (this.isEOF) {
            return -1;
        }
        if (this.currentDataIndex == this.bytesDecoded && !Fetch()) {
            return -1;
        }
        return (int)this.decodedData[this.currentDataIndex++];
    }

    internal override int ReadBytes(byte[] data, int offset, int length) {
        if (this.isEOF) {
            return -1;
        }
        int numberOfBytesRead = 0;
        while (numberOfBytesRead < length) {
            var available = this.bytesDecoded - this.currentDataIndex;
            if (available > 0) {
                var bytes2Copy = Math.Min(length - numberOfBytesRead, available);
                JavaCompat.ArrayCopy(
                    this.decodedData,
                    this.currentDataIndex,
                    data,
                    numberOfBytesRead + offset,
                    bytes2Copy
                );
                this.currentDataIndex += bytes2Copy;
                numberOfBytesRead += bytes2Copy;
            } else {
                if (!Fetch()) {
                    break;
                }
            }
        }
        return numberOfBytesRead;
    }

    public override void Dispose() {
        this.inflater.End();
        base.Dispose();
    }

    internal override bool MarkSupported() {
        return false;
    }

    internal override long Skip(long n) {
        return 0;
    }

    internal override int Available() {
        return 0;
    }

    internal override void Mark(int readlimit) { }

    internal override void Reset() {
        throw new IOException("reset is not supported");
    }
}
