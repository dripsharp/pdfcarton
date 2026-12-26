// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/image/CCITTFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public sealed class CCITTFactory {
    CCITTFactory() { }

    public static PDImageXObject CreateFromImage(PDDocument document, Bitmap image) {
        if (DrawingHelpers.GetImageType(image) != DrawingHelpers.TYPE_BYTE_BINARY
            && DrawingHelpers.GetColorModel(image).PixelSize != 1
        ) {
            throw new ArgumentException("Only 1-bit b/w images supported");
        }
        var height = DrawingHelpers.GetImageHeight(image);
        var width = DrawingHelpers.GetImageWidth(image);
        var bos = new JavaByteArrayOutputStream(Math.Max(32, (width + 1) * height));
        using (var mcios = new ImageOutputStream(bos)) {
            for (int y = 0; y < height; ++y) {
                for (int x = 0; x < width; ++x) {
                    mcios.WriteBits(~(DrawingHelpers.GetRgb(image, x, y) & 1), 1);
                }
                var bitOffset = mcios.BitOffset;
                if (bitOffset != 0) {
                    mcios.WriteBits(0, 8 - bitOffset);
                }
            }
            mcios.Flush();
        }
        return PrepareImageXObject(document, bos.ToArray(), width, height, PDDeviceGray.Instance);
    }

    public static PDImageXObject CreateFromByteArray(PDDocument document, byte[] byteArray) {
        return CreateFromByteArray(document, byteArray, 0);
    }

    public static PDImageXObject CreateFromByteArray(
        PDDocument document,
        byte[] byteArray,
        int number
    ) {
        using (RandomAccessRead raf = new RandomAccessReadBuffer(byteArray)) {
            return CreateFromRandomAccessImpl(document, raf, number);
        }
    }

    static PDImageXObject PrepareImageXObject(
        PDDocument document,
        byte[] byteArray,
        int width,
        int height,
        PDColorSpace initColorSpace
    ) {
        var baos = new JavaByteArrayOutputStream();
        var filter = FilterFactory.Instance.GetFilter(COSName.CcittfaxDecode);
        var dict = new COSDictionary();
        dict.SetInt(COSName.Columns, width);
        dict.SetInt(COSName.Rows, height);
        filter.Encode(JavaCompat.NewMemoryStream(byteArray), baos, dict, 0);
        var encodedByteStream = JavaCompat.NewMemoryStream(baos.ToArray());
        var image = new PDImageXObject(
            document,
            encodedByteStream,
            COSName.CcittfaxDecode,
            width,
            height,
            1,
            initColorSpace
        );
        dict.SetInt(COSName.K, -1);
        image.COSObject.SetItem(COSName.DecodeParms, dict);
        return image;
    }

    public static PDImageXObject CreateFromFile(PDDocument document, FileInfo file) {
        return CreateFromFile(document, file, 0);
    }

    public static PDImageXObject CreateFromFile(PDDocument document, FileInfo file, int number) {
        using (RandomAccessRead raf = new RandomAccessReadBufferedFile(file)) {
            return CreateFromRandomAccessImpl(document, raf, number);
        }
    }

    static PDImageXObject CreateFromRandomAccessImpl(
        PDDocument document,
        RandomAccessRead reader,
        int number
    ) {
        var decodeParms = new COSDictionary();
        var bos = new JavaByteArrayOutputStream();
        ExtractFromTiff(reader, bos, decodeParms, number);
        if (checked((int)bos.Length) == 0) {
            return null;
        }
        var encodedByteStream = JavaCompat.NewMemoryStream(bos.ToArray());
        var pdImage = new PDImageXObject(
            document,
            encodedByteStream,
            COSName.CcittfaxDecode,
            decodeParms.GetInt(COSName.Columns),
            decodeParms.GetInt(COSName.Rows),
            1,
            PDDeviceGray.Instance
        );
        COSDictionary dict = pdImage.COSObject;
        dict.SetItem(COSName.DecodeParms, decodeParms);
        return pdImage;
    }

    static void ExtractFromTiff(
        RandomAccessRead reader,
        Stream os,
        COSDictionary @params,
        int number
    ) {
        try {
            reader.Seek(0);
            var endianess = (char)reader.Read();
            if ((char)reader.Read() != (int)endianess) {
                throw new IOException("Not a valid tiff file");
            }
            if ((int)endianess != (int)'M' && (int)endianess != (int)'I') {
                throw new IOException("Not a valid tiff file");
            }
            var magicNumber = Readshort(endianess, reader);
            if (magicNumber != 42) {
                throw new IOException("Not a valid tiff file");
            }
            long address = Readlong(endianess, reader);
            reader.Seek(address);
            for (int i = 0; i < number; i++) {
                var numtags = Readshort(endianess, reader);
                if (numtags > 50) {
                    throw new IOException("Not a valid tiff file");
                }
                reader.Seek(address + 2 + numtags * 12L);
                address = Readlong(endianess, reader);
                if (address == 0) {
                    return;
                }
                reader.Seek(address);
            }
            var numtags2 = Readshort(endianess, reader);
            if (numtags2 > 50) {
                throw new IOException("Not a valid tiff file");
            }
            int k = -1000;
            int dataoffset = 0;
            int datalength = 0;
            int fillorder = 1;
            for (int i = 0; i < numtags2; i++) {
                var tag = Readshort(endianess, reader);
                var type = Readshort(endianess, reader);
                var count = Readlong(endianess, reader);
                int val;
                switch (type) {
                    case var __case_313_26_0 when __case_313_26_0 == 1:
                        val = reader.Read();
                        reader.Read();
                        reader.Read();
                        reader.Read();
                        break;
                    case var __case_319_26_0 when __case_319_26_0 == 3:
                        val = Readshort(endianess, reader);
                        reader.Read();
                        reader.Read();
                        break;
                    default:
                        val = Readlong(endianess, reader);
                        break;
                }
                switch (tag) {
                    case var __case_330_26_0 when __case_330_26_0 == 256: {
                        @params.SetInt(COSName.Columns, val);
                        break;
                    }
                    case var __case_335_26_0 when __case_335_26_0 == 257: {
                        @params.SetInt(COSName.Rows, val);
                        break;
                    }
                    case var __case_340_26_0 when __case_340_26_0 == 259: {
                        if (val == 4) {
                            k = -1;
                        }
                        if (val == 3) {
                            k = 0;
                        }
                        break;
                    }
                    case var __case_352_26_0 when __case_352_26_0 == 262: {
                        if (val == 1) {
                            @params.SetBoolean(COSName.BlackIs1, true);
                        }
                        break;
                    }
                    case var __case_360_26_0 when __case_360_26_0 == 266: {
                        if (val != 1 && val != 2) {
                            throw new IOException($"FillOrder {val} is not supported");
                        }
                        fillorder = val;
                        break;
                    }
                    case var __case_370_26_0 when __case_370_26_0 == 273: {
                        if (count == 1) {
                            dataoffset = val;
                        }
                        break;
                    }
                    case var __case_378_26_0 when __case_378_26_0 == 274: {
                        if (val != 1) {
                            throw new IOException($"Orientation {val} is not supported");
                        }
                        break;
                    }
                    case var __case_387_26_0 when __case_387_26_0 == 279: {
                        if (count == 1) {
                            datalength = val;
                        }
                        break;
                    }
                    case var __case_395_26_0 when __case_395_26_0 == 292: {
                        if ((val & 1) != 0) {
                            k = 50;
                        }
                        if ((val & 4) != 0) {
                            throw new IOException("CCITT Group 3 'uncompressed mode' is not supported");
                        }
                        if ((val & 2) != 0) {
                            throw new IOException("CCITT Group 3 'fill bits before EOL' is not supported");
                        }
                        break;
                    }
                    case var __case_413_26_0 when __case_413_26_0 == 324: {
                        if (count == 1) {
                            dataoffset = val;
                        }
                        break;
                    }
                    case var __case_421_26_0 when __case_421_26_0 == 325: {
                        if (count == 1) {
                            datalength = val;
                        }
                        break;
                    }
                    default: { }
                        break;
                }
            }
            if (k == -1000) {
                throw new IOException("First image in tiff is not CCITT T4 or T6 compressed");
            }
            if (dataoffset == 0) {
                throw new IOException("First image in tiff is not a single tile/strip");
            }
            @params.SetInt(COSName.K, k);
            reader.Seek(dataoffset);
            var buf = new byte[8192];
            int amountRead;
            while ((amountRead = reader.Read(buf, 0, Math.Min(8192, datalength))) > 0) {
                datalength -= amountRead;
                if (fillorder == 2) {
                    for (int x = 0; x < amountRead; x++) {
                        buf[x] = fliptable[(int)buf[x]];
                    }
                }
                os.Write(buf, 0, amountRead);
            }
        } finally {
            os.Dispose();
        }
    }

    static int Readshort(char endianess, RandomAccessRead raf) {
        if ((int)endianess == (int)'I') {
            return raf.Read() | (raf.Read() << 8);
        }
        return (raf.Read() << 8) | raf.Read();
    }

    static int Readlong(char endianess, RandomAccessRead raf) {
        if ((int)endianess == (int)'I') {
            return ((raf.Read() | (raf.Read() << 8)) | (raf.Read() << 16)) | (raf.Read() << 24);
        }
        return (((raf.Read() << 24) | (raf.Read() << 16)) | (raf.Read() << 8)) | raf.Read();
    }

    static readonly byte[] fliptable = new byte[] {
        (byte)0,
        (byte)0x80,
        (byte)64,
        (byte)0xC0,
        (byte)32,
        (byte)0xA0,
        (byte)96,
        (byte)0xE0,
        (byte)16,
        (byte)0x90,
        (byte)80,
        (byte)0xD0,
        (byte)48,
        (byte)0xB0,
        (byte)112,
        (byte)0xF0,
        (byte)8,
        (byte)0x88,
        (byte)72,
        (byte)0xC8,
        (byte)40,
        (byte)0xA8,
        (byte)104,
        (byte)0xE8,
        (byte)24,
        (byte)0x98,
        (byte)88,
        (byte)0xD8,
        (byte)56,
        (byte)0xB8,
        (byte)120,
        (byte)0xF8,
        (byte)4,
        (byte)0x84,
        (byte)68,
        (byte)0xC4,
        (byte)36,
        (byte)0xA4,
        (byte)100,
        (byte)0xE4,
        (byte)20,
        (byte)0x94,
        (byte)84,
        (byte)0xD4,
        (byte)52,
        (byte)0xB4,
        (byte)116,
        (byte)0xF4,
        (byte)12,
        (byte)0x8C,
        (byte)76,
        (byte)0xCC,
        (byte)44,
        (byte)0xAC,
        (byte)108,
        (byte)0xEC,
        (byte)28,
        (byte)0x9C,
        (byte)92,
        (byte)0xDC,
        (byte)60,
        (byte)0xBC,
        (byte)124,
        (byte)0xFC,
        (byte)2,
        (byte)0x82,
        (byte)66,
        (byte)0xC2,
        (byte)34,
        (byte)0xA2,
        (byte)98,
        (byte)0xE2,
        (byte)18,
        (byte)0x92,
        (byte)82,
        (byte)0xD2,
        (byte)50,
        (byte)0xB2,
        (byte)114,
        (byte)0xF2,
        (byte)10,
        (byte)0x8A,
        (byte)74,
        (byte)0xCA,
        (byte)42,
        (byte)0xAA,
        (byte)106,
        (byte)0xEA,
        (byte)26,
        (byte)0x9A,
        (byte)90,
        (byte)0xDA,
        (byte)58,
        (byte)0xBA,
        (byte)122,
        (byte)0xFA,
        (byte)6,
        (byte)0x86,
        (byte)70,
        (byte)0xC6,
        (byte)38,
        (byte)0xA6,
        (byte)102,
        (byte)0xE6,
        (byte)22,
        (byte)0x96,
        (byte)86,
        (byte)0xD6,
        (byte)54,
        (byte)0xB6,
        (byte)118,
        (byte)0xF6,
        (byte)14,
        (byte)0x8E,
        (byte)78,
        (byte)0xCE,
        (byte)46,
        (byte)0xAE,
        (byte)110,
        (byte)0xEE,
        (byte)30,
        (byte)0x9E,
        (byte)94,
        (byte)0xDE,
        (byte)62,
        (byte)0xBE,
        (byte)126,
        (byte)0xFE,
        (byte)1,
        (byte)0x81,
        (byte)65,
        (byte)0xC1,
        (byte)33,
        (byte)0xA1,
        (byte)97,
        (byte)0xE1,
        (byte)17,
        (byte)0x91,
        (byte)81,
        (byte)0xD1,
        (byte)49,
        (byte)0xB1,
        (byte)113,
        (byte)0xF1,
        (byte)9,
        (byte)0x89,
        (byte)73,
        (byte)0xC9,
        (byte)41,
        (byte)0xA9,
        (byte)105,
        (byte)0xE9,
        (byte)25,
        (byte)0x99,
        (byte)89,
        (byte)0xD9,
        (byte)57,
        (byte)0xB9,
        (byte)121,
        (byte)0xF9,
        (byte)5,
        (byte)0x85,
        (byte)69,
        (byte)0xC5,
        (byte)37,
        (byte)0xA5,
        (byte)101,
        (byte)0xE5,
        (byte)21,
        (byte)0x95,
        (byte)85,
        (byte)0xD5,
        (byte)53,
        (byte)0xB5,
        (byte)117,
        (byte)0xF5,
        (byte)13,
        (byte)0x8D,
        (byte)77,
        (byte)0xCD,
        (byte)45,
        (byte)0xAD,
        (byte)109,
        (byte)0xED,
        (byte)29,
        (byte)0x9D,
        (byte)93,
        (byte)0xDD,
        (byte)61,
        (byte)0xBD,
        (byte)125,
        (byte)0xFD,
        (byte)3,
        (byte)0x83,
        (byte)67,
        (byte)0xC3,
        (byte)35,
        (byte)0xA3,
        (byte)99,
        (byte)0xE3,
        (byte)19,
        (byte)0x93,
        (byte)83,
        (byte)0xD3,
        (byte)51,
        (byte)0xB3,
        (byte)115,
        (byte)0xF3,
        (byte)11,
        (byte)0x8B,
        (byte)75,
        (byte)0xCB,
        (byte)43,
        (byte)0xAB,
        (byte)107,
        (byte)0xEB,
        (byte)27,
        (byte)0x9B,
        (byte)91,
        (byte)0xDB,
        (byte)59,
        (byte)0xBB,
        (byte)123,
        (byte)0xFB,
        (byte)7,
        (byte)0x87,
        (byte)71,
        (byte)0xC7,
        (byte)39,
        (byte)0xA7,
        (byte)103,
        (byte)0xE7,
        (byte)23,
        (byte)0x97,
        (byte)87,
        (byte)0xD7,
        (byte)55,
        (byte)0xB7,
        (byte)119,
        (byte)0xF7,
        (byte)15,
        (byte)0x8F,
        (byte)79,
        (byte)0xCF,
        (byte)47,
        (byte)0xAF,
        (byte)111,
        (byte)0xEF,
        (byte)31,
        (byte)0x9F,
        (byte)95,
        (byte)0xDF,
        (byte)63,
        (byte)0xBF,
        (byte)127,
        (byte)0xFF,
    };
}
