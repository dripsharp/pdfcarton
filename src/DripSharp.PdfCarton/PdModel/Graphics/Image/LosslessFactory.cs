// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/image/LosslessFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public sealed class LosslessFactory {
    internal const bool USE_PREDICTOR_ENCODER = true;

    LosslessFactory() { }

    public static PDImageXObject CreateFromImage(PDDocument document, Bitmap image) {
        if (IsGrayImage(image)) {
            return CreateFromGrayImage(image, document);
        }
        if (USE_PREDICTOR_ENCODER) {
            var pdImageXObject = new PredictorEncoder(document, image).Encode();
            if (pdImageXObject != null) {
                if (pdImageXObject.ColorSpace == PDDeviceRGB.Instance
                    && pdImageXObject.BitsPerComponent < 16
                    && DrawingHelpers.GetImageWidth(image) * DrawingHelpers.GetImageHeight(image)
                        <= unchecked(50 * 50)
                ) {
                    var pdImageXObjectClassic = CreateFromRGBImage(image, document);
                    if (pdImageXObjectClassic.COSObject.Length < pdImageXObject.COSObject.Length) {
                        pdImageXObject.COSObject.Dispose();
                        return pdImageXObjectClassic;
                    } else {
                        pdImageXObjectClassic.COSObject.Dispose();
                    }
                }
                return pdImageXObject;
            }
        }
        return CreateFromRGBImage(image, document);
    }

    static bool IsGrayImage(Bitmap image) {
        if (DrawingHelpers.GetTransparency(image) != Transparency.OPAQUE) {
            return false;
        }
        if (DrawingHelpers.GetImageType(image) == DrawingHelpers.TYPE_BYTE_GRAY
            && DrawingHelpers.GetColorModel(image).PixelSize <= 8
        ) {
            return true;
        }
        if (DrawingHelpers.GetImageType(image) == DrawingHelpers.TYPE_BYTE_BINARY
            && DrawingHelpers.GetColorModel(image).PixelSize == 1
        ) {
            return true;
        }
        return false;
    }

    static PDImageXObject CreateFromGrayImage(Bitmap image, PDDocument document) {
        var height = DrawingHelpers.GetImageHeight(image);
        var width = DrawingHelpers.GetImageWidth(image);
        var rgbLineBuffer = new int[width];
        var bpc = DrawingHelpers.GetColorModel(image).PixelSize;
        var baos = new JavaByteArrayOutputStream(
            (width * bpc / 8 + ((width * bpc % 8) != 0 ? 1 : 0)) * height
        );
        using (var mcios = new ImageOutputStream(baos)) {
            for (int y = 0; y < height; ++y) {
                foreach (var pixel in DrawingHelpers.GetRgb(image, 0, y, width, 1, rgbLineBuffer, 0, width)) {
                    mcios.WriteBits(pixel & 255, bpc);
                }
                var bitOffset = mcios.BitOffset;
                if (bitOffset != 0) {
                    mcios.WriteBits(0, 8 - bitOffset);
                }
            }
            mcios.Flush();
        }
        return PrepareImageXObject(
            document,
            baos.ToArray(),
            DrawingHelpers.GetImageWidth(image),
            DrawingHelpers.GetImageHeight(image),
            bpc,
            PDDeviceGray.Instance
        );
    }

    static PDImageXObject CreateFromRGBImage(Bitmap image, PDDocument document) {
        var height = DrawingHelpers.GetImageHeight(image);
        var width = DrawingHelpers.GetImageWidth(image);
        var rgbLineBuffer = new int[width];
        int bpc = 8;
        PDDeviceColorSpace deviceColorSpace = PDDeviceRGB.Instance;
        var imageData = new byte[(width * height * 3)];
        int byteIdx = 0;
        int alphaByteIdx = 0;
        int alphaBitPos = 7;
        var transparency = DrawingHelpers.GetTransparency(image);
        int apbc = transparency == Transparency.BITMASK ? 1 : 8;
        byte[] alphaImageData;
        if (transparency != Transparency.OPAQUE) {
            alphaImageData = new byte[((width * apbc / 8 + ((width * apbc % 8) != 0 ? 1 : 0)) * height)];
        } else {
            alphaImageData = new byte[0];
        }
        for (int y = 0; y < height; ++y) {
            foreach (var pixel in DrawingHelpers.GetRgb(image, 0, y, width, 1, rgbLineBuffer, 0, width)) {
                imageData[byteIdx++] = (byte)((pixel >> 16) & 255);
                imageData[byteIdx++] = (byte)((pixel >> 8) & 255);
                imageData[byteIdx++] = (byte)(pixel & 255);
                if (transparency == Transparency.BITMASK) {
                    JavaCompat.CompoundAssign(
                        ref alphaImageData[alphaByteIdx],
                        __dripsharpValue_199_21_0 =>
                            (byte)(__dripsharpValue_199_21_0 | (((pixel >> 24) & 1) << alphaBitPos))
                    );
                    if (--alphaBitPos < 0) {
                        alphaBitPos = 7;
                        ++alphaByteIdx;
                    }
                } else {
                    if (transparency != Transparency.OPAQUE) {
                        alphaImageData[alphaByteIdx++] = (byte)((pixel >> 24) & 255);
                    }
                }
            }
            if (transparency == Transparency.BITMASK && alphaBitPos != 7) {
                alphaBitPos = 7;
                ++alphaByteIdx;
            }
        }
        var pdImage = PrepareImageXObject(
            document,
            imageData,
            DrawingHelpers.GetImageWidth(image),
            DrawingHelpers.GetImageHeight(image),
            bpc,
            deviceColorSpace
        );
        if (transparency != Transparency.OPAQUE) {
            var pdMask = PrepareImageXObject(
                document,
                alphaImageData,
                DrawingHelpers.GetImageWidth(image),
                DrawingHelpers.GetImageHeight(image),
                apbc,
                PDDeviceGray.Instance
            );
            pdImage.COSObject.SetItem(COSName.Smask, pdMask);
        }
        return pdImage;
    }

    internal static PDImageXObject PrepareImageXObject(
        PDDocument document,
        byte[] byteArray,
        int width,
        int height,
        int bitsPerComponent,
        PDColorSpace initColorSpace
    ) {
        var baos = new JavaByteArrayOutputStream(byteArray.Length / 2);
        var filter = FilterFactory.Instance.GetFilter(COSName.FlateDecode);
        filter.Encode(JavaCompat.NewMemoryStream(byteArray), baos, new COSDictionary(), 0);
        var encodedByteStream = JavaCompat.NewMemoryStream(baos.ToArray());
        return new PDImageXObject(
            document,
            encodedByteStream,
            COSName.FlateDecode,
            width,
            height,
            bitsPerComponent,
            initColorSpace
        );
    }

    internal class PredictorEncoder {
        internal readonly PDDocument document = null;

        internal readonly Bitmap image = null;

        internal readonly int componentsPerPixel = default;

        internal readonly int transferType = default;

        internal readonly int bytesPerComponent = default;

        internal readonly int bytesPerPixel = default;

        internal readonly int height = default;

        internal readonly int width = default;

        internal readonly byte[] dataRawRowNone = null;

        internal readonly byte[] dataRawRowSub = null;

        internal readonly byte[] dataRawRowUp = null;

        internal readonly byte[] dataRawRowAverage = null;

        internal readonly byte[] dataRawRowPaeth = null;

        internal readonly int imageType = default;

        internal readonly bool hasAlpha = default;

        internal readonly byte[] alphaImageData = null;

        internal readonly byte[] aValues = null;

        internal readonly byte[] cValues = null;

        internal readonly byte[] bValues = null;

        internal readonly byte[] xValues = null;

        internal readonly byte[] tmpResultValues = null;

        internal PredictorEncoder(PDDocument document, Bitmap image) {
            this.document = document;
            this.image = image;
            this.componentsPerPixel = DrawingHelpers.GetColorModel(image).NumberOfComponents;
            this.transferType = DrawingHelpers.GetRaster(image).TransferType;
            this.bytesPerComponent = this.transferType == DrawingHelpers.DATA_BUFFER_TYPE_SHORT
                || this.transferType == DrawingHelpers.DATA_BUFFER_TYPE_USHORT
                    ? 2
                    : 1;
            this.bytesPerPixel = DrawingHelpers.GetColorModel(image).NumberOfColorComponents
                * this.bytesPerComponent;
            this.height = DrawingHelpers.GetImageHeight(image);
            this.width = DrawingHelpers.GetImageWidth(image);
            this.imageType = DrawingHelpers.GetImageType(image);
            this.hasAlpha = DrawingHelpers.GetColorModel(image).NumberOfComponents
                != DrawingHelpers.GetColorModel(image).NumberOfColorComponents;
            this.alphaImageData = this.hasAlpha
                ? new byte[(this.width * this.height * this.bytesPerComponent)]
                : (byte[])null;
            var dataRowByteCount = this.width * this.bytesPerPixel + 1;
            this.dataRawRowNone = new byte[dataRowByteCount];
            this.dataRawRowSub = new byte[dataRowByteCount];
            this.dataRawRowUp = new byte[dataRowByteCount];
            this.dataRawRowAverage = new byte[dataRowByteCount];
            this.dataRawRowPaeth = new byte[dataRowByteCount];
            this.dataRawRowNone[0] = (byte)0;
            this.dataRawRowSub[0] = (byte)1;
            this.dataRawRowUp[0] = (byte)2;
            this.dataRawRowAverage[0] = (byte)3;
            this.dataRawRowPaeth[0] = (byte)4;
            this.aValues = new byte[this.bytesPerPixel];
            this.cValues = new byte[this.bytesPerPixel];
            this.bValues = new byte[this.bytesPerPixel];
            this.xValues = new byte[this.bytesPerPixel];
            this.tmpResultValues = new byte[this.bytesPerPixel];
        }

        internal virtual PDImageXObject Encode() {
            var imageRaster = DrawingHelpers.GetRaster(this.image);
            int elementsInRowPerPixel;
            object prevRow;
            object transferRow;
            switch (this.imageType) {
                case var __case_355_22_0 when __case_355_22_0 == DrawingHelpers.TYPE_CUSTOM:
                    switch (imageRaster.TransferType) {
                        case var __case_358_30_0
                            when __case_358_30_0 == DrawingHelpers.DATA_BUFFER_TYPE_USHORT:
                            elementsInRowPerPixel = this.componentsPerPixel;
                            prevRow = new short[(this.width * elementsInRowPerPixel)];
                            transferRow = new short[(this.width * elementsInRowPerPixel)];
                            break;
                        case var __case_363_30_0
                            when __case_363_30_0 == DrawingHelpers.DATA_BUFFER_TYPE_BYTE:
                            elementsInRowPerPixel = this.componentsPerPixel;
                            prevRow = new byte[(this.width * elementsInRowPerPixel)];
                            transferRow = new byte[(this.width * elementsInRowPerPixel)];
                            break;
                        default:
                            return null;
                    }
                    break;
                case var __case_373_22_0 when __case_373_22_0 == DrawingHelpers.TYPE_3BYTE_BGR:
                case var __case_374_22_0 when __case_374_22_0 == DrawingHelpers.TYPE_4BYTE_ABGR:
                    elementsInRowPerPixel = this.componentsPerPixel;
                    prevRow = new byte[(this.width * elementsInRowPerPixel)];
                    transferRow = new byte[(this.width * elementsInRowPerPixel)];
                    break;
                case var __case_380_22_0 when __case_380_22_0 == DrawingHelpers.TYPE_INT_BGR:
                case var __case_381_22_0 when __case_381_22_0 == DrawingHelpers.TYPE_INT_ARGB:
                case var __case_382_22_0 when __case_382_22_0 == DrawingHelpers.TYPE_INT_RGB:
                    elementsInRowPerPixel = 1;
                    prevRow = new int[(this.width * elementsInRowPerPixel)];
                    transferRow = new int[(this.width * elementsInRowPerPixel)];
                    break;
                default:
                    return null;
            }
            var elementsInTransferRow = this.width * elementsInRowPerPixel;
            var stream = new JavaByteArrayOutputStream(this.height * this.width * this.bytesPerPixel / 2);
            var deflater = new JavaDeflater(Filter.GetCompressionLevel());
            var zip = new JavaDeflaterOutputStream(stream, deflater);
            int alphaPtr = 0;
            for (int rowNum = 0; rowNum < this.height; rowNum++) {
                imageRaster.GetDataElements(0, rowNum, this.width, 1, transferRow);
                int writerPtr = 1;
                JavaCompat.Fill(this.aValues, (byte)0);
                JavaCompat.Fill(this.cValues, (byte)0);
                byte[] transferRowByte;
                byte[] prevRowByte;
                int[] transferRowInt;
                int[] prevRowInt;
                short[] transferRowShort;
                short[] prevRowShort;
                if (transferRow is byte[]) {
                    transferRowByte = (byte[])transferRow;
                    prevRowByte = (byte[])prevRow;
                    transferRowInt = prevRowInt = null;
                    transferRowShort = prevRowShort = null;
                } else {
                    if (transferRow is int[]) {
                        transferRowInt = (int[])transferRow;
                        prevRowInt = (int[])prevRow;
                        transferRowShort = prevRowShort = null;
                        transferRowByte = prevRowByte = null;
                    } else {
                        transferRowShort = (short[])transferRow;
                        prevRowShort = (short[])prevRow;
                        transferRowInt = prevRowInt = null;
                        transferRowByte = prevRowByte = null;
                    }
                }
                for (
                    int indexInTransferRow = 0;
                    indexInTransferRow < elementsInTransferRow;
                    indexInTransferRow += elementsInRowPerPixel, alphaPtr += this.bytesPerComponent
                ) {
                    if (transferRowByte != null) {
                        CopyImageBytes(
                            transferRowByte,
                            indexInTransferRow,
                            this.xValues,
                            this.alphaImageData,
                            alphaPtr
                        );
                        CopyImageBytes(
                            prevRowByte,
                            indexInTransferRow,
                            this.bValues,
                            (byte[])null,
                            0
                        );
                    } else {
                        if (transferRowInt != null) {
                            CopyIntToBytes(
                                transferRowInt,
                                indexInTransferRow,
                                this.xValues,
                                this.alphaImageData,
                                alphaPtr
                            );
                            CopyIntToBytes(
                                prevRowInt,
                                indexInTransferRow,
                                this.bValues,
                                (byte[])null,
                                0
                            );
                        } else {
                            CopyShortsToBytes(
                                transferRowShort,
                                indexInTransferRow,
                                this.xValues,
                                this.alphaImageData,
                                alphaPtr
                            );
                            CopyShortsToBytes(
                                prevRowShort,
                                indexInTransferRow,
                                this.bValues,
                                (byte[])null,
                                0
                            );
                        }
                    }
                    var length = this.xValues.Length;
                    for (int bytePtr = 0; bytePtr < length; bytePtr++) {
                        var x = (int)this.xValues[bytePtr];
                        var a = (int)this.aValues[bytePtr];
                        var b = (int)this.bValues[bytePtr];
                        var c = (int)this.cValues[bytePtr];
                        this.dataRawRowNone[writerPtr] = (byte)x;
                        this.dataRawRowSub[writerPtr] = PngFilterSub(x, a);
                        this.dataRawRowUp[writerPtr] = PngFilterUp(x, b);
                        this.dataRawRowAverage[writerPtr] = PngFilterAverage(x, a, b);
                        this.dataRawRowPaeth[writerPtr] = PngFilterPaeth(x, a, b, c);
                        writerPtr++;
                    }
                    JavaCompat.ArrayCopy(this.xValues, 0, this.aValues, 0, this.bytesPerPixel);
                    JavaCompat.ArrayCopy(this.bValues, 0, this.cValues, 0, this.bytesPerPixel);
                }
                var rowToWrite = ChooseDataRowToWrite();
                zip.Write(rowToWrite, 0, rowToWrite.Length);
                var temp = prevRow;
                prevRow = transferRow;
                transferRow = temp;
            }
            zip.Dispose();
            deflater.End();
            return PreparePredictorPDImage(stream, this.bytesPerComponent * 8);
        }

        internal void CopyIntToBytes(
            int[] transferRow,
            int indexInTranferRow,
            byte[] targetValues,
            byte[] alphaImageData,
            int alphaPtr
        ) {
            var val = transferRow[indexInTranferRow];
            var b0 = (byte)(val & 255);
            var b1 = (byte)((val >> 8) & 255);
            var b2 = (byte)((val >> 16) & 255);
            switch (this.imageType) {
                case var __case_512_22_0 when __case_512_22_0 == DrawingHelpers.TYPE_INT_BGR:
                    targetValues[0] = b0;
                    targetValues[1] = b1;
                    targetValues[2] = b2;
                    break;
                case var __case_518_22_0 when __case_518_22_0 == DrawingHelpers.TYPE_INT_ARGB:
                    targetValues[0] = b2;
                    targetValues[1] = b1;
                    targetValues[2] = b0;
                    if (alphaImageData != null) {
                        var b3 = (byte)((val >> 24) & 255);
                        alphaImageData[alphaPtr] = b3;
                    }
                    break;
                case var __case_528_22_0 when __case_528_22_0 == DrawingHelpers.TYPE_INT_RGB:
                    targetValues[0] = b2;
                    targetValues[1] = b1;
                    targetValues[2] = b0;
                    break;
                default:
                    break;
            }
        }

        internal void CopyImageBytes(
            byte[] transferRow,
            int indexInTranferRow,
            byte[] targetValues,
            byte[] alphaImageData,
            int alphaPtr
        ) {
            JavaCompat.ArrayCopy(
                transferRow,
                indexInTranferRow,
                targetValues,
                0,
                targetValues.Length
            );
            if (alphaImageData != null) {
                alphaImageData[alphaPtr] = transferRow[indexInTranferRow + targetValues.Length];
            }
        }

        internal static void CopyShortsToBytes(
            short[] transferRow,
            int indexInTranferRow,
            byte[] targetValues,
            byte[] alphaImageData,
            int alphaPtr
        ) {
            var itr = indexInTranferRow;
            for (int i = 0; i < targetValues.Length - 1; i += 2) {
                var val = transferRow[itr++];
                targetValues[i] = (byte)((val >> 8) & 255);
                targetValues[i + 1] = (byte)(val & 255);
            }
            if (alphaImageData != null) {
                var alpha = transferRow[itr];
                alphaImageData[alphaPtr] = (byte)((alpha >> 8) & 255);
                alphaImageData[alphaPtr + 1] = (byte)(alpha & 255);
            }
        }

        internal PDImageXObject PreparePredictorPDImage(
            JavaByteArrayOutputStream stream,
            int bitsPerComponent
        ) {
            var h = DrawingHelpers.GetImageHeight(this.image);
            var w = DrawingHelpers.GetImageWidth(this.image);
            var srcCspace = DrawingHelpers.GetColorModel(this.image).ColorSpace;
            var srcCspaceType = srcCspace.Type;
            PDColorSpace pdColorSpace = srcCspaceType == ColorSpace.TYPE_CMYK
                ? (PDColorSpace)PDDeviceCMYK.Instance
                : (srcCspaceType == ColorSpace.TYPE_GRAY
                        ? (PDColorSpace)PDDeviceGray.Instance
                        : (PDColorSpace)PDDeviceRGB.Instance
                );
            if (srcCspace is IccColorSpace) {
                var profile = ((IccColorSpace)srcCspace).Profile;
                if (profile != DrawingHelpers.GetIccProfile(ColorSpace.CS_sRGB)) {
                    var pdProfile = new PDICCBased(this.document);
                    using (var outputStream = pdProfile.PDStream.CreateOutputStream(COSName.FlateDecode)) {
                        JavaCompat.OutputStreamWrite(outputStream, profile.GetData());
                    }
                    pdProfile.PDStream.COSObject.SetInt(COSName.N, srcCspace.NumberOfComponents);
                    pdProfile.PDStream.COSObject.SetItem(
                        COSName.Alternate,
                        srcCspaceType == ColorSpace.TYPE_GRAY
                            ? (COSBase)COSName.Devicegray
                            : (srcCspaceType == ColorSpace.TYPE_CMYK
                                    ? (COSBase)COSName.Devicecmyk
                                    : (COSBase)COSName.Devicergb
                            )
                    );
                    pdColorSpace = pdProfile;
                }
            }
            var imageXObject = new PDImageXObject(
                this.document,
                JavaCompat.NewMemoryStream(stream.ToArray()),
                COSName.FlateDecode,
                w,
                h,
                bitsPerComponent,
                pdColorSpace
            );
            var decodeParms = new COSDictionary();
            decodeParms.SetItem(COSName.BitsPerComponent, COSInteger.Get(bitsPerComponent));
            decodeParms.SetItem(COSName.Predictor, COSInteger.Get(15));
            decodeParms.SetItem(COSName.Columns, COSInteger.Get(w));
            decodeParms.SetItem(COSName.Colors, COSInteger.Get(srcCspace.NumberOfComponents));
            imageXObject.COSObject.SetItem(COSName.DecodeParms, decodeParms);
            if (DrawingHelpers.GetTransparency(this.image) != Transparency.OPAQUE) {
                var pdMask = PrepareImageXObject(
                    this.document,
                    this.alphaImageData,
                    DrawingHelpers.GetImageWidth(this.image),
                    DrawingHelpers.GetImageHeight(this.image),
                    8 * this.bytesPerComponent,
                    PDDeviceGray.Instance
                );
                imageXObject.COSObject.SetItem(COSName.Smask, pdMask);
            }
            return imageXObject;
        }

        internal byte[] ChooseDataRowToWrite() {
            var rowToWrite = this.dataRawRowNone;
            var estCompressSum = EstCompressSum(this.dataRawRowNone);
            var estCompressSumSub = EstCompressSum(this.dataRawRowSub);
            var estCompressSumUp = EstCompressSum(this.dataRawRowUp);
            var estCompressSumAvg = EstCompressSum(this.dataRawRowAverage);
            var estCompressSumPaeth = EstCompressSum(this.dataRawRowPaeth);
            if (estCompressSum > estCompressSumSub) {
                rowToWrite = this.dataRawRowSub;
                estCompressSum = estCompressSumSub;
            }
            if (estCompressSum > estCompressSumUp) {
                rowToWrite = this.dataRawRowUp;
                estCompressSum = estCompressSumUp;
            }
            if (estCompressSum > estCompressSumAvg) {
                rowToWrite = this.dataRawRowAverage;
                estCompressSum = estCompressSumAvg;
            }
            if (estCompressSum > estCompressSumPaeth) {
                rowToWrite = this.dataRawRowPaeth;
            }
            return rowToWrite;
        }

        internal static byte PngFilterSub(int x, int a) {
            return (byte)((x & 255) - (a & 255));
        }

        internal static byte PngFilterUp(int x, int b) {
            return PngFilterSub(x, b);
        }

        internal static byte PngFilterAverage(int x, int a, int b) {
            return (byte)(x - (b + a) / 2);
        }

        internal static byte PngFilterPaeth(int x, int a, int b, int c) {
            var p = a + b - c;
            var pa = Math.Abs(p - a);
            var pb = Math.Abs(p - b);
            var pc = Math.Abs(p - c);
            int pr;
            if (pa <= pb && pa <= pc) {
                pr = a;
            } else {
                if (pb <= pc) {
                    pr = b;
                } else {
                    pr = c;
                }
            }
            var r = x - pr;
            return (byte)r;
        }

        internal static long EstCompressSum(byte[] dataRawRowSub) {
            long sum = 0;
            foreach (var aDataRawRowSub in dataRawRowSub) {
                sum += Math.Abs((int)(sbyte)aDataRawRowSub);
            }
            return sum;
        }
    }
}
