// Mechanically translated from: org/apache/pdfbox/pdmodel/common/filespecification/PDEmbeddedFile.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Common.FileSpecification;

public class PDEmbeddedFile : PDStream {
    public PDEmbeddedFile(PDDocument document) : base(document) {
        COSObject.SetItem(COSName.Type, COSName.EmbeddedFile);
    }

    public PDEmbeddedFile(COSStream str) : base(str) { }

    public PDEmbeddedFile(PDDocument doc, Stream str) : base(doc, str) {
        COSObject.SetItem(COSName.Type, COSName.EmbeddedFile);
    }

    public PDEmbeddedFile(PDDocument doc, Stream input, COSName filter) : base(doc, input, filter) {
        COSObject.SetItem(COSName.Type, COSName.EmbeddedFile);
    }

    public virtual string Subtype {
        get => COSObject.GetNameAsString(COSName.Subtype);
        set => COSObject.SetName(COSName.Subtype, value);
    }

    public virtual int Size {
        get => COSObject.GetEmbeddedInt(COSName.Params, COSName.Size);
        set => COSObject.SetEmbeddedInt(COSName.Params, COSName.Size, value);
    }

    public virtual DateTimeOffset? CreationDate {
        get => COSObject.GetEmbeddedDate(COSName.Params, COSName.CreationDate);
        set => COSObject.SetEmbeddedDate(COSName.Params, COSName.CreationDate, value);
    }

    public virtual DateTimeOffset? ModDate {
        get => COSObject.GetEmbeddedDate(COSName.Params, COSName.ModDate);
        set => COSObject.SetEmbeddedDate(COSName.Params, COSName.ModDate, value);
    }

    public virtual string CheckSum {
        get => COSObject.GetEmbeddedString(COSName.Params, COSName.CheckSum);
        set => COSObject.SetEmbeddedString(COSName.Params, COSName.CheckSum, value);
    }

    public virtual string MacSubtype {
        get {
            var @params = COSObject.GetCOSDictionary(COSName.Params);
            return @params != null
                ? @params.GetEmbeddedString(COSName.Mac, COSName.Subtype)
                : (string)null;
        }
        set {
            var @params = COSObject.GetCOSDictionary(COSName.Params);
            if (@params == null && value != null) {
                @params = new COSDictionary();
                COSObject.SetItem(COSName.Params, @params);
            }
            if (@params != null) {
                @params.SetEmbeddedString(COSName.Mac, COSName.Subtype, value);
            }
        }
    }

    public virtual string MacCreator {
        get {
            var @params = COSObject.GetCOSDictionary(COSName.Params);
            return @params != null
                ? @params.GetEmbeddedString(COSName.Mac, COSName.Creator)
                : (string)null;
        }
        set {
            var @params = COSObject.GetCOSDictionary(COSName.Params);
            if (@params == null && value != null) {
                @params = new COSDictionary();
                COSObject.SetItem(COSName.Params, @params);
            }
            if (@params != null) {
                @params.SetEmbeddedString(COSName.Mac, COSName.Creator, value);
            }
        }
    }

    public virtual string MacResFork {
        get {
            var @params = COSObject.GetCOSDictionary(COSName.Params);
            return @params != null
                ? @params.GetEmbeddedString(COSName.Mac, COSName.ResFork)
                : (string)null;
        }
        set {
            var @params = COSObject.GetCOSDictionary(COSName.Params);
            if (@params == null && value != null) {
                @params = new COSDictionary();
                COSObject.SetItem(COSName.Params, @params);
            }
            if (@params != null) {
                @params.SetEmbeddedString(COSName.Mac, COSName.ResFork, value);
            }
        }
    }
}
