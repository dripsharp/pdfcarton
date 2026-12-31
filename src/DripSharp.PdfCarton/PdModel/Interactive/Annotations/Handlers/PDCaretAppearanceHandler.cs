// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDCaretAppearanceHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

public class PDCaretAppearanceHandler : PDAbstractAppearanceHandler {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDCaretAppearanceHandler));

    public PDCaretAppearanceHandler(PDAnnotation annotation) : base(annotation) { }

    public PDCaretAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) { }

    public override void GenerateNormalAppearance() {
        var annotation = (PDAnnotationCaret)Annotation;
        try {
            using (var contentStream = GetNormalAppearanceAsContentStream()) {
                var color = Color;
                contentStream.SetStrokingColor(color);
                contentStream.SetNonStrokingColor(color);
                SetOpacity(contentStream, annotation.ConstantOpacity);
                var rect = Rectangle;
                var rectWidth = rect.Width;
                var rectHeight = rect.Height;
                var bbox = new PDRectangle(rectWidth, rectHeight);
                var pdAppearanceStream = annotation.GetNormalAppearanceStream();
                if (!annotation.COSObject.ContainsKey(COSName.Rd)) {
                    var rd = Math.Min(rectHeight / 10, 5);
                    annotation.SetRectDifferences(rd);
                    bbox = new PDRectangle(-rd, -rd, rectWidth + 2 * rd, rectHeight + 2 * rd);
                    var matrix = pdAppearanceStream.Matrix;
                    pdAppearanceStream.SetMatrix(matrix.CreateAffineTransform());
                    var rect2 = new PDRectangle(
                        rect.LowerLeftX - rd,
                        rect.LowerLeftY - rd,
                        rectWidth + 2 * rd,
                        rectHeight + 2 * rd
                    );
                    annotation.Rectangle = rect2;
                }
                pdAppearanceStream.BBox = bbox;
                var halfX = rectWidth / 2;
                var halfY = rectHeight / 2;
                contentStream.MoveTo(0, 0);
                contentStream.CurveTo(halfX, 0, halfX, halfY, halfX, rectHeight);
                contentStream.CurveTo(halfX, halfY, halfX, 0, rectWidth, 0);
                contentStream.ClosePath();
                contentStream.Fill();
            }
        } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
            LOG.LogError("{E}", e);
        }
    }

    public override void GenerateRolloverAppearance() { }

    public override void GenerateDownAppearance() { }
}
