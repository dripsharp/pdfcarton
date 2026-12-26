// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/image/PNGConverter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

sealed class PNGConverter {
    static readonly ILogger LOG;

    const int CHUNK_IHDR = 1229472850;

    const int CHUNK_IDAT = 1229209940;

    const int CHUNK_PLTE = 1347179589;

    const int CHUNK_IEND = 1229278788;

    const int CHUNK_TRNS = 1951551059;

    const int CHUNK_CHRM = 1665684045;

    const int CHUNK_GAMA = 1732332865;

    const int CHUNK_ICCP = 1766015824;

    const int CHUNK_SBIT = 1933723988;

    const int CHUNK_SRGB = 1934772034;

    const int CHUNK_TEXT = 1950701684;

    const int CHUNK_ZTXT = 2052348020;

    const int CHUNK_ITXT = 1767135348;

    const int CHUNK_KBKG = 1799506759;

    const int CHUNK_HIST = 1749635924;

    const int CHUNK_PHYS = 1883789683;

    const int CHUNK_SPLT = 1934642260;

    const int CHUNK_TIME = 1950960965;

    static readonly int[] CRC_TABLE;

    static PNGConverter() {
        LOG = PdfCartonLogger.For(typeof(PNGConverter));
        CRC_TABLE = new int[256];
        {
            MakeCrcTable();
        }
    }

    PNGConverter() { }

    internal static PDImageXObject ConvertPNGImage(PDDocument doc, byte[] imageData) {
        var state = ParsePNGChunks(imageData);
        if (!CheckConverterState(state)) {
            return null;
        }
        return ConvertPng(doc, state);
    }

    static PDImageXObject ConvertPng(PDDocument doc, PNGConverterState state) {
        var ihdr = state.IHDR;
        var ihdrStart = ihdr.start;
        var width = ReadInt(ihdr.bytes, ihdrStart);
        var height = ReadInt(ihdr.bytes, ihdrStart + 4);
        var bitDepth = (int)ihdr.bytes[ihdrStart + 8];
        var colorType = (int)ihdr.bytes[ihdrStart + 9];
        var compressionMethod = (int)ihdr.bytes[ihdrStart + 10];
        var filterMethod = (int)ihdr.bytes[ihdrStart + 11];
        var interlaceMethod = (int)ihdr.bytes[ihdrStart + 12];
        if (bitDepth != 1 && bitDepth != 2 && bitDepth != 4 && bitDepth != 8 && bitDepth != 16) {
            LOG.LogError("{Value}", JavaCompat.JavaStringFormat("Invalid bit depth %d.", bitDepth));
            return null;
        }
        if (width <= 0 || height <= 0) {
            LOG.LogError(
                "{Value}",
                JavaCompat.JavaStringFormat("Invalid image size %d x %d", width, height)
            );
            return null;
        }
        if (compressionMethod != 0) {
            LOG.LogError(
                "{Value}",
                JavaCompat.JavaStringFormat("Unknown PNG compression method %d.", compressionMethod)
            );
            return null;
        }
        if (filterMethod != 0) {
            LOG.LogError(
                "{Value}",
                JavaCompat.JavaStringFormat("Unknown PNG filtering method %d.", compressionMethod)
            );
            return null;
        }
        if (interlaceMethod != 0) {
            LOG.LogDebug(
                "{Value}",
                JavaCompat.JavaStringFormat("Can't handle interlace method %d.", interlaceMethod)
            );
            return null;
        }
        state.width = width;
        state.height = height;
        state.bitsPerComponent = bitDepth;
        switch (colorType) {
            case var __case_177_14_0 when __case_177_14_0 == 0:
                LOG.LogDebug("Can't handle grayscale yet.");
                return null;
            case var __case_181_14_0 when __case_181_14_0 == 2:
                if (state.tRNS != null) {
                    LOG.LogDebug("Can't handle images with transparent colors.");
                    return null;
                }
                return BuildImageObject(doc, state);
            case var __case_189_14_0 when __case_189_14_0 == 3:
                return BuildIndexImage(doc, state);
            case var __case_192_14_0 when __case_192_14_0 == 4:
                LOG.LogDebug(
                    "Can't handle grayscale with alpha, would need to separate alpha from image data"
                );
                return null;
            case var __case_197_14_0 when __case_197_14_0 == 6:
                LOG.LogDebug(
                    "Can't handle truecolor with alpha, would need to separate alpha from image data"
                );
                return null;
            default:
                LOG.LogError("Unknown PNG color type {ColorType}", colorType);
                return null;
        }
    }

    static PDImageXObject BuildIndexImage(PDDocument doc, PNGConverterState state) {
        var plte = state.PLTE;
        if (plte == null) {
            LOG.LogError("Indexed image without PLTE chunk.");
            return null;
        }
        if ((plte.length % 3) != 0) {
            LOG.LogError("PLTE table corrupted, last (r,g,b) tuple is not complete.");
            return null;
        }
        if (state.bitsPerComponent > 8) {
            LOG.LogDebug(
                "{Value}",
                JavaCompat.JavaStringFormat(
                    "Can only convert indexed images with bit depth <= 8, not %d.",
                    state.bitsPerComponent
                )
            );
            return null;
        }
        var image = BuildImageObject(doc, state);
        if (image == null) {
            return null;
        }
        var highVal = plte.length / 3 - 1;
        if (highVal > 255) {
            LOG.LogError(
                "{Value}",
                JavaCompat.JavaStringFormat(
                    "Too much colors in PLTE, only 256 allowed, found %d colors.",
                    highVal + 1
                )
            );
            return null;
        }
        SetupIndexedColorSpace(doc, plte, image, highVal);
        if (state.tRNS != null) {
            image.COSObject.SetItem(
                COSName.Smask,
                BuildTransparencyMaskFromIndexedData(doc, image, state)
            );
        }
        return image;
    }

    static PDImageXObject BuildTransparencyMaskFromIndexedData(
        PDDocument doc,
        PDImageXObject image,
        PNGConverterState state
    ) {
        var flateDecode = FilterFactory.Instance.GetFilter(COSName.FlateDecode);
        var outputStream = new JavaByteArrayOutputStream();
        var decodeParams = BuildDecodeParams(state, PDDeviceGray.Instance);
        var imageDict = new COSDictionary();
        imageDict.SetItem(COSName.Filter, COSName.FlateDecode);
        imageDict.SetItem(COSName.DecodeParms, decodeParams);
        flateDecode.Decode(GetIDATInputStream(state), outputStream, imageDict, 0);
        var length = image.Width * image.Height;
        var bytes = new byte[length];
        var transparencyTable = state.tRNS.Data;
        var decodedIDAT = outputStream.ToArray();
        using (var iis = new ImageInputStream(JavaCompat.NewMemoryStream(decodedIDAT))) {
            var bitsPerComponent = state.bitsPerComponent;
            int w = 0;
            var neededBits = bitsPerComponent * state.width;
            var bitPadding = neededBits % 8;
            for (int i = 0; i < bytes.Length; i++) {
                var idx = (int)iis.ReadBits(bitsPerComponent);
                if (idx < transparencyTable.Length) {
                    bytes[i] = transparencyTable[idx];
                } else {
                    bytes[i] = (byte)0xFF;
                }
                w++;
                if (w == state.width) {
                    w = 0;
                    iis.ReadBits(bitPadding);
                }
            }
        }
        return LosslessFactory.PrepareImageXObject(
            doc,
            bytes,
            image.Width,
            image.Height,
            8,
            PDDeviceGray.Instance
        );
    }

    static void SetupIndexedColorSpace(
        PDDocument doc,
        Chunk lookupTable,
        PDImageXObject image,
        int highVal
    ) {
        var indexedArray = new COSArray();
        indexedArray.Add(COSName.Indexed);
        indexedArray.Add(image.ColorSpace);
        ((COSDictionary)image.COSObject.GetItem(COSName.DecodeParms)).SetItem(
            COSName.Colors,
            COSInteger.One
        );
        indexedArray.Add(COSInteger.Get(highVal));
        var colorTable = new PDStream(doc);
        using (var colorTableStream = colorTable.CreateOutputStream(COSName.FlateDecode)) {
            colorTableStream.Write(lookupTable.bytes, lookupTable.start, lookupTable.length);
        }
        indexedArray.Add(colorTable);
        var indexed = new PDIndexed(indexedArray);
        image.ColorSpace = indexed;
    }

    static PDImageXObject BuildImageObject(PDDocument document, PNGConverterState state) {
        var encodedByteStream = GetIDATInputStream(state);
        PDColorSpace colorSpace = PDDeviceRGB.Instance;
        var imageXObject = new PDImageXObject(
            document,
            encodedByteStream,
            COSName.FlateDecode,
            state.width,
            state.height,
            state.bitsPerComponent,
            colorSpace
        );
        var decodeParams = BuildDecodeParams(state, colorSpace);
        imageXObject.COSObject.SetItem(COSName.DecodeParms, decodeParams);
        var hasICCColorProfile = state.sRGB != null || state.iCCP != null;
        if (state.gAMA != null && !hasICCColorProfile) {
            if (state.gAMA.length != 4) {
                LOG.LogError("Invalid gAMA chunk length {Length}", state.gAMA.length);
                return null;
            }
            var gamma = ReadPNGFloat(state.gAMA.bytes, state.gAMA.start);
            if (Math.Abs(gamma - 1 / 2.2F) > 1.0E-5D) {
                LOG.LogDebug(
                    "{Value}",
                    JavaCompat.JavaStringFormat("We can't handle gamma of %f yet.", gamma)
                );
                return null;
            }
        }
        if (state.sRGB != null) {
            if (state.sRGB.length != 1) {
                LOG.LogError(
                    "{Value}",
                    JavaCompat.JavaStringFormat(
                        "sRGB chunk has an invalid length of %d",
                        state.sRGB.length
                    )
                );
                return null;
            }
            int renderIntent = (sbyte)state.sRGB.bytes[state.sRGB.start];
            var value = MapPNGRenderIntent(renderIntent);
            imageXObject.COSObject.SetItem(COSName.Intent, value);
        }
        if (state.cHRM != null && !hasICCColorProfile) {
            if (state.cHRM.length != 32) {
                LOG.LogError("Invalid cHRM chunk length {Length}", state.cHRM.length);
                return null;
            }
            LOG.LogDebug("We can not handle cHRM chunks yet.");
            return null;
        }
        if (state.iCCP != null || state.sRGB != null) {
            var cosStream = CreateCOSStreamwithIccProfile(document, colorSpace, state);
            if (cosStream == null) {
                return null;
            }
            var array = new COSArray();
            array.Add(COSName.Iccbased);
            array.Add(cosStream);
            var profile = PDICCBased.Create(array, (PDResources)null);
            imageXObject.ColorSpace = profile;
        }
        return imageXObject;
    }

    static COSStream CreateCOSStreamwithIccProfile(
        PDDocument document,
        PDColorSpace colorSpace,
        PNGConverterState state
    ) {
        var numberOfComponents = colorSpace.NumberOfComponents;
        var cosStream = document.Document.CreateCOSStream();
        cosStream.SetInt(COSName.N, numberOfComponents);
        cosStream.SetItem(
            COSName.Alternate,
            numberOfComponents == 1 ? (COSBase)COSName.Devicegray : (COSBase)COSName.Devicergb
        );
        cosStream.SetItem(COSName.Filter, COSName.FlateDecode);
        if (state.iCCP != null) {
            int iccProfileDataStart = 0;
            while (iccProfileDataStart < 80 && iccProfileDataStart < state.iCCP.length) {
                if (state.iCCP.bytes[state.iCCP.start + iccProfileDataStart] == 0) {
                    break;
                }
                iccProfileDataStart++;
            }
            iccProfileDataStart++;
            if (iccProfileDataStart >= state.iCCP.length) {
                LOG.LogError("Invalid iCCP chunk, to few bytes");
                return null;
            }
            var compressionMethod = state.iCCP.bytes[state.iCCP.start + iccProfileDataStart];
            if (compressionMethod != 0) {
                LOG.LogError(
                    "{Value}",
                    JavaCompat.JavaStringFormat(
                        "iCCP chunk: invalid compression method %d",
                        (sbyte)compressionMethod
                    )
                );
                return null;
            }
            iccProfileDataStart++;
            using (var rawOutputStream = cosStream.CreateRawOutputStream()) {
                rawOutputStream.Write(
                    state.iCCP.bytes,
                    state.iCCP.start + iccProfileDataStart,
                    state.iCCP.length - iccProfileDataStart
                );
            }
        } else {
            var rgbProfile = DrawingHelpers.GetIccProfile(ColorSpace.CS_sRGB);

            using (var outputStream = cosStream.CreateOutputStream()) {
                JavaCompat.OutputStreamWrite(outputStream, rgbProfile.GetData());
            }
        }
        return cosStream;
    }

    static COSDictionary BuildDecodeParams(PNGConverterState state, PDColorSpace colorSpace) {
        var decodeParms = new COSDictionary();
        decodeParms.SetItem(COSName.BitsPerComponent, COSInteger.Get(state.bitsPerComponent));
        decodeParms.SetItem(COSName.Predictor, COSInteger.Get(15));
        decodeParms.SetItem(COSName.Columns, COSInteger.Get(state.width));
        decodeParms.SetItem(COSName.Colors, COSInteger.Get(colorSpace.NumberOfComponents));
        return decodeParms;
    }

    static Stream GetIDATInputStream(PNGConverterState state) {
        var inputStream = new MultipleInputStream();
        foreach (var idat in state.IDATs) {
            inputStream.inputStreams.Add(
                JavaCompat.NewMemoryStream(idat.bytes, idat.start, idat.length)
            );
        }
        return inputStream;
    }

    internal class MultipleInputStream : InputStream {
        internal readonly IList<Stream> inputStreams;

        internal int currentStreamIdx = default;

        internal Stream currentStream = null;

        internal bool EnsureStream() {
            if (this.currentStream == null) {
                if (this.currentStreamIdx >= this.inputStreams.Count) {
                    return false;
                }
                this.currentStream = this.inputStreams[this.currentStreamIdx++];
            }
            return true;
        }

        internal override int Read() {
            if (!EnsureStream()) {
                return -1;
            }
            var ret = JavaCompat.InputStreamRead(this.currentStream);
            if (ret == -1) {
                this.currentStream = null;
                return Read();
            }
            return ret;
        }

        internal override int Available() {
            if (!EnsureStream()) {
                return 0;
            }
            return 1;
        }

        internal override int ReadBytes(byte[] b, int off, int len) {
            if (!EnsureStream()) {
                return -1;
            }
            var ret = JavaCompat.InputStreamRead(this.currentStream, b, off, len);
            if (ret == -1) {
                this.currentStream = null;
                return ReadBytes(b, off, len);
            }
            return ret;
        }

        internal MultipleInputStream() {
            this.inputStreams = new List<Stream>();
        }
    }

    internal static COSName MapPNGRenderIntent(int renderIntent) {
        COSName value;
        switch (renderIntent) {
            case var __case_567_14_0 when __case_567_14_0 == 0:
                value = COSName.Perceptual;
                break;
            case var __case_570_14_0 when __case_570_14_0 == 1:
                value = COSName.RelativeColorimetric;
                break;
            case var __case_573_14_0 when __case_573_14_0 == 2:
                value = COSName.Saturation;
                break;
            case var __case_576_14_0 when __case_576_14_0 == 3:
                value = COSName.AbsoluteColorimetric;
                break;
            default:
                value = null;
                break;
        }
        return value;
    }

    internal static bool CheckConverterState(PNGConverterState state) {
        if (state == null) {
            return false;
        }
        if (state.IHDR == null || !CheckChunkSane(state.IHDR)) {
            LOG.LogError("Invalid IHDR chunk.");
            return false;
        }
        if (!CheckChunkSane(state.PLTE)) {
            LOG.LogError("Invalid PLTE chunk.");
            return false;
        }
        if (!CheckChunkSane(state.iCCP)) {
            LOG.LogError("Invalid iCCP chunk.");
            return false;
        }
        if (!CheckChunkSane(state.tRNS)) {
            LOG.LogError("Invalid tRNS chunk.");
            return false;
        }
        if (!CheckChunkSane(state.sRGB)) {
            LOG.LogError("Invalid sRGB chunk.");
            return false;
        }
        if (!CheckChunkSane(state.cHRM)) {
            LOG.LogError("Invalid cHRM chunk.");
            return false;
        }
        if (!CheckChunkSane(state.gAMA)) {
            LOG.LogError("Invalid gAMA chunk.");
            return false;
        }
        if (state.IDATs.Count == 0) {
            LOG.LogError("No IDAT chunks.");
            return false;
        }
        foreach (var idat in state.IDATs) {
            if (!CheckChunkSane(idat)) {
                LOG.LogError("Invalid IDAT chunk.");
                return false;
            }
        }
        return true;
    }

    internal static bool CheckChunkSane(Chunk chunk) {
        if (chunk == null) {
            return true;
        }
        if (chunk.start + chunk.length > chunk.bytes.Length) {
            return false;
        }
        if (chunk.start < 4) {
            return false;
        }
        var ourCRC = Crc(chunk.bytes, chunk.start - 4, chunk.length + 4);
        if (ourCRC != chunk.crc) {
            LOG.LogError(
                "{Value}",
                JavaCompat.JavaStringFormat(
                    "Invalid CRC %08X on chunk %08X, expected %08X.",
                    ourCRC,
                    chunk.chunkType,
                    chunk.crc
                )
            );
            return false;
        }
        return true;
    }

    internal sealed class Chunk {
        internal byte[] bytes = null;

        internal int chunkType = default;

        internal int crc = default;

        internal int start = default;

        internal int length = default;

        internal byte[] Data =>
            JavaCompat.CopyOfRange(this.bytes, this.start, this.start + this.length);
    }

    internal sealed class PNGConverterState {
        internal IList<Chunk> IDATs = new List<Chunk>();

        internal Chunk IHDR = null;

        internal Chunk PLTE = null;

        internal Chunk iCCP = null;

        internal Chunk tRNS = null;

        internal Chunk sRGB = null;

        internal Chunk gAMA = null;

        internal Chunk cHRM = null;

        internal int width = default;

        internal int height = default;

        internal int bitsPerComponent = default;
    }

    static int ReadInt(byte[] data, int offset) {
        var b1 = data[offset] << 24;
        var b2 = data[offset + 1] << 16;
        var b3 = data[offset + 2] << 8;
        var b4 = (int)data[offset + 3];
        return ((b1 | b2) | b3) | b4;
    }

    static float ReadPNGFloat(byte[] bytes, int offset) {
        var v = ReadInt(bytes, offset);
        return v / 100000.0F;
    }

    static PNGConverterState ParsePNGChunks(byte[] imageData) {
        if (imageData.Length < 20) {
            LOG.LogError("ByteArray way to small: {ImageDataLength}", imageData.Length);
            return null;
        }
        var state = new PNGConverterState();
        int ptr = 8;
        var firstChunkType = ReadInt(imageData, ptr + 4);
        if (firstChunkType != CHUNK_IHDR) {
            LOG.LogError(
                "{Value}",
                JavaCompat.JavaStringFormat("First Chunktype was %08X, not IHDR", firstChunkType)
            );
            return null;
        }
        while (ptr + 12 <= imageData.Length) {
            var chunkLength = ReadInt(imageData, ptr);
            var chunkType = ReadInt(imageData, ptr + 4);
            ptr += 8;
            if (ptr + chunkLength + 4 > imageData.Length) {
                LOG.LogError(
                    "Not enough bytes. At offset {Ptr} are {ChunkLength} bytes expected. Overall length is {ImageDataLength}",
                    ptr,
                    chunkLength,
                    imageData.Length
                );
                return null;
            }
            var chunk = new Chunk();
            chunk.chunkType = chunkType;
            chunk.bytes = imageData;
            chunk.start = ptr;
            chunk.length = chunkLength;
            switch (chunkType) {
                case var __case_805_18_0 when __case_805_18_0 == CHUNK_IHDR:
                    if (state.IHDR != null) {
                        LOG.LogError("Two IHDR chunks? There is something wrong.");
                        return null;
                    }
                    state.IHDR = chunk;
                    break;
                case var __case_813_18_0 when __case_813_18_0 == CHUNK_IDAT:
                    state.IDATs.Add(chunk);
                    break;
                case var __case_817_18_0 when __case_817_18_0 == CHUNK_PLTE:
                    if (state.PLTE != null) {
                        LOG.LogError("Two PLTE chunks? There is something wrong.");
                        return null;
                    }
                    state.PLTE = chunk;
                    break;
                case var __case_826_18_0 when __case_826_18_0 == CHUNK_IEND:
                    return state;
                case var __case_829_18_0 when __case_829_18_0 == CHUNK_TRNS:
                    if (state.tRNS != null) {
                        LOG.LogError("Two tRNS chunks? There is something wrong.");
                        return null;
                    }
                    state.tRNS = chunk;
                    break;
                case var __case_838_18_0 when __case_838_18_0 == CHUNK_GAMA:
                    state.gAMA = chunk;
                    break;
                case var __case_842_18_0 when __case_842_18_0 == CHUNK_CHRM:
                    state.cHRM = chunk;
                    break;
                case var __case_846_18_0 when __case_846_18_0 == CHUNK_ICCP:
                    state.iCCP = chunk;
                    break;
                case var __case_850_18_0 when __case_850_18_0 == CHUNK_SBIT:
                    LOG.LogDebug("Can't convert PNGs with sBIT chunk.");
                    break;
                case var __case_853_18_0 when __case_853_18_0 == CHUNK_SRGB:
                    state.sRGB = chunk;
                    break;
                case var __case_857_18_0 when __case_857_18_0 == CHUNK_TEXT:
                case var __case_858_18_0 when __case_858_18_0 == CHUNK_ZTXT:
                case var __case_859_18_0 when __case_859_18_0 == CHUNK_ITXT:
                    break;
                case var __case_862_18_0 when __case_862_18_0 == CHUNK_KBKG:
                    break;
                case var __case_865_18_0 when __case_865_18_0 == CHUNK_HIST:
                    break;
                case var __case_868_18_0 when __case_868_18_0 == CHUNK_PHYS:
                    break;
                case var __case_873_18_0 when __case_873_18_0 == CHUNK_SPLT:
                    break;
                case var __case_876_18_0 when __case_876_18_0 == CHUNK_TIME:
                    break;
                default:
                    LOG.LogDebug(
                        "{Value}",
                        JavaCompat.JavaStringFormat("Unknown chunk type %08X, skipping.", chunkType)
                    );
                    break;
            }
            ptr += chunkLength;
            chunk.crc = ReadInt(imageData, ptr);
            ptr += 4;
        }
        LOG.LogError("No IEND chunk found.");
        return null;
    }

    static void MakeCrcTable() {
        int c;
        for (int n = 0; n < 256; n++) {
            c = n;
            for (int k = 0; k < 8; k++) {
                if ((c & 1) != 0) {
                    c = -306674912 ^ (c >>> 1);
                } else {
                    c = (c >>> 1);
                }
            }
            CRC_TABLE[n] = c;
        }
    }

    static int UpdateCrc(byte[] buf, int offset, int len) {
        int c = -1;
        var end = offset + len;
        for (int n = offset; n < end; n++) {
            c = CRC_TABLE[(c ^ buf[n]) & 255] ^ (c >>> 8);
        }
        return c;
    }

    internal static int Crc(byte[] buf, int offset, int len) {
        return ~UpdateCrc(buf, offset, len);
    }
}
