// Mechanically translated from: org/apache/xmpbox/type/Types.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Xmp.Types;

/// <summary>The value types of XMP properties, under their names in extension schemas.</summary>
public enum XmpType {
    Structured,
    DefinedType,
    Text,
    Date,
    Boolean,
    Integer,
    Real,
    GPSCoordinate,
    ProperName,
    Locale,
    AgentName,
    GUID,
    XPath,
    Part,
    URL,
    URI,
    Choice,
    MIMEType,
    LangAlt,
    RenditionClass,
    Rational,
    Colorant,
    Font,
    Layer,
    Thumbnail,
    ResourceEvent,
    ResourceRef,
    Version,
    PDFASchema,
    PDFAField,
    PDFAProperty,
    PDFAType,
    Job,
    OECF,
    CFAPattern,
    DeviceSettings,
    Flash,
    Dimensions,
}

public static class XmpTypeExtensions {
    public static bool IsSimple(this XmpType type) =>
        type is >= XmpType.Text and <= XmpType.Rational;

    public static bool IsStructured(this XmpType type) =>
        type is >= XmpType.Colorant and <= XmpType.Dimensions;

    /// <summary>The class that holds such values; null for the general types.</summary>
    public static Type GetImplementingClass(this XmpType type) => type switch {
        XmpType.Text => typeof(TextType),
        XmpType.Date => typeof(DateType),
        XmpType.Boolean => typeof(BooleanType),
        XmpType.Integer => typeof(IntegerType),
        XmpType.Real => typeof(RealType),
        XmpType.GPSCoordinate => typeof(TextType),
        XmpType.ProperName => typeof(ProperNameType),
        XmpType.Locale => typeof(LocaleType),
        XmpType.AgentName => typeof(AgentNameType),
        XmpType.GUID => typeof(GUIDType),
        XmpType.XPath => typeof(XPathType),
        XmpType.Part => typeof(PartType),
        XmpType.URL => typeof(URLType),
        XmpType.URI => typeof(URIType),
        XmpType.Choice => typeof(ChoiceType),
        XmpType.MIMEType => typeof(MIMEType),
        XmpType.LangAlt => typeof(TextType),
        XmpType.RenditionClass => typeof(RenditionClassType),
        XmpType.Rational => typeof(RationalType),
        XmpType.Colorant => typeof(ColorantType),
        XmpType.Font => typeof(FontType),
        XmpType.Layer => typeof(LayerType),
        XmpType.Thumbnail => typeof(ThumbnailType),
        XmpType.ResourceEvent => typeof(ResourceEventType),
        XmpType.ResourceRef => typeof(ResourceRefType),
        XmpType.Version => typeof(VersionType),
        XmpType.PDFASchema => typeof(PDFASchemaType),
        XmpType.PDFAField => typeof(PDFAFieldType),
        XmpType.PDFAProperty => typeof(PDFAPropertyType),
        XmpType.PDFAType => typeof(PDFATypeType),
        XmpType.Job => typeof(JobType),
        XmpType.OECF => typeof(OECFType),
        XmpType.CFAPattern => typeof(CFAPatternType),
        XmpType.DeviceSettings => typeof(DeviceSettingsType),
        XmpType.Flash => typeof(FlashType),
        XmpType.Dimensions => typeof(DimensionsType),
        _ => null,
    };
}
