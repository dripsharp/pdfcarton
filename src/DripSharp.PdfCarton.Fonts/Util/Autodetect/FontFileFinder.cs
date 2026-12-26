// Mechanically translated from: org/apache/fontbox/util/autodetect/FontFileFinder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Util.Autodetect;

public class FontFileFinder {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(FontFileFinder));

    IFontDirFinder fontDirFinder = null;

    public FontFileFinder() { }

    IFontDirFinder DetermineDirFinder() {
        var osName = JavaCompat.GetProperty("os.name");
        if (osName.StartsWith("Windows", StringComparison.Ordinal)) {
            return new WindowsFontDirFinder();
        } else {
            if (osName.StartsWith("Mac", StringComparison.Ordinal)) {
                return new MacFontDirFinder();
            } else {
                if (osName.StartsWith("OS/400", StringComparison.Ordinal)) {
                    return new OS400FontDirFinder();
                } else {
                    return new UnixFontDirFinder();
                }
            }
        }
    }

    public virtual IList<Uri> Find() {
        if (this.fontDirFinder == null) {
            this.fontDirFinder = DetermineDirFinder();
        }
        var fontDirs = this.fontDirFinder.Find();
        IList<Uri> results = new List<Uri>();
        JavaCompat.ForEach(fontDirs, (dir) => Walk(dir, results));
        return results;
    }

    public virtual IList<Uri> Find(string dir) {
        IList<Uri> results = new List<Uri>();
        var directory = JavaCompat.NewJavaFile(dir);
        if (FontDiscovery.FileIsDirectory(directory)) {
            Walk(directory, results);
        }
        return results;
    }

    void Walk(JavaFile directory, IList<Uri> results) {
        if (!FontDiscovery.FileIsDirectory(directory)) {
            return;
        }
        var filelist = FontDiscovery.FileListFiles(directory);
        if (filelist == null) {
            return;
        }
        foreach (var file in filelist) {
            if (FontDiscovery.FileIsDirectory(file)) {
                if (FontDiscovery.FileIsHidden(file)) {
                    if (LOG.IsEnabled(LogLevel.Debug)) {
                        LOG.LogDebug("skip hidden directory {File}", file);
                    }
                    continue;
                }
                Walk(file, results);
            } else {
                if (LOG.IsEnabled(LogLevel.Debug)) {
                    LOG.LogDebug("checkFontfile check {File}", file);
                }
                if (CheckFontfile(file)) {
                    if (LOG.IsEnabled(LogLevel.Debug)) {
                        LOG.LogDebug("checkFontfile found {File}", file);
                    }
                    results.Add(FontDiscovery.FileToUri(file));
                }
            }
        }
    }

    bool CheckFontfile(JavaFile file) {
        var name = file.Name.ToLowerInvariant();
        return (name.EndsWith(".ttf", StringComparison.Ordinal)
                || name.EndsWith(".otf", StringComparison.Ordinal)
                || name.EndsWith(".pfb", StringComparison.Ordinal)
                || name.EndsWith(".ttc", StringComparison.Ordinal)
            ) && !name.StartsWith("fonts.", StringComparison.Ordinal);
    }
}
