// Mechanically translated from: org/apache/xmpbox/schema/ExifSchema.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Xmp.Types;

namespace DripSharp.PdfCarton.Xmp.Schema;

[StructuredType("http://ns.adobe.com/exif/1.0/", "exif")]
public class ExifSchema : XMPSchema {
    [PropertyType(XmpType.LangAlt, Cardinality.Simple)]
    public const string UserCommentKey = "UserComment";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string ExifVersionKey = "ExifVersion";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string FlashPixVersionKey = "FlashpixVersion";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string ColorSpaceKey = "ColorSpace";

    [PropertyType(XmpType.Integer, Cardinality.Seq)]
    public const string ComponentsConfigurationKey = "ComponentsConfiguration";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string CompressedBppKey = "CompressedBitsPerPixel";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string PixelXDimensionKey = "PixelXDimension";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string PixelYDimensionKey = "PixelYDimension";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string RelatedSoundFileKey = "RelatedSoundFile";

    [PropertyType(XmpType.Date, Cardinality.Simple)]
    public const string DateTimeOriginalKey = "DateTimeOriginal";

    [PropertyType(XmpType.Date, Cardinality.Simple)]
    public const string DateTimeDigitizedKey = "DateTimeDigitized";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string ExposureTimeKey = "ExposureTime";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string FNumberKey = "FNumber";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string ExposureProgramKey = "ExposureProgram";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string SpectralSensitivityKey = "SpectralSensitivity";

    [PropertyType(XmpType.Integer, Cardinality.Seq)]
    public const string IsoSpeedRatingsKey = "ISOSpeedRatings";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string ShutterSpeedValueKey = "ShutterSpeedValue";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string ApertureValueKey = "ApertureValue";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string BrightnessValueKey = "BrightnessValue";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string ExposureBiasValueKey = "ExposureBiasValue";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string MaxApertureValueKey = "MaxApertureValue";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string SubjectDistanceKey = "SubjectDistance";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string MeteringModeKey = "MeteringMode";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string LightSourceKey = "LightSource";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string FlashEnergyKey = "FlashEnergy";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string FocalLengthKey = "FocalLength";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string FocalPlaneXresolutionKey = "FocalPlaneXResolution";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string FocalPlaneYresolutionKey = "FocalPlaneYResolution";

    [PropertyType(XmpType.Integer, Cardinality.Seq)]
    public const string SubjectAreaKey = "SubjectArea";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string FocalPlaneResolutionUnitKey = "FocalPlaneResolutionUnit";

    [PropertyType(XmpType.Integer, Cardinality.Seq)]
    public const string SubjectLocationKey = "SubjectLocation";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string ExposureIndexKey = "ExposureIndex";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string SensingMethodKey = "SensingMethod";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string FileSourceKey = "FileSource";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string SceneTypeKey = "SceneType";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string CustomRenderedKey = "CustomRendered";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string WhiteBalanceKey = "WhiteBalance";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string ExposureModeKey = "ExposureMode";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string DigitalZoomRatioKey = "DigitalZoomRatio";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string FocalLengthIn35mmFilmKey = "FocalLengthIn35mmFilm";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string SceneCaptureTypeKey = "SceneCaptureType";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string GainControlKey = "GainControl";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string ContrastKey = "Contrast";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string SaturationKey = "Saturation";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string SharpnessKey = "Sharpness";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string SubjectDistanceRangeKey = "SubjectDistanceRange";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string ImageUniqueIdKey = "ImageUniqueID";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string GpsversionIdKey = "GPSVersionID";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string GpsSatellitesKey = "GPSSatellites";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string GpsStatusKey = "GPSStatus";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string GpsMeasureModeKey = "GPSMeasureMode";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string GpsMapDatumKey = "GPSMapDatum";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string GpsSpeedRefKey = "GPSSpeedRef";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string GpsTrackRefKey = "GPSTrackRef";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string GpsImgDirectionRefKey = "GPSImgDirectionRef";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string GpsDestBearingRefKey = "GPSDestBearingRef";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string GpsDestDistanceRefKey = "GPSDestDistanceRef";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string GpsProcessingMethodKey = "GPSProcessingMethod";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string GpsAreaInformationKey = "GPSAreaInformation";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string GpsAltitudeKey = "GPSAltitude";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string GpsDopKey = "GPSDOP";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string GpsSpeedKey = "GPSSpeed";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string GpsTrackKey = "GPSTrack";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string GpsImgDirectionKey = "GPSImgDirection";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string GpsDestBearingKey = "GPSDestBearing";

    [PropertyType(XmpType.Rational, Cardinality.Simple)]
    public const string GpsDestDistanceKey = "GPSDestDistance";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string GpsAltitudeRefKey = "GPSAltitudeRef";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string GpsDifferentialKey = "GPSDifferential";

    [PropertyType(XmpType.Date, Cardinality.Simple)]
    public const string GpsTimeStampKey = "GPSTimeStamp";

    [PropertyType(XmpType.OECF, Cardinality.Simple)]
    public const string OecfKey = "OECF";

    [PropertyType(XmpType.OECF, Cardinality.Simple)]
    public const string SpatialFrequencyResponseKey = "SpatialFrequencyResponse";

    [PropertyType(XmpType.GPSCoordinate, Cardinality.Simple)]
    public const string GpsLatitudeKey = "GPSLatitude";

    [PropertyType(XmpType.GPSCoordinate, Cardinality.Simple)]
    public const string GpsLongitudeKey = "GPSLongitude";

    [PropertyType(XmpType.GPSCoordinate, Cardinality.Simple)]
    public const string GpsDestLatitudeKey = "GPSDestLatitude";

    [PropertyType(XmpType.GPSCoordinate, Cardinality.Simple)]
    public const string GpsDestLongitudeKey = "GPSDestLongitude";

    [PropertyType(XmpType.CFAPattern, Cardinality.Simple)]
    public const string CfaPatternKey = "CFAPattern";

    [PropertyType(XmpType.Flash, Cardinality.Simple)]
    public const string FlashKey = "Flash";

    [PropertyType(XmpType.CFAPattern, Cardinality.Simple)]
    public const string CfaPatternTypeKey = "CFAPatternType";

    [PropertyType(XmpType.DeviceSettings, Cardinality.Simple)]
    public const string DeviceSettingDescriptionKey = "DeviceSettingDescription";

    public ExifSchema(XMPMetadata metadata) : base(metadata) { }

    public ExifSchema(XMPMetadata metadata, string ownPrefix) : base(metadata, ownPrefix) { }

    public virtual ArrayProperty UserCommentProperty =>
        GetPropertyAs<ArrayProperty>(UserCommentKey, typeof(ArrayProperty));

    public virtual IList<string> UserCommentLanguages =>
        GetUnqualifiedLanguagePropertyLanguagesValue(UserCommentKey);

    public virtual string GetUserComment(string lang) {
        return GetUnqualifiedLanguagePropertyValue(UserCommentKey, lang);
    }

    public virtual string UserComment => GetUserComment((string)null);
}
