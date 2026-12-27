// Mechanically translated from: org/apache/xmpbox/schema/XMPBasicSchema.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Schema;

[StructuredType("http://ns.adobe.com/xap/1.0/", "xmp")]
public class XMPBasicSchema : XMPSchema {
    [PropertyType(XmpType.XPath, Cardinality.Bag)]
    public const string AdvisoryKey = "Advisory";

    [PropertyType(XmpType.URL, Cardinality.Simple)]
    public const string BaseurlKey = "BaseURL";

    [PropertyType(XmpType.Date, Cardinality.Simple)]
    public const string CreatedateKey = "CreateDate";

    [PropertyType(XmpType.AgentName, Cardinality.Simple)]
    public const string CreatortoolKey = "CreatorTool";

    [PropertyType(XmpType.Text, Cardinality.Bag)]
    public const string IdentifierKey = "Identifier";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string LabelKey = "Label";

    [PropertyType(XmpType.Date, Cardinality.Simple)]
    public const string MetadatadateKey = "MetadataDate";

    [PropertyType(XmpType.Date, Cardinality.Simple)]
    public const string ModifydateKey = "ModifyDate";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string NicknameKey = "Nickname";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string RatingKey = "Rating";

    [PropertyType(XmpType.Thumbnail, Cardinality.Alt)]
    public const string ThumbnailsKey = "Thumbnails";

    [PropertyType(XmpType.Date, Cardinality.Simple)]
    public const string ModifierDateKey = "ModifierDate";

    ArrayProperty altThumbs = null;

    public XMPBasicSchema(XMPMetadata metadata) : base(metadata) { }

    public XMPBasicSchema(XMPMetadata metadata, string ownPrefix) : base(metadata, ownPrefix) { }

    public virtual void AddThumbnails(int? height, int? width, string format, string img) {
        if (this.altThumbs == null) {
            this.altThumbs = CreateArrayProperty(ThumbnailsKey, Cardinality.Alt);
            AddProperty(this.altThumbs);
        }
        var thumb = new ThumbnailType(Metadata);
        thumb.Height = height;
        thumb.Width = width;
        thumb.Format = format;
        thumb.Image = img;
        this.altThumbs.Container.AddProperty(thumb);
    }

    public virtual void AddAdvisory(string xpath) {
        AddQualifiedBagValue(AdvisoryKey, xpath);
    }

    public virtual void RemoveAdvisory(string xpath) {
        RemoveUnqualifiedBagValue(AdvisoryKey, xpath);
    }

    public virtual void SetBaseURLProperty(URLType url) {
        AddProperty(url);
    }

    public virtual void SetCreatorToolProperty(AgentNameType creatorTool) {
        AddProperty(creatorTool);
    }

    public virtual void AddIdentifier(string text) {
        AddQualifiedBagValue(IdentifierKey, text);
    }

    public virtual void RemoveIdentifier(string text) {
        RemoveUnqualifiedBagValue(IdentifierKey, text);
    }

    public virtual ArrayProperty AdvisoryProperty =>
        GetPropertyAs<ArrayProperty>(AdvisoryKey, typeof(ArrayProperty));

    public virtual IList<string> Advisory => GetUnqualifiedBagValueList(AdvisoryKey);

    public virtual TextType BaseURLProperty =>
        GetPropertyAs<TextType>(BaseurlKey, typeof(TextType));

    public virtual string BaseURL {
        get {
            var tt = BaseURLProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (URLType)InstanciateSimple(BaseurlKey, value);
            SetBaseURLProperty(tt);
        }
    }

    public virtual DateType CreateDateProperty {
        get => GetPropertyAs<DateType>(CreatedateKey, typeof(DateType));
        set => AddProperty(value);
    }

    public virtual DateTimeOffset? CreateDate {
        get {
            var createDate = CreateDateProperty;
            if (createDate != null) {
                return createDate.Value;
            }
            return null;
        }
        set {
            var tt = (DateType)InstanciateSimple(CreatedateKey, value);
            CreateDateProperty = tt;
        }
    }

    public virtual TextType CreatorToolProperty =>
        GetPropertyAs<TextType>(CreatortoolKey, typeof(TextType));

    public virtual string CreatorTool {
        get {
            var tt = CreatorToolProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (AgentNameType)InstanciateSimple(CreatortoolKey, value);
            SetCreatorToolProperty(tt);
        }
    }

    public virtual ArrayProperty IdentifiersProperty =>
        GetPropertyAs<ArrayProperty>(IdentifierKey, typeof(ArrayProperty));

    public virtual IList<string> Identifiers => GetUnqualifiedBagValueList(IdentifierKey);

    public virtual TextType LabelProperty {
        get => GetPropertyAs<TextType>(LabelKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string Label {
        get {
            var tt = LabelProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(LabelKey, value);
            LabelProperty = tt;
        }
    }

    public virtual DateType MetadataDateProperty {
        get => GetPropertyAs<DateType>(MetadatadateKey, typeof(DateType));
        set => AddProperty(value);
    }

    public virtual DateTimeOffset? MetadataDate {
        get {
            var dt = MetadataDateProperty;
            return dt == null ? (DateTimeOffset?)null : dt.Value;
        }
        set {
            var tt = (DateType)InstanciateSimple(MetadatadateKey, value);
            MetadataDateProperty = tt;
        }
    }

    public virtual DateType ModifyDateProperty {
        get => GetPropertyAs<DateType>(ModifydateKey, typeof(DateType));
        set => AddProperty(value);
    }

    public virtual DateType ModifierDateProperty {
        get => GetPropertyAs<DateType>(ModifierDateKey, typeof(DateType));
        set => AddProperty(value);
    }

    public virtual DateTimeOffset? ModifyDate {
        get {
            var modifyDate = ModifyDateProperty;
            if (modifyDate != null) {
                return modifyDate.Value;
            }
            return null;
        }
        set {
            var tt = (DateType)InstanciateSimple(ModifydateKey, value);
            ModifyDateProperty = tt;
        }
    }

    public virtual DateTimeOffset? ModifierDate {
        get {
            var modifierDate = ModifierDateProperty;
            if (modifierDate != null) {
                return modifierDate.Value;
            }
            return null;
        }
        set {
            var tt = (DateType)InstanciateSimple(ModifierDateKey, value);
            ModifierDateProperty = tt;
        }
    }

    public virtual TextType NicknameProperty {
        get => GetPropertyAs<TextType>(NicknameKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string Nickname {
        get {
            var tt = NicknameProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (TextType)InstanciateSimple(NicknameKey, value);
            NicknameProperty = tt;
        }
    }

    public virtual IntegerType RatingProperty {
        get => GetPropertyAs<IntegerType>(RatingKey, typeof(IntegerType));
        set => AddProperty(value);
    }

    public virtual int? Rating {
        get {
            var it = RatingProperty;
            return it == null ? (int?)null : it.Value;
        }
        set {
            var tt = (IntegerType)InstanciateSimple(RatingKey, value);
            RatingProperty = tt;
        }
    }

    public virtual IList<ThumbnailType> GetThumbnailsProperty() {
        var tmp = GetUnqualifiedArrayList(ThumbnailsKey);
        if (tmp != null) {
            IList<ThumbnailType> thumbs = new List<ThumbnailType>();
            foreach (var abstractField in tmp) {
                if (abstractField is ThumbnailType) {
                    thumbs.Add((ThumbnailType)abstractField);
                } else {
                    throw new BadFieldValueException(
                        $"Thumbnail expected and {JavaCompat.ClassName(((object)abstractField).GetType(),
            "DripSharp.PdfCarton.Xmp", "org.apache.xmpbox")} found."
                    );
                }
            }
            return thumbs;
        }
        return null;
    }
}
