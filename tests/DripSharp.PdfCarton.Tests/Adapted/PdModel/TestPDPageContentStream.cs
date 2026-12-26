// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Graphics.Shading;
using DripSharp.PdfCarton.PdModel.Graphics.State;
using DripSharp.PdfCarton.Util;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel;

public class TestPDPageContentStream {
    internal virtual void TestSetCmykColors() {
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            using (var contentStream = new PDPageContentStream(
                doc,
                page,
                PDPageContentStream.AppendMode.Overwrite,
                true
            )) {
                contentStream.SetNonStrokingColor(0.1F, 0.2F, 0.3F, 0.4F);
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetNonStrokingColor(1.1F, 0, 0, 0),
                    null
                );
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetNonStrokingColor(0, 1.1F, 0, 0),
                    null
                );
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetNonStrokingColor(0, 0, 1.1F, 0),
                    null
                );
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetNonStrokingColor(0, 0, 0, 1.1F),
                    null
                );
            }
            var parser = new PDFStreamParser(page);
            var pageTokens = parser.Parse();
            JavaAssertions.Equal(0.1F, ((COSNumber)pageTokens[0]).FloatValue, null);
            JavaAssertions.Equal(0.2F, ((COSNumber)pageTokens[1]).FloatValue, null);
            JavaAssertions.Equal(0.3F, ((COSNumber)pageTokens[2]).FloatValue, null);
            JavaAssertions.Equal(0.4F, ((COSNumber)pageTokens[3]).FloatValue, null);
            JavaAssertions.Equal(
                OperatorName.NonStrokingCmyk,
                ((Operator)pageTokens[4]).Name,
                null
            );
            page = new PDPage();
            doc.AddPage(page);
            using (var contentStream = new PDPageContentStream(
                doc,
                page,
                PDPageContentStream.AppendMode.Overwrite,
                false
            )) {
                contentStream.SetStrokingColor(0.5F, 0.6F, 0.7F, 0.8F);
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetStrokingColor(1.1F, 0, 0, 0),
                    null
                );
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetStrokingColor(0, 1.1F, 0, 0),
                    null
                );
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetStrokingColor(0, 0, 1.1F, 0),
                    null
                );
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetStrokingColor(0, 0, 0, 1.1F),
                    null
                );
            }
            parser = new PDFStreamParser(page);
            pageTokens = parser.Parse();
            JavaAssertions.Equal(0.5F, ((COSNumber)pageTokens[0]).FloatValue, null);
            JavaAssertions.Equal(0.6F, ((COSNumber)pageTokens[1]).FloatValue, null);
            JavaAssertions.Equal(0.7F, ((COSNumber)pageTokens[2]).FloatValue, null);
            JavaAssertions.Equal(0.8F, ((COSNumber)pageTokens[3]).FloatValue, null);
            JavaAssertions.Equal(
                OperatorName.StrokingColorCmyk,
                ((Operator)pageTokens[4]).Name,
                null
            );
        }
    }

    internal virtual void TestSetRGBandGColors() {
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            using (var contentStream = new PDPageContentStream(
                doc,
                page,
                PDPageContentStream.AppendMode.Overwrite,
                true
            )) {
                contentStream.SetNonStrokingColor(0.1F, 0.2F, 0.3F);
                contentStream.SetNonStrokingColor(0.8F);
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetNonStrokingColor(1.1F, 0, 0),
                    null
                );
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetNonStrokingColor(0, 1.1F, 0),
                    null
                );
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetNonStrokingColor(0, 0, 1.1F),
                    null
                );
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetNonStrokingColor(1.1F),
                    null
                );
            }
            var parser = new PDFStreamParser(page);
            var pageTokens = parser.Parse();
            JavaAssertions.Equal(0.1F, ((COSNumber)pageTokens[0]).FloatValue, null);
            JavaAssertions.Equal(0.2F, ((COSNumber)pageTokens[1]).FloatValue, null);
            JavaAssertions.Equal(0.3F, ((COSNumber)pageTokens[2]).FloatValue, null);
            JavaAssertions.Equal(OperatorName.NonStrokingRgb, ((Operator)pageTokens[3]).Name, null);
            JavaAssertions.Equal(0.8F, ((COSNumber)pageTokens[4]).FloatValue, null);
            JavaAssertions.Equal(
                OperatorName.NonStrokingGray,
                ((Operator)pageTokens[5]).Name,
                null
            );
            page = new PDPage();
            doc.AddPage(page);
            using (var contentStream = new PDPageContentStream(
                doc,
                page,
                PDPageContentStream.AppendMode.Overwrite,
                false
            )) {
                contentStream.SetStrokingColor(0.5F, 0.6F, 0.7F);
                contentStream.SetStrokingColor(0.8F);
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetStrokingColor(1.1F, 0, 0),
                    null
                );
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetStrokingColor(0, 1.1F, 0),
                    null
                );
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetStrokingColor(0, 0, 1.1F),
                    null
                );
                JavaAssertions.Throws<ArgumentException>(
                    () => contentStream.SetStrokingColor(1.1F),
                    null
                );
            }
            parser = new PDFStreamParser(page);
            pageTokens = parser.Parse();
            JavaAssertions.Equal(0.5F, ((COSNumber)pageTokens[0]).FloatValue, null);
            JavaAssertions.Equal(0.6F, ((COSNumber)pageTokens[1]).FloatValue, null);
            JavaAssertions.Equal(0.7F, ((COSNumber)pageTokens[2]).FloatValue, null);
            JavaAssertions.Equal(
                OperatorName.StrokingColorRgb,
                ((Operator)pageTokens[3]).Name,
                null
            );
            JavaAssertions.Equal(0.8F, ((COSNumber)pageTokens[4]).FloatValue, null);
            JavaAssertions.Equal(
                OperatorName.StrokingColorGray,
                ((Operator)pageTokens[5]).Name,
                null
            );
        }
    }

    internal virtual void TestMissingContentStream() {
        var page = new PDPage();
        var parser = new PDFStreamParser(page);
        var tokens = parser.Parse();
        JavaAssertions.Equal(0, tokens.Count, null);
    }

    internal virtual void TestCloseContract() {
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            var contentStream =
                new PDPageContentStream(doc, page, PDPageContentStream.AppendMode.Overwrite, true);
            contentStream.Dispose();
            contentStream.Dispose();
        }
    }

    internal virtual void TestGeneralGraphicStateOperatorTextMode() {
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            var contentStream = new PDPageContentStream(doc, page);
            contentStream.BeginText();
            var img1 = new PDImageXObject(doc);
            var img2 = new PDInlineImage(new COSDictionary(), new byte[0], new PDResources());
            JavaAssertions.Throws<InvalidOperationException>(
                () => contentStream.DrawImage(img1, 0.0F, 0.0F, 1.0F, 1.0F),
                null
            );
            JavaAssertions.Throws<InvalidOperationException>(
                () => contentStream.DrawImage(img1, new Matrix()),
                null
            );
            JavaAssertions.Throws<InvalidOperationException>(
                () => contentStream.DrawImage(img2, 0.0F, 0.0F, 1.0F, 1.0F),
                null
            );
            JavaAssertions.Throws<InvalidOperationException>(
                () => contentStream.AddRect(0, 0, 1, 1),
                null
            );
            JavaAssertions.Throws<InvalidOperationException>(
                () => contentStream.CurveTo(0, 0, 1, 1, 2, 2),
                null
            );
            JavaAssertions.Throws<InvalidOperationException>(
                () => contentStream.CurveTo1(0, 0, 1, 1),
                null
            );
            JavaAssertions.Throws<InvalidOperationException>(
                () => contentStream.CurveTo2(0, 0, 1, 1),
                null
            );
            JavaAssertions.Throws<InvalidOperationException>(
                () => contentStream.MoveTo(0, 0),
                null
            );
            JavaAssertions.Throws<InvalidOperationException>(
                () => contentStream.LineTo(1, 1),
                null
            );
            JavaAssertions.Throws<InvalidOperationException>(
                () => contentStream.ShadingFill(new PDShadingType1(new COSDictionary())),
                null
            );
            JavaAssertions.Throws<InvalidOperationException>(contentStream.Stroke, null);
            JavaAssertions.Throws<InvalidOperationException>(contentStream.CloseAndStroke, null);
            JavaAssertions.Throws<InvalidOperationException>(
                contentStream.CloseAndFillAndStroke,
                null
            );
            JavaAssertions.Throws<InvalidOperationException>(
                contentStream.CloseAndFillAndStrokeEvenOdd,
                null
            );
            JavaAssertions.Throws<InvalidOperationException>(contentStream.Fill, null);
            JavaAssertions.Throws<InvalidOperationException>(contentStream.FillAndStroke, null);
            JavaAssertions.Throws<InvalidOperationException>(
                contentStream.FillAndStrokeEvenOdd,
                null
            );
            JavaAssertions.Throws<InvalidOperationException>(contentStream.FillEvenOdd, null);
            JavaAssertions.Throws<InvalidOperationException>(contentStream.ClosePath, null);
            JavaAssertions.Throws<InvalidOperationException>(contentStream.Clip, null);
            JavaAssertions.Throws<InvalidOperationException>(contentStream.ClipEvenOdd, null);
            contentStream.SetLineCapStyle(0);
            contentStream.SetLineJoinStyle(0);
            contentStream.SetLineWidth(10.0F);
            contentStream.SetLineDashPattern(new float[] { 2, 1 }, 0.0F);
            contentStream.SetMiterLimit(1.0F);
            contentStream.SetGraphicsStateParameters(new PDExtendedGraphicsState());
            contentStream.EndText();
            contentStream.Dispose();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0436749240_592a10af687a5424() {
        try {
            TestCloseContract();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3510148339_985ff1633e8eb4bf() {
        try {
            TestGeneralGraphicStateOperatorTextMode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3348271429_ebc07c9591edc58e() {
        try {
            TestMissingContentStream();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1433408540_4083b71cbc2d825f() {
        try {
            TestSetCmykColors();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1263292125_559491d984d9f0ef() {
        try {
            TestSetRGBandGColors();
        } finally { }
    }
}
