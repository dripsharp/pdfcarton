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
using DripSharp.PdfCarton.Imaging;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

public sealed class IccProfile
{
    public const int CLASS_INPUT = 0;
    public const int CLASS_DISPLAY = 1;
    public const int CLASS_OUTPUT = 2;
    public const int CLASS_DEVICELINK = 3;
    public const int CLASS_COLORSPACECONVERSION = 4;
    public const int CLASS_ABSTRACT = 5;
    public const int CLASS_NAMEDCOLOR = 6;
    public const int icSigDisplayClass = 1835955314;
    public const int icPerceptual = 0;
    public const int icSigHead = 1751474532;
    public const int icHdrDeviceClass = 12;
    public const int icHdrModel = 52;
    public const int icHdrRenderingIntent = 64;

    private readonly IccProfileData profile;

    internal IccProfile(byte[] data)
    {
        profile = new IccProfileData(data);
    }

    public byte[] GetData() => profile.GetData();

    public byte[] GetData(int tag) =>
        tag == icSigHead ? profile.GetHeader() : profile.GetTag(tag);

    public int GetProfileClass() => profile.DeviceClassSignature switch
    {
        0x73636e72 => CLASS_INPUT, // scnr
        0x6d6e7472 => CLASS_DISPLAY, // mntr
        0x70727472 => CLASS_OUTPUT, // prtr
        0x6c696e6b => CLASS_DEVICELINK, // link
        0x73706163 => CLASS_COLORSPACECONVERSION, // spac
        0x61627374 => CLASS_ABSTRACT, // abst
        0x6e6d636c => CLASS_NAMEDCOLOR, // nmcl
        _ => throw new ArgumentException("ICC profile has an unknown device class.")
    };

    public int GetColorSpaceType() => profile.ColorSpaceType;

    public int NumberOfComponents => profile.NumberOfComponents;
    public int GetMajorVersion() => profile.MajorVersion;
    public int GetMinorVersion() => profile.MinorVersion;
    internal void ToRgb(ReadOnlySpan<float> components, Span<float> rgb) =>
        profile.ToRgb(components, rgb);
    internal int FromRgb(ReadOnlySpan<float> rgb, Span<float> components) =>
        profile.FromRgb(rgb, components);
    internal IccProfileData Data => profile;
}
