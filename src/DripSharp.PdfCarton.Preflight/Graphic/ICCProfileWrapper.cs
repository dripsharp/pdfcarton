// Mechanically translated from: org/apache/pdfbox/preflight/graphic/ICCProfileWrapper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;

namespace DripSharp.PdfCarton.Preflight.Graphic;

public class ICCProfileWrapper {
    readonly IccProfile profile = null;

    readonly IccColorSpace colorSpace = null;

    public ICCProfileWrapper(IccProfile _profile) {
        this.profile = _profile;
        this.colorSpace = new IccColorSpace(_profile);
    }

    public virtual int ColorSpaceType => this.colorSpace.Type;

    public virtual IccProfile Profile => this.profile;

    public virtual bool IsRGBColorSpace => ColorSpace.TYPE_RGB == this.colorSpace.Type;

    public virtual bool IsCMYKColorSpace => ColorSpace.TYPE_CMYK == this.colorSpace.Type;

    public virtual bool IsGrayColorSpace => ColorSpace.TYPE_GRAY == this.colorSpace.Type;

    static ICCProfileWrapper SearchFirstICCProfile(PreflightContext context) {
        var document = context.Document;
        var catalog = document.DocumentCatalog;
        var outputIntents = catalog.COSObject.GetCOSArray(COSName.OutputIntents);
        if (outputIntents == null) {
            return null;
        }
        for (int i = 0; i < outputIntents.Count; ++i) {
            // The validation of the catalog reports one that is not a dictionary.
            var outputIntentDict = outputIntents.GetObject(i) as COSDictionary;
            var destOutputProfile = outputIntentDict?.GetDictionaryObject(COSName.DestOutputProfile);
            if (destOutputProfile is COSStream) {
                try {
                    using (Stream @is = ((COSStream)destOutputProfile).CreateInputStream()) {
                        return new ICCProfileWrapper(DrawingHelpers.GetIccProfile(@is));
                    }
                } catch (Exception e) when (e is IndexOutOfRangeException or ArgumentException) {
                    context.AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicOutputIntentIccProfileInvalid,
                            $"DestOutputProfile isn't a valid ICCProfile. Caused by : {e.Message}",
                            e
                        )
                    );
                } catch (IOException e) {
                    context.AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicOutputIntentIccProfileInvalid,
                            $"Unable to parse the ICCProfile. Caused by : {e.Message}",
                            e
                        )
                    );
                }
            }
        }
        return null;
    }

    public static ICCProfileWrapper GetOrSearchICCProfile(PreflightContext context) {
        var profileWrapper = context.IccProfileWrapper;
        if (profileWrapper == null && !context.IsIccProfileAlreadySearched) {
            profileWrapper = context.Memory.DoOnce(() => SearchFirstICCProfile(context));
            context.IsIccProfileAlreadySearched = true;
        }
        return profileWrapper;
    }
}
