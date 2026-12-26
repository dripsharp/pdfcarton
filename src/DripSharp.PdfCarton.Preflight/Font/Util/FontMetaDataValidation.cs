// Mechanically translated from: org/apache/pdfbox/preflight/font/util/FontMetaDataValidation.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Preflight.Font.Container;
using DripSharp.PdfCarton.Preflight.Font.Descriptor;
using DripSharp.PdfCarton.Xmp;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Font.Util;

public class FontMetaDataValidation {
    public virtual IList<ValidationResult.ValidationError> ValidatePDFAIdentifer(
        XMPMetadata metadata,
        PDFontDescriptor fontDesc
    ) {
        IList<ValidationResult.ValidationError> ve = new List<ValidationResult.ValidationError>();
        AnalyseFontName(metadata, fontDesc, ve);
        AnalyseRights(metadata, fontDesc, ve);
        return ve;
    }

    public virtual bool AnalyseFontName(
        XMPMetadata metadata,
        PDFontDescriptor fontDesc,
        IList<ValidationResult.ValidationError> ve
    ) {
        var fontName = fontDesc.FontName;
        var noSubSetName = fontName;
        if (FontDescriptorHelper<IFontContainer>.IsSubSet(fontName)) {
            noSubSetName = JavaCompat.StringSplit(fontName, "\\+", 0)[1];
        }
        var dc = metadata.DublinCoreSchema;
        if (dc != null && dc.TitleProperty != null) {
            string defaultTitle;
            try {
                defaultTitle = dc.GetTitle("x-default");
            } catch (BadFieldValueException) {
                ve.Add(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorMetadataPropertyFormat,
                        "Title property of XMP information is not a multi-lingual property"
                    )
                );
                return false;
            }
            if (defaultTitle != null) {
                if (defaultTitle != fontName && noSubSetName != null && defaultTitle != noSubSetName) {
                    ve.Add(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorMetadataMismatch,
                            "FontName present in the FontDescriptor dictionary doesn't match with XMP information dc:title of the Font File Stream."
                        )
                    );
                    return false;
                }
                return true;
            } else {
                var it = JavaCompat.Iterator(dc.TitleProperty.Container.AllProperties);
                bool empty = true;
                while (it.HasNext) {
                    empty = false;
                    var tmp = it.Next();
                    if (tmp is TextType) {
                        var val = ((TextType)tmp).StringValue;
                        if (val == fontName || val == noSubSetName) {
                            return true;
                        }
                    }
                }
                if (empty) {
                    ve.Add(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorMetadataPropertyMissing,
                            "FontName present in the FontDescriptor dictionary can't be found in XMP information the Font File Stream."
                        )
                    );
                } else {
                    ve.Add(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorMetadataMismatch,
                            "FontName present in the FontDescriptor dictionary doesn't match with XMP information dc:title of the Font File Stream."
                        )
                    );
                }
                return false;
            }
        }
        return true;
    }

    public virtual bool AnalyseRights(
        XMPMetadata metadata,
        PDFontDescriptor fontDesc,
        IList<ValidationResult.ValidationError> ve
    ) {
        var dc = metadata.DublinCoreSchema;
        if (dc != null) {
            var copyrights = dc.RightsProperty;
            if (copyrights == null
                || copyrights.Container == null
                || copyrights.Container.AllProperties.Count == 0
            ) {
                ve.Add(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorMetadataPropertyMissing,
                        "CopyRights is missing from the XMP information (dc:rights) of the Font File Stream."
                    )
                );
                return false;
            }
        }
        var rights = metadata.XMPRightsManagementSchema;
        if (rights != null) {
            var marked = rights.MarkedProperty;
            if (marked != null && !(bool)marked.Value) {
                ve.Add(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorMetadataPropertyMissing,
                        "the XMP information (xmpRights:Marked) is invalid for the Font File Stream."
                    )
                );
                return false;
            }
        }
        return true;
    }
}
