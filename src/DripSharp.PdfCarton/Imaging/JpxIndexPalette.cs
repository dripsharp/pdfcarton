// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.IO;
using System.Linq;
using CoreJ2K;
using CoreJ2K.j2k.codestream;
using CoreJ2K.j2k.codestream.reader;
using CoreJ2K.j2k.fileformat.reader;
using CoreJ2K.j2k.util;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Imaging;

// The palette (pclr) of a JP2 file whose codestream has a single component,
// the palette index. For such files jai-imageio-jpeg2000 1.4.0 returns the
// indexes, not the colours (checked against Java PDFBox 3.0.8 JPXFilter). A
// palette of three or four columns gives an IndexColorModel of the index
// precision: channel c (red, green, blue, then alpha) holds the low eight
// bits of the column the c-th component mapping (cmap) entry names, whatever
// its mapping type, or of column c without a cmap; a cmap without an entry
// for each column, or naming a column past the palette, fails the read. Any
// other column count gives grey indexes: 1-, 2- and 4-bit indexes as an
// IndexColorModel of an even grey ramp, wider ones as CS_GRAY samples of 8
// or 16 bits. Files with more components keep the decoder's palette
// expansion.
sealed class JpxIndexPalette {
    readonly int[][] entries;
    readonly int columnCount;
    readonly int[]? mappedColumns;

    JpxIndexPalette(int[][] entries, int columnCount, int[]? mappedColumns) {
        this.entries = entries;
        this.columnCount = columnCount;
        this.mappedColumns = mappedColumns;
    }

    internal static JpxIndexPalette? Read(byte[] encoded) {
        using var stream =
            new MemoryStream(encoded, 0, encoded.Length, writable: false, publiclyVisible: true);
        var input = new ISRandomAccessIO(stream);
        var fileFormat = new FileFormatReader(input);
        fileFormat.readFileFormat();
        var palette = fileFormat.Metadata.Palette;
        if (!fileFormat.JP2FFUsed
            || palette?.Entries is not { Length: > 0 } entries
            || entries.Any(entry => entry is null || entry.Length < palette.NumColumns)
        ) {
            return null;
        }
        input.seek(fileFormat.FirstCodeStreamPos);
        var header = new HeaderDecoder(
            input,
            new ParameterList(J2kImage.GetDefaultDecoderParameterList()),
            new HeaderInfo()
        );
        if (header.NumComps != 1) {
            return null;
        }

        var mapping = fileFormat.Metadata.ComponentMapping;
        int[]? mappedColumns = null;
        if (mapping is not null) {
            mappedColumns = new int[mapping.NumChannels];
            for (var channel = 0; channel < mappedColumns.Length; channel++) {
                mappedColumns[channel] = mapping.GetPaletteColumn(channel);
            }
        }
        return new JpxIndexPalette(entries, palette.NumColumns, mappedColumns);
    }

    internal ColorModel CreateColorModel(int indexBits) {
        if (columnCount is 3 or 4) {
            return new ColorModel(
                indexBits,
                entries.Length,
                Channel(0),
                Channel(1),
                Channel(2),
                columnCount == 4 ? Channel(3) : null
            );
        }
        if (indexBits is 1 or 2 or 4) {
            var levels = 1 << indexBits;
            var ramp = new byte[levels];
            for (var level = 0; level < levels; level++) {
                ramp[level] = (byte)(level * 255 / (levels - 1));
            }
            return new ColorModel(indexBits, levels, ramp, ramp, ramp);
        }
        var bits = indexBits <= 8
            ? 8
            : indexBits <= 16
                ? 16
                : indexBits;
        return new ColorModel(
            DrawingHelpers.GetColorSpace(ColorSpace.CS_GRAY),
            false,
            ImageCodecs.DataType(bits),
            [bits]
        );
    }

    byte[] Channel(int channel) {
        var column = mappedColumns is null
            ? channel
            : channel < mappedColumns.Length
                ? mappedColumns[channel]
                : -1;
        if ((uint)column >= (uint)columnCount) {
            throw new IOException($"JPEG 2000 palette has no column for colour channel {channel}.");
        }
        var values = new byte[entries.Length];
        for (var entry = 0; entry < values.Length; entry++) {
            values[entry] = (byte)entries[entry][column];
        }
        return values;
    }
}
