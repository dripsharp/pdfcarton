// Mechanically translated from: org/apache/pdfbox/pdmodel/font/FileSystemFontProvider.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DripSharp.PdfCarton.Fonts;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.PdfCarton.Fonts.Util.Autodetect;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font;

sealed class FileSystemFontProvider : FontProvider {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(FileSystemFontProvider));

    static readonly bool SKIP_CHECKSUMS =
        "true" == JavaCompat.GetProperty("pdfbox.fontcache.skipchecksums");

    const string CHECKSUM_PLACEHOLDER = "-";

    // Enough for about 100,000 fonts. The file of a computer with 433 fonts has 51 KB.
    const int MaxDiskCacheBytes = 16_000_000;

    // Only the disk cache uses the checksums, and they take most of the time of a scan.
    readonly bool skipChecksums = SKIP_CHECKSUMS;

    IList<FSFontInfo> fontInfoList;

    readonly FontCache cache = null;

    readonly object cacheCheckLock = new object();

    // The font files that were compared with what the disk cache says about them.
    readonly ISet<string> checkedFiles = new HashSet<string>();

    bool cacheRejected;

    internal class FSFontInfo : FontInfo {
        internal readonly string postScriptName = null;

        internal readonly FontFormat format;

        internal readonly CIDSystemInfo cidSystemInfo = null;

        internal readonly int usWeightClass = default;

        internal readonly int sFamilyClass = default;

        internal readonly int ulCodePageRange1 = default;

        internal readonly int ulCodePageRange2 = default;

        internal readonly int macStyle = default;

        internal readonly PDPanoseClassification panose = null;

        internal readonly JavaFile file = null;

        internal readonly FileSystemFontProvider parent = null;

        internal readonly string hash = null;

        internal readonly long lastModified = default;

        /// <summary>Whether this comes from the disk cache, not from the font file.</summary>
        internal bool FromDiskCache { get; init; }

        internal FSFontInfo(
            JavaFile file,
            FontFormat format,
            string postScriptName,
            CIDSystemInfo cidSystemInfo,
            int usWeightClass,
            int sFamilyClass,
            int ulCodePageRange1,
            int ulCodePageRange2,
            int macStyle,
            byte[] panose,
            FileSystemFontProvider parent,
            string hash,
            long lastModified
        ) {
            this.file = file;
            this.format = format;
            this.postScriptName = postScriptName;
            this.cidSystemInfo = cidSystemInfo;
            this.usWeightClass = usWeightClass;
            this.sFamilyClass = sFamilyClass;
            this.ulCodePageRange1 = ulCodePageRange1;
            this.ulCodePageRange2 = ulCodePageRange2;
            this.macStyle = macStyle;
            this.panose = panose != null && panose.Length >= PDPanoseClassification.Length
                ? new PDPanoseClassification(panose)
                : (PDPanoseClassification)null;
            this.parent = parent;
            this.hash = hash;
            this.lastModified = lastModified;
        }

        public override string PostScriptName => this.postScriptName;

        public override FontFormat Format => this.format;

        public override CIDSystemInfo CIDSystemInfo => this.cidSystemInfo;

        public override IFontBoxFont Font {
            get {
                var cached = this.parent.cache.GetFont(this);
                if (cached != null) {
                    return cached;
                } else {
                    IFontBoxFont font;
                    // Otherwise the font would seem damaged, and the document would keep another one instead.
                    using var suspension = PageBudget.Suspend();
                    switch (this.format) {
                        case FontFormat.Pfb:
                            font = GetType1Font(this.postScriptName, this.file);
                            break;
                        case FontFormat.Ttf:
                            font = GetTrueTypeFont(this.postScriptName, this.file);
                            break;
                        case FontFormat.Otf:
                            font = GetOTFFont(this.postScriptName, this.file);
                            break;
                        default:
                            throw new Exception("can't happen");
                    }
                    if (font != null) {
                        this.parent.cache.AddFont(this, font);
                    }
                    return font;
                }
            }
        }

        public override int FamilyClass => this.sFamilyClass;

        public override int WeightClass => this.usWeightClass;

        public override int CodePageRange1 => this.ulCodePageRange1;

        public override int CodePageRange2 => this.ulCodePageRange2;

        public override int MacStyle => this.macStyle;

        public override PDPanoseClassification Panose => this.panose;

        public override string ToString() {
            return $"{base.ToString()} {JavaCompat.StringValueOf(this.file)} {this.hash} {this.lastModified}";
        }

        internal TrueTypeFont GetTrueTypeFont(string postScriptName, JavaFile file) {
            try {
                var ttf = ReadTrueTypeFont(postScriptName, file);
                if (LOG.IsEnabled(LogLevel.Debug)) {
                    LOG.LogDebug("Loaded {PostScriptName} from {File}", postScriptName, file);
                }
                return ttf;
            } catch (IOException e) {
                LOG.LogWarning(e, "Could not load font file: {File}", file);
            }
            return null;
        }

        internal TrueTypeFont ReadTrueTypeFont(string postScriptName, JavaFile file) {
            if (file.Name.ToLowerInvariant().EndsWith(".ttc", StringComparison.Ordinal)) {
                var ttc = new TrueTypeCollection(file);
                TrueTypeFont ttf;
                try {
                    ttf = ttc.GetFontByName(postScriptName);
                } catch (IOException) {
                    ttc.Dispose();
                    throw;
                }
                if (ttf == null) {
                    ttc.Dispose();
                    throw new IOException(
                        $"Font {postScriptName} not found in {JavaCompat.StringValueOf(file)}"
                    );
                }
                return ttf;
            } else {
                var ttfParser = new TTFParser(false);
                return ttfParser.Parse(new RandomAccessReadBufferedFile(file));
            }
        }

        internal OpenTypeFont GetOTFFont(string postScriptName, JavaFile file) {
            try {
                if (file.Name.ToLowerInvariant().EndsWith(".ttc", StringComparison.Ordinal)) {
                    var ttc = new TrueTypeCollection(file);
                    TrueTypeFont ttf;
                    try {
                        ttf = ttc.GetFontByName(postScriptName);
                    } catch (IOException ex) {
                        LOG.LogError(ex, "{Message}", ex.Message);
                        ttc.Dispose();
                        return null;
                    }
                    if (ttf == null) {
                        ttc.Dispose();
                        throw new IOException(
                            $"Font {postScriptName} not found in {JavaCompat.StringValueOf(file)}"
                        );
                    }
                    return (OpenTypeFont)ttf;
                }
                var parser = new OTFParser(false);
                var otf = parser.Parse(new RandomAccessReadBufferedFile(file));
                if (LOG.IsEnabled(LogLevel.Debug)) {
                    LOG.LogDebug("Loaded {PostScriptName} from {File}", postScriptName, file);
                }
                return otf;
            } catch (IOException e) {
                LOG.LogWarning(e, "Could not load font file: {File}", file);
            }
            return null;
        }

        internal Type1Font GetType1Font(string postScriptName, JavaFile file) {
            try {
                using (var input = JavaCompat.OpenFileInput(file)) {
                    var type1 = Type1Font.CreateWithPFB(input);
                    if (LOG.IsEnabled(LogLevel.Debug)) {
                        LOG.LogDebug("Loaded {PostScriptName} from {File}", postScriptName, file);
                    }
                    return type1;
                }
            } catch (IOException e) {
                LOG.LogWarning(e, "Could not load font file: {File}", file);
            }
            return null;
        }
    }

    FSFontInfo CreateFSIgnored(JavaFile file, FontFormat format, string postScriptName) {
        string hash;
        try {
            hash = this.skipChecksums
                ? CHECKSUM_PLACEHOLDER
                : ComputeHash(JavaCompat.OpenInputStream(JavaCompat.FileToPath(file)));
        } catch (IOException) {
            hash = "";
        }
        return new FSFontInfo(
            file,
            format,
            postScriptName,
            (CIDSystemInfo)null,
            0,
            0,
            0,
            0,
            0,
            (byte[])null,
            (FileSystemFontProvider)null,
            hash,
            JavaCompat.FileLastModified(file)
        );
    }

    internal FileSystemFontProvider(FontCache cache) {
        this.cache = cache;
        this.skipChecksums = SKIP_CHECKSUMS || !PdfCartonSettings.UseFontCache;
        // What is found is kept for all documents, so the time of one page must not cut it short.
        using var suspension = PageBudget.Suspend();
        FindFonts(true);
    }

    /// <summary>Reads only one file, to compare it with the disk cache.</summary>
    FileSystemFontProvider(JavaFile file) {
        this.skipChecksums = true;
        this.fontInfoList = new List<FSFontInfo>();
        ScanFonts(new[] { file });
    }

    /// <summary>
    /// Whether <paramref name="info"/> can be used. Anyone who can write the disk cache can give a font
    /// the name of another one, so the first time a font file is used, it is compared with what the cache
    /// says about it. If they differ, this scans all fonts, replaces the cache and returns false. The
    /// caller then has to look in <see cref="FontInfo"/> again. That happens at most once, because what
    /// a scan finds is not checked.
    /// </summary>
    internal bool Check(FontInfo info) {
        if (info is not FSFontInfo { FromDiskCache: true } cached) {
            return true;
        }
        lock (this.cacheCheckLock) {
            if (this.cacheRejected) {
                return false;
            }
            var path = JavaCompat.FileGetAbsolutePath(cached.file);
            if (!this.checkedFiles.Add(path)) {
                return true;
            }
            using var suspension = PageBudget.Suspend();
            var said = new List<FSFontInfo>();
            foreach (var other in this.fontInfoList) {
                if (JavaCompat.FileGetAbsolutePath(other.file) == path) {
                    said.Add(other);
                }
            }
            if (Describe(said) == Describe(new FileSystemFontProvider(cached.file).fontInfoList)) {
                return true;
            }
            LOG.LogWarning(
                "The font cache is wrong about {FontFile}, will be re-built",
                JavaCompat.FileGetAbsolutePath(cached.file)
            );
            this.cacheRejected = true;
            FindFonts(false);
            return false;
        }
    }

    string Describe(IEnumerable<FSFontInfo> infos) {
        var writer = new StringWriter();
        foreach (var info in infos) {
            WriteFontDescription(writer, info);
            writer.WriteLine();
        }
        return writer.ToString();
    }

    void FindFonts(bool readDiskCache) {
        this.fontInfoList = new List<FSFontInfo>();
        try {
            if (LOG.IsEnabled(LogLevel.Trace)) {
                LOG.LogTrace("Will search the local system for fonts");
            }
            var fontFileFinder = new FontFileFinder();
            var fonts = fontFileFinder.Find();
            IList<JavaFile> files = new List<JavaFile>(fonts.Count);
            foreach (var font in fonts) {
                files.Add(JavaCompat.NewJavaFile(font));
            }
            if (LOG.IsEnabled(LogLevel.Trace)) {
                LOG.LogTrace("Found {Files} fonts on the local system", files.Count);
            }
            if (files.Count > 0) {
                var diskCacheFile = DiskCacheFile;
                var cachedInfos = readDiskCache && diskCacheFile != null
                    ? LoadDiskCache(diskCacheFile, files)
                    : null;
                if (cachedInfos != null && cachedInfos.Count > 0) {
                    JavaCompat.AddAll(this.fontInfoList, cachedInfos);
                } else {
                    LOG.LogInformation("Reading the fonts of the system, this may take a while");
                    ScanFonts(files);
                    if (diskCacheFile != null) {
                        SaveDiskCache(diskCacheFile);
                    }
                    LOG.LogInformation(
                        "Finished reading the fonts of the system, found {FontInfoList} fonts",
                        this.fontInfoList.Count
                    );
                }
            }
        } catch (UnauthorizedAccessException e) {
            LOG.LogError(e, "Error accessing the file system");
        }
    }

    void ScanFonts(IList<JavaFile> files) {
        foreach (var file in files) {
            var filePath = file.ToString().ToLowerInvariant();
            if (filePath.EndsWith(".ttf", StringComparison.Ordinal)
                || filePath.EndsWith(".otf", StringComparison.Ordinal)
            ) {
                AddTrueTypeFont(file);
            } else {
                if (filePath.EndsWith(".ttc", StringComparison.Ordinal)
                    || filePath.EndsWith(".otc", StringComparison.Ordinal)
                ) {
                    AddTrueTypeCollection(file);
                } else {
                    if (filePath.EndsWith(".pfb", StringComparison.Ordinal)) {
                        AddType1Font(file);
                    }
                }
            }
        }
    }

    /// <summary>Null when there is to be no disk cache.</summary>
    JavaFile DiskCacheFile {
        get {
            if (!PdfCartonSettings.UseFontCache) {
                return null;
            }
            var chosen = PdfCartonSettings.FontCacheDirectory;
            if (chosen != null) {
                if (IsBadPath(chosen)) {
                    LOG.LogWarning(
                        "There is no font cache, because {Directory} is not a directory that can be written to",
                        chosen
                    );
                    return null;
                }
                return JavaCompat.NewJavaFile(chosen, ".pdfbox.cache");
            }
            var path = JavaCompat.GetProperty("pdfbox.fontcache");
            if (IsBadPath(path)) {
                path = JavaCompat.GetProperty("user.home");
                if (IsBadPath(path)) {
                    path = JavaCompat.GetProperty("java.io.tmpdir");
                }
            }
            return JavaCompat.NewJavaFile(path, ".pdfbox.cache");
        }
    }

    static bool IsBadPath(string path) {
        return path == null
            || !JavaCompat.FileIsDirectory(JavaCompat.NewJavaFile(path))
            || !JavaCompat.FileCanWrite(JavaCompat.NewJavaFile(path));
    }

    void SaveDiskCache(JavaFile file) {
        try {
            using (TextWriter writer =
                new StreamWriter(JavaCompat.OpenFileOutput(file), JavaStandardCharsets.UTF8)
            ) {
                foreach (var fontInfo in this.fontInfoList) {
                    WriteFontInfo(writer, fontInfo);
                }
            }
        } catch (Exception e) {
            // The fonts are known, so this must not end their only initialization.
            LOG.LogWarning(e, "Could not write to font cache");
            LOG.LogWarning("Installed fonts information will have to be reloaded for each start");
            LOG.LogWarning("You can assign a directory to PdfCartonSettings.FontCacheDirectory");
        }
    }

    // Cache files have the format in capitals, also those written by earlier versions and by PDFBox.
    internal static string ToCacheName(FontFormat format) => format.ToString().ToUpperInvariant();

    internal static FontFormat ParseCacheName(string name) => name switch {
        "TTF" => FontFormat.Ttf,
        "OTF" => FontFormat.Otf,
        "PFB" => FontFormat.Pfb,
        _ => throw new ArgumentException($"There is no font format named '{name}'.", nameof(name)),
    };

    void WriteFontInfo(TextWriter writer, FSFontInfo fontInfo) {
        WriteFontDescription(writer, fontInfo);
        writer.Write("|");
        writer.Write(fontInfo.hash);
        writer.Write("|");
        writer.Write(JavaCompat.StringValueOf(JavaCompat.FileLastModified(fontInfo.file)));
        writer.WriteLine();
    }

    void WriteFontDescription(TextWriter writer, FSFontInfo fontInfo) {
        writer.Write(JavaCompat.StringTrim(fontInfo.postScriptName));
        writer.Write("|");
        writer.Write(ToCacheName(fontInfo.format));
        writer.Write("|");
        if (fontInfo.cidSystemInfo != null) {
            writer.Write(
                $"{fontInfo.cidSystemInfo.Registry}-{fontInfo.cidSystemInfo.Ordering}-{fontInfo.cidSystemInfo.Supplement}"
            );
        }
        writer.Write("|");
        if (fontInfo.usWeightClass > -1) {
            writer.Write(JavaCompat.ToHexString(fontInfo.usWeightClass));
        }
        writer.Write("|");
        if (fontInfo.sFamilyClass > -1) {
            writer.Write(JavaCompat.ToHexString(fontInfo.sFamilyClass));
        }
        writer.Write("|");
        writer.Write(JavaCompat.ToHexString(fontInfo.ulCodePageRange1));
        writer.Write("|");
        writer.Write(JavaCompat.ToHexString(fontInfo.ulCodePageRange2));
        writer.Write("|");
        if (fontInfo.macStyle > -1) {
            writer.Write(JavaCompat.ToHexString(fontInfo.macStyle));
        }
        writer.Write("|");
        if (fontInfo.panose != null) {
            var bytes = fontInfo.panose.GetBytes();
            for (int i = 0; i < 10; i++) {
                var str = JavaCompat.ToHexString((sbyte)bytes[i]);
                if (str.Length == 1) {
                    JavaCompat.WriterWriteCharCode(writer, (int)'0');
                }
                writer.Write(str);
            }
        }
        writer.Write("|");
        writer.Write(JavaCompat.FileGetAbsolutePath(fontInfo.file));
    }

    /// <summary>
    /// The fonts in the disk cache, or null if it has to be built again: it is damaged, or a font file
    /// is new or has changed. Nothing may be thrown because of what is in the file. This runs in the
    /// initializer of a static field, and if that fails, the process can use no system fonts at all.
    /// </summary>
    IList<FSFontInfo> LoadDiskCache(JavaFile diskCacheFile, IList<JavaFile> files) {
        if (!JavaCompat.FileExists(diskCacheFile)) {
            return null;
        }
        try {
            var known = new Dictionary<string, JavaFile>();
            foreach (var file in files) {
                known[JavaCompat.FileGetAbsolutePath(file)] = file;
            }
            var pending = new HashSet<string>(known.Keys);
            var newHashes = new Dictionary<string, string>();
            var results = new List<FSFontInfo>();
            using var reader = new StringReader(ReadDiskCache(diskCacheFile));
            string line;
            while ((line = reader.ReadLine()) != null) {
                var info = ParseFontInfo(line, known, newHashes);
                if (info != null) {
                    results.Add(info);
                    pending.Remove(JavaCompat.FileGetAbsolutePath(info.file));
                }
            }
            if (pending.Count > 0) {
                LOG.LogInformation(
                    "{PendingCount} new font files found, font cache will be re-built",
                    pending.Count
                );
                return null;
            }
            return results;
        } catch (Exception e) {
            LOG.LogWarning(e, "Error loading font cache, will be re-built");
            return null;
        }
    }

    static string ReadDiskCache(JavaFile diskCacheFile) {
        using var input = JavaCompat.OpenFileInput(diskCacheFile);
        using var bytes = new MemoryStream();
        var buffer = new byte[81920];
        int count;
        while ((count = input.Read(buffer, 0, buffer.Length)) > 0) {
            bytes.Write(buffer, 0, count);
            if (bytes.Length > MaxDiskCacheBytes) {
                throw new IOException($"Font cache has more than {MaxDiskCacheBytes} bytes.");
            }
        }
        return JavaStandardCharsets.UTF8.GetString(bytes.GetBuffer(), 0, (int)bytes.Length);
    }

    /// <summary>
    /// Reads a line of the disk cache. Null if its font file was not found on the system, or has changed.
    /// </summary>
    FSFontInfo ParseFontInfo(
        string line,
        IDictionary<string, JavaFile> known,
        IDictionary<string, string> newHashes
    ) {
        var parts = JavaCompat.StringSplit(line, "\\|", 12);
        if (parts.Length < 10) {
            throw new IOException($"Incorrect line '{line}' in font disk cache");
        }
        var format = ParseCacheName(parts[1]);
        CIDSystemInfo cidSystemInfo = null;
        if (parts[2].Length > 0) {
            var ros = JavaCompat.StringSplit(parts[2], "-", 0);
            cidSystemInfo = new CIDSystemInfo(ros[0], ros[1], JavaCompat.ParseInt(ros[2], 10));
        }
        int usWeightClass = parts[3].Length > 0 ? (int)JavaCompat.ParseLong(parts[3], 16) : -1;
        int sFamilyClass = parts[4].Length > 0 ? (int)JavaCompat.ParseLong(parts[4], 16) : -1;
        int ulCodePageRange1 = (int)JavaCompat.ParseLong(parts[5], 16);
        int ulCodePageRange2 = (int)JavaCompat.ParseLong(parts[6], 16);
        int macStyle = parts[7].Length > 0 ? (int)JavaCompat.ParseLong(parts[7], 16) : -1;
        byte[] panose = null;
        if (parts[8].Length > 0) {
            panose = new byte[10];
            for (int i = 0; i < 10; i++) {
                var str = JavaCompat.StringSubstring(parts[8], i * 2, i * 2 + 2);
                panose[i] = (byte)(JavaCompat.ParseInt(str, 16) & 255);
            }
        }
        string hash = "";
        long lastModified = 0;
        if (parts.Length >= 12 && parts[10].Length != 0 && parts[11].Length != 0) {
            hash = parts[10];
            lastModified = JavaCompat.ParseLong(parts[11]);
        }
        // The cache must not decide which files are opened. PDFBox accepts any file that exists.
        var path = JavaCompat.FileGetAbsolutePath(JavaCompat.NewJavaFile(parts[9]));
        if (!known.TryGetValue(path, out var fontFile)) {
            LOG.LogDebug("Font file {FontFile} not found, skipped", path);
            return null;
        }
        var modified = JavaCompat.FileLastModified(fontFile);
        if (modified != lastModified) {
            if (SKIP_CHECKSUMS || hash != HashOnce(fontFile, path, newHashes)) {
                LOG.LogDebug("Font file {FontFile} is different", path);
                return null;
            }
        }
        return new FSFontInfo(
            fontFile,
            format,
            parts[0],
            cidSystemInfo,
            usWeightClass,
            sFamilyClass,
            ulCodePageRange1,
            ulCodePageRange2,
            macStyle,
            panose,
            this,
            hash,
            modified
        ) {
            FromDiskCache = true,
        };
    }

    // Any number of lines can name the same file, which can have many megabytes.
    static string HashOnce(JavaFile file, string path, IDictionary<string, string> hashes) {
        if (!hashes.TryGetValue(path, out var hash)) {
            try {
                hash = ComputeHash(JavaCompat.OpenInputStream(JavaCompat.FileToPath(file)));
            } catch (IOException ex) {
                LOG.LogDebug(ex, "Error reading font file {FontFile}", path);
                hash = "<err>";
            }
            hashes[path] = hash;
        }
        return hash;
    }

    void AddTrueTypeCollection(JavaFile ttcFile) {
        try {
            string hash = this.skipChecksums
                ? CHECKSUM_PLACEHOLDER
                : ComputeHash(JavaCompat.OpenInputStream(JavaCompat.FileToPath(ttcFile)));
            TrueTypeCollection.ProcessAllFontHeaders(
                ttcFile,
                (fontHeaders) => AddTrueTypeFontImpl(fontHeaders, ttcFile, hash)
            );
        } catch (IOException e) {
            LOG.LogWarning(e, "Could not load font file: {TtcFile}", ttcFile);
            this.fontInfoList.Add(CreateFSIgnored(ttcFile, FontFormat.Ttf, "*skipexception*"));
        }
    }

    void AddTrueTypeFont(JavaFile ttfFile) {
        var isOtf = ttfFile.ToString().EndsWith(".otf", StringComparison.OrdinalIgnoreCase);
        try {
            var parser = isOtf ? new OTFParser(false) : new TTFParser(false);
            var headers = parser.ParseTableHeaders(new RandomAccessReadBufferedFile(ttfFile));
            AddTrueTypeFontImpl(
                headers,
                ttfFile,
                this.skipChecksums
                    ? CHECKSUM_PLACEHOLDER
                    : ComputeHash(JavaCompat.OpenInputStream(JavaCompat.FileToPath(ttfFile)))
            );
        } catch (IOException e) {
            LOG.LogWarning(e, "Could not load font file: {TtfFile}", ttfFile);
            this.fontInfoList.Add(
                CreateFSIgnored(ttfFile, isOtf ? FontFormat.Otf : FontFormat.Ttf, "*skipexception*")
            );
        }
    }

    void AddTrueTypeFontImpl(FontHeaders fontHeaders, JavaFile file, string hash) {
        var error = fontHeaders.Error;
        if (error == null) {
            var name = fontHeaders.Name;
            if (name != null && name.Contains("|")) {
                this.fontInfoList.Add(CreateFSIgnored(file, FontFormat.Ttf, "*skippipeinname*"));
                LOG.LogWarning("Skipping font with '|' in name {Name} in file {File}", name, file);
            } else {
                if (name != null) {
                    var macStyle = fontHeaders.HeaderMacStyle;
                    if (macStyle == null) {
                        this.fontInfoList.Add(CreateFSIgnored(file, FontFormat.Ttf, name));
                        return;
                    }
                    int sFamilyClass = -1;
                    int usWeightClass = -1;
                    int ulCodePageRange1 = 0;
                    int ulCodePageRange2 = 0;
                    byte[] panose = null;
                    var os2WindowsMetricsTable = fontHeaders.OS2Windows;
                    if (os2WindowsMetricsTable != null) {
                        sFamilyClass = os2WindowsMetricsTable.FamilyClass;
                        usWeightClass = os2WindowsMetricsTable.WeightClass;
                        ulCodePageRange1 = (int)os2WindowsMetricsTable.CodePageRange1;
                        ulCodePageRange2 = (int)os2WindowsMetricsTable.CodePageRange2;
                        panose = os2WindowsMetricsTable.Panose;
                    }
                    FontFormat format;
                    CIDSystemInfo ros = null;
                    if (fontHeaders.IsOpenTypePostScript) {
                        format = FontFormat.Otf;
                        var registry = fontHeaders.OtfRegistry;
                        var ordering = fontHeaders.OtfOrdering;
                        if (registry != null || ordering != null) {
                            ros = new CIDSystemInfo(registry, ordering, fontHeaders.OtfSupplement);
                        }
                    } else {
                        var bytes = fontHeaders.NonOtfTableGCID142;
                        if (bytes != null) {
                            var reg =
                                JavaCompat.NewString(bytes, 10, 64, JavaStandardCharsets.USASCII);
                            var registryName =
                                reg.Substring(0, JavaCompat.StringIndexOf(reg, (int)'\u0000'));
                            var ord =
                                JavaCompat.NewString(bytes, 76, 64, JavaStandardCharsets.USASCII);
                            var orderName =
                                ord.Substring(0, JavaCompat.StringIndexOf(ord, (int)'\u0000'));
                            var supplementVersion = ((sbyte)bytes[140] << 8) & bytes[141];
                            ros = new CIDSystemInfo(registryName, orderName, supplementVersion);
                        }
                        format = FontFormat.Ttf;
                    }
                    this.fontInfoList.Add(
                        new FSFontInfo(
                            file,
                            format,
                            name,
                            ros,
                            usWeightClass,
                            sFamilyClass,
                            ulCodePageRange1,
                            ulCodePageRange2,
                            macStyle.Value,
                            panose,
                            this,
                            hash,
                            JavaCompat.FileLastModified(file)
                        )
                    );
                    if (LOG.IsEnabled(LogLevel.Trace)) {
                        LOG.LogTrace(
                            "{Format}: '{Name}' / '{FontFamily}' / '{FontSubFamily}'",
                            ToCacheName(format),
                            name,
                            fontHeaders.FontFamily,
                            fontHeaders.FontSubFamily
                        );
                    }
                } else {
                    this.fontInfoList.Add(CreateFSIgnored(file, FontFormat.Ttf, "*skipnoname*"));
                    LOG.LogWarning("Missing 'name' entry for PostScript name in font {File}", file);
                }
            }
        } else {
            this.fontInfoList.Add(CreateFSIgnored(file, FontFormat.Ttf, "*skipexception*"));
            LOG.LogWarning("Could not load font file '{File}': {Error}", file, error);
        }
    }

    void AddType1Font(JavaFile pfbFile) {
        try {
            using (var input = JavaCompat.OpenFileInput(pfbFile)) {
                var type1 = Type1Font.CreateWithPFB(input);
                if (type1.Name == null) {
                    this.fontInfoList.Add(CreateFSIgnored(pfbFile, FontFormat.Pfb, "*skipnoname*"));
                    LOG.LogWarning(
                        "Missing 'name' entry for PostScript name in font {PfbFile}",
                        pfbFile
                    );
                    return;
                }
                if (type1.Name.Contains("|")) {
                    this.fontInfoList.Add(
                        CreateFSIgnored(pfbFile, FontFormat.Pfb, "*skippipeinname*")
                    );
                    LOG.LogWarning(
                        "Skipping font with '|' in name {Name} in file {PfbFile}",
                        type1.Name,
                        pfbFile
                    );
                    return;
                }
                string hash = this.skipChecksums
                    ? CHECKSUM_PLACEHOLDER
                    : ComputeHash(JavaCompat.OpenInputStream(JavaCompat.FileToPath(pfbFile)));
                this.fontInfoList.Add(
                    new FSFontInfo(
                        pfbFile,
                        FontFormat.Pfb,
                        type1.Name,
                        (CIDSystemInfo)null,
                        -1,
                        -1,
                        0,
                        0,
                        -1,
                        (byte[])null,
                        this,
                        hash,
                        JavaCompat.FileLastModified(pfbFile)
                    )
                );
                if (LOG.IsEnabled(LogLevel.Trace)) {
                    LOG.LogTrace(
                        "PFB: '{Name}' / '{FamilyName}' / '{Weight}'",
                        type1.Name,
                        type1.FamilyName,
                        type1.Weight
                    );
                }
            }
        } catch (IOException e) {
            this.fontInfoList.Add(CreateFSIgnored(pfbFile, FontFormat.Pfb, "*skipexception*"));
            LOG.LogWarning(e, "Could not load font file: {PfbFile}", pfbFile);
        }
    }

    public override string ToDebugString() {
        var sb = new StringBuilder();
        foreach (var info in this.fontInfoList) {
            sb.Append(ToCacheName(info.Format));
            sb.Append(": ");
            sb.Append(info.PostScriptName);
            sb.Append(": ");
            sb.Append(info.file.ToString());
            sb.Append('\n');
        }
        return sb.ToString();
    }

    public override IReadOnlyList<FontInfo> FontInfo =>
        JavaCompat.ToReadOnlyList<FontInfo>(this.fontInfoList);

    static string ComputeHash(Stream @is) {
        var crc = new JavaCrc32();
        try {
            var buffer = new byte[4096];
            int readBytes;
            while ((readBytes = JavaCompat.InputStreamRead(@is, buffer)) != -1) {
                crc.Update(buffer, 0, readBytes);
            }
            var hash = crc.GetValue();
            return JavaCompat.ToHexString(hash);
        } finally {
            IOUtils.CloseQuietly(@is);
        }
    }
}
