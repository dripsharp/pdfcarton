// Mechanically translated from: org/apache/pdfbox/pdmodel/font/encoding/BuiltInEncoding.java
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

namespace DripSharp.PdfCarton.PdModel.Font.Encodings;

public class BuiltInEncoding : Encoding {
    public BuiltInEncoding(IDictionary<int, string> codeToName) {
        JavaCompat.ForEach(codeToName, Add);
    }

    public override COSBase COSObject {
        get { throw new NotSupportedException("Built-in encodings cannot be serialized"); }
    }

    public override string EncodingName => "built-in (TTF)";
}
