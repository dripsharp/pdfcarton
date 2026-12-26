// Mechanically translated from: org/apache/fontbox/util/autodetect/NativeFontDirFinder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using System.Security;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Util.Autodetect;

public abstract class NativeFontDirFinder : IFontDirFinder {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(NativeFontDirFinder));

    public virtual IList<FileInfo> Find() {
        IList<FileInfo> fontDirList = new List<FileInfo>();
        var searchableDirectories = SearchableDirectories;
        if (searchableDirectories != null) {
            foreach (var searchableDirectorie in searchableDirectories) {
                var fontDir = JavaCompat.NewJavaFile(searchableDirectorie);
                try {
                    if (FontDiscovery.FileExists(fontDir) && FontDiscovery.FileCanRead(fontDir)) {
                        fontDirList.Add(fontDir);
                    }
                } catch (SecurityException e) {
                    LOG.LogDebug(e, "Couldn't get native font directories - ignoring");
                }
            }
        }
        return fontDirList;
    }

    protected internal abstract string[] SearchableDirectories { get; }

    public NativeFontDirFinder() { }
}
