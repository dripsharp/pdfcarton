// Mechanically translated from: org/apache/xmpbox/type/AbstractSimpleProperty.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

public abstract class AbstractSimpleProperty : AbstractField {
    readonly string @namespace = null;

    readonly string prefix = null;

    readonly object rawValue = null;

    public AbstractSimpleProperty(
        XMPMetadata metadata,
        string namespaceURI,
        string prefix,
        string propertyName,
        object value
    )
        : base(metadata, propertyName) {
        SetValue(value);
        this.@namespace = namespaceURI;
        this.prefix = prefix;
        this.rawValue = value;
    }

    public abstract void SetValue(object value);

    public abstract string StringValue { get; }

    public virtual object Value => __DripSharpCovariantBridgeGetValue();

    public virtual object RawValue => this.rawValue;

    public override string ToString() {
        return $"[{PropertyName}={((object)this).GetType().Name}:{StringValue}]";
    }

    public override string Namespace => this.@namespace;

    public override string Prefix => this.prefix;

    protected abstract object __DripSharpCovariantBridgeGetValue();
}
