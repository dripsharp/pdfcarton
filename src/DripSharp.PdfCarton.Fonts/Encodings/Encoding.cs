// Mechanically translated from: org/apache/fontbox/encoding/Encoding.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Encodings;

public abstract class Encoding {
    readonly IDictionary<int, string> codeToName = JavaCompat.NewJavaDictionary<int, string>(250);

    readonly IDictionary<string, int> nameToCode = JavaCompat.NewJavaDictionary<string, int>(250);

    protected internal virtual void AddCharacterEncoding(int code, string name) {
        this.codeToName[code] = name;
        this.nameToCode[name] = code;
    }

    public virtual int? GetCode(string name) {
        return JavaCompat.MapGetNullable(this.nameToCode, name);
    }

    public virtual string GetName(int code) {
        var name = JavaCompat.MapGet(this.codeToName, code);
        if (name != null) {
            return name;
        }
        return ".notdef";
    }

    public virtual IDictionary<int, string> CodeToNameMap =>
        JavaCompat.UnmodifiableMap(JavaCompat.CastDictionary<int, string>(this.codeToName));

    public Encoding() { }
}
