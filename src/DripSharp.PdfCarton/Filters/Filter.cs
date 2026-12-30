// Mechanically translated from: org/apache/pdfbox/filter/Filter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Filters;

public abstract class Filter {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(Filter));

    public const string SyspropDeflatelevel = "org.apache.pdfbox.filter.deflatelevel";

    public const string SyspropCcittfaxMaxbytes = "org.apache.pdfbox.filter.ccittmaxbytes";

    protected internal Filter() { }

    public abstract DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index
    );

    public virtual DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index,
        DecodeOptions options
    ) {
        return Decode(encoded, decoded, parameters, index);
    }

    public void Encode(Stream input, Stream encoded, COSDictionary parameters, int index) {
        Encode(input, encoded, parameters.AsUnmodifiableDictionary());
    }

    public abstract void Encode(Stream input, Stream encoded, COSDictionary parameters);

    protected internal virtual COSDictionary GetDecodeParams(COSDictionary dictionary, int index) {
        var filter = dictionary.GetDictionaryObject(COSName.F, COSName.Filter);
        var obj = dictionary.GetDictionaryObject(COSName.Dp, COSName.DecodeParms);
        if (filter is COSName && obj is COSDictionary) {
            return (COSDictionary)obj;
        } else {
            if (filter is COSArray && obj is COSArray) {
                var array = (COSArray)obj;
                if (index < array.Count) {
                    var objAtIndex = array.GetObject(index);
                    if (objAtIndex is COSDictionary) {
                        return (COSDictionary)objAtIndex;
                    }
                }
            } else {
                if (obj != null && !(filter is COSArray || obj is COSArray)) {
                    LOG.LogError(
                        "Expected DecodeParams to be an Array or Dictionary but found {Type}",
                        JavaCompat.ClassName(
                            ((object)obj).GetType(),
                            "DripSharp.PdfCarton",
                            "org.apache.pdfbox"
                        )
                    );
                }
            }
        }
        return new COSDictionary();
    }

    internal static ImageReader FindImageReader(string formatName, string errorCause) {
        var readers = ImageIO.GetImageReadersByFormatName(formatName);
        while (readers.HasNext) {
            var reader = readers.Next();
            if (reader != null) {
                return reader;
            }
        }
        throw new MissingImageReaderException($"Cannot read {formatName} image: {errorCause}");
    }

    internal static ImageReader FindRasterReader(string formatName, string errorCause) {
        var readers = ImageIO.GetImageReadersByFormatName(formatName);
        while (readers.HasNext) {
            var reader = readers.Next();
            if (reader != null) {
                if (reader.CanReadRaster) {
                    return reader;
                }
                reader.Dispose();
            }
        }
        throw new MissingImageReaderException($"Cannot read {formatName} image: {errorCause}");
    }

    public static int GetCompressionLevel() {
        int compressionLevel = JavaDeflater.DEFAULT_COMPRESSION;
        try {
            compressionLevel =
                JavaCompat.ParseInt(JavaCompat.GetProperty(SyspropDeflatelevel, "-1"), 10);
        } catch (JavaNumberFormatException ex) {
            LOG.LogWarning(ex, "{Message}", ex.Message);
        }
        return Math.Max(-1, Math.Min(JavaDeflater.BEST_COMPRESSION, compressionLevel));
    }

    public static IRandomAccessRead Decode(
        Stream encoded,
        IList<Filter> filterList,
        COSDictionary parameters,
        DecodeOptions options,
        IList<DecodeResult> results
    ) {
        return Decode(encoded, filterList, parameters, options, results, 0);
    }

    /// <summary>Decodes an image, whose samples may need imageBytes more than other data.</summary>
    internal static IRandomAccessRead Decode(
        Stream encoded,
        IList<Filter> filterList,
        COSDictionary parameters,
        DecodeOptions options,
        IList<DecodeResult> results,
        long imageBytes
    ) {
        // A filter may read a second stream, which is decoded here too.
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var encodedLength = DecodeLimit.EncodedLength(encoded);
        var length = parameters.GetLong(COSName.Length, RandomAccessReadBuffer.DefaultChunkSize4kb);
        if (filterList.Count == 0) {
            throw new ArgumentException("Empty filterList");
        }
        if (filterList.Count > 1) {
            ISet<Filter> filterSet = new HashSet<Filter>(filterList);
            if (filterSet.Count != filterList.Count) {
                IList<Filter> reducedFilterList = new List<Filter>();
                foreach (var filter in filterList) {
                    if (!reducedFilterList.Contains(filter)) {
                        reducedFilterList.Add(filter);
                    }
                }
                filterList = reducedFilterList;
                LOG.LogWarning("Removed duplicated filter entries");
            }
        }
        var input = encoded;
        RandomAccessReadWriteBuffer randomAccessWriteBuffer = null;
        Stream output = null;
        for (int i = 0; i < filterList.Count; i++) {
            if (i > 0) {
                randomAccessWriteBuffer.Seek(0);
                input = new RandomAccessInputStream(randomAccessWriteBuffer);
                length = randomAccessWriteBuffer.Length;
            }
            if (length <= 0 || length >= RandomAccessReadBuffer.DefaultChunkSize4kb / 4) {
                length = RandomAccessReadBuffer.DefaultChunkSize4kb;
            } else {
                length = length * 4;
            }
            randomAccessWriteBuffer = new RandomAccessReadWriteBuffer((int)length);
            output = DecodeLimit.Limit(
                new RandomAccessOutputStream(randomAccessWriteBuffer),
                encodedLength,
                imageBytes
            );
            try {
                var result = filterList[i].Decode(input, output, parameters, i, options);
                if (results != null) {
                    results.Add(result);
                }
            } finally {
                IOUtils.CloseQuietly(input);
            }
        }
        randomAccessWriteBuffer.Seek(0);
        return randomAccessWriteBuffer;
    }
}
