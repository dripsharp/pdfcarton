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
    [PropertyType("LangAlt", "Simple")]
    public const string UserCommentKey = "UserComment";

    [PropertyType("Text", "Simple")]
    public const string ExifVersionKey = "ExifVersion";

    [PropertyType("Text", "Simple")]
    public const string FlashPixVersionKey = "FlashpixVersion";

    [PropertyType("Integer", "Simple")]
    public const string ColorSpaceKey = "ColorSpace";

    [PropertyType("Integer", "Seq")]
    public const string ComponentsConfigurationKey = "ComponentsConfiguration";

    [PropertyType("Rational", "Simple")]
    public const string CompressedBppKey = "CompressedBitsPerPixel";

    [PropertyType("Integer", "Simple")]
    public const string PixelXDimensionKey = "PixelXDimension";

    [PropertyType("Integer", "Simple")]
    public const string PixelYDimensionKey = "PixelYDimension";

    [PropertyType("Text", "Simple")]
    public const string RelatedSoundFileKey = "RelatedSoundFile";

    [PropertyType("Date", "Simple")]
    public const string DateTimeOriginalKey = "DateTimeOriginal";

    [PropertyType("Date", "Simple")]
    public const string DateTimeDigitizedKey = "DateTimeDigitized";

    [PropertyType("Rational", "Simple")]
    public const string ExposureTimeKey = "ExposureTime";

    [PropertyType("Rational", "Simple")]
    public const string FNumberKey = "FNumber";

    [PropertyType("Integer", "Simple")]
    public const string ExposureProgramKey = "ExposureProgram";

    [PropertyType("Text", "Simple")]
    public const string SpectralSensitivityKey = "SpectralSensitivity";

    [PropertyType("Integer", "Seq")]
    public const string IsoSpeedRatingsKey = "ISOSpeedRatings";

    [PropertyType("Rational", "Simple")]
    public const string ShutterSpeedValueKey = "ShutterSpeedValue";

    [PropertyType("Rational", "Simple")]
    public const string ApertureValueKey = "ApertureValue";

    [PropertyType("Rational", "Simple")]
    public const string BrightnessValueKey = "BrightnessValue";

    [PropertyType("Rational", "Simple")]
    public const string ExposureBiasValueKey = "ExposureBiasValue";

    [PropertyType("Rational", "Simple")]
    public const string MaxApertureValueKey = "MaxApertureValue";

    [PropertyType("Rational", "Simple")]
    public const string SubjectDistanceKey = "SubjectDistance";

    [PropertyType("Integer", "Simple")]
    public const string MeteringModeKey = "MeteringMode";

    [PropertyType("Integer", "Simple")]
    public const string LightSourceKey = "LightSource";

    [PropertyType("Rational", "Simple")]
    public const string FlashEnergyKey = "FlashEnergy";

    [PropertyType("Rational", "Simple")]
    public const string FocalLengthKey = "FocalLength";

    [PropertyType("Rational", "Simple")]
    public const string FocalPlaneXresolutionKey = "FocalPlaneXResolution";

    [PropertyType("Rational", "Simple")]
    public const string FocalPlaneYresolutionKey = "FocalPlaneYResolution";

    [PropertyType("Integer", "Seq")]
    public const string SubjectAreaKey = "SubjectArea";

    [PropertyType("Integer", "Simple")]
    public const string FocalPlaneResolutionUnitKey = "FocalPlaneResolutionUnit";

    [PropertyType("Integer", "Seq")]
    public const string SubjectLocationKey = "SubjectLocation";

    [PropertyType("Rational", "Simple")]
    public const string ExposureIndexKey = "ExposureIndex";

    [PropertyType("Integer", "Simple")]
    public const string SensingMethodKey = "SensingMethod";

    [PropertyType("Integer", "Simple")]
    public const string FileSourceKey = "FileSource";

    [PropertyType("Integer", "Simple")]
    public const string SceneTypeKey = "SceneType";

    [PropertyType("Integer", "Simple")]
    public const string CustomRenderedKey = "CustomRendered";

    [PropertyType("Integer", "Simple")]
    public const string WhiteBalanceKey = "WhiteBalance";

    [PropertyType("Integer", "Simple")]
    public const string ExposureModeKey = "ExposureMode";

    [PropertyType("Rational", "Simple")]
    public const string DigitalZoomRatioKey = "DigitalZoomRatio";

    [PropertyType("Integer", "Simple")]
    public const string FocalLengthIn35mmFilmKey = "FocalLengthIn35mmFilm";

    [PropertyType("Integer", "Simple")]
    public const string SceneCaptureTypeKey = "SceneCaptureType";

    [PropertyType("Integer", "Simple")]
    public const string GainControlKey = "GainControl";

    [PropertyType("Integer", "Simple")]
    public const string ContrastKey = "Contrast";

    [PropertyType("Integer", "Simple")]
    public const string SaturationKey = "Saturation";

    [PropertyType("Integer", "Simple")]
    public const string SharpnessKey = "Sharpness";

    [PropertyType("Integer", "Simple")]
    public const string SubjectDistanceRangeKey = "SubjectDistanceRange";

    [PropertyType("Text", "Simple")]
    public const string ImageUniqueIdKey = "ImageUniqueID";

    [PropertyType("Text", "Simple")]
    public const string GpsversionIdKey = "GPSVersionID";

    [PropertyType("Text", "Simple")]
    public const string GpsSatellitesKey = "GPSSatellites";

    [PropertyType("Text", "Simple")]
    public const string GpsStatusKey = "GPSStatus";

    [PropertyType("Text", "Simple")]
    public const string GpsMeasureModeKey = "GPSMeasureMode";

    [PropertyType("Text", "Simple")]
    public const string GpsMapDatumKey = "GPSMapDatum";

    [PropertyType("Text", "Simple")]
    public const string GpsSpeedRefKey = "GPSSpeedRef";

    [PropertyType("Text", "Simple")]
    public const string GpsTrackRefKey = "GPSTrackRef";

    [PropertyType("Text", "Simple")]
    public const string GpsImgDirectionRefKey = "GPSImgDirectionRef";

    [PropertyType("Text", "Simple")]
    public const string GpsDestBearingRefKey = "GPSDestBearingRef";

    [PropertyType("Text", "Simple")]
    public const string GpsDestDistanceRefKey = "GPSDestDistanceRef";

    [PropertyType("Text", "Simple")]
    public const string GpsProcessingMethodKey = "GPSProcessingMethod";

    [PropertyType("Text", "Simple")]
    public const string GpsAreaInformationKey = "GPSAreaInformation";

    [PropertyType("Rational", "Simple")]
    public const string GpsAltitudeKey = "GPSAltitude";

    [PropertyType("Rational", "Simple")]
    public const string GpsDopKey = "GPSDOP";

    [PropertyType("Rational", "Simple")]
    public const string GpsSpeedKey = "GPSSpeed";

    [PropertyType("Rational", "Simple")]
    public const string GpsTrackKey = "GPSTrack";

    [PropertyType("Rational", "Simple")]
    public const string GpsImgDirectionKey = "GPSImgDirection";

    [PropertyType("Rational", "Simple")]
    public const string GpsDestBearingKey = "GPSDestBearing";

    [PropertyType("Rational", "Simple")]
    public const string GpsDestDistanceKey = "GPSDestDistance";

    [PropertyType("Integer", "Simple")]
    public const string GpsAltitudeRefKey = "GPSAltitudeRef";

    [PropertyType("Integer", "Simple")]
    public const string GpsDifferentialKey = "GPSDifferential";

    [PropertyType("Date", "Simple")]
    public const string GpsTimeStampKey = "GPSTimeStamp";

    [PropertyType("OECF", "Simple")]
    public const string OecfKey = "OECF";

    [PropertyType("OECF", "Simple")]
    public const string SpatialFrequencyResponseKey = "SpatialFrequencyResponse";

    [PropertyType("GPSCoordinate", "Simple")]
    public const string GpsLatitudeKey = "GPSLatitude";

    [PropertyType("GPSCoordinate", "Simple")]
    public const string GpsLongitudeKey = "GPSLongitude";

    [PropertyType("GPSCoordinate", "Simple")]
    public const string GpsDestLatitudeKey = "GPSDestLatitude";

    [PropertyType("GPSCoordinate", "Simple")]
    public const string GpsDestLongitudeKey = "GPSDestLongitude";

    [PropertyType("CFAPattern", "Simple")]
    public const string CfaPatternKey = "CFAPattern";

    [PropertyType("Flash", "Simple")]
    public const string FlashKey = "Flash";

    [PropertyType("CFAPattern", "Simple")]
    public const string CfaPatternTypeKey = "CFAPatternType";

    [PropertyType("DeviceSettings", "Simple")]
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
