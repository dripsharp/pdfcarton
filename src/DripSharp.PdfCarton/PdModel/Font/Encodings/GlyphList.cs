// Mechanically translated from: org/apache/pdfbox/pdmodel/font/encoding/GlyphList.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font.Encodings;

public sealed class GlyphList {
    static readonly ILogger LOG;

    static readonly GlyphList DEFAULT;

    static readonly GlyphList ZAPF_DINGBATS;

    static GlyphList Load(string filename, int numberOfEntries) {
        var path = $"/org/apache/pdfbox/resources/glyphlist/{filename}";
        try {
            using (var resourceAsStream = JavaCompat.ClassGetResourceAsStream(typeof(GlyphList), path)) {
                if (resourceAsStream == null) {
                    throw new IOException($"GlyphList '{path}' not found");
                }
                return new GlyphList(resourceAsStream, numberOfEntries);
            }
        } catch (IOException e) {
            throw new Exception(null, e);
        }
    }

    public static GlyphList AdobeGlyphList => DEFAULT;

    public static GlyphList ZapfDingbats => ZAPF_DINGBATS;

    readonly IDictionary<string, string> nameToUnicode = null;

    readonly IDictionary<string, string> unicodeToName = null;

    readonly IDictionary<string, string> uniNameToUnicodeCache =
        new ConcurrentDictionary<string, string>();

    public GlyphList(Stream input, int numberOfEntries) {
        this.nameToUnicode = JavaCompat.NewJavaDictionary<string, string>(numberOfEntries);
        this.unicodeToName = JavaCompat.NewJavaDictionary<string, string>(numberOfEntries);
        LoadList(input);
    }

    public GlyphList(GlyphList glyphList, Stream input) {
        this.nameToUnicode = JavaCompat.NewJavaDictionary<string, string>(
            JavaCompat.CastDictionary<string, string>(glyphList.nameToUnicode)
        );
        this.unicodeToName = JavaCompat.NewJavaDictionary<string, string>(
            JavaCompat.CastDictionary<string, string>(glyphList.unicodeToName)
        );
        LoadList(input);
    }

    void LoadList(Stream input) {
        using (TextReader @in = new StreamReader(input, JavaStandardCharsets.ISO88591)) {
            while (JavaCompat.ReaderReady(@in)) {
                var line = @in.ReadLine();
                if (line != null && !line.StartsWith("#", StringComparison.Ordinal)) {
                    var parts = JavaCompat.StringSplit(line, ";", 0);
                    if (parts.Length < 2) {
                        throw new IOException($"Invalid glyph list entry: {line}");
                    }
                    var name = parts[0];
                    var unicodeList = JavaCompat.StringSplit(parts[1], " ", 0);
                    var codePoints = new int[unicodeList.Length];
                    int index = 0;
                    foreach (var hex in unicodeList) {
                        codePoints[index++] = JavaCompat.ParseInt(hex, 16);
                    }
                    var @string = JavaCompat.NewString(codePoints, 0, codePoints.Length);
                    var oldMapping = JavaCompat.MapPut(this.nameToUnicode, name, @string);
                    if (oldMapping != null) {
                        LOG.LogWarning(
                            "duplicate value for {Name} -> {Parts} {NameToUnicode}",
                            name,
                            parts[1],
                            JavaCompat.MapGet(this.nameToUnicode, name)
                        );
                    }
                    var forceOverride = WinAnsiEncoding.Instance.Contains(name)
                        || MacRomanEncoding.Instance.Contains(name)
                        || MacExpertEncoding.Instance.Contains(name)
                        || SymbolEncoding.Instance.Contains(name)
                        || ZapfDingbatsEncoding.Instance.Contains(name);
                    if (forceOverride) {
                        this.unicodeToName[@string] = name;
                    } else {
                        JavaCompat.MapPutIfAbsent(this.unicodeToName, @string, name);
                    }
                }
            }
        }
    }

    public string CodePointToName(int codePoint) {
        var name = JavaCompat.MapGet(
            this.unicodeToName,
            JavaCompat.NewString(new int[] { codePoint }, 0, 1)
        );
        if (name == null) {
            return ".notdef";
        }
        return name;
    }

    public string SequenceToName(string unicodeSequence) {
        var name = JavaCompat.MapGet(this.unicodeToName, unicodeSequence);
        if (name == null) {
            return ".notdef";
        }
        return name;
    }

    public string ToUnicode(string name) {
        if (name == null) {
            return null;
        }
        var unicode = JavaCompat.MapGet(this.nameToUnicode, name);
        if (unicode != null) {
            return unicode;
        }
        unicode = JavaCompat.MapGet(this.uniNameToUnicodeCache, name);
        if (unicode == null) {
            if (JavaCompat.StringIndexOf(name, (int)'.') > 0) {
                unicode = ToUnicode(name.Substring(0, JavaCompat.StringIndexOf(name, (int)'.')));
            } else {
                if ((name.Length == 7 && name.StartsWith("uni", StringComparison.Ordinal))
                    || (name.Length == 5 && name.StartsWith("u", StringComparison.Ordinal))
                ) {
                    int start = name.Length == 7 ? 3 : 1;
                    try {
                        var codePoint = JavaCompat.ParseInt(name.Substring(start), 16);
                        if (codePoint > 55295 && codePoint < 57344) {
                            LOG.LogWarning(
                                "Unicode character name with disallowed code area: {Name}",
                                name
                            );
                        } else {
                            unicode = JavaCompat.StringValueOf((char)codePoint);
                        }
                    } catch (JavaNumberFormatException) {
                        LOG.LogWarning("Not a number in Unicode character name: {Name}", name);
                    }
                }
            }
            if (unicode != null) {
                this.uniNameToUnicodeCache[name] = unicode;
            }
        }
        return unicode;
    }

    static GlyphList() {
        LOG = PdfCartonLogger.For(typeof(GlyphList));
        DEFAULT = Load("glyphlist.txt", 4281);
        ZAPF_DINGBATS = Load("zapfdingbats.txt", 201);
    }
}
