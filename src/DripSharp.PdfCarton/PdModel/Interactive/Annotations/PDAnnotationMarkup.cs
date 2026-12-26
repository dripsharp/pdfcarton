// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationMarkup.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationMarkup : PDAnnotation {
    public const string RtReply = "R";

    public const string RtGroup = "Group";

    public PDAnnotationMarkup() { }

    public PDAnnotationMarkup(COSDictionary dict) : base(dict) { }

    public virtual string TitlePopup {
        get => COSObject.GetString(COSName.T);
        set => COSObject.SetString(COSName.T, value);
    }

    public virtual PDAnnotationPopup Popup {
        get {
            var popup = COSObject.GetCOSDictionary(COSName.Popup);
            return popup != null ? new PDAnnotationPopup(popup) : (PDAnnotationPopup)null;
        }
        set => COSObject.SetItem(COSName.Popup, value);
    }

    public virtual float ConstantOpacity {
        get => COSObject.GetFloat(COSName.Ca, 1);
        set => COSObject.SetFloat(COSName.Ca, value);
    }

    public virtual string RichContents {
        get {
            var @base = COSObject.GetDictionaryObject(COSName.Rc);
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
        set => COSObject.SetItem(COSName.Rc, new COSString(value));
    }

    public virtual DateTimeOffset? CreationDate {
        get => COSObject.GetDate(COSName.CreationDate);
        set => COSObject.SetDate(COSName.CreationDate, value);
    }

    public virtual PDAnnotation InReplyTo {
        get {
            var @base = COSObject.GetCOSDictionary(COSName.Irt);
            return @base != null ? PDAnnotation.CreateAnnotation(@base) : (PDAnnotation)null;
        }
        set => COSObject.SetItem(COSName.Irt, value);
    }

    public virtual string Subject {
        get => COSObject.GetString(COSName.Subj);
        set => COSObject.SetString(COSName.Subj, value);
    }

    public virtual string ReplyType {
        get => COSObject.GetNameAsString(COSName.Rt, RtReply);
        set => COSObject.SetName(COSName.Rt, value);
    }

    public virtual string Intent {
        get => COSObject.GetNameAsString(COSName.It);
        set => COSObject.SetName(COSName.It, value);
    }

    public virtual PDExternalDataDictionary ExternalData {
        get {
            var exData = COSObject.GetCOSDictionary(COSName.ExData);
            return exData != null
                ? new PDExternalDataDictionary(exData)
                : (PDExternalDataDictionary)null;
        }
        set => COSObject.SetItem(COSName.ExData, value);
    }

    public virtual PDBorderStyleDictionary BorderStyle {
        get {
            var bs = COSObject.GetCOSDictionary(COSName.Bs);
            return bs != null ? new PDBorderStyleDictionary(bs) : (PDBorderStyleDictionary)null;
        }
        set => COSObject.SetItem(COSName.Bs, value);
    }
}
