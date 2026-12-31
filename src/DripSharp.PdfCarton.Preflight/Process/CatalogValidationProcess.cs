// Mechanically translated from: org/apache/pdfbox/preflight/process/CatalogValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Preflight.Graphic;
using DripSharp.PdfCarton.Preflight.Utils;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Process;

public class CatalogValidationProcess : AbstractProcess {
    static readonly IList<string> listICC = JavaCompat.AsList(
        "FOGRA43",
        "CGATS TR 006",
        "CGATS TR006",
        "FOGRA39",
        "JC200103",
        "FOGRA27",
        "EUROSB104",
        "FOGRA45",
        "FOGRA46",
        "FOGRA41",
        "CGATS TR 001",
        "CGATS TR001",
        "CGATS TR 003",
        "CGATS TR003",
        "CGATS TR 005",
        "CGATS TR005",
        "FOGRA28",
        "JCW2003",
        "EUROSB204",
        "FOGRA47",
        "FOGRA44",
        "FOGRA29",
        "JC200104",
        "FOGRA40",
        "FOGRA30",
        "FOGRA42",
        "IFRA26",
        "JCN2002",
        "CGATS TR 002",
        "CGATS TR002",
        "FOGRA33",
        "FOGRA37",
        "FOGRA31",
        "FOGRA35",
        "FOGRA32",
        "FOGRA34",
        "FOGRA36",
        "FOGRA38",
        "sRGB",
        "sRGB IEC61966-2.1",
        "Adobe RGB (1998)",
        "bg-sRGB",
        "sYCC",
        "scRGB",
        "scRGB-nl",
        "scYCC-nl",
        "ROMM RGB",
        "RIMM RGB",
        "ERIMM RGB",
        "eciRGB",
        "opRGB"
    );

    PDDocumentCatalog catalog = null;

    public CatalogValidationProcess() { }

    bool IsStandardICCCharacterization(string name) {
        return JavaCompat.Any(JavaCompat.Stream(listICC), (i) => i.Contains(name));
    }

    public override void Validate(PreflightContext ctx) {
        PDDocument pdfbox = ctx.Document;
        this.catalog = pdfbox.DocumentCatalog;
        if (this.catalog == null) {
            ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxNocatalog,
                    "There are no Catalog entry in the Document"
                )
            );
        } else {
            ValidateActions(ctx);
            ValidateLang(ctx);
            ValidateNames(ctx);
            ValidateOCProperties(ctx);
            ValidateOutputIntent(ctx);
        }
    }

    void ValidateActions(PreflightContext ctx) {
        ContextHelper.ValidateElement(
            ctx,
            this.catalog.COSObject,
            PreflightConfiguration.ActionsProcess
        );
        if (this.catalog.COSObject.ContainsKey(COSName.Aa)) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionForbiddenAdditionalAction,
                    "The AA field is forbidden for the Catalog  when the PDF is a PDF/A"
                )
            );
        }
    }

    void ValidateLang(PreflightContext ctx) {
        var lang = this.catalog.Language;
        if (lang != null
            && lang.Length != 0
            && !JavaCompat.StringMatches(lang, "[A-Za-z]{1,8}(-[A-Za-z]{1,8})*")
        ) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(PreflightConstants.ErrorSyntaxLangNotRfc1766)
            );
        }
    }

    void ValidateNames(PreflightContext ctx) {
        var names = this.catalog.Names;
        if (names != null) {
            if (names.EmbeddedFiles != null) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxTrailerCatalogEmbeddedfiles,
                        "EmbeddedFile entry is present in the Names dictionary"
                    )
                );
            }
            if (names.JavaScript != null) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorActionForbiddenActionsNamed,
                        "Javascript entry is present in the Names dictionary"
                    )
                );
            }
        }
    }

    void ValidateOCProperties(PreflightContext ctx) {
        if (this.catalog.OCProperties != null) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxTrailerCatalogOcproperties,
                    "A Catalog shall not contain the OCPProperties entry"
                )
            );
        }
    }

    void ValidateOutputIntent(PreflightContext ctx) {
        var outputIntents = this.catalog.COSObject.GetCOSArray(COSName.OutputIntents);
        IDictionary<COSObjectKey, bool> tmpDestOutputProfile =
            JavaCompat.NewJavaDictionary<COSObjectKey, bool>();
        if (outputIntents == null) {
            return;
        }
        for (int i = 0; i < outputIntents.Count; ++i) {
            var outputIntentDict = outputIntents.GetObject(i) as COSDictionary;
            if (outputIntentDict == null) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicOutputIntentInvalidEntry,
                        "OutputIntent object is null or isn't a dictionary"
                    )
                );
            } else {
                var sValue = outputIntentDict.GetCOSName(COSName.S);
                if (!COSName.GtsPdfa1.Equals(sValue)) {
                    AddValidationError(
                        ctx,
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicOutputIntentSValueInvalid,
                            "The S entry of the OutputIntent isn't GTS_PDFA1"
                        )
                    );
                    continue;
                }
                var outputConditionIdentifier =
                    outputIntentDict.GetString(COSName.OutputConditionIdentifier);
                if (outputConditionIdentifier == null) {
                    AddValidationError(
                        ctx,
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicOutputIntentInvalidEntry,
                            "The OutputIntentCondition is missing"
                        )
                    );
                    continue;
                }
                var destOutputProfile = outputIntentDict.GetItem(COSName.DestOutputProfile);
                ValidateICCProfile(destOutputProfile, tmpDestOutputProfile, ctx);
                var config = ctx.Config;
                if (config.IsLazyValidation && !IsStandardICCCharacterization(outputConditionIdentifier)) {
                    var info = outputIntentDict.GetString(COSName.Info);
                    if (info == null || info.Length == 0) {
                        var error = new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicOutputIntentInvalidEntry,
                            "The Info entry of a OutputIntent dictionary is missing"
                        );
                        error.IsWarning = true;
                        AddValidationError(ctx, error);
                    }
                }
            }
        }
    }

    void ValidateICCProfile(
        COSBase destOutputProfile,
        IDictionary<COSObjectKey, bool> mapDestOutputProfile,
        PreflightContext ctx
    ) {
        try {
            if (destOutputProfile is not COSObject) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicOutputIntentInvalidEntry,
                        $"OutputIntent object should be a reference: {destOutputProfile?.ShortText}"
                    )
                );
                return;
            }
            var cosObj = (COSObject)destOutputProfile;
            var key = cosObj.Key;
            if (JavaCompat.MapContainsKey(mapDestOutputProfile, key)) {
                return;
            } else {
                if (mapDestOutputProfile.Count > 0) {
                    AddValidationError(
                        ctx,
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicOutputIntentIccProfileMultiple,
                            $"More than one ICCProfile is defined: {destOutputProfile}"
                        )
                    );
                    return;
                }
            }
            mapDestOutputProfile[key] = true;
            var localDestOutputProfile = cosObj.GetObject();
            if (localDestOutputProfile is not COSStream) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicOutputIntentInvalidEntry,
                        "OutputIntent object must be a stream"
                    )
                );
                return;
            }
            var stream = (COSStream)localDestOutputProfile;
            var array = new COSArray();
            array.Add(COSName.Iccbased);
            array.Add(stream);
            var iccBased = PDICCBased.Create(array, (PDResources)null);
            var cfg = ctx.Config;
            var csFact = cfg.ColorSpaceHelperFact;
            var csHelper = csFact.GetColorSpaceHelper(
                ctx,
                iccBased,
                ColorSpaceHelperFactory.ColorSpaceRestriction.NoRestriction
            );
            csHelper.Validate();
            if (ctx.IccProfileWrapper == null) {
                using (Stream @is = stream.CreateInputStream()) {
                    ctx.IccProfileWrapper = new ICCProfileWrapper(DrawingHelpers.GetIccProfile(@is));
                }
            }
        } catch (Exception e) when (e is ArgumentException or IndexOutOfRangeException) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicOutputIntentIccProfileInvalid,
                    $"DestOutputProfile isn't a valid ICCProfile: {e.Message}",
                    e
                )
            );
        } catch (IOException e) {
            throw new ValidationException("Unable to parse the ICC Profile.", e);
        }
    }
}
