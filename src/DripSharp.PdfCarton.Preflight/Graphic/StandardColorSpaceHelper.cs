// Mechanically translated from: org/apache/pdfbox/preflight/graphic/StandardColorSpaceHelper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Graphic;

public class StandardColorSpaceHelper : IColorSpaceHelper {
    protected internal PreflightContext Context = null;

    protected internal ICCProfileWrapper Iccpw = null;

    protected internal PDColorSpace Pdcs = null;

    // The device color spaces whose default ones are being checked.
    readonly HashSet<string> defaultsInUse = new HashSet<string>();

    // Whether the default color spaces are left out, and a device color space is just that.
    bool ignoresDefaults;

    protected internal StandardColorSpaceHelper(PreflightContext _context, PDColorSpace _cs) {
        this.Context = _context;
        this.Pdcs = _cs;
    }

    public void Validate() {
        if (this.Pdcs == null) {
            throw new ValidationException("Unable to create a PDColorSpace with the value null");
        }
        this.Iccpw = ICCProfileWrapper.GetOrSearchICCProfile(this.Context);
        this.ignoresDefaults = false;
        this.Context.Memory.ValidateColorSpace(
            this.Pdcs,
            GetType(),
            () => ProcessAllColorSpace(this.Pdcs)
        );
    }

    protected internal void ProcessAllColorSpace(PDColorSpace colorSpace) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var cs = EnumNames.Parse<ColorSpaces>(colorSpace.Name);
        switch (cs) {
            case ColorSpaces.DeviceRGB:
            case ColorSpaces.RGB:
                ProcessRGBColorSpace(colorSpace);
                break;
            case ColorSpaces.DeviceCMYK:
            case ColorSpaces.CMYK:
                ProcessCYMKColorSpace(colorSpace);
                break;
            case ColorSpaces.CalRGB:
            case ColorSpaces.CalGray:
            case ColorSpaces.Lab:
                ProcessCalibratedColorSpace(colorSpace);
                break;
            case ColorSpaces.DeviceGray:
            case ColorSpaces.G:
                ProcessGrayColorSpace(colorSpace);
                break;
            case ColorSpaces.ICCBased:
                ProcessICCBasedColorSpace(colorSpace);
                break;
            case ColorSpaces.DeviceN:
                ProcessDeviceNColorSpace(colorSpace);
                break;
            case ColorSpaces.Indexed:
            case ColorSpaces.I:
                ProcessIndexedColorSpace(colorSpace);
                break;
            case ColorSpaces.Separation:
                ProcessSeparationColorSpace(colorSpace);
                break;
            case ColorSpaces.Pattern:
                ProcessPatternColorSpace(colorSpace);
                break;
            default:
                this.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicInvalidUnknownColorSpace,
                        $"{cs} is unknown as ColorSpace"
                    )
                );
                break;
        }
    }

    protected internal virtual void ProcessRGBColorSpace(PDColorSpace colorSpace) {
        if (!ProcessDefaultColorSpace(colorSpace)) {
            if (this.Iccpw == null) {
                this.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicInvalidColorSpaceMissing,
                        "DestOutputProfile is missing"
                    )
                );
            } else {
                if (!this.Iccpw.IsRGBColorSpace) {
                    this.Context.AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicInvalidColorSpaceRgb,
                            "DestOutputProfile isn't RGB ColorSpace"
                        )
                    );
                }
            }
        }
    }

    protected internal virtual void ProcessCYMKColorSpace(PDColorSpace colorSpace) {
        if (!ProcessDefaultColorSpace(colorSpace)) {
            if (this.Iccpw == null) {
                this.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicInvalidColorSpaceMissing,
                        "DestOutputProfile is missing"
                    )
                );
            } else {
                if (!this.Iccpw.IsCMYKColorSpace) {
                    this.Context.AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicInvalidColorSpaceCmyk,
                            "DestOutputProfile isn't CMYK ColorSpace"
                        )
                    );
                }
            }
        }
    }

    protected internal virtual void ProcessPatternColorSpace(PDColorSpace colorSpace) {
        if (this.Iccpw == null) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicInvalidColorSpaceMissing,
                    "DestOutputProfile is missing"
                )
            );
        }
    }

    protected internal virtual void ProcessGrayColorSpace(PDColorSpace colorSpace) {
        if (!ProcessDefaultColorSpace(colorSpace) && this.Iccpw == null) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicInvalidColorSpaceMissing,
                    "DestOutputProfile is missing"
                )
            );
        }
    }

    protected internal virtual void ProcessCalibratedColorSpace(PDColorSpace colorSpace) { }

    protected internal virtual void ProcessICCBasedColorSpace(PDColorSpace colorSpace) {
        var iccBased = (PDICCBased)colorSpace;
        try {
            var iccp = this.Context.Memory.GetProfile(iccBased.PDStream);
            var alternateColorSpace = iccBased.AlternateColorSpace;
            if (alternateColorSpace != null) {
                var altCsId = EnumNames.Parse<ColorSpaces>(alternateColorSpace.Name);
                if (altCsId == ColorSpaces.Pattern) {
                    this.Context.AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicInvalidPatternColorSpaceForbidden,
                            "Pattern is forbidden as AlternateColorSpace of a ICCBased"
                        )
                    );
                }
                if (!ValidateICCProfileNEntry(iccBased.PDStream.COSObject, iccp)) {
                    return;
                }
                if (!ValidateICCProfileVersion(iccp)) {
                    return;
                }
                ValidateICCProfileAlternateEntry(iccBased, alternateColorSpace);
            }
        } catch (Exception e) when (e is ArgumentException or IndexOutOfRangeException) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicInvalidColorSpaceIccbased,
                    $"ICCBased color space is invalid: {e.Message}",
                    e
                )
            );
        } catch (IOException e) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicInvalidColorSpace,
                    $"Unable to read ICCBase color space: {e.Message}",
                    e
                )
            );
        }
    }

    protected internal virtual void ProcessDeviceNColorSpace(PDColorSpace colorSpace) {
        var deviceN = (PDDeviceN)colorSpace;
        try {
            if (this.Iccpw == null) {
                this.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicInvalidColorSpaceMissing,
                        "DestOutputProfile is missing"
                    )
                );
                return;
            }
            var cosAlt = ((COSArray)colorSpace.COSObject).GetObject(2);
            var altColor = this.Context.Memory.CreateColorSpace(cosAlt);
            if (altColor != null) {
                ProcessAllColorSpace(altColor);
            }
            int numberOfColorants = 0;
            var attr = deviceN.Attributes;
            if (attr != null) {
                var colorants = attr.GetColorants((PDResources)null);
                numberOfColorants = colorants.Count;
                JavaCompat.ForEach(
                    JavaCompat.StreamFilter(
                        JavaCompat.Stream(colorants.Values),
                        (value0) => value0 is not null
                    ),
                    ProcessAllColorSpace
                );
                var process = attr.Process;
                if (process != null) {
                    ProcessAllColorSpace(process.ColorSpace);
                }
            }
            var numberOfComponents = deviceN.NumberOfComponents;
            if (numberOfColorants > PreflightConstants.MaxDeviceNLimit
                || numberOfComponents > PreflightConstants.MaxDeviceNLimit
            ) {
                this.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicInvalidColorSpaceTooManyComponentsDevicen,
                        "DeviceN has too many tint components or colorants"
                    )
                );
            }
        } catch (IOException e) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicInvalidColorSpace,
                    $"Unable to read DeviceN color space : {e.Message}",
                    e
                )
            );
        }
    }

    protected internal virtual void ProcessIndexedColorSpace(PDColorSpace colorSpace) {
        var indexed = (PDIndexed)colorSpace;
        var based = indexed.BaseColorSpace;
        var cs = EnumNames.Parse<ColorSpaces>(based.Name);
        if (cs == ColorSpaces.Indexed || cs == ColorSpaces.I) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicInvalidColorSpaceIndexed,
                    "Indexed color space can't be used as Base color space"
                )
            );
            return;
        }
        if (cs == ColorSpaces.Pattern) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicInvalidColorSpaceIndexed,
                    "Pattern color space can't be used as Base color space"
                )
            );
            return;
        }
        ProcessAllColorSpace(based);
    }

    protected internal virtual void ProcessSeparationColorSpace(PDColorSpace colorSpace) {
        try {
            var cosAlt = ((COSArray)colorSpace.COSObject).GetObject(2);
            var altCol = this.Context.Memory.CreateColorSpace(cosAlt);
            if (altCol != null) {
                var acs = EnumNames.Parse<ColorSpaces>(altCol.Name);
                switch (acs) {
                    case ColorSpaces.Separation:
                    case ColorSpaces.DeviceN:
                    case ColorSpaces.Pattern:
                    case ColorSpaces.Indexed:
                    case ColorSpaces.I:
                        this.Context.AddValidationError(
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorGraphicInvalidColorSpaceAlternate,
                                $"{acs} color space can't be used as alternate color space"
                            )
                        );
                        break;
                    default:
                        ProcessAllColorSpace(altCol);
                        break;
                }
            }
        } catch (IOException e) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicInvalidColorSpace,
                    $"Unable to read Separation color space : {e.Message}",
                    e
                )
            );
        }
    }

    protected internal virtual bool ProcessDefaultColorSpace(PDColorSpace colorSpace) {
        bool result = false;
        if (this.ignoresDefaults) {
            return result;
        }
        var vPath = this.Context.ValidationPath;
        var resources = vPath.GetClosestPathElement<PDResources>(typeof(PDResources));
        if (resources != null) {
            PDColorSpace defaultCS = null;
            try {
                if (colorSpace.Name == nameof(ColorSpaces.DeviceCMYK)
                    && resources.HasColorSpace(COSName.DefaultCmyk)
                ) {
                    defaultCS = this.Context.Memory.GetColorSpace(resources, COSName.DefaultCmyk);
                } else {
                    if (colorSpace.Name == nameof(ColorSpaces.DeviceRGB)
                        && resources.HasColorSpace(COSName.DefaultRgb)
                    ) {
                        defaultCS =
                            this.Context.Memory.GetColorSpace(resources, COSName.DefaultRgb);
                    } else {
                        if (colorSpace.Name == nameof(ColorSpaces.DeviceGray)
                            && resources.HasColorSpace(COSName.DefaultGray)
                        ) {
                            defaultCS =
                                this.Context.Memory.GetColorSpace(resources, COSName.DefaultGray);
                        }
                    }
                }
            } catch (IOException e) {
                this.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicInvalidColorSpace,
                        $"Unable to read default color space : {e.Message}",
                        e
                    )
                );
            }
            if (defaultCS != null) {
                if (!this.defaultsInUse.Add(colorSpace.Name)) {
                    // Reported once. The others would only lead to it again, and in many ways.
                    this.ignoresDefaults = true;
                    this.Context.AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicInvalidColorSpace,
                            $"The default color space for {colorSpace.Name} needs itself"
                        )
                    );
                    return result;
                }
                var nbOfErrors = this.Context.Document.Result.ErrorCount;
                var isDevice = defaultCS is PDDeviceColorSpace;
                this.ignoresDefaults = isDevice;
                try {
                    ProcessAllColorSpace(defaultCS);
                } finally {
                    this.defaultsInUse.Remove(colorSpace.Name);
                    if (isDevice) {
                        this.ignoresDefaults = false;
                    }
                }
                var newNbOfErrors = this.Context.Document.Result.ErrorCount;
                result = nbOfErrors == newNbOfErrors;
            }
        }
        return result;
    }

    bool ValidateICCProfileVersion(ValidationMemory.Profile iccp) {
        var config = this.Context.Config;
        if (iccp.MajorVersion == 2) {
            if (iccp.MinorVersion > 64) {
                var error = new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicOutputIntentIccProfileTooRecent,
                    "Invalid version of the ICCProfile"
                );
                error.IsWarning = config.IsLazyValidation;
                this.Context.AddValidationError(error);
                return false;
            }
        } else {
            if (iccp.MajorVersion > 2) {
                var error = new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicOutputIntentIccProfileTooRecent,
                    "Invalid version of the ICCProfile"
                );
                error.IsWarning = config.IsLazyValidation;
                this.Context.AddValidationError(error);
                return false;
            }
        }
        return true;
    }

    bool ValidateICCProfileNEntry(COSStream stream, ValidationMemory.Profile iccp) {
        var nValue = stream.GetItem(COSName.N);
        if (nValue == null) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicOutputIntentInvalidEntry,
                    "/N entry of ICC profile is mandatory"
                )
            );
            return false;
        }
        if (nValue is not COSInteger) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicOutputIntentInvalidEntry,
                    $"/N entry of ICC profile must be a number, but is {nValue.ShortText}"
                )
            );
            return false;
        }
        var nNumberValue = ((COSNumber)nValue).IntValue;
        if (nNumberValue != 1 && nNumberValue != 3 && nNumberValue != 4) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicOutputIntentInvalidEntry,
                    $"/N entry of ICC profile must be 1, 3 or 4, but is {nNumberValue}"
                )
            );
            return false;
        }
        if (iccp.Components != nNumberValue) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicOutputIntentInvalidEntry,
                    $"/N entry of ICC profile is {nNumberValue} but the ICC profile has {iccp.Components} components"
                )
            );
            return false;
        }
        return true;
    }

    void ValidateICCProfileAlternateEntry(PDICCBased iccBased, PDColorSpace alternateColorSpace) {
        if (alternateColorSpace.NumberOfComponents != iccBased.NumberOfComponents) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicOutputIntentInvalidEntry,
                    $"/N entry of ICC profile is different ({iccBased.NumberOfComponents}) than alternate entry colorspace component count ({alternateColorSpace.NumberOfComponents})"
                )
            );
        }
    }
}
