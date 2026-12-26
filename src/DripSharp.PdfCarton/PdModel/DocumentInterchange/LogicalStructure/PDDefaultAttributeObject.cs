// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/logicalstructure/PDDefaultAttributeObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

public class PDDefaultAttributeObject : PDAttributeObject {
    public PDDefaultAttributeObject() { }

    public PDDefaultAttributeObject(COSDictionary dictionary) : base(dictionary) { }

    public virtual IList<string> AttributeNames {
        get {
            IList<string> attrNames = new List<string>();
            JavaCompat.ForEach(
                JavaCompat.Map(
                    JavaCompat.StreamFilter(
                        JavaCompat.Stream(COSObject.KeySet()),
                        (key) => !COSName.O.Equals(key)
                    ),
                    (value0) => value0.Value
                ),
                (value0) => { attrNames.Add(value0); }
            );
            return attrNames;
        }
    }

    public virtual COSBase GetAttributeValue(string attrName) {
        return COSObject.GetDictionaryObject(attrName);
    }

    protected internal virtual COSBase GetAttributeValue(string attrName, COSBase defaultValue) {
        var value = COSObject.GetDictionaryObject(attrName);
        if (value == null) {
            return defaultValue;
        }
        return value;
    }

    public virtual void SetAttribute(string attrName, COSBase attrValue) {
        var old = GetAttributeValue(attrName);
        COSObject.SetItem(COSName.GetPDFName(attrName), attrValue);
        PotentiallyNotifyChanged(old, attrValue);
    }

    public override string ToString() {
        var sb = new StringBuilder().Append(base.ToString()).Append(", attributes={");
        var it = JavaCompat.Iterator(AttributeNames);
        while (it.HasNext) {
            var name = it.Next();
            sb.Append(name).Append('=').Append(JavaCompat.StringValueOf(GetAttributeValue(name)));
            if (it.HasNext) {
                sb.Append(", ");
            }
        }
        return sb.Append('}').ToString();
    }
}
