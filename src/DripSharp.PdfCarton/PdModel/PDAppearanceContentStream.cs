// Mechanically translated from: org/apache/pdfbox/pdmodel/PDAppearanceContentStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;

namespace DripSharp.PdfCarton.PdModel;

public sealed class PDAppearanceContentStream : PDAbstractContentStream, IDisposable {
    public PDAppearanceContentStream(PDAppearanceStream appearance)
        : this(appearance, appearance.Stream.CreateOutputStream()) { }

    public PDAppearanceContentStream(PDAppearanceStream appearance, bool compress)
        : this(
            appearance,
            appearance.Stream.CreateOutputStream(compress ? COSName.FlateDecode : (COSName)null)) { }

    public PDAppearanceContentStream(PDAppearanceStream appearance, Stream outputStream)
        : base((PDDocument)null, outputStream, appearance.Resources) { }

    public bool SetStrokingColorOnDemand(PDColor color) {
        if (color != null) {
            var components = color.Components;
            if (components.Length > 0) {
                SetStrokingColor(components);
                return true;
            }
        }
        return false;
    }

    public void SetStrokingColor(float[] components) {
        foreach (var value in components) {
            WriteOperand(value);
        }
        var numComponents = components.Length;
        switch (numComponents) {
            case var __case_120_14_0 when __case_120_14_0 == 1:
                WriteOperator(OperatorName.StrokingColorGray);
                break;
            case var __case_123_14_0 when __case_123_14_0 == 3:
                WriteOperator(OperatorName.StrokingColorRgb);
                break;
            case var __case_126_14_0 when __case_126_14_0 == 4:
                WriteOperator(OperatorName.StrokingColorCmyk);
                break;
            default:
                break;
        }
    }

    public bool SetNonStrokingColorOnDemand(PDColor color) {
        if (color != null) {
            var components = color.Components;
            if (components.Length > 0) {
                SetNonStrokingColor(components);
                return true;
            }
        }
        return false;
    }

    public void SetNonStrokingColor(float[] components) {
        foreach (var value in components) {
            WriteOperand(value);
        }
        var numComponents = components.Length;
        switch (numComponents) {
            case var __case_180_14_0 when __case_180_14_0 == 1:
                WriteOperator(OperatorName.NonStrokingGray);
                break;
            case var __case_183_14_0 when __case_183_14_0 == 3:
                WriteOperator(OperatorName.NonStrokingRgb);
                break;
            case var __case_186_14_0 when __case_186_14_0 == 4:
                WriteOperator(OperatorName.NonStrokingCmyk);
                break;
            default:
                break;
        }
    }

    public void SetBorderLine(float lineWidth, PDBorderStyleDictionary bs, COSArray border) {
        if (bs != null
            && bs.COSObject.ContainsKey(COSName.D)
            && bs.Style == PDBorderStyleDictionary.StyleDashed
        ) {
            SetLineDashPattern(bs.DashStyle.DashArray, 0);
        } else {
            if (bs == null && border.Count > 3) {
                if (border.GetObject(3) is COSArray) {
                    SetLineDashPattern(((COSArray)border.GetObject(3)).ToFloatArray(), 0);
                } else {
                    SetLineDashPattern(new float[1], 0);
                }
            }
        }
        SetLineWidthOnDemand(lineWidth);
    }

    public void SetLineWidthOnDemand(float lineWidth) {
        if (Math.Abs(lineWidth - 1) >= 1.0E-6D) {
            SetLineWidth(lineWidth);
        }
    }

    public void DrawShape(float lineWidth, bool hasStroke, bool hasFill) {
        var resolvedHasStroke = hasStroke;
        if (lineWidth < 1.0E-6D) {
            resolvedHasStroke = false;
        }
        if (hasFill && resolvedHasStroke) {
            FillAndStroke();
        } else {
            if (resolvedHasStroke) {
                Stroke();
            } else {
                if (hasFill) {
                    Fill();
                } else {
                    WriteOperator(OperatorName.Endpath);
                }
            }
        }
    }
}
