// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDDefaultAppearanceString.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

class PDDefaultAppearanceString {
    const float DEFAULT_FONT_SIZE = 12;

    readonly PDResources defaultResources = null;

    COSName fontName = null;

    PDFont font = null;

    float fontSize = DEFAULT_FONT_SIZE;

    PDColor fontColor = null;

    internal PDDefaultAppearanceString(COSString defaultAppearance, PDResources defaultResources) {
        if (defaultAppearance == null) {
            throw new ArgumentException("/DA is a required entry. Please set a default appearance first.");
        }
        if (defaultResources == null) {
            throw new ArgumentException("/DR is a required entry");
        }
        this.defaultResources = defaultResources;
        ProcessAppearanceStringOperators(defaultAppearance.GetBytes());
    }

    void ProcessAppearanceStringOperators(byte[] content) {
        IList<COSBase> arguments = new List<COSBase>();
        var parser = new PDFStreamParser(content);
        var token = parser.ParseNextToken();
        while (token != null) {
            if (token is Operator) {
                ProcessOperator((Operator)token, arguments);
                arguments = new List<COSBase>();
            } else {
                arguments.Add((COSBase)token);
            }
            token = parser.ParseNextToken();
        }
    }

    void ProcessOperator(Operator @operator, IList<COSBase> operands) {
        switch (@operator.Name) {
            case var __case_127_18_0
                when object.Equals(__case_127_18_0, OperatorName.SetFontAndSize):
                ProcessSetFont(operands);
                break;
            case var __case_130_18_0
                when object.Equals(__case_130_18_0, OperatorName.NonStrokingGray):
            case var __case_131_18_0
                when object.Equals(__case_131_18_0, OperatorName.NonStrokingRgb):
            case var __case_132_18_0
                when object.Equals(__case_132_18_0, OperatorName.NonStrokingCmyk):
                ProcessSetFontColor(operands);
                break;
            default:
                break;
        }
    }

    void ProcessSetFont(IList<COSBase> operands) {
        if (operands.Count < 2) {
            throw new IOException(
                $"Missing operands for set font operator {JavaCompat.ArrayToString(JavaCompat.ToObjectArray(operands))}"
            );
        }
        var base0 = operands[0];
        var base1 = operands[1];
        if (base0 is not COSName) {
            return;
        }
        if (base1 is not COSNumber) {
            return;
        }
        var fontName = (COSName)base0;
        var font = this.defaultResources.GetFont(fontName);
        var fontSize = ((COSNumber)base1).FloatValue;
        if (font == null) {
            throw new IOException($"Could not find font: /{fontName.Value}");
        }
        FontName = fontName;
        Font = font;
        FontSize = fontSize;
    }

    void ProcessSetFontColor(IList<COSBase> operands) {
        PDColorSpace colorSpace;
        switch (operands.Count) {
            case var __case_192_18_0 when __case_192_18_0 == 1:
                colorSpace = PDDeviceGray.Instance;
                break;
            case var __case_195_18_0 when __case_195_18_0 == 3:
                colorSpace = PDDeviceRGB.Instance;
                break;
            case var __case_198_18_0 when __case_198_18_0 == 4:
                colorSpace = PDDeviceCMYK.Instance;
                break;
            default:
                throw new IOException(
                    $"Missing operands for set non stroking color operator {JavaCompat.ArrayToString(JavaCompat.ToObjectArray(operands))}"
                );
        }
        var array = new COSArray();
        array.AddAll(operands);
        FontColor = new PDColor(array, colorSpace);
    }

    internal virtual COSName FontName {
        get => this.fontName;
        set => this.fontName = value;
    }

    internal virtual PDFont Font {
        get => this.font;
        set => this.font = value;
    }

    public virtual float FontSize {
        get => this.fontSize;
        internal set => this.fontSize = value;
    }

    internal virtual PDColor FontColor {
        get => this.fontColor;
        set => this.fontColor = value;
    }

    internal virtual void WriteTo(PDAppearanceContentStream contents, float zeroFontSize) {
        var fontSize = FontSize;
        if (JavaCompat.CompareFloat(fontSize, 0) == 0) {
            fontSize = zeroFontSize;
        }
        contents.SetFont(Font, fontSize);
        if (FontColor != null) {
            contents.SetNonStrokingColor(FontColor);
        }
    }

    internal virtual void CopyNeededResourcesTo(PDAppearanceStream appearanceStream) {
        var streamResources = appearanceStream.Resources;
        if (streamResources == null) {
            streamResources = new PDResources();
            appearanceStream.Resources = streamResources;
        }
        if (streamResources.GetFont(this.fontName) == null) {
            streamResources.Put(this.fontName, Font);
        }
    }
}
