// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

/// <summary>
/// What an appearance handler can change of an annotation: its entries, and those and the contents
/// of the normal appearance that it has. Another appearance, such as that of a page that ran out
/// of time, would look finished to the next page and to a save.
/// </summary>
sealed class AppearanceBackup : IDisposable {
    // The resources that the handlers add to.
    static readonly COSName[] ResourceKinds = [
        COSName.ExtGState,
        COSName.Font,
        COSName.Xobject,
        COSName.Colorspace,
        COSName.Pattern,
    ];

    readonly List<(
        COSDictionary Dictionary,
        KeyValuePair<COSName, COSBase>[] Entries,
        bool IsUpdated
    )> dictionaries = [];

    // Null once it has its contents, old or new.
    COSStream? stream;
    readonly IRandomAccess? contents;

    internal AppearanceBackup(COSDictionary annotation) {
        Add(annotation);
        var appearances = annotation.GetCOSDictionary(COSName.Ap);
        Add(appearances);
        if (appearances?.GetCOSDictionary(COSName.N) is not COSStream normal) {
            return;
        }
        Add(normal);
        var resources = normal.GetCOSDictionary(COSName.Resources);
        Add(resources);
        if (resources != null) {
            foreach (var kind in ResourceKinds) {
                Add(resources.GetCOSDictionary(kind));
            }
        }
        // Last, since the above can end with the time of the page.
        this.stream = normal;
        this.contents = normal.ExchangeBuffer(null);
    }

    void Add(COSDictionary? dictionary) {
        if (dictionary != null) {
            this.dictionaries.Add(
                (dictionary, dictionary.Items.ToArray(), dictionary.UpdateState.IsUpdated)
            );
        }
    }

    internal void Restore() {
        foreach (var (dictionary, entries, isUpdated) in this.dictionaries) {
            // Not with SetItem, which can replace a value.
            dictionary.Items.Clear();
            foreach (var entry in entries) {
                dictionary.Items.Set(entry.Key, entry.Value);
            }
            dictionary.UpdateState.Update(isUpdated);
        }
        this.stream?.ExchangeBuffer(this.contents)?.Dispose();
        this.stream = null;
    }

    /// <summary>Gives up the old contents, unless there are no new ones.</summary>
    public void Dispose() {
        if (this.stream == null || this.contents == null) {
            return;
        }
        var written = this.stream.ExchangeBuffer(this.contents);
        if (written != null) {
            this.stream.ExchangeBuffer(written);
            this.contents.Dispose();
        }
        this.stream = null;
    }
}
