// Mechanically translated from: org/apache/xmpbox/schema/TiffSchema.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Xmp.Types;

namespace DripSharp.PdfCarton.Xmp.Schema;

[StructuredType("http://ns.adobe.com/tiff/1.0/", "tiff")]
public class TiffSchema : XMPSchema {
    [PropertyType(XmpType.LangAlt, Cardinality.Simple)]
    public const string ImageDescriptionKey = "ImageDescription";

    [PropertyType(XmpType.LangAlt, Cardinality.Simple)]
    public const string CopyrightKey = "Copyright";

    [PropertyType(XmpType.ProperName, Cardinality.Simple)]
    public const string ArtistKey = "Artist";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string ImageWidthKey = "ImageWidth";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string ImageLengthKey = "ImageLength";

    [PropertyType(XmpType.Integer, Cardinality.Seq)]
    public const string BitsPerSampleKey = "BitsPerSample";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string CompressionKey = "Compression";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string PhotometricInterpretationKey = "PhotometricInterpretation";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string OrientationKey = "Orientation";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string SamplesPerPixelKey = "SamplesPerPixel";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string PlanarConfigurationKey = "PlanarConfiguration";

    [PropertyType(XmpType.Integer, Cardinality.Seq)]
    public const string YcbCrSubSamplingKey = "YCbCrSubSampling";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string YcbCrPositioningKey = "YCbCrPositioning";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string XresolutionKey = "XResolution";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string YresolutionKey = "YResolution";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string ResolutionUnitKey = "ResolutionUnit";

    [PropertyType(XmpType.Integer, Cardinality.Seq)]
    public const string TransferFunctionKey = "TransferFunction";

    [PropertyType(XmpType.Rational, Cardinality.Seq)]
    public const string WhitePointKey = "WhitePoint";

    [PropertyType(XmpType.Rational, Cardinality.Seq)]
    public const string PrimaryChromaticitiesKey = "PrimaryChromaticities";

    [PropertyType(XmpType.Rational, Cardinality.Seq)]
    public const string YcbCrCoefficientsKey = "YCbCrCoefficients";

    [PropertyType(XmpType.Rational, Cardinality.Seq)]
    public const string ReferenceBlackWhiteKey = "ReferenceBlackWhite";

    [PropertyType(XmpType.Date, Cardinality.Simple)]
    public const string DateTimeKey = "DateTime";

    [PropertyType(XmpType.AgentName, Cardinality.Simple)]
    public const string SoftwareKey = "Software";

    [PropertyType(XmpType.ProperName, Cardinality.Simple)]
    public const string MakeKey = "Make";

    [PropertyType(XmpType.ProperName, Cardinality.Simple)]
    public const string ModelKey = "Model";

    public TiffSchema(XMPMetadata metadata) : base(metadata) { }

    public TiffSchema(XMPMetadata metadata, string prefix) : base(metadata, prefix) { }

    public virtual ProperNameType ArtistProperty =>
        GetPropertyAs<ProperNameType>(ArtistKey, typeof(ProperNameType));

    public virtual string Artist {
        get {
            var tt = ArtistProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set => AddProperty(CreateTextType(ArtistKey, value));
    }

    public virtual ArrayProperty ImageDescriptionProperty =>
        GetPropertyAs<ArrayProperty>(ImageDescriptionKey, typeof(ArrayProperty));

    public virtual IList<string> ImageDescriptionLanguages =>
        GetUnqualifiedLanguagePropertyLanguagesValue(ImageDescriptionKey);

    public virtual string GetImageDescription(string lang) {
        return GetUnqualifiedLanguagePropertyValue(ImageDescriptionKey, lang);
    }

    public virtual string ImageDescription => GetImageDescription((string)null);

    public virtual void AddImageDescription(string lang, string value) {
        SetUnqualifiedLanguagePropertyValue(ImageDescriptionKey, lang, value);
    }

    public virtual ArrayProperty CopyrightProperty =>
        GetPropertyAs<ArrayProperty>(CopyrightKey, typeof(ArrayProperty));

    public virtual IList<string> CopyrightLanguages =>
        GetUnqualifiedLanguagePropertyLanguagesValue(CopyrightKey);

    public virtual string GetCopyright(string lang) {
        return GetUnqualifiedLanguagePropertyValue(CopyrightKey, lang);
    }

    public virtual string Copyright => GetCopyright((string)null);

    public virtual void AddCopyright(string lang, string value) {
        SetUnqualifiedLanguagePropertyValue(CopyrightKey, lang, value);
    }
}
