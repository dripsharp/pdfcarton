// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDColorSpace.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public abstract class PDColorSpace : ICOSObjectable {
    readonly ColorConvertOp colorConvertOp = new ColorConvertOp();

    public static PDColorSpace Create(COSBase colorSpace) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        return Create(colorSpace, (PDResources)null);
    }

    public static PDColorSpace Create(COSBase colorSpace, PDResources resources) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        return Create(colorSpace, resources, false);
    }

    public static PDColorSpace Create(COSBase colorSpace, PDResources resources, bool wasDefault) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        try {
            return Read(colorSpace, resources, wasDefault);
        } catch (Exception e) when (ExceptionFilters.ShouldWrap(e)) {
            throw new IOException($"Damaged color space: {e.Message}", e);
        }
    }

    static PDColorSpace Read(COSBase colorSpace, PDResources resources, bool wasDefault) {
        if (colorSpace is COSObject) {
            return CreateFromCOSObject((COSObject)colorSpace, resources);
        } else {
            if (colorSpace is COSName) {
                var name = (COSName)colorSpace;
                if (resources != null) {
                    COSName defaultName = null;
                    if (name.Equals(COSName.Devicecmyk) && resources.HasColorSpace(COSName.DefaultCmyk)) {
                        defaultName = COSName.DefaultCmyk;
                    } else {
                        if (name.Equals(COSName.Devicergb)
                            && resources.HasColorSpace(COSName.DefaultRgb)
                        ) {
                            defaultName = COSName.DefaultRgb;
                        } else {
                            if (name.Equals(COSName.Devicegray)
                                && resources.HasColorSpace(COSName.DefaultGray)
                            ) {
                                defaultName = COSName.DefaultGray;
                            }
                        }
                    }
                    if (resources.HasColorSpace(defaultName) && !wasDefault) {
                        return resources.GetColorSpace(defaultName, true);
                    }
                }
                if (name == COSName.Devicecmyk) {
                    return PDDeviceCMYK.Instance;
                } else {
                    if (name == COSName.Devicergb) {
                        return PDDeviceRGB.Instance;
                    } else {
                        if (name == COSName.Devicegray) {
                            return PDDeviceGray.Instance;
                        } else {
                            if (name == COSName.Pattern) {
                                return new PDPattern(resources);
                            } else {
                                if (resources != null) {
                                    if (!resources.HasColorSpace(name)) {
                                        throw new MissingResourceException(
                                            $"Missing color space: {name.Value}"
                                        );
                                    }
                                    return resources.GetColorSpace(name);
                                } else {
                                    throw new MissingResourceException(
                                        $"Unknown color space: {name.Value}"
                                    );
                                }
                            }
                        }
                    }
                }
            } else {
                if (colorSpace is COSArray) {
                    var array = (COSArray)colorSpace;
                    if (array.Count == 0) {
                        throw new IOException("Colorspace array is empty");
                    }
                    var base2 = array.GetObject(0);
                    if (base2 is not COSName) {
                        throw new IOException("First element in colorspace array must be a name");
                    }
                    var name = (COSName)base2;
                    if (name == COSName.Calgray) {
                        return new PDCalGray(array);
                    } else {
                        if (name == COSName.Calrgb) {
                            return new PDCalRGB(array);
                        } else {
                            if (name == COSName.Devicen) {
                                return new PDDeviceN(array, resources);
                            } else {
                                if (name == COSName.Indexed) {
                                    return new PDIndexed(array, resources);
                                } else {
                                    if (name == COSName.Separation) {
                                        return new PDSeparation(array, resources);
                                    } else {
                                        if (name == COSName.Iccbased) {
                                            return PDICCBased.Create(array, resources);
                                        } else {
                                            if (name == COSName.Lab) {
                                                return new PDLab(array);
                                            } else {
                                                if (name == COSName.Pattern) {
                                                    if (array.Count == 1) {
                                                        return new PDPattern(resources);
                                                    } else {
                                                        return new PDPattern(
                                                            resources,
                                                            Create(array.Get(1))
                                                        );
                                                    }
                                                } else {
                                                    if (name == COSName.Devicecmyk
                                                        || name == COSName.Devicergb
                                                        || name == COSName.Devicegray
                                                    ) {
                                                        return Create(name, resources, wasDefault);
                                                    } else {
                                                        throw new IOException(
                                                            $"Invalid color space kind: {name}"
                                                        );
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                } else {
                    if (colorSpace is COSDictionary
                        && ((COSDictionary)colorSpace).ContainsKey(COSName.Colorspace)
                    ) {
                        var base2 = ((COSDictionary)colorSpace).GetDictionaryObject(COSName.Colorspace);
                        if (base2 == colorSpace) {
                            throw new IOException(
                                $"Recursion in colorspace: {((COSDictionary)colorSpace).GetItem(COSName.Colorspace)} points to itself"
                            );
                        }
                        return Create(base2, resources, wasDefault);
                    } else {
                        throw new IOException(
                            $"Expected a name or array but got: {colorSpace?.ShortText}"
                        );
                    }
                }
            }
        }
    }

    static PDColorSpace CreateFromCOSObject(COSObject colorSpace, PDResources resources) {
        PDColorSpace cs;
        if (resources != null) {
            var resourceCache = resources.ResourceCache;
            if (resourceCache != null) {
                cs = resourceCache.GetColorSpace(colorSpace);
                if (cs != null) {
                    return cs;
                }
            }
            cs = Create(colorSpace.GetObject(), resources);
            if (resourceCache != null && cs != null) {
                resourceCache.Put(colorSpace, cs);
            }
        } else {
            cs = Create(colorSpace.GetObject());
        }
        return cs;
    }

    /// <summary>
    /// For the color space that another one converts its colors to. A pattern has no components.
    /// </summary>
    internal static PDColorSpace CheckAlternate(PDColorSpace alternate) => alternate is PDPattern
        ? throw new IOException("The alternate color space can not be Pattern")
        : alternate;

    protected internal COSArray Array = null;

    public abstract string Name { get; }

    public abstract int NumberOfComponents { get; }

    public abstract float[] GetDefaultDecode(int bitsPerComponent);

    public abstract PDColor InitialColor { get; }

    public abstract float[] ToRGB(float[] value);

    public abstract Bitmap ToRGBImage(Raster raster);

    public abstract Bitmap ToRawImage(Raster raster);

    protected internal Bitmap ToRawImage(Raster raster, ColorSpace awtColorSpace) {
        var colorModel = DrawingHelpers.ComponentColorModel(
            awtColorSpace,
            false,
            false,
            Transparency.OPAQUE,
            raster.DataBuffer.DataType
        );
        return DrawingHelpers.CreateImage(
            colorModel,
            raster,
            false,
            (JavaHashtable<object, object>)null
        );
    }

    protected internal virtual Bitmap ToRGBImageAWT(Raster raster, ColorSpace colorSpace) {
        var colorModel = DrawingHelpers.ComponentColorModel(
            colorSpace,
            false,
            false,
            Transparency.OPAQUE,
            raster.DataBuffer.DataType
        );
        var src = DrawingHelpers.CreateImage(
            colorModel,
            raster,
            false,
            (JavaHashtable<object, object>)null
        );
        var dest =
            DrawingHelpers.CreateBitmap(raster.Width, raster.Height, DrawingHelpers.TYPE_INT_RGB);
        if (DrawingHelpers.GetImageWidth(src) == 1 || DrawingHelpers.GetImageHeight(src) == 1) {
            var g2d = DrawingHelpers.CreateGraphics(dest);
            g2d.DrawImage(src, 0, 0, (object)null);
            g2d.Dispose();
            return dest;
        }
        this.colorConvertOp.Filter(src, dest);
        return dest;
    }

    public virtual COSBase COSObject => this.Array;

    public PDColorSpace() { }
}
