// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/PDShading.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Common.Function;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Util;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

public abstract class PDShading : COSObjectable {
    readonly COSDictionary dictionary = null;

    COSArray background = null;

    PDRectangle bBox = null;

    PDColorSpace colorSpace = null;

    PDFunction function = null;

    PDFunction[] functionArray = null;

    public const int ShadingType1 = 1;

    public const int ShadingType2 = 2;

    public const int ShadingType3 = 3;

    public const int ShadingType4 = 4;

    public const int ShadingType5 = 5;

    public const int ShadingType6 = 6;

    public const int ShadingType7 = 7;

    public PDShading() {
        this.dictionary = new COSDictionary();
    }

    public PDShading(COSDictionary shadingDictionary) {
        this.dictionary = shadingDictionary;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual string Type => COSName.Shading.Value;

    public abstract int ShadingType { get; }

    public virtual void SetShadingType(int value) =>
        this.dictionary.SetInt(COSName.ShadingType, value);

    public virtual COSArray Background {
        get {
            if (this.background == null) {
                this.background = this.dictionary.GetCOSArray(COSName.Background);
            }
            return this.background;
        }
        set {
            this.background = value;
            this.dictionary.SetItem(COSName.Background, value);
        }
    }

    public virtual PDRectangle BBox {
        get {
            if (this.bBox == null) {
                var array = this.dictionary.GetCOSArray(COSName.Bbox);
                if (array != null) {
                    this.bBox = new PDRectangle(array);
                }
            }
            return this.bBox;
        }
        set {
            this.bBox = value;
            if (this.bBox == null) {
                this.dictionary.RemoveItem(COSName.Bbox);
            } else {
                this.dictionary.SetItem(COSName.Bbox, this.bBox.COSArray);
            }
        }
    }

    public virtual SKRect GetBounds(SKMatrix xform, Matrix matrix) {
        return default;
    }

    public virtual bool AntiAlias {
        get => this.dictionary.GetBoolean(COSName.AntiAlias, false);
        set => this.dictionary.SetBoolean(COSName.AntiAlias, value);
    }

    public virtual PDColorSpace ColorSpace {
        get {
            if (this.colorSpace == null) {
                var colorSpaceDictionary =
                    this.dictionary.GetDictionaryObject(COSName.Cs, COSName.Colorspace);
                this.colorSpace = PDColorSpace.Create(colorSpaceDictionary);
            }
            return this.colorSpace;
        }
        set {
            this.colorSpace = value;
            if (value != null) {
                this.dictionary.SetItem(COSName.Colorspace, value.COSObject);
            } else {
                this.dictionary.RemoveItem(COSName.Colorspace);
            }
        }
    }

    public static PDShading Create(COSDictionary shadingDictionary) {
        PDShading shading = null;
        var shadingType = shadingDictionary.GetInt(COSName.ShadingType, 0);
        switch (shadingType) {
            case var __case_280_18_0 when __case_280_18_0 == ShadingType1:
                shading = new PDShadingType1(shadingDictionary);
                break;
            case var __case_283_18_0 when __case_283_18_0 == ShadingType2:
                shading = new PDShadingType2(shadingDictionary);
                break;
            case var __case_286_18_0 when __case_286_18_0 == ShadingType3:
                shading = new PDShadingType3(shadingDictionary);
                break;
            case var __case_289_18_0 when __case_289_18_0 == ShadingType4:
                shading = new PDShadingType4(shadingDictionary);
                break;
            case var __case_292_18_0 when __case_292_18_0 == ShadingType5:
                shading = new PDShadingType5(shadingDictionary);
                break;
            case var __case_295_18_0 when __case_295_18_0 == ShadingType6:
                shading = new PDShadingType6(shadingDictionary);
                break;
            case var __case_298_18_0 when __case_298_18_0 == ShadingType7:
                shading = new PDShadingType7(shadingDictionary);
                break;
            default:
                throw new IOException($"Error: Unknown shading type {shadingType}");
        }
        return shading;
    }

    public virtual void SetFunction(COSArray newFunctions) {
        this.functionArray = null;
        this.function = null;
        COSObject.SetItem(COSName.Function, newFunctions);
    }

    public virtual PDFunction Function {
        get {
            if (this.function == null) {
                var dictionaryFunctionObject = COSObject.GetDictionaryObject(COSName.Function);
                if (dictionaryFunctionObject != null) {
                    this.function = PDFunction.Create(dictionaryFunctionObject);
                }
            }
            return this.function;
        }
        set {
            this.functionArray = null;
            this.function = value;
            COSObject.SetItem(COSName.Function, value);
        }
    }

    PDFunction[] GetFunctionsArray() {
        if (this.functionArray == null) {
            var functionObject = COSObject.GetDictionaryObject(COSName.Function);
            if (functionObject is COSDictionary) {
                this.functionArray = new PDFunction[1];
                this.functionArray[0] = PDFunction.Create(functionObject);
            } else {
                if (functionObject is COSArray) {
                    var functionCOSArray = (COSArray)functionObject;
                    var numberOfFunctions = functionCOSArray.Count;
                    this.functionArray = new PDFunction[numberOfFunctions];
                    for (int i = 0; i < numberOfFunctions; i++) {
                        this.functionArray[i] = PDFunction.Create(functionCOSArray.Get(i));
                    }
                } else {
                    throw new IOException("mandatory /Function element must be a dictionary or an array");
                }
            }
        }
        return this.functionArray;
    }

    public virtual float[] EvalFunction(float inputValue) {
        return EvalFunction(new float[] { inputValue });
    }

    public virtual float[] EvalFunction(float[] input) {
        var functions = GetFunctionsArray();
        var numberOfFunctions = functions.Length;
        float[] returnValues;
        if (numberOfFunctions == 1) {
            returnValues = functions[0].Eval(input);
        } else {
            returnValues = new float[numberOfFunctions];
            for (int i = 0; i < numberOfFunctions; i++) {
                var newValue = functions[i].Eval(input);
                returnValues[i] = newValue[0];
            }
        }
        for (int i = 0; i < returnValues.Length; ++i) {
            if (returnValues[i] < 0) {
                returnValues[i] = 0;
            } else {
                if (returnValues[i] > 1) {
                    returnValues[i] = 1;
                }
            }
        }
        return returnValues;
    }

    public abstract IPaint ToPaint(Matrix matrix);

    COSBase COSObjectable.COSObject => COSObject;
}
