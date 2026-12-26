// Mechanically translated from: org/apache/pdfbox/pdfparser/PDFObjectStreamParser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdfParser;

public class PDFObjectStreamParser : BaseParser {
    readonly int numberOfObjects = default;

    readonly int firstObject = default;

    public PDFObjectStreamParser(COSStream stream, COSDocument document)
        : base(stream.CreateView()) {
        this.Document = document;
        this.numberOfObjects = stream.GetInt(COSName.N);
        if (this.numberOfObjects == -1) {
            throw new IOException("/N entry missing in object stream");
        }
        if (this.numberOfObjects < 0) {
            throw new IOException($"Illegal /N entry in object stream: {this.numberOfObjects}");
        }
        this.firstObject = stream.GetInt(COSName.First);
        if (this.firstObject == -1) {
            throw new IOException("/First entry missing in object stream");
        }
        if (this.firstObject < 0) {
            throw new IOException($"Illegal /First entry in object stream: {this.firstObject}");
        }
    }

    public virtual COSBase ParseObject(long objectNumber) {
        COSBase streamObject = null;
        try {
            var objectOffset = JavaCompat.MapGetNullable(PrivateReadObjectNumbers(), objectNumber);
            if (objectOffset != null) {
                var currentPosition = base.Source.Position;
                if (this.firstObject > 0 && currentPosition < this.firstObject) {
                    base.Source.Skip(this.firstObject - (int)currentPosition);
                }
                base.Source.Skip(objectOffset.Value);
                streamObject = ParseDirObject();
                if (streamObject != null) {
                    streamObject.IsDirect = false;
                }
            }
        } finally {
            base.Source.Dispose();
            base.Document = null;
        }
        return streamObject;
    }

    public virtual IDictionary<COSObjectKey, COSBase> ParseAllObjects() {
        IDictionary<COSObjectKey, COSBase> allObjects =
            JavaCompat.NewJavaDictionary<COSObjectKey, COSBase>();
        try {
            var objectNumbers = PrivateReadObjectOffsets();
            var numberOfObjNumbers =
                Enumerable.LongCount(Enumerable.Distinct(JavaCompat.Stream(objectNumbers.Values)));
            var indexNeeded = objectNumbers.Count > numberOfObjNumbers;
            var currentPosition = base.Source.Position;
            if (this.firstObject > 0 && currentPosition < this.firstObject) {
                base.Source.Skip(this.firstObject - (int)currentPosition);
            }
            int index = 0;
            foreach (var entry in JavaCompat.MapEntrySet(objectNumbers)) {
                var objectKey = GetObjectKey(entry.Value, 0);
                if (indexNeeded && objectKey.StreamIndex > -1 && objectKey.StreamIndex != index) {
                    index++;
                    continue;
                }
                var finalPosition = this.firstObject + entry.Key;
                currentPosition = base.Source.Position;
                if (finalPosition > 0 && currentPosition < finalPosition) {
                    base.Source.Skip(finalPosition - (int)currentPosition);
                }
                var streamObject = ParseDirObject();
                if (streamObject != null) {
                    streamObject.IsDirect = false;
                }
                allObjects[objectKey] = streamObject;
                index++;
            }
        } finally {
            base.Source.Dispose();
            base.Document = null;
        }
        return allObjects;
    }

    IDictionary<long, int> PrivateReadObjectNumbers() {
        IDictionary<long, int> objectNumbers = JavaCompat.NewJavaDictionary<long, int>();
        var firstObjectPosition = base.Source.Position + this.firstObject - 1;
        for (int i = 0; i < this.numberOfObjects; i++) {
            if (base.Source.Position >= firstObjectPosition) {
                break;
            }
            var objectNumber = ReadObjectNumber();
            var offset = (int)ReadLong();
            objectNumbers[objectNumber] = offset;
        }
        return objectNumbers;
    }

    IDictionary<int, long> PrivateReadObjectOffsets() {
        IDictionary<int, long> objectOffsets = new JavaTreeMap<int, long>();
        var firstObjectPosition = base.Source.Position + this.firstObject - 1;
        for (int i = 0; i < this.numberOfObjects; i++) {
            if (base.Source.Position >= firstObjectPosition) {
                break;
            }
            var objectNumber = ReadObjectNumber();
            var offset = (int)ReadLong();
            objectOffsets[offset] = objectNumber;
        }
        return objectOffsets;
    }

    public virtual IDictionary<long, int> ReadObjectNumbers() {
        IDictionary<long, int> objectNumbers = null;
        try {
            objectNumbers = PrivateReadObjectNumbers();
        } finally {
            base.Source.Dispose();
            base.Document = null;
        }
        return objectNumbers;
    }
}
