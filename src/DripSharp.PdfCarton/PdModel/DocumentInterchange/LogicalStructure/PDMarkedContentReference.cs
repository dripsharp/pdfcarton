// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/logicalstructure/PDMarkedContentReference.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

public class PDMarkedContentReference : ICOSObjectable {
    public const string Type = "MCR";

    readonly COSDictionary dictionary = null;

    public PDMarkedContentReference() {
        this.dictionary = new COSDictionary();
        this.dictionary.SetName(COSName.Type, Type);
    }

    public PDMarkedContentReference(COSDictionary dictionary) {
        this.dictionary = dictionary;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual PDPage Page {
        get {
            var pg = COSObject.GetCOSDictionary(COSName.Pg);
            return pg != null ? new PDPage(pg) : (PDPage)null;
        }
        set => COSObject.SetItem(COSName.Pg, value);
    }

    public virtual int MCID {
        get => COSObject.GetInt(COSName.Mcid);
        set {
            if (value < 0) {
                throw new ArgumentException("MCID is negative");
            }
            COSObject.SetInt(COSName.Mcid, value);
        }
    }

    public override string ToString() {
        return $"mcid={MCID}";
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
