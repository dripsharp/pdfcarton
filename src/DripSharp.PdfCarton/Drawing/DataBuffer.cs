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

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

public class DataBuffer
{
    protected internal readonly Raster Raster;

    protected internal DataBuffer(Raster raster) => Raster = raster;

    public int Size => Raster.StorageSize;
    public int DataType => Raster.TransferType;

    public int GetElement(int index) => Raster.GetStorageElement(index);

    public void SetElement(int index, int value) => Raster.SetStorageElement(index, value);
}

internal sealed class DataBufferByte : DataBuffer
{
    public DataBufferByte(int size)
        : base(new Raster(DrawingHelpers.DATA_BUFFER_TYPE_BYTE, size, 1, 1))
    {
    }

    internal DataBufferByte(Raster raster) : base(raster)
    {
    }

    public byte[] GetData() => Raster.GetByteData();
}

internal sealed class DataBufferUShort : DataBuffer
{

    internal DataBufferUShort(Raster raster) : base(raster)
    {
    }

    public short[] GetData() => Raster.GetUShortData();
}

internal sealed class DataBufferInt : DataBuffer
{
    internal DataBufferInt(Raster raster) : base(raster)
    {
    }

    public int[] GetData() => Raster.GetIntData();
}
