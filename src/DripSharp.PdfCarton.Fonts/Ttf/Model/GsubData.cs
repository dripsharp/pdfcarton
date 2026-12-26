// Mechanically translated from: org/apache/fontbox/ttf/model/GsubData.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;

namespace DripSharp.PdfCarton.Fonts.Ttf.Model;

public interface GsubData {
    public Language Language { get; }

    public string ActiveScriptName { get; }

    public bool IsFeatureSupported(string featureName);

    public ScriptFeature GetFeature(string featureName);

    public ISet<string> SupportedFeatures { get; }
}

public static class GsubDataStatics {
    public static readonly GsubData NoDataFound = new Anonymous_33_30();

    sealed class Anonymous_33_30 : GsubData {
        public Anonymous_33_30() { }

        public bool IsFeatureSupported(string featureName) {
            throw new NotSupportedException();
        }

        public Language Language {
            get { throw new NotSupportedException(); }
        }

        public ScriptFeature GetFeature(string featureName) {
            throw new NotSupportedException();
        }

        public string ActiveScriptName {
            get { throw new NotSupportedException(); }
        }

        public ISet<string> SupportedFeatures {
            get { throw new NotSupportedException(); }
        }
    }
}
