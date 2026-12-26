// Mechanically translated from: org/apache/xmpbox/type/ArrayProperty.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public class ArrayProperty : AbstractComplexProperty {
    readonly Cardinality arrayType = null;

    readonly string @namespace = null;

    readonly string prefix = null;

    public ArrayProperty(
        XMPMetadata metadata,
        string @namespace,
        string prefix,
        string propertyName,
        Cardinality type
    )
        : base(metadata, propertyName) {
        this.arrayType = type;
        this.@namespace = @namespace;
        this.prefix = prefix;
    }

    public virtual Cardinality ArrayType => this.arrayType;

    public virtual IList<string> ElementsAsString {
        get {
            var allProperties = Container.AllProperties;
            IList<string> retval = new List<string>(allProperties.Count);
            JavaCompat.ForEach(
                allProperties,
                (tmp) => JavaCompat.Add(retval, ((AbstractSimpleProperty)tmp).StringValue)
            );
            return JavaCompat.UnmodifiableList(retval);
        }
    }

    public override string Namespace => this.@namespace;

    public override string Prefix => this.prefix;
}
