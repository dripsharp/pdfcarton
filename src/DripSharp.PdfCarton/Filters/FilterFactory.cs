// Mechanically translated from: org/apache/pdfbox/filter/FilterFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Filters;

public sealed class FilterFactory {
    public static readonly FilterFactory Instance;

    readonly IDictionary<COSName, Filter> filters = JavaCompat.NewJavaDictionary<COSName, Filter>();

    FilterFactory() {
        Filter flate = new FlateFilter();
        Filter dct = new DCTFilter();
        Filter ccittFax = new CCITTFaxFilter();
        Filter lzw = new LZWFilter();
        Filter asciiHex = new ASCIIHexFilter();
        Filter ascii85 = new ASCII85Filter();
        Filter runLength = new RunLengthDecodeFilter();
        Filter crypt = new CryptFilter();
        Filter jpx = new JPXFilter();
        Filter jbig2 = new JBIG2Filter();
        this.filters[COSName.FlateDecode] = flate;
        this.filters[COSName.FlateDecodeAbbreviation] = flate;
        this.filters[COSName.DctDecode] = dct;
        this.filters[COSName.DctDecodeAbbreviation] = dct;
        this.filters[COSName.CcittfaxDecode] = ccittFax;
        this.filters[COSName.CcittfaxDecodeAbbreviation] = ccittFax;
        this.filters[COSName.LzwDecode] = lzw;
        this.filters[COSName.LzwDecodeAbbreviation] = lzw;
        this.filters[COSName.AsciiHexDecode] = asciiHex;
        this.filters[COSName.AsciiHexDecodeAbbreviation] = asciiHex;
        this.filters[COSName.Ascii85Decode] = ascii85;
        this.filters[COSName.Ascii85DecodeAbbreviation] = ascii85;
        this.filters[COSName.RunLengthDecode] = runLength;
        this.filters[COSName.RunLengthDecodeAbbreviation] = runLength;
        this.filters[COSName.Crypt] = crypt;
        this.filters[COSName.JpxDecode] = jpx;
        this.filters[COSName.Jbig2Decode] = jbig2;
    }

    public Filter GetFilter(string filterName) {
        return GetFilter(COSName.GetPDFName(filterName));
    }

    public Filter GetFilter(COSName filterName) {
        var filter = JavaCompat.MapGet(this.filters, filterName);
        if (filter == null) {
            throw new IOException($"Invalid filter: {filterName}");
        }
        return filter;
    }

    internal ICollection<Filter> AllFilters => this.filters.Values;

    static FilterFactory() {
        Instance = new FilterFactory();
    }
}
