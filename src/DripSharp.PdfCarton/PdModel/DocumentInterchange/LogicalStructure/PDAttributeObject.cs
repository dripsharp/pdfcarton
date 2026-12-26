// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/logicalstructure/PDAttributeObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.TaggedPdf;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

public abstract class PDAttributeObject : PDDictionaryWrapper {
    public PDAttributeObject() { }

    public PDAttributeObject(COSDictionary dictionary) : base(dictionary) { }

    public static PDAttributeObject Create(COSDictionary dictionary) {
        var owner = dictionary.GetNameAsString(COSName.O);
        if (owner != null) {
            switch (owner) {
                case var __case_70_22_0
                    when object.Equals(__case_70_22_0, PDUserAttributeObject.OwnerUserProperties):
                    return new PDUserAttributeObject(dictionary);
                case var __case_72_22_0
                    when object.Equals(__case_72_22_0, PDListAttributeObject.OwnerList):
                    return new PDListAttributeObject(dictionary);
                case var __case_74_22_0
                    when object.Equals(__case_74_22_0, PDPrintFieldAttributeObject.OwnerPrintField):
                    return new PDPrintFieldAttributeObject(dictionary);
                case var __case_76_22_0
                    when object.Equals(__case_76_22_0, PDTableAttributeObject.OwnerTable):
                    return new PDTableAttributeObject(dictionary);
                case var __case_78_22_0
                    when object.Equals(__case_78_22_0, PDLayoutAttributeObject.OwnerLayout):
                    return new PDLayoutAttributeObject(dictionary);
                case var __case_80_22_0
                    when object.Equals(__case_80_22_0, PDExportFormatAttributeObject.OwnerXml100):
                case var __case_81_22_0
                    when object.Equals(__case_81_22_0, PDExportFormatAttributeObject.OwnerHtml320):
                case var __case_82_22_0
                    when object.Equals(__case_82_22_0, PDExportFormatAttributeObject.OwnerHtml401):
                case var __case_83_22_0
                    when object.Equals(__case_83_22_0, PDExportFormatAttributeObject.OwnerOeb100):
                case var __case_84_22_0
                    when object.Equals(__case_84_22_0, PDExportFormatAttributeObject.OwnerRtf105):
                case var __case_85_22_0
                    when object.Equals(__case_85_22_0, PDExportFormatAttributeObject.OwnerCss100):
                case var __case_86_22_0
                    when object.Equals(__case_86_22_0, PDExportFormatAttributeObject.OwnerCss200):
                    return new PDExportFormatAttributeObject(dictionary);
                default:
                    break;
            }
        }
        return new PDDefaultAttributeObject(dictionary);
    }

    PDStructureElement structureElement = null;

    protected internal virtual PDStructureElement StructureElement {
        get => this.structureElement;
        set => this.structureElement = value;
    }

    public virtual string Owner {
        get => COSObject.GetNameAsString(COSName.O);
        protected internal set => COSObject.SetName(COSName.O, value);
    }

    public virtual bool IsEmpty => COSObject.Count == 1 && Owner != null;

    protected internal virtual void PotentiallyNotifyChanged(COSBase oldBase, COSBase newBase) {
        if (IsValueChanged(oldBase, newBase)) {
            NotifyChanged();
        }
    }

    bool IsValueChanged(COSBase oldValue, COSBase newValue) {
        if (oldValue == null) {
            return newValue != null;
        }
        return !object.Equals(oldValue, newValue);
    }

    protected internal virtual void NotifyChanged() {
        if (StructureElement != null) {
            StructureElement.AttributeChanged(this);
        }
    }

    public override string ToString() {
        return $"O={Owner}";
    }

    protected internal static string ArrayToString(object[] array) {
        var sj = new JavaStringJoiner(", ", "[", "]");
        foreach (var o in array) {
            sj.add(JavaCompat.StringValueOf(o));
        }
        return sj.toString();
    }

    protected internal static string ArrayToString(float[] array) {
        var sj = new JavaStringJoiner(", ", "[", "]");
        foreach (var f in array) {
            sj.add(JavaCompat.StringValueOf(f));
        }
        return sj.toString();
    }
}
