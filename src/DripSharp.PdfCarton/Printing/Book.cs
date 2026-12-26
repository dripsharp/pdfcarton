// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Drawing;

namespace DripSharp.PdfCarton.Printing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

public interface IPrintable {
    int Print(Graphics2D graphics, PageFormat pageFormat, int pageIndex);
}

public interface IPageable {
    int NumberOfPages { get; }
    PageFormat GetPageFormat(int pageIndex);
    IPrintable GetPrintable(int pageIndex);
}

public class Book : IPageable {
    sealed record BookPage(IPrintable Printable, PageFormat Format);

    readonly List<BookPage> pages = new();

    public virtual int NumberOfPages => pages.Count;

    public virtual PageFormat GetPageFormat(int pageIndex) => pages[pageIndex].Format;

    public virtual IPrintable GetPrintable(int pageIndex) => pages[pageIndex].Printable;

    public void SetPage(int pageIndex, IPrintable printable, PageFormat pageFormat) {
        if (printable is null) {
            throw new NullReferenceException("painter is null");
        }
        if (pageFormat is null) {
            throw new NullReferenceException("page is null");
        }
        pages[pageIndex] = new BookPage(printable, pageFormat);
    }

    public void Append(IPrintable printable, PageFormat pageFormat) {
        pages.Add(NewPage(printable, pageFormat));
    }

    public void Append(IPrintable printable, PageFormat pageFormat, int pageCount) {
        var page = NewPage(printable, pageFormat);
        var originalCount = pages.Count;
        var newCount = originalCount + pageCount;
        if (newCount < 0) {
            throw new IndexOutOfRangeException();
        }
        if (newCount < originalCount) {
            pages.RemoveRange(newCount, originalCount - newCount);
            return;
        }
        for (var index = originalCount; index < newCount; index++) {
            pages.Add(page);
        }
    }

    static BookPage NewPage(IPrintable printable, PageFormat pageFormat) => printable is null
        || pageFormat is null
            ? throw new NullReferenceException()
            : new BookPage(printable, pageFormat);
}
