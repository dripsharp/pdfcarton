// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDICCBased.java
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
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public sealed class PDICCBased : PDCIEBasedColorSpace {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDICCBased));

    readonly PDStream stream = null;

    int numberOfComponents;

    IccProfile iccProfile = null;

    PDColorSpace alternateColorSpace = null;

    IccColorSpace awtColorSpace = null;

    PDColor initialColor = null;

    bool isRGB;

    bool useOnlyAlternateColorSpace;

    public PDICCBased(PDDocument doc) {
        this.numberOfComponents = -1;
        this.isRGB = false;
        this.useOnlyAlternateColorSpace = false;

        base.Array = new COSArray();
        base.Array.Add(COSName.Iccbased);
        this.stream = new PDStream(doc);
        base.Array.Add(this.stream);
    }

    PDICCBased(COSArray iccArray) {
        this.numberOfComponents = -1;
        this.isRGB = false;
        this.useOnlyAlternateColorSpace = false;

        this.useOnlyAlternateColorSpace = JavaCompat.GetProperty(
                "org.apache.pdfbox.rendering.UseAlternateInsteadOfICCColorSpace"
            ) != null;
        base.Array = iccArray;
        this.stream = new PDStream((COSStream)iccArray.GetObject(1));
        LoadICCProfile();
    }

    public static PDICCBased Create(COSArray iccArray, PDResources resources) {
        CheckArray(iccArray);
        var @base = iccArray.Get(1);
        if (@base is COSObject && resources != null) {
            var resourceCache = resources.ResourceCache;
            if (resourceCache != null) {
                var indirect = (COSObject)@base;
                var space = resourceCache.GetColorSpace(indirect);
                if (space is PDICCBased) {
                    return (PDICCBased)space;
                } else {
                    var newSpace = new PDICCBased(iccArray);
                    resourceCache.Put(indirect, newSpace);
                    return newSpace;
                }
            }
        }
        return new PDICCBased(iccArray);
    }

    static void CheckArray(COSArray iccArray) {
        if (iccArray.Count < 2) {
            throw new IOException("ICCBased colorspace array must have two elements");
        }
        if (iccArray.GetObject(1) is not COSStream) {
            throw new IOException("ICCBased colorspace array must have a stream as second element");
        }
    }

    public override string Name => COSName.Iccbased.Value;

    public PDStream PDStream => this.stream;

    void LoadICCProfile() {
        if (this.useOnlyAlternateColorSpace) {
            try {
                FallbackToAlternateColorSpace((Exception)null);
                return;
            } catch (IOException e) {
                LOG.LogWarning("Error initializing alternate color space: {Message}", e.Message);
            }
        }
        try {
            using (Stream input = this.stream.CreateInputStream()) {
                IccProfile profile;
                lock (LOG) {
                    profile = DrawingHelpers.GetIccProfile(input);
                    if (Is_sRGB(profile)) {
                        this.isRGB = true;
                        this.awtColorSpace =
                            (IccColorSpace)DrawingHelpers.GetColorSpace(ColorSpace.CS_sRGB);
                        this.iccProfile = this.awtColorSpace.Profile;
                    } else {
                        profile = EnsureDisplayProfile(profile);
                        this.awtColorSpace = new IccColorSpace(profile);
                        this.iccProfile = profile;
                    }
                    var numOfComponents = NumberOfComponents;
                    var initial = new float[numOfComponents];
                    for (int c = 0; c < initial.Length; c++) {
                        initial[c] = Math.Max(0, GetRangeForComponent(c).Min);
                    }
                    this.initialColor = new PDColor(initial, this);
                    this.awtColorSpace.ToRgb(new float[numOfComponents]);
                    DrawingHelpers.ComponentColorModel(
                        this.awtColorSpace,
                        false,
                        false,
                        Transparency.OPAQUE,
                        DrawingHelpers.DATA_BUFFER_TYPE_BYTE
                    );
                }
            }
        } catch (Exception e)
            when (e
                    is ArgumentException
                        or InvalidOperationException
                        or IndexOutOfRangeException
                        or IOException
            ) {
            FallbackToAlternateColorSpace(e);
        }
    }

    void FallbackToAlternateColorSpace(Exception e) {
        this.awtColorSpace = null;
        this.alternateColorSpace = AlternateColorSpace;
        if (object.Equals(this.alternateColorSpace, PDDeviceRGB.Instance)) {
            this.isRGB = true;
        }
        if (e != null) {
            LOG.LogWarning(
                "Can't read embedded ICC profile ({Message}), using alternate color space: {AlternateColorSpaceName}",
                e.Message,
                this.alternateColorSpace.Name
            );
        }
        this.initialColor = this.alternateColorSpace.InitialColor;
    }

    bool Is_sRGB(IccProfile profile) {
        var bytes = JavaCompat.CopyOfRange(
            profile.GetData(IccProfile.icSigHead),
            IccProfile.icHdrModel,
            unchecked(IccProfile.icHdrModel + 7)
        );
        var deviceModel =
            JavaCompat.StringTrim(JavaCompat.NewString(bytes, JavaStandardCharsets.USASCII));
        return deviceModel == "sRGB";
    }

    static IccProfile EnsureDisplayProfile(IccProfile profile) {
        if (profile.ProfileClass != IccProfile.CLASS_DISPLAY) {
            var profileData = profile.GetData();
            if (profileData[IccProfile.icHdrRenderingIntent] == IccProfile.icPerceptual) {
                LOG.LogWarning("ICC profile is Perceptual, ignoring, treating as Display class");
                IntToBigEndian(
                    IccProfile.icSigDisplayClass,
                    profileData,
                    IccProfile.icHdrDeviceClass
                );
                return DrawingHelpers.GetIccProfile(profileData);
            }
        }
        return profile;
    }

    static void IntToBigEndian(int value, byte[] array, int index) {
        array[index] = (byte)(value >> 24);
        array[index + 1] = (byte)(value >> 16);
        array[index + 2] = (byte)(value >> 8);
        array[index + 3] = (byte)value;
    }

    public override float[] ToRGB(float[] value) {
        if (this.isRGB) {
            return value;
        }
        if (this.awtColorSpace != null) {
            return this.awtColorSpace.ToRgb(ClampColors(this.awtColorSpace, value));
        } else {
            return this.alternateColorSpace.ToRGB(value);
        }
    }

    float[] ClampColors(IccColorSpace cs, float[] value) {
        var result = new float[value.Length];
        for (int i = 0; i < value.Length; ++i) {
            var minValue = cs.GetMinValue(i);
            var maxValue = cs.GetMaxValue(i);
            result[i] = value[i] < minValue ? minValue : (value[i] > maxValue ? maxValue : value[i]);
        }
        return result;
    }

    public override Bitmap ToRGBImage(Raster raster) {
        if (this.awtColorSpace != null) {
            return ToRGBImageAWT(raster, this.awtColorSpace);
        } else {
            return this.alternateColorSpace.ToRGBImage(raster);
        }
    }

    public override Bitmap ToRawImage(Raster raster) {
        if (this.awtColorSpace == null) {
            return this.alternateColorSpace.ToRawImage(raster);
        }
        return ToRawImage(raster, this.awtColorSpace);
    }

    public override int NumberOfComponents {
        get {
            if (this.numberOfComponents < 0) {
                this.numberOfComponents = this.stream.COSObject.GetInt(COSName.N);
                if (this.iccProfile != null) {
                    var numIccComponents = this.iccProfile.NumberOfComponents;
                    if (numIccComponents != this.numberOfComponents) {
                        LOG.LogWarning(
                            "Using {NumIccComponents} components from ICC profile info instead of {NumberOfComponents} components from /N entry",
                            numIccComponents,
                            this.numberOfComponents
                        );
                        this.numberOfComponents = numIccComponents;
                    }
                }
            }
            return this.numberOfComponents;
        }
    }

    public override float[] GetDefaultDecode(int bitsPerComponent) {
        if (this.awtColorSpace != null) {
            var n = NumberOfComponents;
            var decode = new float[(n * 2)];
            for (int i = 0; i < n; i++) {
                decode[i * 2] = this.awtColorSpace.GetMinValue(i);
                decode[i * 2 + 1] = this.awtColorSpace.GetMaxValue(i);
            }
            return decode;
        } else {
            return this.alternateColorSpace.GetDefaultDecode(bitsPerComponent);
        }
    }

    public override PDColor InitialColor => this.initialColor;

    public PDColorSpace AlternateColorSpace {
        get {
            var alternate = this.stream.COSObject.GetDictionaryObject(COSName.Alternate);
            COSArray alternateArray;
            if (alternate == null) {
                alternateArray = new COSArray();
                var numComponents = NumberOfComponents;
                COSName csName;
                switch (numComponents) {
                    case var __case_399_22_0 when __case_399_22_0 == 1:
                        csName = COSName.Devicegray;
                        break;
                    case var __case_402_22_0 when __case_402_22_0 == 3:
                        csName = COSName.Devicergb;
                        break;
                    case var __case_405_22_0 when __case_405_22_0 == 4:
                        csName = COSName.Devicecmyk;
                        break;
                    default:
                        throw new IOException($"Unknown color space number of components:{numComponents}");
                }
                alternateArray.Add(csName);
            } else {
                if (alternate is COSArray) {
                    alternateArray = (COSArray)alternate;
                } else {
                    if (alternate is COSName) {
                        alternateArray = new COSArray();
                        alternateArray.Add(alternate);
                    } else {
                        throw new IOException(
                            $"Error: expected COSArray or COSName and not {JavaCompat.ClassName(((object)alternate).GetType(),
              "DripSharp.PdfCarton", "org.apache.pdfbox")}"
                        );
                    }
                }
            }
            return PDColorSpace.Create(alternateArray);
        }
    }

    public PDRange GetRangeForComponent(int n) {
        var rangeArray = this.stream.COSObject.GetCOSArray(COSName.Range);
        if (rangeArray == null || rangeArray.Count < NumberOfComponents * 2) {
            return new PDRange();
        }
        return new PDRange(rangeArray, n);
    }

    public COSStream Metadata {
        get => this.stream.COSObject.GetCOSStream(COSName.Metadata);
        set => this.stream.COSObject.SetItem(COSName.Metadata, value);
    }

    public int ColorSpaceType {
        get {
            if (this.iccProfile != null) {
                return this.iccProfile.ColorSpaceType;
            }
            switch (this.alternateColorSpace.NumberOfComponents) {
                case var __case_478_18_0 when __case_478_18_0 == 1:
                    return ColorSpace.TYPE_GRAY;
                case var __case_480_18_0 when __case_480_18_0 == 3:
                    return ColorSpace.TYPE_RGB;
                case var __case_482_18_0 when __case_482_18_0 == 4:
                    return ColorSpace.TYPE_CMYK;
                default:
                    return -1;
            }
        }
    }

    public void SetAlternateColorSpaces(IList<PDColorSpace> list) {
        COSArray altArray = null;
        if (list != null) {
            altArray = new COSArray(list);
        }
        this.stream.COSObject.SetItem(COSName.Alternate, altArray);
    }

    public void SetRangeForComponent(PDRange range, int n) {
        var rangeArray = this.stream.COSObject.GetCOSArray(COSName.Range);
        if (rangeArray == null) {
            rangeArray = new COSArray();
            this.stream.COSObject.SetItem(COSName.Range, rangeArray);
        }
        while (rangeArray.Count < (n + 1) * 2) {
            rangeArray.Add(COSFloat.Zero);
            rangeArray.Add(COSFloat.One);
        }
        rangeArray.Set(n * 2, new COSFloat(range.Min));
        rangeArray.Set(n * 2 + 1, new COSFloat(range.Max));
    }

    public bool IsSRGB => this.isRGB;

    public override string ToString() {
        return $"{Name}{{numberOfComponents: {NumberOfComponents}}}";
    }
}
