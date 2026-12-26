// Mechanically translated from: org/apache/xmpbox/type/Types.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public sealed class Types {
    [JavaEnumName("Structured")]
    [JavaEnumOrdinal(0)]
    public static readonly Types Structured = new Types(false, (Types)null, (Type)null);

    [JavaEnumName("DefinedType")]
    [JavaEnumOrdinal(1)]
    public static readonly Types DefinedType = new Types(false, (Types)null, (Type)null);

    [JavaEnumName("Text")]
    [JavaEnumOrdinal(2)]
    public static readonly Types Text = new Types(true, (Types)null, typeof(TextType));

    [JavaEnumName("Date")]
    [JavaEnumOrdinal(3)]
    public static readonly Types Date = new Types(true, (Types)null, typeof(DateType));

    [JavaEnumName("Boolean")]
    [JavaEnumOrdinal(4)]
    public static readonly Types Boolean = new Types(true, (Types)null, typeof(BooleanType));

    [JavaEnumName("Integer")]
    [JavaEnumOrdinal(5)]
    public static readonly Types Integer = new Types(true, (Types)null, typeof(IntegerType));

    [JavaEnumName("Real")]
    [JavaEnumOrdinal(6)]
    public static readonly Types Real = new Types(true, (Types)null, typeof(RealType));

    [JavaEnumName("GPSCoordinate")]
    [JavaEnumOrdinal(7)]
    public static readonly Types GPSCoordinate = new Types(true, Text, typeof(TextType));

    [JavaEnumName("ProperName")]
    [JavaEnumOrdinal(8)]
    public static readonly Types ProperName = new Types(true, Text, typeof(ProperNameType));

    [JavaEnumName("Locale")]
    [JavaEnumOrdinal(9)]
    public static readonly Types Locale = new Types(true, Text, typeof(LocaleType));

    [JavaEnumName("AgentName")]
    [JavaEnumOrdinal(10)]
    public static readonly Types AgentName = new Types(true, Text, typeof(AgentNameType));

    [JavaEnumName("GUID")]
    [JavaEnumOrdinal(11)]
    public static readonly Types Guid = new Types(true, Text, typeof(GUIDType));

    [JavaEnumName("XPath")]
    [JavaEnumOrdinal(12)]
    public static readonly Types XPath = new Types(true, Text, typeof(XPathType));

    [JavaEnumName("Part")]
    [JavaEnumOrdinal(13)]
    public static readonly Types Part = new Types(true, Text, typeof(PartType));

    [JavaEnumName("URL")]
    [JavaEnumOrdinal(14)]
    public static readonly Types Url = new Types(true, Text, typeof(URLType));

    [JavaEnumName("URI")]
    [JavaEnumOrdinal(15)]
    public static readonly Types Uri = new Types(true, Text, typeof(URIType));

    [JavaEnumName("Choice")]
    [JavaEnumOrdinal(16)]
    public static readonly Types Choice = new Types(true, Text, typeof(ChoiceType));

    [JavaEnumName("MIMEType")]
    [JavaEnumOrdinal(17)]
    public static readonly Types MIMEType = new Types(true, Text, typeof(MIMEType));

    [JavaEnumName("LangAlt")]
    [JavaEnumOrdinal(18)]
    public static readonly Types LangAlt = new Types(true, Text, typeof(TextType));

    [JavaEnumName("RenditionClass")]
    [JavaEnumOrdinal(19)]
    public static readonly Types RenditionClass = new Types(true, Text, typeof(RenditionClassType));

    [JavaEnumName("Rational")]
    [JavaEnumOrdinal(20)]
    public static readonly Types Rational = new Types(true, Text, typeof(RationalType));

    [JavaEnumName("Colorant")]
    [JavaEnumOrdinal(21)]
    public static readonly Types Colorant = new Types(false, Structured, typeof(ColorantType));

    [JavaEnumName("Font")]
    [JavaEnumOrdinal(22)]
    public static readonly Types Font = new Types(false, Structured, typeof(FontType));

    [JavaEnumName("Layer")]
    [JavaEnumOrdinal(23)]
    public static readonly Types Layer = new Types(false, Structured, typeof(LayerType));

    [JavaEnumName("Thumbnail")]
    [JavaEnumOrdinal(24)]
    public static readonly Types Thumbnail = new Types(false, Structured, typeof(ThumbnailType));

    [JavaEnumName("ResourceEvent")]
    [JavaEnumOrdinal(25)]
    public static readonly Types ResourceEvent =
        new Types(false, Structured, typeof(ResourceEventType));

    [JavaEnumName("ResourceRef")]
    [JavaEnumOrdinal(26)]
    public static readonly Types ResourceRef =
        new Types(false, Structured, typeof(ResourceRefType));

    [JavaEnumName("Version")]
    [JavaEnumOrdinal(27)]
    public static readonly Types Version = new Types(false, Structured, typeof(VersionType));

    [JavaEnumName("PDFASchema")]
    [JavaEnumOrdinal(28)]
    public static readonly Types PDFASchema = new Types(false, Structured, typeof(PDFASchemaType));

    [JavaEnumName("PDFAField")]
    [JavaEnumOrdinal(29)]
    public static readonly Types PDFAField = new Types(false, Structured, typeof(PDFAFieldType));

    [JavaEnumName("PDFAProperty")]
    [JavaEnumOrdinal(30)]
    public static readonly Types PDFAProperty =
        new Types(false, Structured, typeof(PDFAPropertyType));

    [JavaEnumName("PDFAType")]
    [JavaEnumOrdinal(31)]
    public static readonly Types PDFAType = new Types(false, Structured, typeof(PDFATypeType));

    [JavaEnumName("Job")]
    [JavaEnumOrdinal(32)]
    public static readonly Types Job = new Types(false, Structured, typeof(JobType));

    [JavaEnumName("OECF")]
    [JavaEnumOrdinal(33)]
    public static readonly Types Oecf = new Types(false, Structured, typeof(OECFType));

    [JavaEnumName("CFAPattern")]
    [JavaEnumOrdinal(34)]
    public static readonly Types CFAPattern = new Types(false, Structured, typeof(CFAPatternType));

    [JavaEnumName("DeviceSettings")]
    [JavaEnumOrdinal(35)]
    public static readonly Types DeviceSettings =
        new Types(false, Structured, typeof(DeviceSettingsType));

    [JavaEnumName("Flash")]
    [JavaEnumOrdinal(36)]
    public static readonly Types Flash = new Types(false, Structured, typeof(FlashType));

    [JavaEnumName("Dimensions")]
    [JavaEnumOrdinal(37)]
    public static readonly Types Dimensions = new Types(false, Structured, typeof(DimensionsType));

    readonly bool simple = default;

    readonly Types basic = null;

    readonly Type clz = null;

    Types(bool s, Types b, Type c) {
        this.simple = s;
        this.basic = b;
        this.clz = c;
    }

    public bool IsSimple => this.simple;

    public bool IsBasic => this.basic == null;

    public bool IsStructured => this.basic == Structured;

    public bool IsDefined => this == DefinedType;

    public Types Basic => this.basic;

    public Type ImplementingClass => this.clz;

    public static Types[] Values() => JavaCompat.EnumValues<Types>();

    public static Types ValueOf(string name) => JavaCompat.EnumValueOf<Types>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
