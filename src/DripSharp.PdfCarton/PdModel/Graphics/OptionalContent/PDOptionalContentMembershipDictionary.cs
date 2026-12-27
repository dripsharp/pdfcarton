// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/optionalcontent/PDOptionalContentMembershipDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.OptionalContent;

public class PDOptionalContentMembershipDictionary : PDPropertyList {
    public PDOptionalContentMembershipDictionary() {
        this.Dict.SetItem(COSName.Type, COSName.Ocmd);
    }

    public PDOptionalContentMembershipDictionary(COSDictionary dict) : base(dict) {
        if (!object.Equals(dict.GetDictionaryObject(COSName.Type), COSName.Ocmd)) {
            throw new ArgumentException($"Provided dictionary is not of type '{COSName.Ocmd}'");
        }
    }

    public virtual IList<PDPropertyList> OCGs {
        get {
            var @base = base.Dict.GetDictionaryObject(COSName.Ocgs);
            if (@base is COSDictionary) {
                return JavaCompat.ListOf(PDPropertyList.Create((COSDictionary)@base));
            }
            if (@base is COSArray) {
                IList<PDPropertyList> list = new List<PDPropertyList>();
                var ar = (COSArray)@base;
                for (int i = 0; i < ar.Count; ++i) {
                    var elem = ar.GetObject(i);
                    if (elem is COSDictionary) {
                        list.Add(PDPropertyList.Create((COSDictionary)elem));
                    }
                }
                return list;
            }
            return Array.Empty<PDPropertyList>();
        }
        set {
            var ar = new COSArray();
            foreach (var prop in value) {
                ar.Add(prop);
            }
            base.Dict.SetItem(COSName.Ocgs, ar);
        }
    }

    public virtual COSName VisibilityPolicy {
        get => base.Dict.GetCOSName(COSName.P, COSName.AnyOn);
        set => base.Dict.SetItem(COSName.P, value);
    }
}
