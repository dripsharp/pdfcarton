// Mechanically translated from: org/apache/pdfbox/pdmodel/DefaultResourceCache.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;
using DripSharp.PdfCarton.PdModel.Graphics.Shading;
using DripSharp.PdfCarton.PdModel.Graphics.State;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel;

public class DefaultResourceCache : IResourceCache {
    const int maxRemovals = 3;

    readonly bool stableCacheEnabled = default;

    readonly IDictionary<COSObject, JavaSoftReference<PDFont>> fonts =
        JavaCompat.NewJavaDictionary<COSObject, JavaSoftReference<PDFont>>();

    readonly IDictionary<long, int> removedFonts = JavaCompat.NewJavaDictionary<long, int>();

    readonly ISet<long> stableFonts = new HashSet<long>();

    readonly IDictionary<COSObject, JavaSoftReference<PDColorSpace>> colorSpaces =
        JavaCompat.NewJavaDictionary<COSObject, JavaSoftReference<PDColorSpace>>();

    readonly IDictionary<long, int> removedColorSpaces = JavaCompat.NewJavaDictionary<long, int>();

    readonly ISet<long> stableColorSpaces = new HashSet<long>();

    readonly IDictionary<COSObject, JavaSoftReference<PDXObject>> xobjects =
        JavaCompat.NewJavaDictionary<COSObject, JavaSoftReference<PDXObject>>();

    readonly IDictionary<long, int> removedXObjects = JavaCompat.NewJavaDictionary<long, int>();

    readonly ISet<long> stableXObject = new HashSet<long>();

    readonly IDictionary<COSObject, JavaSoftReference<PDExtendedGraphicsState>> extGStates =
        JavaCompat.NewJavaDictionary<COSObject, JavaSoftReference<PDExtendedGraphicsState>>();

    readonly IDictionary<long, int> removedExtGStates = JavaCompat.NewJavaDictionary<long, int>();

    readonly ISet<long> stableExtGStates = new HashSet<long>();

    readonly IDictionary<COSObject, JavaSoftReference<PDShading>> shadings =
        JavaCompat.NewJavaDictionary<COSObject, JavaSoftReference<PDShading>>();

    readonly IDictionary<long, int> removedShadings = JavaCompat.NewJavaDictionary<long, int>();

    readonly ISet<long> stableShadings = new HashSet<long>();

    readonly IDictionary<COSObject, JavaSoftReference<PDAbstractPattern>> patterns =
        JavaCompat.NewJavaDictionary<COSObject, JavaSoftReference<PDAbstractPattern>>();

    readonly IDictionary<long, int> removedPatterns = JavaCompat.NewJavaDictionary<long, int>();

    readonly ISet<long> stablePatterns = new HashSet<long>();

    readonly IDictionary<COSObject, JavaSoftReference<PDPropertyList>> properties =
        JavaCompat.NewJavaDictionary<COSObject, JavaSoftReference<PDPropertyList>>();

    readonly IDictionary<long, int> removedProperties = JavaCompat.NewJavaDictionary<long, int>();

    readonly ISet<long> stableProperties = new HashSet<long>();

    public DefaultResourceCache() : this(true) { }

    public DefaultResourceCache(bool enableStableCache) {
        this.stableCacheEnabled = enableStableCache;
    }

    public virtual PDFont GetFont(COSObject indirect) {
        var font = JavaCompat.MapGet(this.fonts, indirect);
        if (font != null) {
            return font.Get();
        }
        return null;
    }

    // What is made after the time of the page is up can lack a part that was not read, if the error of
    // that part was caught. The page ends, but the next one would find it here. So nothing is kept then.
    public virtual void Put(COSObject indirect, PDFont font) {
        if (!PageBudget.IsExceeded) {
            this.fonts[indirect] = new JavaSoftReference<PDFont>(font);
        }
    }

    public virtual PDFont RemoveFont(COSObject indirect) {
        long? objectKey = this.stableCacheEnabled && indirect.Key != null
            ? (long?)indirect.Key.InternalHash
            : (long?)null;
        if (objectKey != null) {
            if (JavaCompat.CollectionContains(this.stableFonts, objectKey)) {
                return null;
            }
            var counter = JavaCompat.ComputeIfAbsent(this.removedFonts, objectKey.Value, (v) => 1);
            if (counter < maxRemovals) {
                this.removedFonts[objectKey.Value] = ++counter;
            } else {
                this.stableFonts.Add(objectKey.Value);
                JavaCompat.MapRemove(this.removedFonts, objectKey);
                return null;
            }
        }
        var font = JavaCompat.MapRemove(this.fonts, indirect);
        return font != null ? font.Get() : (PDFont)null;
    }

    public virtual PDColorSpace GetColorSpace(COSObject indirect) {
        var colorSpace = JavaCompat.MapGet(this.colorSpaces, indirect);
        if (colorSpace != null) {
            return colorSpace.Get();
        }
        return null;
    }

    public virtual void Put(COSObject indirect, PDColorSpace colorSpace) {
        if (!PageBudget.IsExceeded) {
            this.colorSpaces[indirect] = new JavaSoftReference<PDColorSpace>(colorSpace);
        }
    }

    public virtual PDColorSpace RemoveColorSpace(COSObject indirect) {
        long? objectKey = this.stableCacheEnabled && indirect.Key != null
            ? (long?)indirect.Key.InternalHash
            : (long?)null;
        if (objectKey != null) {
            if (JavaCompat.CollectionContains(this.stableColorSpaces, objectKey)) {
                return null;
            }
            var counter =
                JavaCompat.ComputeIfAbsent(this.removedColorSpaces, objectKey.Value, (v) => 1);
            if (counter < maxRemovals) {
                this.removedColorSpaces[objectKey.Value] = ++counter;
            } else {
                this.stableColorSpaces.Add(objectKey.Value);
                JavaCompat.MapRemove(this.removedColorSpaces, objectKey);
                return null;
            }
        }
        var colorSpace = JavaCompat.MapRemove(this.colorSpaces, indirect);
        return colorSpace != null ? colorSpace.Get() : (PDColorSpace)null;
    }

    public virtual PDExtendedGraphicsState GetExtGState(COSObject indirect) {
        var extGState = JavaCompat.MapGet(this.extGStates, indirect);
        if (extGState != null) {
            return extGState.Get();
        }
        return null;
    }

    public virtual void Put(COSObject indirect, PDExtendedGraphicsState extGState) {
        if (!PageBudget.IsExceeded) {
            this.extGStates[indirect] = new JavaSoftReference<PDExtendedGraphicsState>(extGState);
        }
    }

    public virtual PDExtendedGraphicsState RemoveExtState(COSObject indirect) {
        long? objectKey = this.stableCacheEnabled && indirect.Key != null
            ? (long?)indirect.Key.InternalHash
            : (long?)null;
        if (objectKey != null) {
            if (JavaCompat.CollectionContains(this.stableExtGStates, objectKey)) {
                return null;
            }
            var counter =
                JavaCompat.ComputeIfAbsent(this.removedExtGStates, objectKey.Value, (v) => 1);
            if (counter < maxRemovals) {
                this.removedExtGStates[objectKey.Value] = ++counter;
            } else {
                this.stableExtGStates.Add(objectKey.Value);
                JavaCompat.MapRemove(this.removedExtGStates, objectKey);
                return null;
            }
        }
        var extGState = JavaCompat.MapRemove(this.extGStates, indirect);
        return extGState != null ? extGState.Get() : (PDExtendedGraphicsState)null;
    }

    public virtual PDShading GetShading(COSObject indirect) {
        var shading = JavaCompat.MapGet(this.shadings, indirect);
        if (shading != null) {
            return shading.Get();
        }
        return null;
    }

    public virtual void Put(COSObject indirect, PDShading shading) {
        if (!PageBudget.IsExceeded) {
            this.shadings[indirect] = new JavaSoftReference<PDShading>(shading);
        }
    }

    public virtual PDShading RemoveShading(COSObject indirect) {
        long? objectKey = this.stableCacheEnabled && indirect.Key != null
            ? (long?)indirect.Key.InternalHash
            : (long?)null;
        if (objectKey != null) {
            if (JavaCompat.CollectionContains(this.stableShadings, objectKey)) {
                return null;
            }
            var counter =
                JavaCompat.ComputeIfAbsent(this.removedShadings, objectKey.Value, (v) => 1);
            if (counter < maxRemovals) {
                this.removedShadings[objectKey.Value] = ++counter;
            } else {
                this.stableShadings.Add(objectKey.Value);
                JavaCompat.MapRemove(this.removedShadings, objectKey);
                return null;
            }
        }
        var shading = JavaCompat.MapRemove(this.shadings, indirect);
        return shading != null ? shading.Get() : (PDShading)null;
    }

    public virtual PDAbstractPattern GetPattern(COSObject indirect) {
        var pattern = JavaCompat.MapGet(this.patterns, indirect);
        if (pattern != null) {
            return pattern.Get();
        }
        return null;
    }

    public virtual void Put(COSObject indirect, PDAbstractPattern pattern) {
        if (!PageBudget.IsExceeded) {
            this.patterns[indirect] = new JavaSoftReference<PDAbstractPattern>(pattern);
        }
    }

    public virtual PDAbstractPattern RemovePattern(COSObject indirect) {
        long? objectKey = this.stableCacheEnabled && indirect.Key != null
            ? (long?)indirect.Key.InternalHash
            : (long?)null;
        if (objectKey != null) {
            if (JavaCompat.CollectionContains(this.stablePatterns, objectKey)) {
                return null;
            }
            var counter =
                JavaCompat.ComputeIfAbsent(this.removedPatterns, objectKey.Value, (v) => 1);
            if (counter < maxRemovals) {
                this.removedPatterns[objectKey.Value] = ++counter;
            } else {
                this.stablePatterns.Add(objectKey.Value);
                JavaCompat.MapRemove(this.removedPatterns, objectKey);
                return null;
            }
        }
        var pattern = JavaCompat.MapRemove(this.patterns, indirect);
        return pattern != null ? pattern.Get() : (PDAbstractPattern)null;
    }

    public virtual PDPropertyList GetProperties(COSObject indirect) {
        var propertyList = JavaCompat.MapGet(this.properties, indirect);
        if (propertyList != null) {
            return propertyList.Get();
        }
        return null;
    }

    public virtual void Put(COSObject indirect, PDPropertyList propertyList) {
        if (!PageBudget.IsExceeded) {
            this.properties[indirect] = new JavaSoftReference<PDPropertyList>(propertyList);
        }
    }

    public virtual PDPropertyList RemoveProperties(COSObject indirect) {
        long? objectKey = this.stableCacheEnabled && indirect.Key != null
            ? (long?)indirect.Key.InternalHash
            : (long?)null;
        if (objectKey != null) {
            if (JavaCompat.CollectionContains(this.stableProperties, objectKey)) {
                return null;
            }
            var counter =
                JavaCompat.ComputeIfAbsent(this.removedProperties, objectKey.Value, (v) => 1);
            if (counter < maxRemovals) {
                this.removedProperties[objectKey.Value] = ++counter;
            } else {
                this.stableProperties.Add(objectKey.Value);
                JavaCompat.MapRemove(this.removedProperties, objectKey);
                return null;
            }
        }
        var propertyList = JavaCompat.MapRemove(this.properties, indirect);
        return propertyList != null ? propertyList.Get() : (PDPropertyList)null;
    }

    public virtual PDXObject GetXObject(COSObject indirect) {
        var xobject = JavaCompat.MapGet(this.xobjects, indirect);
        if (xobject != null) {
            return xobject.Get();
        }
        return null;
    }

    public virtual void Put(COSObject indirect, PDXObject xobject) {
        if (!PageBudget.IsExceeded) {
            this.xobjects[indirect] = new JavaSoftReference<PDXObject>(xobject);
        }
    }

    public virtual PDXObject RemoveXObject(COSObject indirect) {
        long? objectKey = this.stableCacheEnabled && indirect.Key != null
            ? (long?)indirect.Key.InternalHash
            : (long?)null;
        if (objectKey != null) {
            if (JavaCompat.CollectionContains(this.stableXObject, objectKey)) {
                return null;
            }
            var counter =
                JavaCompat.ComputeIfAbsent(this.removedXObjects, objectKey.Value, (v) => 1);
            if (counter < maxRemovals) {
                this.removedXObjects[objectKey.Value] = ++counter;
            } else {
                this.stableXObject.Add(objectKey.Value);
                JavaCompat.MapRemove(this.removedXObjects, objectKey);
                return null;
            }
        }
        var xobject = JavaCompat.MapRemove(this.xobjects, indirect);
        return xobject != null ? xobject.Get() : (PDXObject)null;
    }
}
