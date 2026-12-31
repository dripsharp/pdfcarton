// Mechanically translated from: org/apache/pdfbox/cos/COSStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Cos;

public class COSStream : COSDictionary, IDisposable {
    IRandomAccess randomAccess = null;

    IRandomAccessStreamCache streamCache = null;

    bool closeStreamCache;

    bool isWriting = default;

    RandomAccessReadView randomAccessReadView = null;

    // For the data in randomAccessReadView. Null if it is not encrypted.
    StreamDecryption decryption = null;

    static readonly ILogger LOG = PdfCartonLogger.For(typeof(COSStream));

    public COSStream() : this((IRandomAccessStreamCache)null) { }

    public COSStream(IRandomAccessStreamCache streamCache) {
        this.closeStreamCache = false;

        SetInt(COSName.Length, 0);
        this.streamCache = streamCache;
    }

    public COSStream(
        IRandomAccessStreamCache streamCache,
        RandomAccessReadView randomAccessReadView
    )
        : this(streamCache) {
        this.randomAccessReadView = randomAccessReadView;
        SetInt(COSName.Length, (int)randomAccessReadView.Length);
    }

    void CheckClosed() {
        if (this.randomAccess != null && this.randomAccess.IsClosed) {
            throw new IOException(
                "COSStream has been closed and cannot be read. Perhaps its enclosing PDDocument has been closed?"
            );
        }
    }

    /// <summary>
    /// Has the data decrypted each time it is read. False if that is not possible, because
    /// the data is not in the file or is decrypted already.
    /// </summary>
    internal bool DecryptWhenRead(Func<IRandomAccessRead, StreamDecryption> create) {
        if (this.randomAccess != null || this.randomAccessReadView == null || this.decryption != null) {
            return false;
        }
        this.decryption = create(this.randomAccessReadView);
        SetInt(COSName.Length, (int)this.decryption.Length);
        return true;
    }

    /// <summary>The length of the file that the data is read from, or 0 if it is not.</summary>
    internal long SourceLength => this.randomAccess == null && this.randomAccessReadView != null
        ? this.randomAccessReadView.SourceLength
        : 0;

    /// <summary>The length of the data in the file, as it is there, or 0 if it is not from one.</summary>
    internal long LengthInSource => this.randomAccessReadView?.Length ?? 0;

    /// <summary>
    /// Whether the streams of the file lie inside each other so often that copying this one
    /// too would write far more than the file has. It can still be read.
    /// </summary>
    internal bool OverlapsTooMuch { get; set; }

    /// <summary>Throws if the data is still that of the file and OverlapsTooMuch.</summary>
    internal void CheckCanBeCopied() {
        if (OverlapsTooMuch && this.randomAccess == null) {
            throw new IOException(
                $"Stream {Key} is not copied: the streams of the file lie inside each other and add up to more than {COSParser.MaxStreamBytesPerFileByte} times its length"
            );
        }
    }

    /// <summary>
    /// A stream with the same entries, that reads the data of this one until it gets its own.
    /// Encrypting it leaves this one as it is. It must be disposed before this one changes.
    /// </summary>
    internal COSStream CopyToEncrypt() {
        CheckClosed();
        if (this.isWriting) {
            throw new InvalidOperationException("Cannot read while there is an open stream writer");
        }
        var data = this.randomAccess ?? (IRandomAccessRead)this.randomAccessReadView;
        var copy = new COSStream(StreamCache) {
            randomAccessReadView = new RandomAccessReadView(data, 0, data.Length),
            decryption = this.randomAccess == null ? this.decryption : null,
        };
        // Not with SetItem, which can replace a value. The order of the entries stays the same.
        copy.Items.Clear();
        foreach (var entry in this.Items) {
            copy.Items.Set(entry.Key, entry.Value);
        }
        return copy;
    }

    /// <summary>
    /// Replaces the data that was written to this stream, and returns it. Without any, the stream has
    /// that of the file, if it is from one. The entries stay the same.
    /// </summary>
    internal IRandomAccess ExchangeBuffer(IRandomAccess buffer) {
        var old = this.randomAccess;
        this.randomAccess = buffer;
        return old;
    }

    IRandomAccessStreamCache StreamCache {
        get {
            if (this.streamCache == null) {
                this.streamCache = IOUtils.CreateMemoryOnlyStreamCache()();
                this.closeStreamCache = true;
            }
            return this.streamCache;
        }
    }

    public virtual Stream CreateRawInputStream() {
        CheckClosed();
        if (this.isWriting) {
            throw new InvalidOperationException("Cannot read while there is an open stream writer");
        }
        if (this.randomAccess == null) {
            if (this.randomAccessReadView != null) {
                this.randomAccessReadView.Seek(0);
                var input = new RandomAccessInputStream(this.randomAccessReadView);
                return this.decryption == null ? input : this.decryption.Decrypt(input);
            } else {
                throw new IOException(
                    "Create InputStream called without data being written before to stream."
                );
            }
        } else {
            return new RandomAccessInputStream(this.randomAccess);
        }
    }

    public virtual COSInputStream CreateInputStream() {
        return CreateInputStream(DecodeOptions.Default);
    }

    public virtual COSInputStream CreateInputStream(DecodeOptions options) {
        var input = CreateRawInputStream();
        return COSInputStream.Create(GetFilterList(), this, input, options);
    }

    /// <summary>Decodes an image, whose samples may need more than MaxDecodedStreamBytes.</summary>
    internal COSInputStream CreateImageInputStream(DecodeOptions options) {
        return COSInputStream.Create(
            GetFilterList(),
            this,
            CreateRawInputStream(),
            options,
            DecodeLimit.ImageBytes(this)
        );
    }

    public virtual IRandomAccessRead CreateView() {
        return CreateView((DecodeBudget)null);
    }

    /// <summary>Counts the data, encoded and decoded, towards the budget, if there is one.</summary>
    internal IRandomAccessRead CreateView(DecodeBudget budget) {
        budget?.Use(LengthInSource);
        var filterList = GetFilterList();
        if (filterList.Count == 0) {
            if (this.randomAccess == null
                && this.randomAccessReadView != null
                && this.decryption == null
            ) {
                return new RandomAccessReadView(
                    this.randomAccessReadView,
                    0,
                    this.randomAccessReadView.Length
                );
            } else {
                return new RandomAccessReadBuffer(CreateRawInputStream());
            }
        }
        return Filter.Decode(
            CreateRawInputStream(),
            filterList,
            this,
            DecodeOptions.Default,
            (IList<DecodeResult>)null,
            0,
            budget
        );
    }

    public virtual Stream CreateOutputStream() {
        return CreateOutputStream((COSBase)null);
    }

    public virtual Stream CreateOutputStream(COSBase filters) {
        CheckClosed();
        if (this.isWriting) {
            throw new InvalidOperationException("Cannot have more than one open stream writer.");
        }
        if (filters != null) {
            SetItem(COSName.Filter, filters);
        }
        if (this.randomAccess != null) {
            this.randomAccess.Clear();
        } else {
            this.randomAccess = StreamCache.CreateBuffer();
        }
        Stream randomOut = new RandomAccessOutputStream(this.randomAccess);
        Stream cosOut = new COSOutputStream(GetFilterList(), this, randomOut, StreamCache);
        this.isWriting = true;
        return new Anonymous_237_16(cosOut, this);
    }

    sealed class Anonymous_237_16 : FilterOutputStream {
        readonly COSStream outer;

        public Anonymous_237_16(Stream baseArgument0, COSStream outer) : base(baseArgument0) {
            this.outer = outer;
        }

        public override void Write(byte[] b, int off, int len) {
            @out.Write(b, off, len);
        }

        public override void Dispose() {
            base.Dispose();
            this.outer.SetInt(COSName.Length, (int)this.outer.randomAccess.Length);
            this.outer.isWriting = false;
        }
    }

    public virtual Stream CreateRawOutputStream() {
        CheckClosed();
        if (this.isWriting) {
            throw new InvalidOperationException("Cannot have more than one open stream writer.");
        }
        if (this.randomAccess != null) {
            this.randomAccess.Clear();
        } else {
            this.randomAccess = StreamCache.CreateBuffer();
        }
        Stream @out = new RandomAccessOutputStream(this.randomAccess);
        this.isWriting = true;
        return new Anonymous_274_16(@out, this);
    }

    sealed class Anonymous_274_16 : FilterOutputStream {
        readonly COSStream outer;

        public Anonymous_274_16(Stream baseArgument0, COSStream outer) : base(baseArgument0) {
            this.outer = outer;
        }

        public override void Write(byte[] b, int off, int len) {
            @out.Write(b, off, len);
        }

        public override void Dispose() {
            base.Dispose();
            this.outer.SetInt(COSName.Length, (int)this.outer.randomAccess.Length);
            this.outer.isWriting = false;
        }
    }

    internal IList<Filter> GetFilterList() {
        IList<Filter> filterList;
        var filters = Filters;
        if (filters is COSName) {
            filterList = new List<Filter>(1);
            filterList.Add(FilterFactory.Instance.GetFilter((COSName)filters));
        } else {
            if (filters is COSArray) {
                var filterArray = (COSArray)filters;
                filterList = new List<Filter>(filterArray.Count);
                for (int i = 0; i < filterArray.Count; i++) {
                    var @base = filterArray.Get(i);
                    if (@base is not COSName) {
                        throw new IOException(
                            $"Forbidden type in filter array: {(@base == null
              ? "null" : JavaCompat.ClassName(((object)@base).GetType(),
              "DripSharp.PdfCarton", "org.apache.pdfbox"))}"
                        );
                    }
                    filterList.Add(FilterFactory.Instance.GetFilter((COSName)@base));
                }
            } else {
                filterList = new List<Filter>();
            }
        }
        return filterList;
    }

    public virtual long Length {
        get {
            if (this.isWriting) {
                throw new InvalidOperationException(
                    "There is an open OutputStream associated with this COSStream. It must be closed before querying the length of this COSStream."
                );
            }
            return GetInt(COSName.Length, 0);
        }
    }

    public virtual COSBase Filters => GetDictionaryObject(COSName.Filter);

    public virtual string ToTextString() {
        try {
            using (Stream input = CreateInputStream()) {
                var array = IOUtils.ToByteArray(input);
                var @string = new COSString(array);
                return @string.String;
            }
        } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
            LOG.LogDebug(
                e,
                "An exception occurred trying to get the content - returning empty string instead"
            );
            return "";
        }
    }

    public override void Accept(ICOSVisitor visitor) {
        visitor.VisitFromStream(this);
    }

    public virtual void Dispose() {
        try {
            if (this.closeStreamCache && this.streamCache != null) {
                this.streamCache.Dispose();
                this.streamCache = null;
            }
        } finally {
            try {
                if (this.randomAccess != null) {
                    this.randomAccess.Dispose();
                    this.randomAccess = null;
                }
            } finally {
                if (this.randomAccessReadView != null) {
                    this.randomAccessReadView.Dispose();
                    this.randomAccessReadView = null;
                }
            }
        }
    }

    public virtual bool HasData => this.randomAccess != null || this.randomAccessReadView != null;
}
