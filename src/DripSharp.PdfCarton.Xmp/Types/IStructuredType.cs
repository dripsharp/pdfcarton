// Mechanically translated from: org/apache/xmpbox/type/StructuredType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Xmp.Types;

public interface IStructuredType {
    public string @Namespace();

    public string PreferredPrefix { get; }
}

[AttributeUsage(
    AttributeTargets.Class
        | AttributeTargets.Interface
        | AttributeTargets.Struct
        | AttributeTargets.Enum
        | AttributeTargets.Delegate,
    AllowMultiple = false,
    Inherited = false
)]
sealed class StructuredTypeAttribute : System.Attribute, IStructuredType {
    readonly string __namespace;
    readonly string __preferedPrefix;

    public StructuredTypeAttribute(string @namespace, string preferedPrefix) {
        this.__namespace = @namespace;
        this.__preferedPrefix = preferedPrefix;
    }

    public string @Namespace() {
        return this.__namespace;
    }

    public string PreferredPrefix => this.__preferedPrefix;
}
