// Mechanically translated from: org/apache/pdfbox/preflight/PreflightConstants.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Preflight;

public class PreflightConstants {
    PreflightConstants() { }

    public const string FormatPdfA1b = "PDF/A1-b";

    public const string FormatPdfA1a = "PDF/A1-a";

    public const int EdocTokenMgrError = 255;

    public const string EdocTokenMgrErrorTag = " ERROR_CODE: ";

    public const int MaxDictEntries = 4095;

    public const int MaxArrayElements = 8191;

    public const int MaxNameSize = 127;

    public const int MaxStringLength = 65535;

    public const int MaxIndirectObj = 8388607;

    public const int MaxCid = 65535;

    public const int MaxGraphicStates = 28;

    public const int MaxDeviceNLimit = 8;

    public const float MaxPositiveFloat = 32767.0F;

    public const float MaxNegativeFloat = -32767.0F;

    public const string FontDictionaryValueComposite = "Type0";

    public const string FontDictionaryValueTruetype = "TrueType";

    public const string FontDictionaryValueType1 = "Type1";

    public const string FontDictionaryValueType1c = "Type1C";

    public const string FontDictionaryValueMmtype = "MMType1";

    public const string FontDictionaryValueType3 = "Type3";

    public const string FontDictionaryValueType0 = "CIDFontType0";

    public const string FontDictionaryValueType0c = "CIDFontType0C";

    public const string FontDictionaryValueType2 = "CIDFontType2";

    public const string FontDictionaryValueCmapIdentityH = "Identity-H";

    public const string FontDictionaryValueCmapIdentityV = "Identity-V";

    public const int FontDictionaryDefaultCmapWmode = 0;

    public const string StreamDictionaryValueFilterLzw = "LZWDecode";

    public const string StreamDictionaryValueFilterAsciiHex = "ASCIIHexDecode";

    public const string StreamDictionaryValueFilterAscii85 = "ASCII85Decode";

    public const string StreamDictionaryValueFilterRun = "RunLengthDecode";

    public const string StreamDictionaryValueFilterCcittff = "CCITTFaxDecode";

    public const string StreamDictionaryValueFilterJbig = "JBIG2Decode";

    public const string StreamDictionaryValueFilterDct = "DCTDecode";

    public const string StreamDictionaryValueFilterFlateDecode = "FlateDecode";

    public const string InlineDictionaryValueFilterLzw = "LZW";

    public const string InlineDictionaryValueFilterAsciiHex = "AHx";

    public const string InlineDictionaryValueFilterAscii85 = "A85";

    public const string InlineDictionaryValueFilterRun = "RL";

    public const string InlineDictionaryValueFilterCcittff = "CCF";

    public const string InlineDictionaryValueFilterDct = "DCT";

    public const string InlineDictionaryValueFilterFlateDecode = "Fl";

    public const string AnnotDictionaryValueSubtypePrintermark = "PrinterMark";

    public const string AnnotDictionaryValueSubtypeTrapnet = "TrapNet";

    public const string ActionDictionaryValueAtypeNoop = "NOP";

    public const string ActionDictionaryValueAtypeSetstate = "SetState";

    public const string ActionDictionaryValueAtypeNamedNext = "NextPage";

    public const string ActionDictionaryValueAtypeNamedPrev = "PrevPage";

    public const string ActionDictionaryValueAtypeNamedFirst = "FirstPage";

    public const string ActionDictionaryValueAtypeNamedLast = "LastPage";

    public const string ErrorUnknownError = "-1";

    public const string ErrorSyntaxMain = "1";

    public const string ErrorSyntaxCommon = "1.0";

    public const string ErrorSyntaxTooManyEntries = "1.0.1";

    public const string ErrorSyntaxArrayTooLong = "1.0.2";

    public const string ErrorSyntaxNameTooLong = "1.0.3";

    public const string ErrorSyntaxLiteralTooLong = "1.0.4";

    public const string ErrorSyntaxHexaStringTooLong = "1.0.5";

    public const string ErrorSyntaxNumericRange = "1.0.6";

    public const string ErrorSyntaxDictionaryKeyInvalid = "1.0.7";

    public const string ErrorSyntaxLangNotRfc1766 = "1.0.8";

    public const string ErrorSyntaxIndirectObjRange = "1.0.9";

    public const string ErrorSyntaxCidRange = "1.0.10";

    public const string ErrorSyntaxHexaStringEvenNumber = "1.0.11";

    public const string ErrorSyntaxHexaStringInvalid = "1.0.12";

    public const string ErrorSyntaxMissingOffset = "1.0.13";

    public const string ErrorSyntaxInvalidOffset = "1.0.14";

    public const string ErrorSyntaxHeader = "1.1";

    public const string ErrorSyntaxHeaderFirstChar = "1.1.1";

    public const string ErrorSyntaxHeaderFileType = "1.1.2";

    public const string ErrorSyntaxBody = "1.2";

    public const string ErrorSyntaxObjDelimiter = "1.2.1";

    public const string ErrorSyntaxStreamDelimiter = "1.2.2";

    public const string ErrorSyntaxDictInvalid = "1.2.3";

    public const string ErrorSyntaxStreamLengthMissing = "1.2.4";

    public const string ErrorSyntaxStreamLengthInvalid = "1.2.5";

    public const string ErrorSyntaxStreamFxKeys = "1.2.6";

    public const string ErrorSyntaxStreamInvalidFilter = "1.2.7";

    public const string ErrorSyntaxContentStreamInvalid = "1.2.8";

    public const string ErrorSyntaxEmbeddedFiles = "1.2.9";

    public const string ErrorSyntaxContentStreamUnsupportedOp = "1.2.10";

    public const string ErrorSyntaxContentStreamInvalidArgument = "1.2.11";

    public const string ErrorSyntaxStreamUndefinedFilter = "1.2.12";

    public const string ErrorSyntaxStreamDamaged = "1.2.13";

    public const string ErrorSyntaxNocatalog = "1.2.14";

    public const string ErrorSyntaxCrossRef = "1.3";

    public const string ErrorSyntaxTrailer = "1.4";

    public const string ErrorSyntaxTrailerMissingId = "1.4.1";

    public const string ErrorSyntaxTrailerEncrypt = "1.4.2";

    public const string ErrorSyntaxTrailerTypeInvalid = "1.4.3";

    public const string ErrorSyntaxTrailerMissingSize = "1.4.4";

    public const string ErrorSyntaxTrailerMissingRoot = "1.4.5";

    public const string ErrorSyntaxTrailerIdConsistency = "1.4.6";

    public const string ErrorSyntaxTrailerCatalogEmbeddedfiles = "1.4.7";

    public const string ErrorSyntaxTrailerCatalogOcproperties = "1.4.8";

    public const string ErrorSyntaxTrailerOutlinesInvalid = "1.4.9";

    public const string ErrorSyntaxTrailerEof = "1.4.10";

    public const string ErrorGraphicMain = "2";

    public const string ErrorGraphicInvalid = "2.1";

    public const string ErrorGraphicInvalidBbox = "2.1.1";

    public const string ErrorGraphicOutputIntentInvalidEntry = "2.1.2";

    public const string ErrorGraphicOutputIntentSValueInvalid = "2.1.3";

    public const string ErrorGraphicOutputIntentIccProfileInvalid = "2.1.4";

    public const string ErrorGraphicOutputIntentIccProfileMultiple = "2.1.5";

    public const string ErrorGraphicOutputIntentIccProfileTooRecent = "2.1.6";

    public const string ErrorGraphicMissingField = "2.1.7";

    public const string ErrorGraphicTooManyGraphicStates = "2.1.8";

    public const string ErrorGraphicMissingObject = "2.1.9";

    public const string ErrorGraphicXobjectInvalidType = "2.1.10";

    public const string ErrorGraphicTransparency = "2.2";

    public const string ErrorGraphicTransparencyGroup = "2.2.1";

    public const string ErrorGraphicTransparencySmask = "2.2.2";

    public const string ErrorGraphicUnexpectedKey = "2.3";

    public const string ErrorGraphicUnexpectedValueForKey = "2.3.2";

    public const string ErrorGraphicInvalidColorSpace = "2.4";

    public const string ErrorGraphicInvalidColorSpaceRgb = "2.4.1";

    public const string ErrorGraphicInvalidColorSpaceCmyk = "2.4.2";

    public const string ErrorGraphicInvalidColorSpaceMissing = "2.4.3";

    public const string ErrorGraphicInvalidUnknownColorSpace = "2.4.4";

    public const string ErrorGraphicInvalidPatternColorSpaceForbidden = "2.4.5";

    public const string ErrorGraphicInvalidPatternDefinition = "2.4.6";

    public const string ErrorGraphicInvalidColorSpaceAlternate = "2.4.7";

    public const string ErrorGraphicInvalidColorSpaceIndexed = "2.4.8";

    public const string ErrorGraphicInvalidColorSpaceForbidden = "2.4.9";

    public const string ErrorGraphicInvalidColorSpaceTooManyComponentsDevicen = "2.4.10";

    public const string ErrorGraphicInvalidColorSpaceIccbased = "2.4.11";

    public const string ErrorGraphicMissingColorSpaceIccbased = "2.4.12";

    public const string ErrorFontsMain = "3";

    public const string ErrorFontsInvalidData = "3.1";

    public const string ErrorFontsDictionaryInvalid = "3.1.1";

    public const string ErrorFontsDescriptorInvalid = "3.1.2";

    public const string ErrorFontsFontFilexInvalid = "3.1.3";

    public const string ErrorFontsCharsetMissingForSubset = "3.1.4";

    public const string ErrorFontsEncoding = "3.1.5";

    public const string ErrorFontsMetrics = "3.1.6";

    public const string ErrorFontsCidkeyedInvalid = "3.1.7";

    public const string ErrorFontsCidkeyedSysinfo = "3.1.8";

    public const string ErrorFontsCidkeyedCidtogid = "3.1.9";

    public const string ErrorFontsCidkeyedCmapInvalidOrMissing = "3.1.10";

    public const string ErrorFontsCidsetMissingForSubset = "3.1.11";

    public const string ErrorFontsEncodingError = "3.1.12";

    public const string ErrorFontsEncodingIo = "3.1.13";

    public const string ErrorFontsUnknownFontType = "3.1.14";

    public const string ErrorFontsDamaged = "3.2";

    public const string ErrorFontsType1Damaged = "3.2.1";

    public const string ErrorFontsTruetypeDamaged = "3.2.2";

    public const string ErrorFontsCidDamaged = "3.2.3";

    public const string ErrorFontsType3Damaged = "3.2.4";

    public const string ErrorFontsCidCmapDamaged = "3.2.5";

    public const string ErrorFontsGlyph = "3.3";

    public const string ErrorFontsGlyphMissing = "3.3.1";

    public const string ErrorFontsUnknownFontRef = "3.3.2";

    public const string ErrorTransparencyMain = "4";

    public const string ErrorTransparencyExtGraphicalState = "4.1";

    public const string ErrorTransparencyExtGsSoftMask = "4.1.1";

    public const string ErrorTransparencyExtGsCa = "4.1.2";

    public const string ErrorTransparencyExtGsBlendMode = "4.1.3";

    public const string ErrorAnnotMain = "5";

    public const string ErrorAnnotMissingFields = "5.1";

    public const string ErrorAnnotMissingSubtype = "5.1.1";

    public const string ErrorAnnotMissingApNContent = "5.1.2";

    public const string ErrorAnnotMissingAnnotationDictionary = "5.1.3";

    public const string ErrorAnnotForbiddenElement = "5.2";

    public const string ErrorAnnotForbiddenSubtype = "5.2.1";

    public const string ErrorAnnotForbiddenFlag = "5.2.2";

    public const string ErrorAnnotForbiddenColor = "5.2.3";

    public const string ErrorAnnotForbiddenDest = "5.2.4";

    public const string ErrorAnnotForbiddenAa = "5.2.5";

    public const string ErrorAnnotNotRecommendedFlag = "5.2.6";

    public const string ErrorAnnotCatalogForbiddenAa = "5.2.7";

    public const string ErrorAnnotInvalidElement = "5.3";

    public const string ErrorAnnotInvalidApContent = "5.3.1";

    public const string ErrorAnnotInvalidCa = "5.3.2";

    public const string ErrorAnnotInvalidDest = "5.3.3";

    public const string ErrorActionMain = "6";

    public const string ErrorActionInvalidActions = "6.1";

    public const string ErrorActionMisingKey = "6.1.1";

    public const string ErrorActionInvalidType = "6.1.3";

    public const string ErrorActionHideHInvalid = "6.1.4";

    public const string ErrorActionMissingActionDictionary = "6.1.5";

    public const string ErrorActionForbiddenActions = "6.2";

    public const string ErrorActionForbiddenActionsNamed = "6.2.1";

    public const string ErrorActionForbiddenAdditionalAction = "6.2.2";

    public const string ErrorActionForbiddenAdditionalActionsField = "6.2.3";

    public const string ErrorActionForbiddenWidgetActionField = "6.2.4";

    public const string ErrorActionForbiddenActionsExplicitlyForbidden = "6.2.5";

    public const string ErrorActionForbiddenActionsUndef = "6.2.6";

    public const string ErrorMetadataMain = "7";

    public const string ErrorMetadataFormat = "7.1";

    public const string ErrorMetadataPropertyUnknown = "7.1.1";

    public const string ErrorMetadataPropertyFormat = "7.1.2";

    public const string ErrorMetadataFormatUnknown = "7.1.3";

    public const string ErrorMetadataFormatStream = "7.1.4";

    public const string ErrorMetadataFormatXpacket = "7.1.5";

    public const string ErrorMetadataMismatch = "7.2";

    public const string ErrorMetadataXpacketDeprecated = "7.0.0";

    public const string ErrorMetadataAbsentDescriptionSchema = "7.3";

    public const string ErrorMetadataNsUriMissing = "7.4";

    public const string ErrorMetadataWrongNsUri = "7.4.1";

    public const string ErrorMetadataWrongNsPrefix = "7.4.2";

    public const string ErrorMetadataPropertyMissing = "7.5";

    public const string ErrorMetadataUnknownValuetype = "7.6";

    public const string ErrorMetadataPdfaIdMissing = "7.11";

    public const string ErrorMetadataInvalidPdfaConformance = "7.11.1";

    public const string ErrorMetadataInvalidPdfaVersionId = "7.11.2";

    public const string ErrorMetadataRdfAboutAttributeMissing = "7.0";

    public const string ErrorMetadataRdfAboutAttributeInequalValue = "7.0.1";

    public const string ErrorMetadataCategoryPropertyInvalid = "7.5.1";

    public const string ErrorMetadataDictInfoCorrupt = "7.12";

    public const string ErrorPdfProcessing = "8";

    public const string ErrorPdfProcessingMissing = "8.1";
}
