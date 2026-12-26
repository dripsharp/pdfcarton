// Mechanically translated from: org/apache/pdfbox/pdmodel/common/PDStream.java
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
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDStream : ICOSObjectable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDStream));

    readonly COSStream stream = null;

    public PDStream(PDDocument document) {
        this.stream = document.Document.CreateCOSStream();
    }

    public PDStream(COSDocument document) {
        this.stream = document.CreateCOSStream();
    }

    public PDStream(COSStream str) {
        this.stream = str;
    }

    public PDStream(PDDocument doc, Stream input) : this(doc, input, (COSBase)null) { }

    public PDStream(PDDocument doc, Stream input, COSName filter)
        : this(doc, input, (COSBase)filter) { }

    public PDStream(PDDocument doc, Stream input, COSArray filters)
        : this(doc, input, (COSBase)filters) { }

    PDStream(PDDocument doc, Stream input, COSBase filters) {
        this.stream = doc.Document.CreateCOSStream();
        try {
            using (var output = this.stream.CreateOutputStream(filters)) {
                IOUtils.Copy(input, output);
            }
        } finally {
            input.Dispose();
        }
    }

    public virtual COSStream COSObject => this.stream;

    public virtual Stream CreateOutputStream() {
        return this.stream.CreateOutputStream();
    }

    public virtual Stream CreateOutputStream(COSName filter) {
        return this.stream.CreateOutputStream(filter);
    }

    public virtual COSInputStream CreateInputStream() {
        return this.stream.CreateInputStream();
    }

    public virtual COSInputStream CreateInputStream(DecodeOptions options) {
        return this.stream.CreateInputStream(options);
    }

    public virtual Stream CreateInputStream(IList<string> stopFilters) {
        if (stopFilters == null) {
            stopFilters = Array.Empty<string>();
        }
        var @is = this.stream.CreateRawInputStream();
        IList<Filter> someFilters = new List<Filter>();
        var filters = Filters;
        foreach (var nextFilter in filters) {
            if (stopFilters.Contains(nextFilter.Value)) {
                break;
            }
            someFilters.Add(FilterFactory.Instance.GetFilter(nextFilter));
        }
        if (someFilters.Count == 0) {
            return @is;
        }
        var decoded = Filter.Decode(
            @is,
            someFilters,
            COSObject,
            DecodeOptions.Default,
            (IList<DecodeResult>)null
        );
        return new RandomAccessInputStream(decoded);
    }

    public virtual int Length => this.stream.GetInt(COSName.Length, 0);

    public virtual IList<COSName> Filters {
        get {
            var filters = this.stream.Filters;
            if (filters is COSName) {
                return JavaCompat.ListOf((COSName)filters);
            } else {
                if (filters is COSArray) {
                    // The names may be indirect objects, which GetObject resolves.
                    var array = (COSArray)filters;
                    var names = new List<COSName>(array.Count);
                    for (int i = 0; i < array.Count; i++) {
                        if (array.GetObject(i) is COSName name) {
                            names.Add(name);
                        }
                    }
                    return names;
                }
            }
            return Array.Empty<COSName>();
        }
        set => this.stream.SetItem(COSName.Filter, new COSArray(value));
    }

    public virtual IList<object> DecodeParms =>
        InternalGetDecodeParams(COSName.DecodeParms, COSName.Dp);

    public virtual IList<object> FileDecodeParams =>
        InternalGetDecodeParams(COSName.FDecodeParms, (COSName)null);

    IList<object> InternalGetDecodeParams(COSName name1, COSName name2) {
        var dp = this.stream.GetDictionaryObject(name1, name2);
        if (dp is COSDictionary) {
            var map = JavaCompat.CastDictionary<object, object>(
                COSDictionaryMap<object, object>.ConvertBasicTypesToMap((COSDictionary)dp)
            );
            return new COSArrayList<object>(map, dp, this.stream, name1);
        }
        if (dp is COSArray) {
            var array = (COSArray)dp;
            IList<object> actuals = new List<object>(array.Count);
            for (int i = 0; i < array.Count; i++) {
                var @base = array.GetObject(i);
                if (@base is COSDictionary) {
                    actuals.Add(
                        COSDictionaryMap<object, object>.ConvertBasicTypesToMap((COSDictionary)@base)
                    );
                } else {
                    LOG.LogWarning("Expected COSDictionary, got {Base}, ignored", @base);
                }
            }
            return new COSArrayList<object>(actuals, array);
        }
        return null;
    }

    public virtual void SetDecodeParms(IEnumerable<object> decodeParams) {
        this.stream.SetItem(
            COSName.DecodeParms,
            COSArrayList<object>.ConverterToCOSArray(JavaCompat.CastObjects(decodeParams))
        );
    }

    public virtual PDFileSpecification File {
        get {
            var f = this.stream.GetDictionaryObject(COSName.F);
            return PDFileSpecification.CreateFS(f);
        }
        set => this.stream.SetItem(COSName.F, value);
    }

    public virtual IList<string> FileFilters {
        get {
            var filters = this.stream.GetDictionaryObject(COSName.FFilter);
            if (filters is COSName) {
                var name = (COSName)filters;
                return JavaCompat.ListOf(name.Value);
            } else {
                if (filters is COSArray) {
                    return ((COSArray)filters).ToCOSNameStringList();
                }
            }
            return Array.Empty<string>();
        }
        set {
            COSBase obj = COSArray.OfCOSNames(value);
            this.stream.SetItem(COSName.FFilter, obj);
        }
    }

    public virtual void SetFileDecodeParams(IEnumerable<object> decodeParams) {
        this.stream.SetItem(
            COSName.FDecodeParms,
            COSArrayList<object>.ConverterToCOSArray(JavaCompat.CastObjects(decodeParams))
        );
    }

    public virtual byte[] ToByteArray() {
        using (Stream @is = CreateInputStream()) {
            return IOUtils.ToByteArray(@is);
        }
    }

    public virtual PDMetadata Metadata {
        get {
            PDMetadata retval = null;
            var mdStream = this.stream.GetDictionaryObject(COSName.Metadata);
            if (mdStream is COSStream) {
                retval = new PDMetadata((COSStream)mdStream);
            } else {
                if (mdStream is COSNull) { } else {
                    if (mdStream != null) {
                        throw new InvalidOperationException(
                            $"Expected a COSStream but was a {((object)mdStream).GetType().Name}"
                        );
                    }
                }
            }
            return retval;
        }
        set => this.stream.SetItem(COSName.Metadata, value);
    }

    public virtual int DecodedStreamLength {
        get => this.stream.GetInt(COSName.Dl);
        set => this.stream.SetInt(COSName.Dl, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
