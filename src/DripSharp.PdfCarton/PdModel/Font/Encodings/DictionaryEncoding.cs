// Mechanically translated from: org/apache/pdfbox/pdmodel/font/encoding/DictionaryEncoding.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font.Encodings;

public class DictionaryEncoding : Encoding {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(DictionaryEncoding));

    readonly COSDictionary encoding = null;

    readonly Encoding baseEncoding = null;

    readonly IDictionary<int, string> differences;

    public DictionaryEncoding(COSName baseEncoding, COSArray differences) {
        this.differences = JavaCompat.NewJavaDictionary<int, string>();

        this.encoding = new COSDictionary();
        this.encoding.SetItem(COSName.Name, COSName.Encoding);
        this.encoding.SetItem(COSName.Differences, differences);
        if (baseEncoding != COSName.StandardEncoding) {
            this.encoding.SetItem(COSName.BaseEncoding, baseEncoding);
            this.baseEncoding = Encoding.GetInstance(baseEncoding);
        } else {
            this.baseEncoding = Encoding.GetInstance(baseEncoding);
        }
        if (this.baseEncoding == null) {
            throw new ArgumentException($"Invalid encoding: {baseEncoding}");
        }
        JavaCompat.MapPutAll(
            base.CodeToName,
            JavaCompat.CastDictionary<int, string>(this.baseEncoding.CodeToName)
        );
        JavaCompat.MapPutAll(
            base.Inverted,
            JavaCompat.CastDictionary<string, int>(this.baseEncoding.Inverted)
        );
        ApplyDifferences();
    }

    public DictionaryEncoding(COSDictionary fontEncoding) {
        this.differences = JavaCompat.NewJavaDictionary<int, string>();

        this.encoding = fontEncoding;
        var name = this.encoding.GetCOSName(COSName.BaseEncoding);
        if (name != null) {
            this.baseEncoding = Encoding.GetInstance(name);
            if (this.baseEncoding != null) {
                LOG.LogWarning("/BaseEncoding in type 3 font");
                JavaCompat.MapPutAll(
                    base.CodeToName,
                    JavaCompat.CastDictionary<int, string>(this.baseEncoding.CodeToName)
                );
                JavaCompat.MapPutAll(
                    base.Inverted,
                    JavaCompat.CastDictionary<string, int>(this.baseEncoding.Inverted)
                );
            }
        } else {
            this.baseEncoding = null;
        }
        ApplyDifferences();
    }

    public DictionaryEncoding(COSDictionary fontEncoding, bool isNonSymbolic, Encoding builtIn) {
        this.differences = JavaCompat.NewJavaDictionary<int, string>();

        this.encoding = fontEncoding;
        Encoding @base = null;
        var hasBaseEncoding = this.encoding.ContainsKey(COSName.BaseEncoding);
        if (hasBaseEncoding) {
            var name = this.encoding.GetCOSName(COSName.BaseEncoding);
            @base = Encoding.GetInstance(name);
        }
        if (@base == null) {
            if (isNonSymbolic) {
                @base = StandardEncoding.Instance;
            } else {
                if (builtIn != null) {
                    @base = builtIn;
                } else {
                    throw new ArgumentException("Symbolic fonts must have a built-in encoding");
                }
            }
        }
        this.baseEncoding = @base;
        JavaCompat.MapPutAll(
            base.CodeToName,
            JavaCompat.CastDictionary<int, string>(this.baseEncoding.CodeToName)
        );
        JavaCompat.MapPutAll(
            base.Inverted,
            JavaCompat.CastDictionary<string, int>(this.baseEncoding.Inverted)
        );
        ApplyDifferences();
    }

    void ApplyDifferences() {
        var diffArray = this.encoding.GetCOSArray(COSName.Differences);
        if (diffArray == null) {
            return;
        }
        int currentIndex = -1;
        for (int i = 0; i < diffArray.Count; i++) {
            var next = diffArray.GetObject(i);
            if (next is COSNumber) {
                currentIndex = ((COSNumber)next).IntValue;
            } else {
                if (next is COSName) {
                    var name = (COSName)next;
                    Overwrite(currentIndex, name.Value);
                    this.differences[currentIndex] = name.Value;
                    currentIndex++;
                }
            }
        }
    }

    public virtual Encoding BaseEncoding => this.baseEncoding;

    public virtual IDictionary<int, string> Differences => this.differences;

    public override COSBase COSObject => this.encoding;

    public override string EncodingName {
        get {
            if (this.baseEncoding == null) {
                return "differences";
            }
            return $"{this.baseEncoding.EncodingName} with differences";
        }
    }
}
