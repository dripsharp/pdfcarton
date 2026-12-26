// Mechanically translated from: org/apache/fontbox/ttf/TTFSubsetter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public sealed class TTFSubsetter {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(TTFSubsetter));

    static readonly byte[] PAD_BUF = new byte[] { (byte)0, (byte)0, (byte)0, (byte)0 };

    static readonly TimeZoneInfo TIMEZONE_UTC = JavaCompat.GetTimeZone("UTC");

    readonly TrueTypeFont ttf = null;

    readonly ICmapLookup unicodeCmap = null;

    readonly IDictionary<int, int> uniToGID = null;

    readonly IList<string> keepTables = null;

    readonly ISet<int> glyphIds = null;

    readonly ISet<int> invisibleGlyphIds = null;

    string prefix = null;

    bool hasAddedCompoundReferences = default;

    public TTFSubsetter(TrueTypeFont ttf) : this(ttf, (IList<string>)null) { }

    public TTFSubsetter(TrueTypeFont ttf, IList<string> tables) {
        this.ttf = ttf;
        this.keepTables = tables;
        this.uniToGID = new JavaTreeMap<int, int>();
        this.glyphIds = JavaCompat.NewSortedSet<int>();
        this.invisibleGlyphIds = new HashSet<int>();
        this.unicodeCmap = ttf.UnicodeCmapLookup;
        this.glyphIds.Add(0);
    }

    public void SetPrefix(string prefix) {
        this.prefix = prefix;
    }

    public void Add(int unicode) {
        var gid = this.unicodeCmap.GetGlyphId(unicode);
        if (gid != 0) {
            this.uniToGID[unicode] = gid;
            this.glyphIds.Add(gid);
        }
    }

    public void AddAll(ISet<int> unicodeSet) {
        JavaCompat.ForEach(unicodeSet, Add);
    }

    public void ForceInvisible(int unicode) {
        var gid = this.unicodeCmap.GetGlyphId(unicode);
        if (gid != 0) {
            this.invisibleGlyphIds.Add(gid);
        }
    }

    public IDictionary<int, int> GetGIDMap() {
        AddCompoundReferences();
        IDictionary<int, int> newToOld = JavaCompat.NewJavaDictionary<int, int>();
        int newGID = 0;
        foreach (var oldGID in this.glyphIds) {
            newToOld[newGID] = oldGID;
            newGID++;
        }
        return newToOld;
    }

    long WriteFileHeader(JavaDataOutputStream @out, int nTables) {
        @out.writeInt(65536);
        @out.writeShort(nTables);
        var mask = JavaCompat.HighestOneBit(nTables);
        var searchRange = mask * 16;
        @out.writeShort(searchRange);
        var entrySelector = Log2(mask);
        @out.writeShort(entrySelector);
        var last = 16 * nTables - searchRange;
        @out.writeShort(last);
        return 65536L + ToUInt32(nTables, searchRange) + ToUInt32(entrySelector, last);
    }

    long WriteTableHeader(JavaDataOutputStream @out, string tag, long offset, byte[] bytes) {
        long checksum = 0;
        for (int nup = 0, n = bytes.Length; nup < n; nup++) {
            checksum += (bytes[nup] & 255L) << (24 - (nup % 4) * 8);
        }
        checksum &= 4294967295L;
        var tagbytes = JavaCompat.StringGetBytes(tag, JavaStandardCharsets.USASCII);
        @out.write(tagbytes, 0, 4);
        @out.writeInt((int)checksum);
        @out.writeInt((int)offset);
        @out.writeInt(bytes.Length);
        return ToUInt32(tagbytes) + checksum + checksum + offset + bytes.Length;
    }

    void WriteTableBody(Stream os, byte[] bytes) {
        var n = bytes.Length;
        os.Write(bytes, 0, bytes.Length);
        if ((n % 4) != 0) {
            os.Write(PAD_BUF, 0, 4 - (n % 4));
        }
    }

    byte[] BuildHeadTable() {
        var bos = new JavaByteArrayOutputStream(54);
        var @out = new JavaDataOutputStream(bos);
        var h = this.ttf.Header;
        WriteFixed(@out, h.Version);
        WriteFixed(@out, h.FontRevision);
        WriteUint32(@out, 0);
        WriteUint32(@out, h.MagicNumber);
        WriteUint16(@out, h.Flags);
        WriteUint16(@out, h.UnitsPerEm);
        WriteLongDateTime(@out, h.Created);
        WriteLongDateTime(@out, h.Modified);
        WriteSInt16(@out, h.XMin);
        WriteSInt16(@out, h.YMin);
        WriteSInt16(@out, h.XMax);
        WriteSInt16(@out, h.YMax);
        WriteUint16(@out, h.MacStyle);
        WriteUint16(@out, h.LowestRecPPEM);
        WriteSInt16(@out, h.FontDirectionHint);
        WriteSInt16(@out, (short)1);
        WriteSInt16(@out, h.GlyphDataFormat);
        @out.flush();
        return bos.ToArray();
    }

    byte[] BuildHheaTable() {
        var bos = new JavaByteArrayOutputStream(36);
        var @out = new JavaDataOutputStream(bos);
        var h = this.ttf.HorizontalHeader;
        WriteFixed(@out, h.Version);
        WriteSInt16(@out, h.Ascender);
        WriteSInt16(@out, h.Descender);
        WriteSInt16(@out, h.LineGap);
        WriteUint16(@out, h.AdvanceWidthMax);
        WriteSInt16(@out, h.MinLeftSideBearing);
        WriteSInt16(@out, h.MinRightSideBearing);
        WriteSInt16(@out, h.XMaxExtent);
        WriteSInt16(@out, h.CaretSlopeRise);
        WriteSInt16(@out, h.CaretSlopeRun);
        WriteSInt16(@out, h.Reserved1);
        WriteSInt16(@out, h.Reserved2);
        WriteSInt16(@out, h.Reserved3);
        WriteSInt16(@out, h.Reserved4);
        WriteSInt16(@out, h.Reserved5);
        WriteSInt16(@out, h.MetricDataFormat);
        var hmetrics = JavaCompat.SortedSubSet(this.glyphIds, 0, h.NumberOfHMetrics).Count;
        if (JavaCompat.SortedLast(this.glyphIds) >= h.NumberOfHMetrics
            && !this.glyphIds.Contains(h.NumberOfHMetrics - 1)
        ) {
            ++hmetrics;
        }
        WriteUint16(@out, hmetrics);
        @out.flush();
        return bos.ToArray();
    }

    bool ShouldCopyNameRecord(NameRecord nr) {
        return nr.PlatformId == NameRecord.PlatformWindows
            && nr.PlatformEncodingId == NameRecord.EncodingWindowsUnicodeBmp
            && nr.LanguageId == NameRecord.LanguageWindowsEnUs
            && nr.NameId >= 0
            && nr.NameId < 7;
    }

    byte[] BuildNameTable() {
        var bos = new JavaByteArrayOutputStream(512);
        var @out = new JavaDataOutputStream(bos);
        var name = this.ttf.Naming;
        if (name == null || (this.keepTables != null && !this.keepTables.Contains(NamingTable.TableTag))) {
            return null;
        }
        var nameRecords = name.NameRecords;
        var numRecords = (int)
            Enumerable.LongCount(
                JavaCompat.StreamFilter(JavaCompat.Stream(nameRecords), ShouldCopyNameRecord)
            );
        WriteUint16(@out, 0);
        WriteUint16(@out, numRecords);
        WriteUint16(@out, unchecked(2 * 3) + unchecked(2 * 6) * numRecords);
        if (numRecords == 0) {
            return null;
        }
        var names = new byte[numRecords][];
        int j = 0;
        foreach (var nameRecord in nameRecords) {
            if (ShouldCopyNameRecord(nameRecord)) {
                var platform = nameRecord.PlatformId;
                var encoding = nameRecord.PlatformEncodingId;
                var charset = JavaStandardCharsets.ISO88591;
                if (platform == CmapTable.PlatformWindows && encoding == CmapTable.EncodingWinUnicodeBmp) {
                    charset = JavaStandardCharsets.UTF16BE;
                } else {
                    if (platform == 2) {
                        if (encoding == 0) {
                            charset = JavaStandardCharsets.USASCII;
                        } else {
                            if (encoding == 1) {
                                charset = JavaStandardCharsets.UTF16BE;
                            }
                        }
                    }
                }
                var value = nameRecord.String;
                if (nameRecord.NameId == 6 && this.prefix != null) {
                    value = $"{this.prefix}{value}";
                }
                names[j] = JavaCompat.StringGetBytes(value, charset);
                j++;
            }
        }
        int offset = 0;
        j = 0;
        foreach (var nr in nameRecords) {
            if (ShouldCopyNameRecord(nr)) {
                WriteUint16(@out, nr.PlatformId);
                WriteUint16(@out, nr.PlatformEncodingId);
                WriteUint16(@out, nr.LanguageId);
                WriteUint16(@out, nr.NameId);
                WriteUint16(@out, names[j].Length);
                WriteUint16(@out, offset);
                offset += names[j].Length;
                j++;
            }
        }
        for (int i = 0; i < numRecords; i++) {
            @out.Write(names[i]);
        }
        @out.flush();
        return bos.ToArray();
    }

    byte[] BuildMaxpTable() {
        var bos = new JavaByteArrayOutputStream(32);
        var @out = new JavaDataOutputStream(bos);
        var p = this.ttf.MaximumProfile;
        WriteFixed(@out, p.Version);
        WriteUint16(@out, this.glyphIds.Count);
        if (p.Version >= 1.0F) {
            WriteUint16(@out, p.MaxPoints);
            WriteUint16(@out, p.MaxContours);
            WriteUint16(@out, p.MaxCompositePoints);
            WriteUint16(@out, p.MaxCompositeContours);
            WriteUint16(@out, p.MaxZones);
            WriteUint16(@out, p.MaxTwilightPoints);
            WriteUint16(@out, p.MaxStorage);
            WriteUint16(@out, p.MaxFunctionDefs);
            WriteUint16(@out, p.MaxInstructionDefs);
            WriteUint16(@out, p.MaxStackElements);
            WriteUint16(@out, p.MaxSizeOfInstructions);
            WriteUint16(@out, p.MaxComponentElements);
            WriteUint16(@out, p.MaxComponentDepth);
        }
        @out.flush();
        return bos.ToArray();
    }

    byte[] BuildOS2Table() {
        var os2 = this.ttf.OS2Windows;
        if (os2 == null
            || this.uniToGID.Count == 0
            || (this.keepTables != null
                && !this.keepTables.Contains(OS2WindowsMetricsTable.TableTag)
            )
        ) {
            return null;
        }
        var bos = new JavaByteArrayOutputStream(78);
        var @out = new JavaDataOutputStream(bos);
        WriteUint16(@out, os2.Version);
        WriteSInt16(@out, os2.AverageCharWidth);
        WriteUint16(@out, os2.WeightClass);
        WriteUint16(@out, os2.WidthClass);
        WriteSInt16(@out, os2.FsType);
        WriteSInt16(@out, os2.SubscriptXSize);
        WriteSInt16(@out, os2.SubscriptYSize);
        WriteSInt16(@out, os2.SubscriptXOffset);
        WriteSInt16(@out, os2.SubscriptYOffset);
        WriteSInt16(@out, os2.SuperscriptXSize);
        WriteSInt16(@out, os2.SuperscriptYSize);
        WriteSInt16(@out, os2.SuperscriptXOffset);
        WriteSInt16(@out, os2.SuperscriptYOffset);
        WriteSInt16(@out, os2.StrikeoutSize);
        WriteSInt16(@out, os2.StrikeoutPosition);
        WriteSInt16(@out, (short)os2.FamilyClass);
        @out.Write(os2.Panose);
        WriteUint32(@out, 0);
        WriteUint32(@out, 0);
        WriteUint32(@out, 0);
        WriteUint32(@out, 0);
        @out.Write(JavaCompat.StringGetBytes(os2.AchVendId, JavaStandardCharsets.USASCII));
        WriteUint16(@out, os2.FsSelection);
        WriteUint16(@out, JavaCompat.SortedFirstKey(this.uniToGID));
        WriteUint16(@out, JavaCompat.SortedLastKey(this.uniToGID));
        WriteUint16(@out, os2.TypoAscender);
        WriteUint16(@out, os2.TypoDescender);
        WriteUint16(@out, os2.TypoLineGap);
        WriteUint16(@out, os2.WinAscent);
        WriteUint16(@out, os2.WinDescent);
        @out.flush();
        return bos.ToArray();
    }

    byte[] BuildLocaTable(long[] newOffsets) {
        var bos = new JavaByteArrayOutputStream(newOffsets.Length * 4);
        var @out = new JavaDataOutputStream(bos);
        foreach (var offset in newOffsets) {
            WriteUint32(@out, offset);
        }
        @out.flush();
        return bos.ToArray();
    }

    void AddCompoundReferences() {
        if (this.hasAddedCompoundReferences) {
            return;
        }
        this.hasAddedCompoundReferences = true;
        bool hasNested;
        var g = this.ttf.Glyph;
        var offsets = this.ttf.IndexToLocation.Offsets;
        do {
            ISet<int> glyphIdsToAdd = null;
            using (var @is = this.ttf.GetOriginalData()) {
                var isResult = JavaCompat.InputStreamSkip(@is, g.Offset);
                if (JavaCompat.CompareLong(isResult, g.Offset) != 0) {
                    LOG.LogDebug(
                        "Tried skipping {Offset} bytes but skipped only {IsResult} bytes",
                        g.Offset,
                        isResult
                    );
                }
                long lastOff = 0L;
                foreach (var gid in this.glyphIds) {
                    var offset = offsets[gid];
                    var length = offsets[gid + 1] - offset;
                    isResult = JavaCompat.InputStreamSkip(@is, offset - lastOff);
                    if (JavaCompat.CompareLong(isResult, offset - lastOff) != 0) {
                        LOG.LogDebug(
                            "Tried skipping {Value} bytes but skipped only {IsResult} bytes",
                            offset - lastOff,
                            isResult
                        );
                    }
                    var buf = new byte[(int)length];
                    isResult = JavaCompat.InputStreamRead(@is, buf);
                    if (JavaCompat.CompareLong(isResult, length) != 0) {
                        LOG.LogDebug(
                            "Tried reading {Length} bytes but only {IsResult} bytes read",
                            length,
                            isResult
                        );
                    }
                    if (buf.Length >= 2 && (sbyte)buf[0] == -1 && (sbyte)buf[1] == -1) {
                        int off = unchecked(2 * 5);
                        int flags;
                        do {
                            flags = (buf[off] << 8) | buf[off + 1];
                            off += 2;
                            var ogid = (buf[off] << 8) | buf[off + 1];
                            if (!this.glyphIds.Contains(ogid)) {
                                if (glyphIdsToAdd == null) {
                                    glyphIdsToAdd = JavaCompat.NewSortedSet<int>();
                                }
                                glyphIdsToAdd.Add(ogid);
                            }
                            off += 2;
                            if ((flags & (1 << 0)) != 0) {
                                off += unchecked(2 * 2);
                            } else {
                                off += 2;
                            }
                            if ((flags & (1 << 7)) != 0) {
                                off += unchecked(2 * 4);
                            } else {
                                if ((flags & (1 << 6)) != 0) {
                                    off += unchecked(2 * 2);
                                } else {
                                    if ((flags & (1 << 3)) != 0) {
                                        off += 2;
                                    }
                                }
                            }
                        } while ((flags & (1 << 5)) != 0);
                    }
                    lastOff = offsets[gid + 1];
                }
            }
            hasNested = glyphIdsToAdd != null;
            if (hasNested) {
                JavaCompat.AddAll(this.glyphIds, glyphIdsToAdd);
            }
        } while (hasNested);
    }

    byte[] BuildGlyfTable(long[] newOffsets) {
        var bos = new JavaByteArrayOutputStream(512);
        var g = this.ttf.Glyph;
        var offsets = this.ttf.IndexToLocation.Offsets;
        using (var @is = this.ttf.GetOriginalData()) {
            var isResult = JavaCompat.InputStreamSkip(@is, g.Offset);
            if (JavaCompat.CompareLong(isResult, g.Offset) != 0) {
                LOG.LogDebug(
                    "Tried skipping {Offset} bytes but skipped only {IsResult} bytes",
                    g.Offset,
                    isResult
                );
            }
            long lastOff = 0;
            long newOffset = 0;
            int newGid = 0;
            foreach (var gid in this.glyphIds) {
                var offset = offsets[gid];
                var length = offsets[gid + 1] - offset;
                newOffsets[newGid++] = newOffset;
                isResult = JavaCompat.InputStreamSkip(@is, offset - lastOff);
                if (JavaCompat.CompareLong(isResult, offset - lastOff) != 0) {
                    LOG.LogDebug(
                        "Tried skipping {Value} bytes but skipped only {IsResult} bytes",
                        offset - lastOff,
                        isResult
                    );
                }
                if (this.invisibleGlyphIds.Contains(gid)) {
                    lastOff = offset;
                    continue;
                }
                var buf = new byte[(int)length];
                isResult = JavaCompat.InputStreamRead(@is, buf);
                if (JavaCompat.CompareLong(isResult, length) != 0) {
                    LOG.LogDebug(
                        "Tried reading {Length} bytes but only {IsResult} bytes read",
                        length,
                        isResult
                    );
                }
                if (buf.Length >= 2 && (sbyte)buf[0] == -1 && (sbyte)buf[1] == -1) {
                    int off = unchecked(2 * 5);
                    int flags;
                    do {
                        flags = (buf[off] << 8) | buf[off + 1];
                        off += 2;
                        var componentGid = (buf[off] << 8) | buf[off + 1];
                        if (!this.glyphIds.Contains(componentGid)) {
                            throw new IOException(
                                $"Internal error: componentGid {componentGid} not in glyphIds set"
                            );
                        }
                        var newComponentGid = GetNewGlyphId((int?)componentGid);
                        buf[off] = (byte)(newComponentGid >>> 8);
                        buf[off + 1] = (byte)newComponentGid;
                        off += 2;
                        if ((flags & (1 << 0)) != 0) {
                            off += unchecked(2 * 2);
                        } else {
                            off += 2;
                        }
                        if ((flags & (1 << 7)) != 0) {
                            off += unchecked(2 * 4);
                        } else {
                            if ((flags & (1 << 6)) != 0) {
                                off += unchecked(2 * 2);
                            } else {
                                if ((flags & (1 << 3)) != 0) {
                                    off += 2;
                                }
                            }
                        }
                    } while ((flags & (1 << 5)) != 0);
                    if ((flags & 256) == 256) {
                        var numInstr = (buf[off] << 8) | buf[off + 1];
                        off += 2;
                        off += numInstr;
                    }
                    bos.Write(buf, 0, off);
                    newOffset += off;
                } else {
                    if (buf.Length > 0) {
                        bos.Write(buf, 0, buf.Length);
                        newOffset += buf.Length;
                    }
                }
                if ((newOffset % 4) != 0) {
                    var len = 4 - (int)(newOffset % 4);
                    bos.Write(PAD_BUF, 0, len);
                    newOffset += len;
                }
                lastOff = offset + length;
            }
            newOffsets[newGid++] = newOffset;
        }
        return bos.ToArray();
    }

    int GetNewGlyphId(int? oldGid) {
        return JavaCompat.SortedHeadSet(this.glyphIds, oldGid.Value).Count;
    }

    byte[] BuildCmapTable() {
        if (this.ttf.Cmap == null
            || this.uniToGID.Count == 0
            || (this.keepTables != null && !this.keepTables.Contains(CmapTable.TableTag))
        ) {
            return null;
        }
        var bos = new JavaByteArrayOutputStream(64);
        var @out = new JavaDataOutputStream(bos);
        WriteUint16(@out, 0);
        WriteUint16(@out, 1);
        WriteUint16(@out, CmapTable.PlatformWindows);
        WriteUint16(@out, CmapTable.EncodingWinUnicodeBmp);
        WriteUint32(@out, 12);
        var it = JavaCompat.Iterator(JavaCompat.MapEntrySet(this.uniToGID));
        var lastChar = it.Next();
        var prevChar = lastChar;
        var lastGid = GetNewGlyphId((int?)lastChar.Value);
        var startCode = new int[(this.uniToGID.Count + 1)];
        var endCode = new int[startCode.Length];
        var idDelta = new int[startCode.Length];
        int segCount = 0;
        while (it.HasNext) {
            var curChar2Gid = it.Next();
            var curGid = GetNewGlyphId((int?)curChar2Gid.Value);
            if (curChar2Gid.Key > 65535) {
                throw new NotSupportedException("non-BMP Unicode character");
            }
            if (curChar2Gid.Key != prevChar.Key + 1
                || curGid - lastGid != curChar2Gid.Key - lastChar.Key
            ) {
                if (lastGid != 0) {
                    startCode[segCount] = JavaCompat.UnboxObject<int>(lastChar.Key);
                    endCode[segCount] = JavaCompat.UnboxObject<int>(prevChar.Key);
                    idDelta[segCount] = lastGid - lastChar.Key;
                    segCount++;
                } else {
                    if (lastChar.Key != prevChar.Key) {
                        startCode[segCount] = lastChar.Key + 1;
                        endCode[segCount] = JavaCompat.UnboxObject<int>(prevChar.Key);
                        idDelta[segCount] = lastGid - lastChar.Key;
                        segCount++;
                    }
                }
                lastGid = curGid;
                lastChar = curChar2Gid;
            }
            prevChar = curChar2Gid;
        }
        startCode[segCount] = JavaCompat.UnboxObject<int>(lastChar.Key);
        endCode[segCount] = JavaCompat.UnboxObject<int>(prevChar.Key);
        idDelta[segCount] = lastGid - lastChar.Key;
        segCount++;
        startCode[segCount] = 65535;
        endCode[segCount] = 65535;
        idDelta[segCount] = 1;
        segCount++;
        var searchRange = 2 * JavaCompat.NumberIntValue(Math.Pow(2, Log2(segCount)));
        WriteUint16(@out, 4);
        WriteUint16(@out, unchecked(8 * 2) + segCount * 4 * 2);
        WriteUint16(@out, 0);
        WriteUint16(@out, segCount * 2);
        WriteUint16(@out, searchRange);
        WriteUint16(@out, Log2(searchRange / 2));
        WriteUint16(@out, 2 * segCount - searchRange);
        for (int i = 0; i < segCount; i++) {
            WriteUint16(@out, endCode[i]);
        }
        WriteUint16(@out, 0);
        for (int i = 0; i < segCount; i++) {
            WriteUint16(@out, startCode[i]);
        }
        for (int i = 0; i < segCount; i++) {
            WriteUint16(@out, idDelta[i]);
        }
        for (int i = 0; i < segCount; i++) {
            WriteUint16(@out, 0);
        }
        return bos.ToArray();
    }

    byte[] BuildPostTable() {
        var post = this.ttf.PostScript;
        if (post == null
            || post.GlyphNames == null
            || (this.keepTables != null && !this.keepTables.Contains(PostScriptTable.TableTag))
        ) {
            return null;
        }
        var bos = new JavaByteArrayOutputStream(64);
        var @out = new JavaDataOutputStream(bos);
        WriteFixed(@out, 2.0D);
        WriteFixed(@out, post.ItalicAngle);
        WriteSInt16(@out, post.UnderlinePosition);
        WriteSInt16(@out, post.UnderlineThickness);
        WriteUint32(@out, post.IsFixedPitch);
        WriteUint32(@out, post.MinMemType42);
        WriteUint32(@out, post.MaxMemType42);
        WriteUint32(@out, post.MinMemType1);
        WriteUint32(@out, post.MaxMemType1);
        WriteUint16(@out, this.glyphIds.Count);
        IDictionary<string, int> names = new JavaLinkedHashMap<string, int>();
        foreach (var gid in this.glyphIds) {
            var name = post.GetName(gid);
            var macId = WGL4Names.GetGlyphIndex(name);
            if (macId != null) {
                WriteUint16(@out, macId.Value);
            } else {
                var ordinal = JavaCompat.ComputeIfAbsent(names, name, (dummy) => names.Count);
                WriteUint16(@out, 258 + ordinal);
            }
        }
        foreach (var name in JavaCompat.MapKeySet(names)) {
            var buf = JavaCompat.StringGetBytes(name, JavaStandardCharsets.USASCII);
            WriteUint8(@out, buf.Length);
            @out.Write(buf);
        }
        @out.flush();
        return bos.ToArray();
    }

    byte[] BuildHmtxTable() {
        var bos = new JavaByteArrayOutputStream();
        var h = this.ttf.HorizontalHeader;
        var hm = this.ttf.HorizontalMetrics;
        var @is = this.ttf.GetOriginalData();
        var lastgid = h.NumberOfHMetrics - 1;
        var needLastGidWidth =
            JavaCompat.SortedLast(this.glyphIds) > lastgid && !this.glyphIds.Contains(lastgid);
        try {
            var isResult = JavaCompat.InputStreamSkip(@is, hm.Offset);
            if (JavaCompat.CompareLong(isResult, hm.Offset) != 0) {
                LOG.LogDebug(
                    "Tried skipping {Offset} bytes but only {IsResult} bytes skipped",
                    hm.Offset,
                    isResult
                );
            }
            long lastOffset = 0;
            foreach (var gid in this.glyphIds) {
                long offset;
                if (gid <= lastgid) {
                    if (this.invisibleGlyphIds.Contains(gid)) {
                        bos.Write(PAD_BUF, 0, 4);
                    } else {
                        offset = gid * 4L;
                        lastOffset = CopyBytes(@is, bos, offset, lastOffset, 4);
                    }
                } else {
                    if (needLastGidWidth) {
                        needLastGidWidth = false;
                        offset = lastgid * 4L;
                        lastOffset = CopyBytes(@is, bos, offset, lastOffset, 2);
                    }
                    offset = h.NumberOfHMetrics * 4L + (gid - h.NumberOfHMetrics) * 2L;
                    lastOffset = CopyBytes(@is, bos, offset, lastOffset, 2);
                }
            }
            return bos.ToArray();
        } finally {
            @is.Dispose();
        }
    }

    long CopyBytes(Stream @is, Stream os, long newOffset, long lastOffset, int count) {
        var nskip = newOffset - lastOffset;
        if (nskip != JavaCompat.InputStreamSkip(@is, nskip)) {
            throw new EndOfStreamException("Unexpected EOF exception parsing glyphId of hmtx table.");
        }
        var buf = new byte[count];
        if (count != JavaCompat.InputStreamRead(@is, buf, 0, count)) {
            throw new EndOfStreamException("Unexpected EOF exception parsing glyphId of hmtx table.");
        }
        os.Write(buf, 0, count);
        return newOffset + count;
    }

    public void WriteToStream(Stream os) {
        if (this.glyphIds.Count == 0 && this.uniToGID.Count == 0) {
            LOG.LogInformation("font subset is empty");
        }
        AddCompoundReferences();
        using (var @out = new JavaDataOutputStream(os)) {
            var newLoca = new long[(this.glyphIds.Count + 1)];
            var head = BuildHeadTable();
            var hhea = BuildHheaTable();
            var maxp = BuildMaxpTable();
            var name = BuildNameTable();
            var os2 = BuildOS2Table();
            var glyf = BuildGlyfTable(newLoca);
            var loca = BuildLocaTable(newLoca);
            var cmap = BuildCmapTable();
            var hmtx = BuildHmtxTable();
            var post = BuildPostTable();
            IDictionary<string, byte[]> tables = new JavaTreeMap<string, byte[]>();
            if (os2 != null) {
                tables[OS2WindowsMetricsTable.TableTag] = os2;
            }
            if (cmap != null) {
                tables[CmapTable.TableTag] = cmap;
            }
            tables[GlyphTable.TableTag] = glyf;
            tables[HeaderTable.TableTag] = head;
            tables[HorizontalHeaderTable.TableTag] = hhea;
            tables[HorizontalMetricsTable.TableTag] = hmtx;
            tables[IndexToLocationTable.TableTag] = loca;
            tables[MaximumProfileTable.TableTag] = maxp;
            if (name != null) {
                tables[NamingTable.TableTag] = name;
            }
            if (post != null) {
                tables[PostScriptTable.TableTag] = post;
            }
            foreach (var entry in JavaCompat.MapEntrySet(this.ttf.TableMap)) {
                var tag = entry.Key;
                var table = entry.Value;
                if (!JavaCompat.MapContainsKey(tables, tag)
                    && (this.keepTables == null || this.keepTables.Contains(tag))
                ) {
                    tables[tag] = this.ttf.GetTableBytes(table);
                }
            }
            var checksum = WriteFileHeader(@out, tables.Count);
            var offset = 12L + 16L * tables.Count;
            foreach (var entry in JavaCompat.MapEntrySet(tables)) {
                checksum += WriteTableHeader(@out, entry.Key, offset, entry.Value);
                offset += (entry.Value.Length + 3L) / 4 * 4;
            }
            checksum = 2981146554L - (checksum & 4294967295L);
            head[8] = (byte)(checksum >>> 24);
            head[9] = (byte)(checksum >>> 16);
            head[10] = (byte)(checksum >>> 8);
            head[11] = (byte)checksum;
            foreach (var bytes in tables.Values) {
                WriteTableBody(@out, bytes);
            }
        }
    }

    void WriteFixed(JavaDataOutputStream @out, double f) {
        var ip = Math.Floor(f);
        var fp = (f - ip) * 65536.0D;
        @out.writeShort(JavaCompat.NumberIntValue(ip));
        @out.writeShort(JavaCompat.NumberIntValue(fp));
    }

    void WriteUint32(JavaDataOutputStream @out, long l) {
        @out.writeInt((int)l);
    }

    void WriteUint16(JavaDataOutputStream @out, int i) {
        @out.writeShort(i);
    }

    void WriteSInt16(JavaDataOutputStream @out, short i) {
        @out.writeShort(i);
    }

    void WriteUint8(JavaDataOutputStream @out, int i) {
        @out.writeByte(i);
    }

    void WriteLongDateTime(JavaDataOutputStream @out, DateTimeOffset? calendar) {
        DateTimeOffset? cal = JavaCompat.CalendarInstance(JavaCompat.Clone(TIMEZONE_UTC));
        cal = JavaCompat.CalendarSet(cal, 1904, 0, 1, 0, 0, 0);
        cal = JavaCompat.CalendarSet(cal, 14, 0);
        var millisFor1904 = JavaCompat.CalendarGetTimeInMillis(cal);
        var secondsSince1904 = (JavaCompat.CalendarGetTimeInMillis(calendar) - millisFor1904) / 1000L;
        @out.writeLong(secondsSince1904);
    }

    long ToUInt32(int high, int low) {
        return ((high & 65535L) << 16) | (low & 65535L);
    }

    long ToUInt32(byte[] bytes) {
        return ((((bytes[0] & 255L) << 24) | ((bytes[1] & 255L) << 16)) | ((bytes[2] & 255L) << 8))
            | (bytes[3] & 255L);
    }

    int Log2(int num) {
        return JavaCompat.NumberIntValue(Math.Floor(Math.Log(num) / Math.Log(2)));
    }

    public void AddGlyphIds(ISet<int> allGlyphIds) {
        JavaCompat.AddAll(this.glyphIds, allGlyphIds);
    }
}
