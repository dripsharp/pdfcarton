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

namespace DripSharp.PdfCarton.Printing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

public static class PrintConstants
{
    public const int PAGE_EXISTS = 0;
    public const int NO_SUCH_PAGE = 1;
    public const int UNKNOWN_NUMBER_OF_PAGES = -1;
}

public class Paper : ICloneable
{
    private double width = 612;
    private double height = 792;
    private double imageableX = 72;
    private double imageableY = 72;
    private double imageableWidth = 468;
    private double imageableHeight = 648;

    public double Width => width;
    public double Height => height;
    public double ImageableX => imageableX;
    public double ImageableY => imageableY;
    public double ImageableWidth => imageableWidth;
    public double ImageableHeight => imageableHeight;

    public void SetSize(double width, double height)
    {
        this.width = width;
        this.height = height;
    }

    public void SetImageableArea(double x, double y, double width, double height)
    {
        imageableX = x;
        imageableY = y;
        imageableWidth = width;
        imageableHeight = height;
    }

    public object Clone() => Copy();

    internal Paper Copy()
    {
        var copy = new Paper();
        copy.SetSize(width, height);
        copy.SetImageableArea(
            imageableX, imageableY, imageableWidth, imageableHeight);
        return copy;
    }
}

public class PageFormat : ICloneable
{
    public const int LANDSCAPE = 0;
    public const int PORTRAIT = 1;
    public const int REVERSE_LANDSCAPE = 2;

    private Paper paper = new();
    private int orientation = PORTRAIT;

    public Paper Paper {
    get => paper.Copy();
    set {
          if (value is null)
              throw new NullReferenceException();
          this.paper = value.Copy();
      }
  }
    public int Orientation {
    get => orientation;
    set {
          if (value is not LANDSCAPE and not PORTRAIT and not REVERSE_LANDSCAPE)
              throw new ArgumentException("Unknown page orientation.", nameof(value));
          this.orientation = value;
      }
  }

    public double Width => orientation == PORTRAIT ? paper.Width : paper.Height;

    public double Height => orientation == PORTRAIT ? paper.Height : paper.Width;

    public double ImageableWidth => orientation == PORTRAIT ? paper.ImageableWidth : paper.ImageableHeight;

    public double ImageableHeight => orientation == PORTRAIT ? paper.ImageableHeight : paper.ImageableWidth;

    public double ImageableX => orientation switch
        {
            LANDSCAPE =>
                paper.Height - paper.ImageableY - paper.ImageableHeight,
            REVERSE_LANDSCAPE => paper.ImageableY,
            _ => paper.ImageableX
        };

    public double ImageableY => orientation switch
        {
            LANDSCAPE => paper.ImageableX,
            REVERSE_LANDSCAPE =>
                paper.Width - paper.ImageableX - paper.ImageableWidth,
            _ => paper.ImageableY
        };

    public double[] Matrix => orientation switch
        {
            LANDSCAPE =>
                [0d, -1d, 1d, 0d, 0d, paper.Height],
            PORTRAIT =>
                [1d, 0d, 0d, 1d, 0d, 0d],
            REVERSE_LANDSCAPE =>
                [0d, 1d, -1d, 0d, paper.Width, 0d],
            _ => throw new ArgumentException()
        };

    public object Clone()
    {
        var copy = new PageFormat();
        copy.paper = paper.Copy();
        copy.orientation = orientation;
        return copy;
    }
}
