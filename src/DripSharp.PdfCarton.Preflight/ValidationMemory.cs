// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Preflight.Utils;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight;

/// <summary>
/// What preflight has read and validated in a document, so that a small operator or character code
/// that names something large does not make it read that again. What is read is kept for the
/// document. Outcomes are kept for a page, as they depend on it and their errors have its number,
/// and every use adds the errors again.
/// </summary>
sealed class ValidationMemory(PreflightContext context) {
    /// <summary>What preflight needs to know of an ICC profile, without its data.</summary>
    internal readonly record struct Profile(int Components, int MajorVersion, int MinorVersion);

    // The profile of an ICCBased color space is the only thing that matters in it.
    readonly Dictionary<
        (COSDictionary? Resources, COSBase Object, bool IsProfile),
        (JavaSoftReference<PDColorSpace>? ColorSpace, IOException? Error)
    > colorSpaces = [];

    readonly Dictionary<COSStream, (Profile Profile, Exception? Error)> profiles = [];

    readonly ColorSpaceNesting nesting = new();

    // Null outside a page.
    PageOutcomes? page;

    // The errors since the start of what is being validated, if that is to be remembered.
    List<ValidationResult.ValidationError>? recorded;

    /// <summary>How often something was read or validated, and not remembered. For tests.</summary>
    internal int ColorSpacesRead { get; private set; }

    internal int ProfilesRead { get; private set; }

    internal int ColorSpacesValidated { get; private set; }

    internal int GlyphsValidated { get; private set; }

    internal void StartPage() => page = new PageOutcomes();

    internal void EndPage() => page = null;

    internal void Record(ValidationResult.ValidationError error) {
        // One more than the result can have, so that it also says that some are left out.
        if (recorded != null && recorded.Count <= context.Config.MaxErrors) {
            recorded.Add(error);
        }
    }

    /// <summary>
    /// Does something that is done once for the document, whatever needs it first. Its errors are
    /// not those of what is being validated, so other uses of that do not have them.
    /// </summary>
    internal T DoOnce<T>(Func<T> get) {
        var outer = recorded;
        recorded = null;
        try {
            return get();
        } finally {
            recorded = outer;
        }
    }

    /// <summary>As <see cref="PDResources.GetColorSpace(COSName)"/>.</summary>
    internal PDColorSpace GetColorSpace(PDResources resources, COSName name) {
        var found =
            resources.COSObject.GetCOSDictionary(COSName.Colorspace)?.GetDictionaryObject(name);
        var key = ProfileOf(found) is { } profile
            ? ((COSDictionary?)null, (COSBase)profile, true)
            : (resources.COSObject, name, false);
        return ReadColorSpace(key, found ?? name, resources, () => resources.GetColorSpace(name));
    }

    /// <summary>As <see cref="PDColorSpace.Create(COSBase)"/>.</summary>
    internal PDColorSpace CreateColorSpace(COSBase? colorSpace) {
        var found = colorSpace is COSObject reference ? reference.GetObject() : colorSpace;
        if (found == null) {
            return PDColorSpace.Create(colorSpace);
        }
        var profile = ProfileOf(found);
        return ReadColorSpace(
            (null, profile ?? found, profile != null),
            found,
            null,
            () => PDColorSpace.Create(colorSpace)
        );
    }

    static COSStream? ProfileOf(COSBase? colorSpace) => colorSpace is COSArray { Count: > 1 } array
        && COSName.Iccbased.Equals(array.GetObject(0))
            ? array.GetObject(1) as COSStream
            : null;

    PDColorSpace ReadColorSpace(
        (COSDictionary? Resources, COSBase Object, bool IsProfile) key,
        COSBase colorSpaceObject,
        PDResources? resources,
        Func<PDColorSpace> read
    ) {
        if (colorSpaces.TryGetValue(key, out var known)) {
            if (known.Error != null) {
                throw known.Error;
            }
            if (known.ColorSpace?.Get() is { } remembered) {
                return remembered;
            }
        }
        ColorSpacesRead++;
        using var budget = PageBudget.Begin();
        try {
            nesting.Check(colorSpaceObject, resources);
            var colorSpace = read();
            // Without time left, a color space can become its alternate one.
            if (colorSpace != null && !budget.Exceeded) {
                colorSpaces[key] = (new JavaSoftReference<PDColorSpace>(colorSpace), null);
            }
            return colorSpace!;
        } catch (IOException e) when (!budget.Exceeded) {
            colorSpaces[key] = (null, e);
            throw;
        }
    }

    /// <summary>Reads the profile of an ICCBased color space, or throws what reading it threw.</summary>
    internal Profile GetProfile(PDStream stream) {
        if (!profiles.TryGetValue(stream.COSObject, out var known)) {
            ProfilesRead++;
            using var budget = PageBudget.Begin();
            try {
                using var input = stream.CreateInputStream();
                var profile = DrawingHelpers.GetIccProfile(input);
                known.Profile = new Profile(
                    profile.NumberOfComponents,
                    profile.MajorVersion,
                    profile.MinorVersion
                );
            } catch (Exception e)
                when (e is ArgumentException or IndexOutOfRangeException or IOException
                    && !budget.Exceeded
                ) {
                known.Error = e;
            }
            profiles.Add(stream.COSObject, known);
        }
        return known.Error == null ? known.Profile : throw known.Error;
    }

    /// <summary>
    /// Validates a color space once for a page, for each kind of helper, and for each set of
    /// default color spaces that it can be checked with.
    /// </summary>
    internal void ValidateColorSpace(PDColorSpace colorSpace, Type helper, Action validate) {
        // What a helper of someone else looks at is not known.
        if (page == null || helper.Assembly != typeof(ValidationMemory).Assembly) {
            ColorSpacesValidated++;
            validate();
            return;
        }
        var outcomes = page.ColorSpaces.GetOrCreateValue(colorSpace);
        var key = (helper, ContextHelper.DefaultColorSpaces(context.ValidationPath));
        if (outcomes.TryGetValue(key, out var errors)) {
            AddAgain(errors);
            return;
        }
        ColorSpacesValidated++;
        outcomes[key] = ErrorsOf(validate);
    }

    /// <summary>
    /// Validates a glyph procedure once for a page and for the resources it uses, and returns its
    /// width. What ends with an exception ends the validation of the font, and is not remembered.
    /// </summary>
    internal float ValidateGlyph(PDType3CharProc glyph, Func<float> validate) {
        var stream = glyph.COSObject;
        var key = (
            stream,
            stream.ContainsKey(COSName.Resources) ? null : glyph.Font.Resources?.COSObject,
            ContextHelper.DefaultColorSpaces(context.ValidationPath)
        );
        if (page != null && page.Glyphs.TryGetValue(key, out var known)) {
            AddAgain(known.Errors);
            return known.Width;
        }
        GlyphsValidated++;
        float width = 0;
        var errors = ErrorsOf(() => width = validate());
        if (page != null) {
            page.Glyphs[key] = (width, errors);
        }
        return width;
    }

    List<ValidationResult.ValidationError> ErrorsOf(Action validate) {
        var outer = recorded;
        var errors = recorded = [];
        try {
            validate();
        } finally {
            recorded = outer;
            errors.ForEach(Record);
        }
        return errors;
    }

    void AddAgain(List<ValidationResult.ValidationError> errors) {
        PageBudget.Check();
        foreach (var error in errors) {
            context.AddValidationError(error.Copy());
            if (context.Document.Result.LeavesOutErrors) {
                // The others were counted the first time, and there is no place for them.
                return;
            }
        }
    }

    sealed class PageOutcomes {
        internal ConditionalWeakTable<
            PDColorSpace,
            Dictionary<(Type Helper, COSDictionary? Defaults), List<ValidationResult.ValidationError>>
        > ColorSpaces { get; } = new();

        internal Dictionary<
            (COSStream Glyph, COSDictionary? Resources, COSDictionary? Defaults),
            (float Width, List<ValidationResult.ValidationError> Errors)
        > Glyphs { get; } = [];
    }
}
