// Mechanically translated from: org/apache/pdfbox/pdmodel/ResourceCacheFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.PdModel;

public class ResourceCacheFactory {
    static IResourceCacheCreateFunction resourceCacheCreateFunction;

    static ResourceCacheFactory() {
        resourceCacheCreateFunction = null;
        {
            ResourceCacheCreateFunction = new DefaultResourceCacheCreateImpl();
        }
    }

    public static IResourceCacheCreateFunction ResourceCacheCreateFunction {
        get => resourceCacheCreateFunction;
        set => resourceCacheCreateFunction = value;
    }

    public static IResourceCache CreateResourceCache() {
        return resourceCacheCreateFunction != null
            ? resourceCacheCreateFunction.Create()
            : (IResourceCache)null;
    }
}
