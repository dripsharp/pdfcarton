// Mechanically translated from: org/apache/pdfbox/pdmodel/PDResources.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Graphics.OptionalContent;
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;
using DripSharp.PdfCarton.PdModel.Graphics.Shading;
using DripSharp.PdfCarton.PdModel.Graphics.State;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel;

public sealed class PDResources : ICOSObjectable {
    readonly COSDictionary resources = null;

    readonly IResourceCache cache = null;

    readonly IDictionary<COSName, JavaSoftReference<PDFont>> directFontCache = null;

    public PDResources() {
        this.resources = new COSDictionary();
        this.cache = null;
        this.directFontCache = JavaCompat.NewJavaDictionary<COSName, JavaSoftReference<PDFont>>();
    }

    public PDResources(COSDictionary resourceDictionary) {
        if (resourceDictionary == null) {
            throw new ArgumentException("resourceDictionary is null");
        }
        this.resources = resourceDictionary;
        this.cache = null;
        this.directFontCache = JavaCompat.NewJavaDictionary<COSName, JavaSoftReference<PDFont>>();
    }

    public PDResources(COSDictionary resourceDictionary, IResourceCache resourceCache) {
        if (resourceDictionary == null) {
            throw new ArgumentException("resourceDictionary is null");
        }
        this.resources = resourceDictionary;
        this.cache = resourceCache;
        this.directFontCache = JavaCompat.NewJavaDictionary<COSName, JavaSoftReference<PDFont>>();
    }

    internal PDResources(
        COSDictionary resourceDictionary,
        IResourceCache resourceCache,
        IDictionary<COSName, JavaSoftReference<PDFont>> directFontCache
    ) {
        if (resourceDictionary == null) {
            throw new ArgumentException("resourceDictionary is null");
        }
        if (directFontCache == null) {
            throw new ArgumentException("directFontCache is null");
        }
        this.resources = resourceDictionary;
        this.cache = resourceCache;
        this.directFontCache = directFontCache;
    }

    public COSDictionary COSObject => this.resources;

    public PDFont GetFont(COSName name) {
        var indirect = GetIndirect(COSName.Font, name);
        if (this.cache != null && indirect != null) {
            var cached = this.cache.GetFont(indirect);
            if (cached != null) {
                return cached;
            }
        } else {
            if (indirect == null) {
                var @ref = JavaCompat.MapGet(this.directFontCache, name);
                if (@ref != null) {
                    var cached = @ref.Get();
                    if (cached != null) {
                        return cached;
                    }
                }
            }
        }
        PDFont font = null;
        var @base = Get(COSName.Font, name);
        if (@base is COSDictionary) {
            font = PDFontFactory.CreateFont((COSDictionary)@base, this.cache);
        }
        if (this.cache != null && indirect != null) {
            this.cache.Put(indirect, font);
        } else {
            // As in DefaultResourceCache, a font that may lack something is not kept.
            if (indirect == null && !PageBudget.IsExceeded) {
                this.directFontCache[name] = new JavaSoftReference<PDFont>(font);
            }
        }
        return font;
    }

    public PDColorSpace GetColorSpace(COSName name) {
        return GetColorSpace(name, false);
    }

    public PDColorSpace GetColorSpace(COSName name, bool wasDefault) {
        var indirect = GetIndirect(COSName.Colorspace, name);
        if (this.cache != null && indirect != null) {
            var cached = this.cache.GetColorSpace(indirect);
            if (cached != null) {
                return cached;
            }
        }
        PDColorSpace colorSpace;
        var @object = Get(COSName.Colorspace, name);
        if (@object != null) {
            colorSpace = PDColorSpace.Create(@object, this, wasDefault);
        } else {
            colorSpace = PDColorSpace.Create(name, this, wasDefault);
        }
        if (this.cache != null && indirect != null && colorSpace is not PDPattern) {
            this.cache.Put(indirect, colorSpace);
        }
        return colorSpace;
    }

    public bool HasColorSpace(COSName name) {
        return Get(COSName.Colorspace, name) != null;
    }

    public PDExtendedGraphicsState GetExtGState(COSName name) {
        var indirect = GetIndirect(COSName.ExtGState, name);
        if (this.cache != null && indirect != null) {
            var cached = this.cache.GetExtGState(indirect);
            if (cached != null) {
                return cached;
            }
        }
        PDExtendedGraphicsState extGState = null;
        var @base = Get(COSName.ExtGState, name);
        if (@base is COSDictionary) {
            extGState = new PDExtendedGraphicsState((COSDictionary)@base, ResourceCache);
        }
        if (this.cache != null && indirect != null) {
            this.cache.Put(indirect, extGState);
        }
        return extGState;
    }

    public PDShading GetShading(COSName name) {
        var indirect = GetIndirect(COSName.Shading, name);
        if (this.cache != null && indirect != null) {
            var cached = this.cache.GetShading(indirect);
            if (cached != null) {
                return cached;
            }
        }
        PDShading shading = null;
        var @base = Get(COSName.Shading, name);
        if (@base is COSDictionary) {
            shading = PDShading.Create((COSDictionary)@base);
        }
        if (this.cache != null && indirect != null) {
            this.cache.Put(indirect, shading);
        }
        return shading;
    }

    public PDAbstractPattern GetPattern(COSName name) {
        var indirect = GetIndirect(COSName.Pattern, name);
        if (this.cache != null && indirect != null) {
            var cached = this.cache.GetPattern(indirect);
            if (cached != null) {
                return cached;
            }
        }
        PDAbstractPattern pattern = null;
        var @base = Get(COSName.Pattern, name);
        if (@base is COSDictionary) {
            pattern = PDAbstractPattern.Create((COSDictionary)@base, ResourceCache);
        }
        if (this.cache != null && indirect != null) {
            this.cache.Put(indirect, pattern);
        }
        return pattern;
    }

    public PDPropertyList GetProperties(COSName name) {
        var indirect = GetIndirect(COSName.Properties, name);
        if (this.cache != null && indirect != null) {
            var cached = this.cache.GetProperties(indirect);
            if (cached != null) {
                return cached;
            }
        }
        PDPropertyList propertyList = null;
        var @base = Get(COSName.Properties, name);
        if (@base is COSDictionary) {
            propertyList = PDPropertyList.Create((COSDictionary)@base);
        }
        if (this.cache != null && indirect != null) {
            this.cache.Put(indirect, propertyList);
        }
        return propertyList;
    }

    public bool IsImageXObject(COSName name) {
        var value = Get(COSName.Xobject, name);
        if (value == null) {
            return false;
        } else {
            if (value is COSObject) {
                value = ((COSObject)value).GetObject();
            }
        }
        if (value is not COSStream) {
            return false;
        }
        var stream = (COSStream)value;
        return COSName.Image.Equals(stream.GetCOSName(COSName.Subtype));
    }

    public PDXObject GetXObject(COSName name) {
        var indirect = GetIndirect(COSName.Xobject, name);
        if (this.cache != null && indirect != null) {
            var cached = this.cache.GetXObject(indirect);
            if (cached != null) {
                return cached;
            }
        }
        PDXObject xobject;
        var value = Get(COSName.Xobject, name);
        if (value == null) {
            xobject = null;
        } else {
            if (value is COSObject) {
                xobject = PDXObject.CreateXObject(((COSObject)value).GetObject(), this);
            } else {
                xobject = PDXObject.CreateXObject(value, this);
            }
        }
        if (this.cache != null && indirect != null && IsAllowedCache(xobject)) {
            this.cache.Put(indirect, xobject);
        }
        return xobject;
    }

    bool IsAllowedCache(PDXObject xobject) {
        if (xobject is PDImageXObject) {
            var colorSpaceName = xobject.COSObject.GetCOSName(COSName.Colorspace);
            if (colorSpaceName != null) {
                if (colorSpaceName.Equals(COSName.Devicecmyk) && HasColorSpace(COSName.DefaultCmyk)) {
                    return false;
                }
                if (colorSpaceName.Equals(COSName.Devicergb) && HasColorSpace(COSName.DefaultRgb)) {
                    return false;
                }
                if (colorSpaceName.Equals(COSName.Devicegray) && HasColorSpace(COSName.DefaultGray)) {
                    return false;
                }
                if (HasColorSpace(colorSpaceName)) {
                    return false;
                }
            }
        }
        return true;
    }

    COSObject GetIndirect(COSName kind, COSName name) {
        var dict = this.resources.GetCOSDictionary(kind);
        if (dict == null) {
            return null;
        }
        var @base = dict.GetItem(name);
        if (@base is COSObject) {
            return (COSObject)@base;
        }
        return null;
    }

    COSBase Get(COSName kind, COSName name) {
        var dict = this.resources.GetCOSDictionary(kind);
        return dict != null ? dict.GetDictionaryObject(name) : (COSBase)null;
    }

    public IEnumerable<COSName> ColorSpaceNames => GetNames(COSName.Colorspace);

    public IEnumerable<COSName> XObjectNames => GetNames(COSName.Xobject);

    public IEnumerable<COSName> FontNames => GetNames(COSName.Font);

    public IEnumerable<COSName> PropertiesNames => GetNames(COSName.Properties);

    public IEnumerable<COSName> ShadingNames => GetNames(COSName.Shading);

    public IEnumerable<COSName> PatternNames => GetNames(COSName.Pattern);

    public IEnumerable<COSName> ExtGStateNames => GetNames(COSName.ExtGState);

    IEnumerable<COSName> GetNames(COSName kind) {
        var dict = this.resources.GetCOSDictionary(kind);
        return dict != null
            ? (IEnumerable<COSName>)dict.KeySet()
            : (IEnumerable<COSName>)JavaCompat.EmptySet<COSName>();
    }

    public COSName Add(PDFont font) {
        return Add(COSName.Font, "F", font);
    }

    public COSName Add(PDColorSpace colorSpace) {
        return Add(COSName.Colorspace, "cs", colorSpace);
    }

    public COSName Add(PDExtendedGraphicsState extGState) {
        return Add(COSName.ExtGState, "gs", extGState);
    }

    public COSName Add(PDShading shading) {
        return Add(COSName.Shading, "sh", shading);
    }

    public COSName Add(PDAbstractPattern pattern) {
        return Add(COSName.Pattern, "p", pattern);
    }

    public COSName Add(PDPropertyList properties) {
        if (properties is PDOptionalContentGroup) {
            return Add(COSName.Properties, "oc", properties);
        } else {
            return Add(COSName.Properties, "Prop", properties);
        }
    }

    public COSName Add(PDImageXObject image) {
        return Add(COSName.Xobject, "Im", image);
    }

    public COSName Add(PDFormXObject form) {
        return Add(COSName.Xobject, "Form", form);
    }

    public COSName Add(PDXObject xobject, string prefix) {
        return Add(COSName.Xobject, prefix, xobject);
    }

    COSName Add(COSName kind, string prefix, ICOSObjectable @object) {
        var dict = this.resources.GetCOSDictionary(kind);
        if (dict != null && dict.ContainsValue(@object.COSObject)) {
            return dict.GetKeyForValue(@object.COSObject);
        }
        if (dict != null && COSName.Font.Equals(kind)) {
            foreach (var entry in dict.Items) {
                if (entry.Value is COSObject
                    && @object.COSObject == ((COSObject)entry.Value).GetObject()
                ) {
                    return entry.Key;
                }
            }
        }
        var name = CreateKey(kind, prefix);
        Put(kind, name, @object);
        return name;
    }

    COSName CreateKey(COSName kind, string prefix) {
        var dict = this.resources.GetCOSDictionary(kind);
        if (dict == null) {
            return COSName.GetPDFName($"{prefix}{1}");
        }
        string key;
        var n = dict.KeySet().Count;
        do {
            ++n;
            key = $"{prefix}{n}";
        } while (dict.ContainsKey(key));
        return COSName.GetPDFName(key);
    }

    void Put(COSName kind, COSName name, ICOSObjectable @object) {
        var dict = this.resources.GetCOSDictionary(kind);
        if (dict == null) {
            dict = new COSDictionary();
            this.resources.SetItem(kind, dict);
        }
        dict.SetItem(name, @object);
    }

    public void Put(COSName name, PDFont font) {
        Put(COSName.Font, name, font);
    }

    public void Put(COSName name, PDColorSpace colorSpace) {
        Put(COSName.Colorspace, name, colorSpace);
    }

    public void Put(COSName name, PDExtendedGraphicsState extGState) {
        Put(COSName.ExtGState, name, extGState);
    }

    public void Put(COSName name, PDShading shading) {
        Put(COSName.Shading, name, shading);
    }

    public void Put(COSName name, PDAbstractPattern pattern) {
        Put(COSName.Pattern, name, pattern);
    }

    public void Put(COSName name, PDPropertyList properties) {
        Put(COSName.Properties, name, properties);
    }

    public void Put(COSName name, PDXObject xobject) {
        Put(COSName.Xobject, name, xobject);
    }

    public IResourceCache ResourceCache => this.cache;

    COSBase ICOSObjectable.COSObject => COSObject;
}
