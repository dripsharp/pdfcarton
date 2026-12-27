// Mechanically translated from: org/apache/fontbox/util/autodetect/WindowsFontDirFinder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Util.Autodetect;

public class WindowsFontDirFinder : IFontDirFinder {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(WindowsFontDirFinder));

    public virtual IList<FileInfo> Find() {
        IList<FileInfo> fontDirList = new List<FileInfo>();
        string windir = null;
        try {
            windir = JavaCompat.GetProperty("env.windir");
        } catch (SecurityException e) {
            LOG.LogDebug(e, "Couldn't get Windows font directories - ignoring");
        }
        if (windir == null) {
            try {
                windir = JavaCompat.Getenv("windir");
            } catch (SecurityException e) {
                LOG.LogDebug(e, "Couldn't get Windows font directories - ignoring");
            }
        }
        JavaFile osFontsDir;
        JavaFile psFontsDir;
        if (windir != null && windir.Length > 2) {
            if (windir.EndsWith("/", StringComparison.Ordinal)) {
                windir = windir.Substring(0, windir.Length - 1);
            }
            osFontsDir = JavaCompat.NewJavaFile($"{windir}{Path.DirectorySeparatorChar.ToString()}FONTS");
            if (FontDiscovery.FileExists(osFontsDir) && FontDiscovery.FileCanRead(osFontsDir)) {
                fontDirList.Add(osFontsDir);
            }
            psFontsDir = JavaCompat.NewJavaFile(
                $"{windir.Substring(0, 2)}{Path.DirectorySeparatorChar.ToString()}PSFONTS"
            );
            if (FontDiscovery.FileExists(psFontsDir) && FontDiscovery.FileCanRead(psFontsDir)) {
                fontDirList.Add(psFontsDir);
            }
        } else {
            var osName = JavaCompat.GetProperty("os.name");
            string windowsDirName =
                osName.EndsWith("NT", StringComparison.Ordinal) ? "WINNT" : "WINDOWS";
            for (char driveLetter = 'C'; (int)driveLetter <= (int)'E'; driveLetter++) {
                osFontsDir = JavaCompat.NewJavaFile(
                    $"{driveLetter}:{Path.DirectorySeparatorChar.ToString()}{windowsDirName}{Path.DirectorySeparatorChar.ToString()}FONTS"
                );
                try {
                    if (FontDiscovery.FileExists(osFontsDir) && FontDiscovery.FileCanRead(osFontsDir)) {
                        fontDirList.Add(osFontsDir);
                        break;
                    }
                } catch (SecurityException e) {
                    LOG.LogDebug(e, "Couldn't get Windows font directories - ignoring");
                }
            }
            for (char driveLetter = 'C'; (int)driveLetter <= (int)'E'; driveLetter++) {
                psFontsDir = JavaCompat.NewJavaFile(
                    $"{driveLetter}:{Path.DirectorySeparatorChar.ToString()}PSFONTS"
                );
                try {
                    if (FontDiscovery.FileExists(psFontsDir) && FontDiscovery.FileCanRead(psFontsDir)) {
                        fontDirList.Add(psFontsDir);
                        break;
                    }
                } catch (SecurityException e) {
                    LOG.LogDebug(e, "Couldn't get Windows font directories - ignoring");
                }
            }
        }
        try {
            var localAppData = JavaCompat.Getenv("LOCALAPPDATA");
            if (localAppData != null && localAppData.Length != 0) {
                var localFontDir = JavaCompat.NewJavaFile(
                    $"{localAppData}{Path.DirectorySeparatorChar.ToString()}Microsoft{Path.DirectorySeparatorChar.ToString()}Windows{Path.DirectorySeparatorChar.ToString()}Fonts"
                );
                if (FontDiscovery.FileExists(localFontDir) && FontDiscovery.FileCanRead(localFontDir)) {
                    fontDirList.Add(localFontDir);
                }
            }
        } catch (SecurityException e) {
            LOG.LogDebug(e, "Couldn't get LOCALAPPDATA directory - ignoring");
        }
        return fontDirList;
    }
}
