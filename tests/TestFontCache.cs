// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace DripSharp.PdfCarton.Testing;

/// <summary>
/// Runs before anything else in each test program, so that none of them reads or writes the font cache in
/// the profile of whoever runs it.
/// </summary>
static class TestFontCache {
    internal static readonly string Folder =
        Directory.CreateTempSubdirectory("pdfcarton-test-fonts-").FullName;

    [ModuleInitializer]
    internal static void Use() {
        PdfCartonSettings.FontCacheDirectory = Folder;
        AppDomain.CurrentDomain.ProcessExit += (_, _) => {
            try {
                Directory.Delete(Folder, true);
            } catch (IOException) {
                // It is in the temporary directory of the system.
            }
        };
    }
}
