// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDTargetDirectory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDTargetDirectory : ICOSObjectable {
    readonly COSDictionary dict = null;

    public PDTargetDirectory() {
        this.dict = new COSDictionary();
    }

    public PDTargetDirectory(COSDictionary dictionary) {
        this.dict = dictionary;
    }

    public virtual COSDictionary COSObject => this.dict;

    public virtual COSName Relationship {
        get => this.dict.GetCOSName(COSName.R);
        set {
            if (!COSName.P.Equals(value) && !COSName.C.Equals(value)) {
                throw new ArgumentException($"The only valid are P or C, not {value.Value}");
            }
            this.dict.SetItem(COSName.R, value);
        }
    }

    public virtual string Filename {
        get => this.dict.GetString(COSName.N);
        set => this.dict.SetString(COSName.N, value);
    }

    public virtual PDTargetDirectory TargetDirectory {
        get {
            var targetDict = this.dict.GetCOSDictionary(COSName.T);
            return targetDict != null ? new PDTargetDirectory(targetDict) : (PDTargetDirectory)null;
        }
        set => this.dict.SetItem(COSName.T, value);
    }

    public virtual int PageNumber {
        get => this.dict.GetInt(COSName.P, -1);
        set {
            if (value < 0) {
                this.dict.RemoveItem(COSName.P);
            } else {
                this.dict.SetInt(COSName.P, value);
            }
        }
    }

    public virtual PDNamedDestination NamedDestination {
        get {
            var @base = this.dict.GetDictionaryObject(COSName.P);
            if (@base is COSString) {
                return new PDNamedDestination((COSString)@base);
            }
            return null;
        }
        set {
            if (value == null) {
                this.dict.RemoveItem(COSName.P);
            } else {
                this.dict.SetItem(COSName.P, value);
            }
        }
    }

    public virtual int AnnotationIndex {
        get => this.dict.GetInt(COSName.A, -1);
        set {
            if (value < 0) {
                this.dict.RemoveItem(COSName.A);
            } else {
                this.dict.SetInt(COSName.A, value);
            }
        }
    }

    public virtual string AnnotationName {
        get => this.dict.GetString(COSName.A);
        set => this.dict.SetString(COSName.A, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
