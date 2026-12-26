// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Graphics.State;

public class RenderingIntentTest {
    [Theory]
    [InlineData("AbsoluteColorimetric", RenderingIntent.AbsoluteColorimetric)]
    [InlineData("RelativeColorimetric", RenderingIntent.RelativeColorimetric)]
    [InlineData("Perceptual", RenderingIntent.Perceptual)]
    [InlineData("Saturation", RenderingIntent.Saturation)]
    [InlineData("", RenderingIntent.RelativeColorimetric)]
    [InlineData("0", RenderingIntent.RelativeColorimetric)]
    [InlineData("saturation", RenderingIntent.RelativeColorimetric)]
    public void ReadsNames(string name, RenderingIntent expected) {
        var dictionary = new COSDictionary();
        dictionary.SetName(COSName.Ri, name);
        Assert.Equal(expected, new PDExtendedGraphicsState(dictionary).RenderingIntent);
    }

    [Fact]
    public void IsNullWithoutEntry() {
        var state = new PDExtendedGraphicsState();
        Assert.Null(state.RenderingIntent);
        state.RenderingIntent = RenderingIntent.Saturation;
        Assert.Equal("Saturation", state.COSObject.GetNameAsString(COSName.Ri));
        state.RenderingIntent = null;
        Assert.False(state.COSObject.ContainsKey(COSName.Ri));
    }

    [Theory]
    [InlineData(RenderingMode.Fill, true, false, false)]
    [InlineData(RenderingMode.Stroke, false, true, false)]
    [InlineData(RenderingMode.FillStroke, true, true, false)]
    [InlineData(RenderingMode.Neither, false, false, false)]
    [InlineData(RenderingMode.FillClip, true, false, true)]
    [InlineData(RenderingMode.StrokeClip, false, true, true)]
    [InlineData(RenderingMode.FillStrokeClip, true, true, true)]
    [InlineData(RenderingMode.NeitherClip, false, false, true)]
    public void RenderingModes(RenderingMode mode, bool fill, bool stroke, bool clip) {
        Assert.Equal(fill, mode.IsFill());
        Assert.Equal(stroke, mode.IsStroke());
        Assert.Equal(clip, mode.IsClip());
    }
}
