// Mechanically translated from: org/apache/pdfbox/pdfparser/XrefTrailerResolver.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdfParser;

public class XrefTrailerResolver {
    internal class XrefTrailerObj {
        protected internal COSDictionary Trailer = null;

        internal XRefType xrefType = null;

        internal readonly IDictionary<COSObjectKey, long> xrefTable =
            JavaCompat.NewJavaDictionary<COSObjectKey, long>();

        internal XrefTrailerObj() {
            this.xrefType = XRefType.Table;
        }

        public virtual void Reset() {
            this.xrefTable.Clear();
        }
    }

    public sealed class XRefType {
        [JavaEnumName("TABLE")]
        [JavaEnumOrdinal(0)]
        public static readonly XRefType Table = new XRefType();

        [JavaEnumName("STREAM")]
        [JavaEnumOrdinal(1)]
        public static readonly XRefType Stream = new XRefType();

        XRefType() { }

        public static XRefType[] Values() => JavaCompat.EnumValues<XRefType>();

        public static XRefType ValueOf(string name) => JavaCompat.EnumValueOf<XRefType>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }

    readonly IDictionary<long, XrefTrailerObj> bytePosToXrefMap =
        JavaCompat.NewJavaDictionary<long, XrefTrailerObj>();

    XrefTrailerObj curXrefTrailerObj = null;

    XrefTrailerObj resolvedXrefTrailer = null;

    static readonly ILogger LOG = PdfCartonLogger.For(typeof(XrefTrailerResolver));

    public COSDictionary FirstTrailer {
        get {
            if (this.bytePosToXrefMap.Count == 0) {
                return null;
            }
            var offsets = JavaCompat.MapKeySet(this.bytePosToXrefMap);
            ISet<long> sortedOffset = new SortedSet<long>(offsets);
            return JavaCompat
                .MapGet(this.bytePosToXrefMap, JavaCompat.SortedFirst(sortedOffset))
                .Trailer;
        }
    }

    public COSDictionary LastTrailer {
        get {
            if (this.bytePosToXrefMap.Count == 0) {
                return null;
            }
            var offsets = JavaCompat.MapKeySet(this.bytePosToXrefMap);
            ISet<long> sortedOffset = new SortedSet<long>(offsets);
            return JavaCompat
                .MapGet(this.bytePosToXrefMap, JavaCompat.SortedLast(sortedOffset))
                .Trailer;
        }
    }

    public int TrailerCount => this.bytePosToXrefMap.Count;

    public virtual void NextXrefObj(long startBytePos, XRefType type) {
        this.curXrefTrailerObj = new XrefTrailerObj();
        this.bytePosToXrefMap[startBytePos] = this.curXrefTrailerObj;
        this.curXrefTrailerObj.xrefType = type;
    }

    public virtual XRefType XrefType =>
        this.resolvedXrefTrailer == null ? (XRefType)null : this.resolvedXrefTrailer.xrefType;

    public virtual void SetXRef(COSObjectKey objKey, long offset) {
        if (this.curXrefTrailerObj == null) {
            LOG.LogWarning(
                "Cannot add XRef entry for '{Number}' because XRef start was not signalled.",
                objKey.Number
            );
            return;
        }
        if (!JavaCompat.MapContainsKey(this.curXrefTrailerObj.xrefTable, objKey)) {
            this.curXrefTrailerObj.xrefTable[objKey] = offset;
        }
    }

    public virtual COSDictionary CurrentTrailer => this.curXrefTrailerObj.Trailer;

    public virtual void SetStartxref(long startxrefBytePosValue) {
        if (this.resolvedXrefTrailer != null) {
            LOG.LogWarning("Method must be called only ones with last startxref value.");
            return;
        }
        this.resolvedXrefTrailer = new XrefTrailerObj();
        this.resolvedXrefTrailer.Trailer = new COSDictionary();
        var curObj = JavaCompat.MapGet(this.bytePosToXrefMap, startxrefBytePosValue);
        IList<long> xrefSeqBytePos = new List<long>();
        if (curObj == null) {
            LOG.LogWarning(
                "Did not found XRef object at specified startxref position {StartxrefBytePosValue}",
                startxrefBytePosValue
            );
            JavaCompat.AddAll(xrefSeqBytePos, JavaCompat.MapKeySet(this.bytePosToXrefMap));
            JavaCompat.SortList(xrefSeqBytePos);
        } else {
            this.resolvedXrefTrailer.xrefType = curObj.xrefType;
            xrefSeqBytePos.Add(startxrefBytePosValue);
            while (curObj.Trailer != null) {
                var prevBytePos = curObj.Trailer.GetLong(COSName.Prev, -1L);
                if (prevBytePos == -1) {
                    break;
                }
                curObj = JavaCompat.MapGet(this.bytePosToXrefMap, prevBytePos);
                if (curObj == null) {
                    LOG.LogWarning(
                        "Did not found XRef object pointed to by 'Prev' key at position {PrevBytePos}",
                        prevBytePos
                    );
                    break;
                }
                xrefSeqBytePos.Add(prevBytePos);
                if (xrefSeqBytePos.Count >= this.bytePosToXrefMap.Count) {
                    break;
                }
            }
            JavaCompat.Reverse(xrefSeqBytePos);
        }
        foreach (var bPos in xrefSeqBytePos) {
            curObj = JavaCompat.MapGet(this.bytePosToXrefMap, bPos);
            if (curObj.Trailer != null) {
                this.resolvedXrefTrailer.Trailer.AddAll(curObj.Trailer);
            }
            JavaCompat.MapPutAll(
                this.resolvedXrefTrailer.xrefTable,
                JavaCompat.CastDictionary<COSObjectKey, long>(curObj.xrefTable)
            );
        }
    }

    public virtual COSDictionary Trailer {
        get => this.resolvedXrefTrailer == null
            ? (COSDictionary)null
            : this.resolvedXrefTrailer.Trailer;
        set {
            if (this.curXrefTrailerObj == null) {
                LOG.LogWarning("Cannot add trailer because XRef start was not signalled.");
                return;
            }
            this.curXrefTrailerObj.Trailer = value;
        }
    }

    public virtual IDictionary<COSObjectKey, long> XrefTable => this.resolvedXrefTrailer == null
        ? (IDictionary<COSObjectKey, long>)null
        : this.resolvedXrefTrailer.xrefTable;

    public virtual ISet<long> GetContainedObjectNumbers(int objstmObjNr) {
        if (this.resolvedXrefTrailer == null) {
            return null;
        }
        ISet<long> refObjNrs = new HashSet<long>();
        long cmpVal = -objstmObjNr;
        JavaCompat.ForEach(
            this.resolvedXrefTrailer.xrefTable,
            (key, value) => {
                if (value == cmpVal) {
                    refObjNrs.Add(key.Number);
                }
            }
        );
        return refObjNrs;
    }

    protected internal virtual void Reset() {
        foreach (var trailerObj in this.bytePosToXrefMap.Values) {
            trailerObj.Reset();
        }
        this.curXrefTrailerObj = null;
        this.resolvedXrefTrailer = null;
    }
}
