// Mechanically translated from: org/apache/pdfbox/pdfparser/PDFXRefStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdfParser.XRef;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdfParser;

public class PDFXRefStream {
    readonly IList<IXReferenceEntry> streamData = new List<IXReferenceEntry>();

    readonly ISet<long> objectNumbers = JavaCompat.NewSortedSet<long>();

    readonly COSStream stream = null;

    long size = -1;

    public PDFXRefStream(COSDocument cosDocument) {
        this.stream = cosDocument.CreateCOSStream();
    }

    public virtual COSStream GetStream() {
        this.stream.SetItem(COSName.Type, COSName.Xref);
        if (this.size == -1) {
            throw new ArgumentException("size is not set in xrefstream");
        }
        this.stream.SetLong(COSName.Size, this.size);
        var indexEntry = GetIndexEntry();
        var indexAsArray = new COSArray();
        foreach (var i in indexEntry) {
            indexAsArray.Add(COSInteger.Get(i));
        }
        this.stream.SetItem(COSName.Index, indexAsArray);
        var wEntry = GetWEntry();
        var wAsArray = new COSArray();
        foreach (var j in wEntry) {
            wAsArray.Add(COSInteger.Get(j));
        }
        this.stream.SetItem(COSName.W, wAsArray);
        using (var outputStream = this.stream.CreateOutputStream(COSName.FlateDecode)) {
            WriteStreamData(outputStream, wEntry);
            outputStream.Flush();
        }
        var keySet = this.stream.KeySet();
        foreach (var cosName in keySet) {
            if (COSName.Root.Equals(cosName)
                || COSName.Info.Equals(cosName)
                || COSName.Prev.Equals(cosName)
            ) {
                continue;
            }
            if (COSName.Encrypt.Equals(cosName)) {
                continue;
            }
            var dictionaryObject = this.stream.GetDictionaryObject(cosName);
            dictionaryObject.IsDirect = true;
        }
        return this.stream;
    }

    public virtual void AddTrailerInfo(COSDictionary trailerDict) {
        trailerDict.ForEach((key, value) => {
            if (COSName.Info.Equals(key)
                || COSName.Root.Equals(key)
                || COSName.Encrypt.Equals(key)
                || COSName.Id.Equals(key)
                || COSName.Prev.Equals(key)
            ) {
                this.stream.SetItem(key, value);
            }
        });
    }

    public virtual void AddEntry(IXReferenceEntry entry) {
        if (this.objectNumbers.Contains(entry.ReferencedKey.Number)) {
            return;
        }
        this.objectNumbers.Add(entry.ReferencedKey.Number);
        this.streamData.Add(entry);
    }

    int[] GetWEntry() {
        var wMax = new long[3];
        foreach (var entry in this.streamData) {
            wMax[0] = Math.Max(wMax[0], entry.FirstColumnValue);
            wMax[1] = Math.Max(wMax[1], entry.SecondColumnValue);
            wMax[2] = Math.Max(wMax[2], entry.ThirdColumnValue);
        }
        var w = new int[3];
        for (int i = 0; i < w.Length; i++) {
            while (wMax[i] > 0) {
                w[i]++;
                wMax[i] >>= 8;
            }
        }
        return w;
    }

    public virtual void SetSize(long streamSize) {
        this.size = streamSize;
    }

    IList<long> GetIndexEntry() {
        var linkedList = new List<long>();
        long? first = null;
        long? length = null;
        ISet<long> objNumbers = JavaCompat.NewSortedSet<long>();
        objNumbers.Add(0L);
        JavaCompat.AddAll(objNumbers, this.objectNumbers);
        foreach (var objNumber in objNumbers) {
            if (first == null) {
                first = objNumber;
                length = 1L;
            }
            if (first.Value + length.Value == objNumber) {
                length += 1;
            }
            if (first.Value + length.Value < objNumber) {
                linkedList.Add(first.Value);
                linkedList.Add(length.Value);
                first = objNumber;
                length = 1L;
            }
        }
        linkedList.Add(first.Value);
        linkedList.Add(length.Value);
        return linkedList;
    }

    void WriteNumber(Stream os, long number, int bytes) {
        var buffer = new byte[bytes];
        for (int i = 0; i < bytes; i++) {
            buffer[i] = (byte)(number & 255);
            number >>= 8;
        }
        for (int i = 0; i < bytes; i++) {
            os.WriteByte((byte)(int)(sbyte)buffer[bytes - i - 1]);
        }
    }

    void WriteStreamData(Stream os, int[] w) {
        JavaCompat.SortList(this.streamData);
        var nullEntry = FreeXReference.NullEntry;
        WriteNumber(os, nullEntry.FirstColumnValue, w[0]);
        WriteNumber(os, nullEntry.SecondColumnValue, w[1]);
        WriteNumber(os, nullEntry.ThirdColumnValue, w[2]);
        foreach (var entry in this.streamData) {
            WriteNumber(os, entry.FirstColumnValue, w[0]);
            WriteNumber(os, entry.SecondColumnValue, w[1]);
            WriteNumber(os, entry.ThirdColumnValue, w[2]);
        }
    }
}
