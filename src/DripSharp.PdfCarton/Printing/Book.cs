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
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Printing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

public interface IPrintable
{
    int Print(Graphics2D graphics, PageFormat pageFormat, int pageIndex);
}

public interface IPageable
{
    int GetNumberOfPages();
    PageFormat GetPageFormat(int pageIndex);
    IPrintable GetPrintable(int pageIndex);
}

public class Book : IPageable
{
    private sealed record BookPage(
        IPrintable Printable,
        PageFormat Format);

    private readonly List<BookPage> pages = new();

    public virtual int GetNumberOfPages() => pages.Count;

    public virtual PageFormat GetPageFormat(int pageIndex) =>
        pages[pageIndex].Format;

    public virtual IPrintable GetPrintable(int pageIndex) =>
        pages[pageIndex].Printable;

    public void SetPage(
        int pageIndex,
        IPrintable printable,
        PageFormat pageFormat)
    {
        if (printable is null)
            throw new NullReferenceException("painter is null");
        if (pageFormat is null)
            throw new NullReferenceException("page is null");
        pages[pageIndex] = new BookPage(printable, pageFormat);
    }

    public void Append(IPrintable printable, PageFormat pageFormat)
    {
        pages.Add(NewPage(printable, pageFormat));
    }

    public void Append(
        IPrintable printable,
        PageFormat pageFormat,
        int pageCount)
    {
        var page = NewPage(printable, pageFormat);
        var originalCount = pages.Count;
        var newCount = unchecked(originalCount + pageCount);
        if (newCount < 0)
            throw new IndexOutOfRangeException();
        if (newCount < originalCount)
        {
            pages.RemoveRange(newCount, originalCount - newCount);
            return;
        }
        for (var index = originalCount; index < newCount; index++)
            pages.Add(page);
    }

    private static BookPage NewPage(
        IPrintable printable,
        PageFormat pageFormat) =>
        printable is null || pageFormat is null
            ? throw new NullReferenceException()
            : new BookPage(printable, pageFormat);
}
