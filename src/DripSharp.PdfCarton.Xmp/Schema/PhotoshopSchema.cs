// Mechanically translated from: org/apache/xmpbox/schema/PhotoshopSchema.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Schema;

[StructuredType("http://ns.adobe.com/photoshop/1.0/", "photoshop")]
public class PhotoshopSchema : XMPSchema {
    public PhotoshopSchema(XMPMetadata metadata) : base(metadata) { }

    public PhotoshopSchema(XMPMetadata metadata, string ownPrefix) : base(metadata, ownPrefix) { }

    [PropertyType(XmpType.URI, Cardinality.Simple)]
    public const string AncestoridKey = "AncestorID";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string AuthorsPositionKey = "AuthorsPosition";

    [PropertyType(XmpType.ProperName, Cardinality.Simple)]
    public const string CaptionWriterKey = "CaptionWriter";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string CategoryKey = "Category";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string CityKey = "City";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string ColorModeKey = "ColorMode";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string CountryKey = "Country";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string CreditKey = "Credit";

    [PropertyType(XmpType.Date, Cardinality.Simple)]
    public const string DateCreatedKey = "DateCreated";

    [PropertyType(XmpType.Text, Cardinality.Bag)]
    public const string DocumentAncestorsKey = "DocumentAncestors";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string HeadlineKey = "Headline";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string HistoryKey = "History";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string IccProfileKey = "ICCProfile";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string InstructionsKey = "Instructions";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string SourceKey = "Source";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string StateKey = "State";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string SupplementalCategoriesKey = "SupplementalCategories";

    [PropertyType(XmpType.Layer, Cardinality.Seq)]
    public const string TextLayersKey = "TextLayers";

    ArrayProperty seqLayer = null;

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string TransmissionReferenceKey = "TransmissionReference";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string UrgencyKey = "Urgency";

    public virtual URIType AncestorIDProperty {
        get => GetPropertyAs<URIType>(AncestoridKey, typeof(URIType));
        set => AddProperty(value);
    }

    public virtual string AncestorID {
        get {
            TextType tt = AncestorIDProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (URIType)InstanciateSimple(AncestoridKey, value);
            AncestorIDProperty = tt;
        }
    }

    public virtual TextType AuthorsPositionProperty {
        get => GetPropertyAs<TextType>(AuthorsPositionKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string AuthorsPosition {
        get {
            var tt = AuthorsPositionProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(AuthorsPositionKey, value);
            AuthorsPositionProperty = tt;
        }
    }

    public virtual TextType CaptionWriterProperty =>
        GetPropertyAs<TextType>(CaptionWriterKey, typeof(TextType));

    public virtual string CaptionWriter {
        get {
            var tt = CaptionWriterProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (ProperNameType)InstanciateSimple(CaptionWriterKey, value);
            SetCaptionWriterProperty(tt);
        }
    }

    public virtual void SetCaptionWriterProperty(ProperNameType text) {
        AddProperty(text);
    }

    public virtual TextType CategoryProperty {
        get => GetPropertyAs<TextType>(CategoryKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string Category {
        get {
            var tt = CategoryProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(CategoryKey, value);
            CategoryProperty = tt;
        }
    }

    public virtual TextType CityProperty {
        get => GetPropertyAs<TextType>(CityKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string City {
        get {
            var tt = CityProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(CityKey, value);
            CityProperty = tt;
        }
    }

    public virtual IntegerType ColorModeProperty {
        get => GetPropertyAs<IntegerType>(ColorModeKey, typeof(IntegerType));
        set => AddProperty(value);
    }

    public virtual int? ColorMode {
        get {
            var tt = ColorModeProperty;
            return tt == null ? (int?)null : tt.Value;
        }
    }

    public virtual void SetColorMode(string text) {
        var tt = (IntegerType)InstanciateSimple(ColorModeKey, text);
        ColorModeProperty = tt;
    }

    public virtual TextType CountryProperty {
        get => GetPropertyAs<TextType>(CountryKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string Country {
        get {
            var tt = CountryProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(CountryKey, value);
            CountryProperty = tt;
        }
    }

    public virtual TextType CreditProperty {
        get => GetPropertyAs<TextType>(CreditKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string Credit {
        get {
            var tt = CreditProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(CreditKey, value);
            CreditProperty = tt;
        }
    }

    public virtual DateType DateCreatedProperty {
        get => GetPropertyAs<DateType>(DateCreatedKey, typeof(DateType));
        set => AddProperty(value);
    }

    public virtual string DateCreated {
        get {
            var dt = DateCreatedProperty;
            return dt == null ? (string)null : dt.StringValue;
        }
        set {
            var tt = (DateType)InstanciateSimple(DateCreatedKey, value);
            DateCreatedProperty = tt;
        }
    }

    public virtual void AddDocumentAncestors(string text) {
        AddQualifiedBagValue(DocumentAncestorsKey, text);
    }

    public virtual ArrayProperty DocumentAncestorsProperty =>
        GetPropertyAs<ArrayProperty>(DocumentAncestorsKey, typeof(ArrayProperty));

    public virtual IList<string> DocumentAncestors => GetUnqualifiedBagValueList(DocumentAncestorsKey);

    public virtual TextType HeadlineProperty {
        get => GetPropertyAs<TextType>(HeadlineKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string Headline {
        get {
            var tt = HeadlineProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(HeadlineKey, value);
            HeadlineProperty = tt;
        }
    }

    public virtual TextType HistoryProperty {
        get => GetPropertyAs<TextType>(HistoryKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string History {
        get {
            var tt = HistoryProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(HistoryKey, value);
            HistoryProperty = tt;
        }
    }

    public virtual TextType ICCProfileProperty {
        get => GetPropertyAs<TextType>(IccProfileKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string ICCProfile {
        get {
            var tt = ICCProfileProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(IccProfileKey, value);
            ICCProfileProperty = tt;
        }
    }

    public virtual TextType InstructionsProperty {
        get => GetPropertyAs<TextType>(InstructionsKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string Instructions {
        get {
            var tt = InstructionsProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(InstructionsKey, value);
            InstructionsProperty = tt;
        }
    }

    public virtual TextType SourceProperty {
        get => GetPropertyAs<TextType>(SourceKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string Source {
        get {
            var tt = SourceProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var source = (TextType)InstanciateSimple(SourceKey, value);
            SourceProperty = source;
        }
    }

    public virtual TextType StateProperty {
        get => GetPropertyAs<TextType>(StateKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string State {
        get {
            var tt = StateProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(StateKey, value);
            StateProperty = tt;
        }
    }

    public virtual TextType SupplementalCategoriesProperty {
        get => GetPropertyAs<TextType>(SupplementalCategoriesKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string SupplementalCategories {
        get {
            var tt = SupplementalCategoriesProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(SupplementalCategoriesKey, value);
            SupplementalCategoriesProperty = tt;
        }
    }

    public virtual void AddTextLayers(string layerName, string layerText) {
        if (this.seqLayer == null) {
            this.seqLayer = CreateArrayProperty(TextLayersKey, Cardinality.Seq);
            AddProperty(this.seqLayer);
        }
        var layer = new LayerType(Metadata);
        layer.LayerName = layerName;
        layer.LayerText = layerText;
        this.seqLayer.Container.AddProperty(layer);
    }

    public virtual IList<LayerType> GetTextLayers() {
        var tmp = GetUnqualifiedArrayList(TextLayersKey);
        if (tmp != null) {
            IList<LayerType> layers = new List<LayerType>();
            foreach (var abstractField in tmp) {
                if (abstractField is LayerType) {
                    layers.Add((LayerType)abstractField);
                } else {
                    throw new BadFieldValueException(
                        $"Layer expected and {JavaCompat.ClassName(((object)abstractField).GetType(),
            "DripSharp.PdfCarton.Xmp", "org.apache.xmpbox")} found."
                    );
                }
            }
            return layers;
        }
        return null;
    }

    public virtual TextType TransmissionReferenceProperty {
        get => GetPropertyAs<TextType>(TransmissionReferenceKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string TransmissionReference {
        get {
            var tt = TransmissionReferenceProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(TransmissionReferenceKey, value);
            TransmissionReferenceProperty = tt;
        }
    }

    public virtual IntegerType UrgencyProperty {
        get => GetPropertyAs<IntegerType>(UrgencyKey, typeof(IntegerType));
        set => AddProperty(value);
    }

    public virtual int? Urgency {
        get {
            var tt = UrgencyProperty;
            return tt == null ? (int?)null : tt.Value;
        }
        set {
            var tt = (IntegerType)InstanciateSimple(UrgencyKey, value);
            UrgencyProperty = tt;
        }
    }

    public virtual void SetUrgency(string s) {
        var tt = (IntegerType)InstanciateSimple(UrgencyKey, s);
        UrgencyProperty = tt;
    }
}
