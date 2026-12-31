// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAppearanceEntry.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAppearanceEntry : ICOSObjectable {
    COSDictionary entry = null;

    PDAppearanceEntry() { }

    public PDAppearanceEntry(COSDictionary entry) {
        this.entry = entry;
    }

    public virtual COSDictionary COSObject => this.entry;

    public virtual bool IsSubDictionary => this.entry is not COSStream;

    public virtual bool IsStream => this.entry is COSStream;

    public virtual PDAppearanceStream AppearanceStream {
        get {
            if (!IsStream) {
                throw new InvalidOperationException("This entry is not an appearance stream");
            }
            return new PDAppearanceStream((COSStream)this.entry);
        }
    }

    public virtual IDictionary<COSName, PDAppearanceStream> GetSubDictionary() {
        if (!IsSubDictionary) {
            throw new InvalidOperationException("This entry is not an appearance subdictionary");
        }
        var dict = this.entry;
        IDictionary<COSName, PDAppearanceStream> map =
            JavaCompat.NewJavaDictionary<COSName, PDAppearanceStream>();
        foreach (var name in dict.KeySet()) {
            var stream = dict.GetCOSStream(name);
            if (stream != null) {
                map[name] = new PDAppearanceStream(stream);
            }
        }
        return new COSDictionaryMap<COSName, PDAppearanceStream>(map, dict);
    }

    /// <summary>
    /// The stream of this state, or null. GetSubDictionary reads all of the states, and any
    /// number of annotations can share them.
    /// </summary>
    internal PDAppearanceStream GetAppearanceStream(COSName state) {
        var stream = this.entry.GetCOSStream(state);
        return stream != null ? new PDAppearanceStream(stream) : null;
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
