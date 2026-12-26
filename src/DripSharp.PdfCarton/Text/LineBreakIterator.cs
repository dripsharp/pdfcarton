// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Xml;
using SkiaSharp;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Text;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

internal sealed class LineBreakIterator
{
    public const int DONE = -1;

    private readonly List<int> boundaries = new();
    private int boundaryIndex;

    public void SetText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        boundaries.Clear();
        boundaries.Add(0);

        for (var index = 0; index < text.Length; index++)
        {
            var character = text[index];
            var nextIndex = index + 1;
            if (character == '\r' && nextIndex < text.Length && text[nextIndex] == '\n')
            {
                nextIndex++;
                index++;
            }

            if (char.IsWhiteSpace(character) ||
                character is '-' or '\u00ad' or '\u200b')
            {
                while (nextIndex < text.Length &&
                       char.IsWhiteSpace(text[nextIndex]) &&
                       text[nextIndex] is not '\r' and not '\n' and not '\u2028' and not '\u2029')
                {
                    nextIndex++;
                    index++;
                }
                AddBoundary(nextIndex);
            }
        }

        AddBoundary(text.Length);
        boundaryIndex = 0;
    }

    public int First()
    {
        boundaryIndex = 0;
        return boundaries.Count == 0 ? 0 : boundaries[0];
    }

    public int Next()
    {
        if (boundaryIndex + 1 >= boundaries.Count)
        {
            boundaryIndex = boundaries.Count;
            return DONE;
        }
        return boundaries[++boundaryIndex];
    }

    private void AddBoundary(int boundary)
    {
        if (boundaries.Count == 0 || boundaries[^1] != boundary)
        {
            boundaries.Add(boundary);
        }
    }
}
