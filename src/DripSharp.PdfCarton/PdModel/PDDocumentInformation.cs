// Mechanically translated from: org/apache/pdfbox/pdmodel/PDDocumentInformation.java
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

namespace DripSharp.PdfCarton.PdModel;

public class PDDocumentInformation : ICOSObjectable {
    readonly COSDictionary info = null;

    public PDDocumentInformation() {
        this.info = new COSDictionary();
    }

    public PDDocumentInformation(COSDictionary dic) {
        this.info = dic;
    }

    public virtual COSDictionary COSObject => this.info;

    public virtual object GetPropertyStringValue(string propertyKey) {
        return this.info.GetString(propertyKey);
    }

    public virtual string Title {
        get => this.info.GetString(COSName.Title);
        set => this.info.SetString(COSName.Title, value);
    }

    public virtual string Author {
        get => this.info.GetString(COSName.Author);
        set => this.info.SetString(COSName.Author, value);
    }

    public virtual string Subject {
        get => this.info.GetString(COSName.Subject);
        set => this.info.SetString(COSName.Subject, value);
    }

    public virtual string Keywords {
        get => this.info.GetString(COSName.Keywords);
        set => this.info.SetString(COSName.Keywords, value);
    }

    public virtual string Creator {
        get => this.info.GetString(COSName.Creator);
        set => this.info.SetString(COSName.Creator, value);
    }

    public virtual string Producer {
        get => this.info.GetString(COSName.Producer);
        set => this.info.SetString(COSName.Producer, value);
    }

    public virtual DateTimeOffset? CreationDate {
        get => this.info.GetDate(COSName.CreationDate);
        set => this.info.SetDate(COSName.CreationDate, value);
    }

    public virtual DateTimeOffset? ModificationDate {
        get => this.info.GetDate(COSName.ModDate);
        set => this.info.SetDate(COSName.ModDate, value);
    }

    public virtual string Trapped {
        get => this.info.GetNameAsString(COSName.Trapped);
        set {
            if (value != null && value != "True" && value != "False" && value != "Unknown") {
                throw new ArgumentException("Valid values for trapped are 'True', 'False', or 'Unknown'");
            }
            this.info.SetName(COSName.Trapped, value);
        }
    }

    public virtual ISet<string> MetadataKeys {
        get {
            ISet<string> keys = JavaCompat.NewSortedSet<string>();
            foreach (var key in this.info.KeySet()) {
                keys.Add(key.Value);
            }
            return keys;
        }
    }

    public virtual string GetCustomMetadataValue(string fieldName) {
        return this.info.GetString(fieldName);
    }

    public virtual void SetCustomMetadataValue(string fieldName, string fieldValue) {
        this.info.SetString(fieldName, fieldValue);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
