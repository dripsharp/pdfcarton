// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFJavaScript.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFJavaScript : ICOSObjectable {
    readonly COSDictionary dictionary = null;

    public FDFJavaScript() {
        this.dictionary = new COSDictionary();
    }

    public FDFJavaScript(COSDictionary javaScript) {
        this.dictionary = javaScript;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual string Before {
        get {
            var @base = this.dictionary.GetDictionaryObject(COSName.Before);
            if (@base is COSString) {
                return ((COSString)@base).String;
            } else {
                if (@base is COSStream) {
                    return ((COSStream)@base).ToTextString();
                } else {
                    return null;
                }
            }
        }
        set => this.dictionary.SetItem(COSName.Before, new COSString(value));
    }

    public virtual string After {
        get {
            var @base = this.dictionary.GetDictionaryObject(COSName.After);
            if (@base is COSString) {
                return ((COSString)@base).String;
            } else {
                if (@base is COSStream) {
                    return ((COSStream)@base).ToTextString();
                } else {
                    return null;
                }
            }
        }
        set => this.dictionary.SetItem(COSName.After, new COSString(value));
    }

    public virtual IDictionary<string, PDActionJavaScript> Doc {
        get {
            var array = this.dictionary.GetCOSArray(COSName.Doc);
            if (array == null) {
                return null;
            }
            IDictionary<string, PDActionJavaScript> map =
                new JavaLinkedHashMap<string, PDActionJavaScript>();
            for (int i = 0; i + 1 < array.Count; i += 2) {
                var name = array.GetName(i);
                if (name != null) {
                    var @base = array.GetObject(i + 1);
                    if (@base is COSDictionary) {
                        var action = PDActionFactory.CreateAction((COSDictionary)@base);
                        if (action is PDActionJavaScript) {
                            map[name] = (PDActionJavaScript)action;
                        }
                    }
                }
            }
            return map;
        }
        set {
            var array = new COSArray();
            JavaCompat.ForEach(
                value,
                (key, item) => {
                    array.Add(new COSString(key));
                    array.Add(item);
                }
            );
            this.dictionary.SetItem(COSName.Doc, array);
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
