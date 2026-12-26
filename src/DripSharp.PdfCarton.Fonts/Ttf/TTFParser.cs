// Mechanically translated from: org/apache/fontbox/ttf/TTFParser.java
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

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class TTFParser {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(TTFParser));

    bool isEmbedded = false;

    public TTFParser() : this(false) { }

    public TTFParser(bool isEmbedded) {
        this.isEmbedded = isEmbedded;
    }

    public virtual TrueTypeFont Parse(RandomAccessRead randomAccessRead) {
        var dataStream = new RandomAccessReadDataStream(randomAccessRead);
        try {
            return Parse(dataStream);
        } catch (IOException) {
            dataStream.Dispose();
            throw;
        } finally {
            randomAccessRead.Dispose();
        }
    }

    public virtual TrueTypeFont ParseEmbedded(Stream inputStream) {
        this.isEmbedded = true;
        var dataStream = new RandomAccessReadDataStream(inputStream);
        try {
            return Parse(dataStream);
        } catch (IOException) {
            dataStream.Dispose();
            throw;
        } finally {
            inputStream.Dispose();
        }
    }

    public virtual FontHeaders ParseTableHeaders(RandomAccessRead randomAccessRead) {
        using (TTFDataStream dataStream = new RandomAccessReadUnbufferedDataStream(randomAccessRead)) {
            return ParseTableHeaders(dataStream);
        }
    }

    TrueTypeFont CreateFontWithTables(TTFDataStream raf) {
        var font = NewFont(raf);
        font.Version = raf.Read32Fixed();
        var numberOfTables = raf.ReadUnsignedShort();
        var searchRange = raf.ReadUnsignedShort();
        var entrySelector = raf.ReadUnsignedShort();
        var rangeShift = raf.ReadUnsignedShort();
        for (int i = 0; i < numberOfTables; i++) {
            var table = ReadTableDirectory(raf);
            if (table != null) {
                if (table.Offset + table.Length > font.OriginalDataSize) {
                    LOG.LogWarning(
                        "Skip table '{Tag}' which goes past the file size; offset: {Offset}, size: {TableLength}, font size: {OriginalDataSize}",
                        table.Tag,
                        table.Offset,
                        table.Length,
                        font.OriginalDataSize
                    );
                } else {
                    font.AddTable(table);
                }
            }
        }
        return font;
    }

    internal virtual TrueTypeFont Parse(TTFDataStream raf) {
        var font = CreateFontWithTables(raf);
        ParseTables(font);
        return font;
    }

    internal virtual TrueTypeFont NewFont(TTFDataStream raf) {
        return new TrueTypeFont(raf);
    }

    void ParseTables(TrueTypeFont font) {
        foreach (var table in font.Tables) {
            if (!table.Initialized) {
                font.ReadTable(table);
            }
        }
        var hasCFF = JavaCompat.MapContainsKey(font.tables, CFFTable.TableTag);
        var isOTF = font is OpenTypeFont;
        bool isPostScript = isOTF ? ((OpenTypeFont)font).IsPostScript : hasCFF;
        var head = font.Header;
        if (head == null) {
            throw new IOException("'head' table is mandatory");
        }
        var hh = font.HorizontalHeader;
        if (hh == null) {
            throw new IOException("'hhea' table is mandatory");
        }
        var maxp = font.MaximumProfile;
        if (maxp == null) {
            throw new IOException("'maxp' table is mandatory");
        }
        var post = font.PostScript;
        if (post == null && !this.isEmbedded) {
            throw new IOException("'post' table is mandatory");
        }
        if (!isPostScript) {
            if (font.IndexToLocation == null) {
                throw new IOException("'loca' table is mandatory");
            }
            if (font.Glyph == null) {
                throw new IOException("'glyf' table is mandatory");
            }
        } else {
            if (!isOTF) {
                throw new IOException("True Type fonts using CFF outlines are not supported");
            }
        }
        if (font.Naming == null && !this.isEmbedded) {
            throw new IOException("'name' table is mandatory");
        }
        if (font.HorizontalMetrics == null) {
            throw new IOException("'hmtx' table is mandatory");
        }
        if (!this.isEmbedded && font.Cmap == null) {
            throw new IOException("'cmap' table is mandatory");
        }
    }

    internal virtual FontHeaders ParseTableHeaders(TTFDataStream raf) {
        var outHeaders = new FontHeaders();
        using (var font = CreateFontWithTables(raf)) {
            font.ReadTableHeaders(NamingTable.TableTag, outHeaders);
            font.ReadTableHeaders(HeaderTable.TableTag, outHeaders);
            outHeaders.SetOs2Windows(font.OS2Windows);
            bool isOTFAndPostScript = false;
            if (font is OpenTypeFont && ((OpenTypeFont)font).IsPostScript) {
                if (((OpenTypeFont)font).IsSupportedOTF) {
                    isOTFAndPostScript = true;
                    font.ReadTableHeaders(CFFTable.TableTag, outHeaders);
                } else {
                    outHeaders.Error = "OpenType fonts using CFF2 outlines are not supported";
                    return outHeaders;
                }
            } else {
                if (font is not OpenTypeFont
                    && JavaCompat.MapContainsKey(font.tables, CFFTable.TableTag)
                ) {
                    outHeaders.Error = "True Type fonts using CFF outlines are not supported";
                    return outHeaders;
                } else {
                    var gcid = JavaCompat.MapGet(font.TableMap, "gcid");
                    if (gcid != null && gcid.Length >= FontHeaders.BYTES_GCID) {
                        outHeaders.SetNonOtfGcid142(
                            font.GetTableNBytes(gcid, FontHeaders.BYTES_GCID)
                        );
                    }
                }
            }
            outHeaders.SetIsOTFAndPostScript(isOTFAndPostScript);
            var mandatoryTables = new string[] {
                HeaderTable.TableTag,
                HorizontalHeaderTable.TableTag,
                MaximumProfileTable.TableTag,
                this.isEmbedded ? (string)null : PostScriptTable.TableTag,
                isOTFAndPostScript ? (string)null : IndexToLocationTable.TableTag,
                isOTFAndPostScript ? (string)null : GlyphTable.TableTag,
                this.isEmbedded ? (string)null : NamingTable.TableTag,
                HorizontalMetricsTable.TableTag,
                this.isEmbedded ? (string)null : CmapTable.TableTag,
            };
            foreach (var tag in mandatoryTables) {
                if (tag != null && !JavaCompat.MapContainsKey(font.tables, tag)) {
                    outHeaders.Error = $"'{tag}' table is mandatory";
                    return outHeaders;
                }
            }
        }
        return outHeaders;
    }

    protected internal virtual bool AllowCFF() {
        return false;
    }

    TTFTable ReadTableDirectory(TTFDataStream raf) {
        TTFTable table;
        var tag = raf.ReadString(4);
        switch (tag) {
            case var __case_341_18_0 when object.Equals(__case_341_18_0, CmapTable.TableTag):
                table = new CmapTable();
                break;
            case var __case_344_18_0 when object.Equals(__case_344_18_0, GlyphTable.TableTag):
                table = new GlyphTable();
                break;
            case var __case_347_18_0 when object.Equals(__case_347_18_0, HeaderTable.TableTag):
                table = new HeaderTable();
                break;
            case var __case_350_18_0
                when object.Equals(__case_350_18_0, HorizontalHeaderTable.TableTag):
                table = new HorizontalHeaderTable();
                break;
            case var __case_353_18_0
                when object.Equals(__case_353_18_0, HorizontalMetricsTable.TableTag):
                table = new HorizontalMetricsTable();
                break;
            case var __case_356_18_0
                when object.Equals(__case_356_18_0, IndexToLocationTable.TableTag):
                table = new IndexToLocationTable();
                break;
            case var __case_359_18_0
                when object.Equals(__case_359_18_0, MaximumProfileTable.TableTag):
                table = new MaximumProfileTable();
                break;
            case var __case_362_18_0 when object.Equals(__case_362_18_0, NamingTable.TableTag):
                table = new NamingTable();
                break;
            case var __case_365_18_0
                when object.Equals(__case_365_18_0, OS2WindowsMetricsTable.TableTag):
                table = new OS2WindowsMetricsTable();
                break;
            case var __case_368_18_0 when object.Equals(__case_368_18_0, PostScriptTable.TableTag):
                table = new PostScriptTable();
                break;
            case var __case_371_18_0
                when object.Equals(__case_371_18_0, DigitalSignatureTable.TableTag):
                table = new DigitalSignatureTable();
                break;
            case var __case_374_18_0 when object.Equals(__case_374_18_0, KerningTable.TableTag):
                table = new KerningTable();
                break;
            case var __case_377_18_0
                when object.Equals(__case_377_18_0, VerticalHeaderTable.TableTag):
                table = new VerticalHeaderTable();
                break;
            case var __case_380_18_0
                when object.Equals(__case_380_18_0, VerticalMetricsTable.TableTag):
                table = new VerticalMetricsTable();
                break;
            case var __case_383_18_0
                when object.Equals(__case_383_18_0, VerticalOriginTable.TableTag):
                table = new VerticalOriginTable();
                break;
            case var __case_386_18_0
                when object.Equals(__case_386_18_0, GlyphSubstitutionTable.TableTag):
                table = new GlyphSubstitutionTable();
                break;
            default:
                table = ReadTable(tag);
                break;
        }
        table.Tag = tag;
        table.CheckSum = raf.ReadUnsignedInt();
        table.Offset = raf.ReadUnsignedInt();
        table.Length = raf.ReadUnsignedInt();
        if (table.Length == 0 && tag != GlyphTable.TableTag) {
            return null;
        }
        return table;
    }

    protected internal virtual TTFTable ReadTable(string tag) {
        return new TTFTable();
    }
}
