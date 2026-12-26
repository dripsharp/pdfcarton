// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;

namespace DripSharp.PdfCarton.Imaging;

// Some encoders write the index of a tile's last tile-part in the SOT
// marker's TNsot, where ISO/IEC 15444-1 A.4.2 puts the number of tile-parts,
// so each tile has one tile-part more than it announces.
// jai-imageio-jpeg2000 reads every tile-part present. The vendored decoder
// does too (the CoreJ2K 0383d9f backport), but its header decoder sizes the
// packed packet header (PPT) bookkeeping of a tile from the first TNsot it
// reads and cannot take in the PPT markers of a tile-part past that count.
// Like JpxChannelDefinitions, this leaves the snapshot unpatched: in a tile
// with a tile-part whose TPsot reaches its non-zero TNsot, Normalize raises
// every TNsot, including 0 (count not given, from which the decoder also
// sizes the tile), to one past the tile's highest TPsot, so the decoder sizes
// the tile from its real count. Codestreams it does not recognise, or whose
// counts are consistent, are returned unchanged and without a copy.
static class JpxTilePartCounts {
    const int StartOfCodestream = 0xFF4F;
    const int StartOfTilePart = 0xFF90;
    const uint CodestreamBox = 0x6A703263; // "jp2c"

    internal static byte[] Normalize(byte[] encoded) {
        if (!TryFindCodestream(encoded, out var start, out var end)
            || !TryFindFirstTilePart(encoded, start, end, out var first)
            || !Undercounts(encoded, first, end, null, null)
        ) {
            return encoded;
        }

        var counts = new Dictionary<int, int>();
        var undercounting = new HashSet<int>();
        Undercounts(encoded, first, end, counts, undercounting);
        var result = (byte[])encoded.Clone();
        for (var sot = first; IsTilePart(result, sot, end); ) {
            var tile = JpxChannelDefinitions.ReadUInt16(result, sot + 4);
            if (undercounting.Contains(tile) && result[sot + 11] < counts[tile]) {
                result[sot + 11] = (byte)counts[tile];
            }
            if (!TryNext(result, sot, end, out sot)) {
                break;
            }
        }
        return result;
    }

    // Whether a tile-part's TPsot reaches its non-zero TNsot. Optionally
    // records each tile's highest TPsot + 1, and the tiles where one does
    // and that count stays within 255.
    static bool Undercounts(
        byte[] data,
        int sot,
        int end,
        Dictionary<int, int>? counts,
        HashSet<int>? undercounting
    ) {
        var found = false;
        while (IsTilePart(data, sot, end)) {
            var tile = JpxChannelDefinitions.ReadUInt16(data, sot + 4);
            var tilePart = data[sot + 10];
            var announced = data[sot + 11];
            var under = announced != 0 && tilePart >= announced && tilePart < 255;
            found |= under;
            if (counts != null) {
                counts.TryGetValue(tile, out var count);
                counts[tile] = Math.Max(count, tilePart + 1);
            }
            if (under) {
                undercounting?.Add(tile);
            }
            if (!TryNext(data, sot, end, out sot)) {
                break;
            }
        }
        if (counts != null && undercounting != null) {
            undercounting.RemoveWhere(tile => counts[tile] > 255);
        }
        return found;
    }

    static bool IsTilePart(byte[] data, int sot, int end) => sot >= 0
        && end - sot >= 12
        && JpxChannelDefinitions.ReadUInt16(data, sot) == StartOfTilePart
        && JpxChannelDefinitions.ReadUInt16(data, sot + 2) == 10;

    // The next tile-part after the one at sot; Psot 0 runs to the end.
    static bool TryNext(byte[] data, int sot, int end, out int next) {
        var length = JpxChannelDefinitions.ReadUInt32(data, sot + 6);
        next = length == 0 || length > (uint)(end - sot) ? end : sot + (int)length;
        return next < end;
    }

    // The codestream of a raw J2K stream or the first jp2c box of a JP2 file.
    static bool TryFindCodestream(byte[] data, out int start, out int end) {
        (start, end) = (0, data.Length);
        if (data.Length >= 2 && JpxChannelDefinitions.ReadUInt16(data, 0) == StartOfCodestream) {
            return true;
        }
        for (
            var position = 0;
            JpxChannelDefinitions.TryReadBox(
                data,
                position,
                data.Length,
                out var type,
                out var content,
                out var next
            );
            position = next
        ) {
            if (type != CodestreamBox) {
                continue;
            }
            (start, end) = (content, next);
            return end - start >= 2 && JpxChannelDefinitions.ReadUInt16(data, start) == StartOfCodestream;
        }
        return false;
    }

    // The first SOT after the main header's marker segments. Markers FF30 to
    // FF3F have no segment (ISO/IEC 15444-1 A.1), as the decoder reads them.
    static bool TryFindFirstTilePart(byte[] data, int start, int end, out int sot) {
        for (sot = start + 2; end - sot >= 4; ) {
            var marker = JpxChannelDefinitions.ReadUInt16(data, sot);
            if (marker == StartOfTilePart) {
                return true;
            }
            if (marker >> 8 != 0xFF) {
                return false;
            }
            sot += marker is >= 0xFF30 and <= 0xFF3F
                ? 2
                : 2 + JpxChannelDefinitions.ReadUInt16(data, sot + 2);
        }
        return false;
    }
}
