// Mechanically translated from: org/apache/pdfbox/pdmodel/font/encoding/Encoding.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font.Encodings;

public abstract class Encoding : ICOSObjectable {
    protected internal const int CharCode = 0;

    protected internal const int CharName = 1;

    public static Encoding GetInstance(COSName name) {
        if (COSName.StandardEncoding.Equals(name)) {
            return StandardEncoding.Instance;
        } else {
            if (COSName.WinAnsiEncoding.Equals(name)) {
                return WinAnsiEncoding.Instance;
            } else {
                if (COSName.MacRomanEncoding.Equals(name)) {
                    return MacRomanEncoding.Instance;
                } else {
                    if (COSName.MacExpertEncoding.Equals(name)) {
                        return MacExpertEncoding.Instance;
                    } else {
                        return null;
                    }
                }
            }
        }
    }

    protected internal readonly IDictionary<int, string> CodeToName =
        JavaCompat.NewJavaDictionary<int, string>(250);

    protected internal readonly IDictionary<string, int> Inverted =
        JavaCompat.NewJavaDictionary<string, int>(250);

    public virtual IDictionary<int, string> CodeToNameMap =>
        JavaCompat.UnmodifiableMap(JavaCompat.CastDictionary<int, string>(this.CodeToName));

    public virtual IDictionary<string, int> NameToCodeMap =>
        JavaCompat.UnmodifiableMap(JavaCompat.CastDictionary<string, int>(this.Inverted));

    protected internal virtual void Add(int code, string name) {
        this.CodeToName[code] = name;
        JavaCompat.MapPutIfAbsent(this.Inverted, name, code);
    }

    protected internal virtual void Overwrite(int code, string name) {
        var oldName = JavaCompat.MapGet(this.CodeToName, code);
        if (oldName != null) {
            var oldCode = JavaCompat.MapGetNullable(this.Inverted, oldName);
            if (oldCode != null && oldCode.Value == code) {
                JavaCompat.MapRemove(this.Inverted, oldName);
            }
        }
        this.Inverted[name] = code;
        this.CodeToName[code] = name;
    }

    public virtual bool Contains(string name) {
        return JavaCompat.MapContainsKey(this.Inverted, name);
    }

    public virtual bool Contains(int code) {
        return this.CodeToName.ContainsKey(code);
    }

    public virtual string GetName(int code) {
        return JavaCompat.MapGetOrDefault(this.CodeToName, code, ".notdef");
    }

    public abstract string EncodingName { get; }

    public abstract COSBase COSObject { get; }

    public Encoding() { }
}
