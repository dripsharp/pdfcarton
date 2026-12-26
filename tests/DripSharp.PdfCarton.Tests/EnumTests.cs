// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DripSharp.PdfCarton.ContentStream;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.OptionalContent;
using DripSharp.PdfCarton.PdModel.Graphics.State;
using DripSharp.PdfCarton.PdModel.Interactive.ViewerPreferences;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Util.FileTypes;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;
using Xunit;
using FontName = DripSharp.PdfCarton.PdModel.Font.Standard14Fonts.FontName;

namespace DripSharp.PdfCarton.Tests;

// Missing and unknown values: an enum has no null, so its first member must not stand in for them.
public class EnumTests {
    [Theory]
    [InlineData("Seq", true)]
    [InlineData("seq", false)]
    [InlineData(" Seq", false)]
    [InlineData("2", false)]
    [InlineData("Bag, Seq", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void OnlyExactNamesAreRead(string name, bool expected) {
        Assert.Equal(expected, EnumNames.TryParse(name, out Cardinality value));
        Assert.Equal(expected ? Cardinality.Seq : default, value);
    }

    [Theory]
    [InlineData("Times-Roman", FontName.TimesRoman)]
    [InlineData("Arial,Bold", FontName.HelveticaBold)]
    [InlineData("TimesRoman", null)]
    [InlineData("Comic Sans", null)]
    [InlineData(null, null)]
    public void StandardFontNames(string name, FontName? expected) {
        Assert.Equal(expected, Standard14Fonts.GetMappedFontName(name));
        Assert.Equal(expected != null, Standard14Fonts.GetAFM(name) != null);
    }

    [Fact]
    public void StandardFontsHaveMetricsUnderTheirName() {
        foreach (var font in (FontName[])Enum.GetValues(typeof(FontName))) {
            Assert.Equal(font.GetName(), Standard14Fonts.GetAFM(font.GetName()).FontName);
        }
    }

    [Theory]
    [InlineData(new byte[] { 0xFF, 0xD8, 0xFF }, FileType.Jpeg)]
    [InlineData(new byte[] { 0x49, 0x49, 42, 0, 1 }, FileType.Tiff)]
    [InlineData(new byte[] { 0x49, 0x49, 42, 0, 16, 0, 0, 0, 67, 82 }, FileType.Cr2)]
    [InlineData(new byte[] { 0x49, 0x49 }, FileType.Unknown)]
    [InlineData(new byte[] { 1, 2, 3 }, FileType.Unknown)]
    [InlineData(new byte[0], FileType.Unknown)]
    public void FileTypes(byte[] bytes, FileType expected) =>
        Assert.Equal(expected, FileTypeDetector.DetectFileType(bytes));

    // The names in cache files that are already on disk.
    [Theory]
    [InlineData(FontFormat.Ttf, "TTF")]
    [InlineData(FontFormat.Otf, "OTF")]
    [InlineData(FontFormat.Pfb, "PFB")]
    public void FontFormatsInTheDiskCache(FontFormat format, string name) {
        Assert.Equal(name, FileSystemFontProvider.ToCacheName(format));
        Assert.Equal(format, FileSystemFontProvider.ParseCacheName(name));
    }

    [Fact]
    public void MissingViewerPreferencesReadAsDefaults() {
        var preferences = new PDViewerPreferences();
        Assert.Equal(NonFullScreenPageMode.UseNone, preferences.NonFullScreenPageMode);
        Assert.Equal(ReadingDirection.L2R, preferences.ReadingDirection);
        Assert.Equal(PageBoundary.CropBox, preferences.ViewArea);
        Assert.Equal(PageBoundary.CropBox, preferences.ViewClip);
        Assert.Equal(PageBoundary.CropBox, preferences.PrintArea);
        Assert.Equal(PageBoundary.CropBox, preferences.PrintClip);
        Assert.Equal(PrintScaling.AppDefault, preferences.PrintScaling);
        Assert.Null(preferences.Duplex);

        preferences.COSObject.SetName(COSName.PrintArea, "Page");
        preferences.COSObject.SetName(COSName.Duplex, "Both");
        Assert.Equal(PageBoundary.CropBox, preferences.PrintArea);
        Assert.Null(preferences.Duplex);
    }

    [Fact]
    public void ViewerPreferencesAreWrittenByName() {
        var preferences = new PDViewerPreferences {
            NonFullScreenPageMode = NonFullScreenPageMode.UseOC,
            ReadingDirection = ReadingDirection.R2L,
            ViewArea = PageBoundary.MediaBox,
            ViewClip = PageBoundary.BleedBox,
            PrintArea = PageBoundary.TrimBox,
            PrintClip = PageBoundary.ArtBox,
            Duplex = Duplex.DuplexFlipLongEdge,
            PrintScaling = PrintScaling.None,
        };
        string Name(string key) => preferences.COSObject.GetNameAsString(key);
        Assert.Equal("UseOC", Name("NonFullScreenPageMode"));
        Assert.Equal("R2L", Name("Direction"));
        Assert.Equal("MediaBox", Name("ViewArea"));
        Assert.Equal("BleedBox", Name("ViewClip"));
        Assert.Equal("TrimBox", Name("PrintArea"));
        Assert.Equal("ArtBox", Name("PrintClip"));
        Assert.Equal("DuplexFlipLongEdge", Name("Duplex"));
        Assert.Equal("None", Name("PrintScaling"));
        Assert.Equal(Duplex.DuplexFlipLongEdge, preferences.Duplex);
        preferences.Duplex = null;
        Assert.False(preferences.COSObject.ContainsKey(COSName.Duplex));
    }

    [Fact]
    public void OptionalContentStates() {
        var group = new PDOptionalContentGroup("layer");
        Assert.Null(group.GetRenderState(RenderDestination.View));
        var view = new COSDictionary();
        var usage = new COSDictionary();
        usage.SetItem(COSName.View, view);
        group.COSObject.SetItem(COSName.Usage, usage);
        Assert.Null(group.GetRenderState(RenderDestination.View));
        view.SetItem(COSName.ViewState, COSName.OFF);
        Assert.Equal(
            PDOptionalContentGroup.RenderState.Off,
            group.GetRenderState(RenderDestination.View)
        );
        Assert.Null(group.GetRenderState(RenderDestination.Print));

        var properties = new PDOptionalContentProperties();
        Assert.Equal(OptionalContentBaseState.On, properties.BaseState);
        foreach (var (state, name) in new[] {
            (OptionalContentBaseState.Off, "OFF"),
            (OptionalContentBaseState.Unchanged, "Unchanged"),
            (OptionalContentBaseState.On, "ON"),
        }) {
            properties.BaseState = state;
            Assert.Equal(state, properties.BaseState);
            Assert.Equal(
                name,
                properties.COSObject.GetCOSDictionary(COSName.D).GetNameAsString("BaseState")
            );
        }
    }

    [Fact]
    public void GraphicsStateStartsWithTheDefaultIntent() {
        var state = new PDGraphicsState(PDRectangle.A4);
        Assert.Equal(RenderingIntent.RelativeColorimetric, state.RenderingIntent);
        state.RenderingIntent = RenderingIntent.Perceptual;
        new PDExtendedGraphicsState().CopyIntoGraphicsState(state);
        Assert.Equal(RenderingIntent.Perceptual, state.RenderingIntent);
    }
}
