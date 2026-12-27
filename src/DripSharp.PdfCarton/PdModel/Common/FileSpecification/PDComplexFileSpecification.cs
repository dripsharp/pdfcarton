// Mechanically translated from: org/apache/pdfbox/pdmodel/common/filespecification/PDComplexFileSpecification.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Common.FileSpecification;

public class PDComplexFileSpecification : PDFileSpecification {
    readonly COSDictionary fs = null;

    COSDictionary efDictionary = null;

    public PDComplexFileSpecification() {
        this.fs = new COSDictionary();
        this.fs.SetItem(COSName.Type, COSName.Filespec);
    }

    public PDComplexFileSpecification(COSDictionary dict) {
        if (dict == null) {
            this.fs = new COSDictionary();
            this.fs.SetItem(COSName.Type, COSName.Filespec);
        } else {
            this.fs = dict;
        }
    }

    public override COSBase COSObject => this.fs;

    COSDictionary EFDictionary {
        get {
            if (this.efDictionary == null && this.fs != null) {
                this.efDictionary = this.fs.GetCOSDictionary(COSName.Ef);
            }
            return this.efDictionary;
        }
    }

    COSBase GetObjectFromEFDictionary(COSName key) {
        var ef = EFDictionary;
        if (ef != null) {
            return ef.GetDictionaryObject(key);
        }
        return null;
    }

    public virtual string Filename {
        get {
            var filename = FileUnicode;
            if (filename == null) {
                filename = FileDos;
            }
            if (filename == null) {
                filename = FileMac;
            }
            if (filename == null) {
                filename = FileUnix;
            }
            if (filename == null) {
                filename = File;
            }
            return filename;
        }
    }

    public virtual string FileUnicode {
        get => this.fs.GetString(COSName.Uf);
        set => this.fs.SetString(COSName.Uf, value);
    }

    public override string File {
        get => this.fs.GetString(COSName.F);
        set => this.fs.SetString(COSName.F, value);
    }

    public virtual string FileDos => this.fs.GetString(COSName.Dos);

    public virtual string FileMac => this.fs.GetString(COSName.Mac);

    public virtual string FileUnix => this.fs.GetString(COSName.Unix);

    public virtual bool IsVolatile {
        get => this.fs.GetBoolean(COSName.V, false);
        set => this.fs.SetBoolean(COSName.V, value);
    }

    public virtual PDEmbeddedFile EmbeddedFile {
        get {
            var @base = GetObjectFromEFDictionary(COSName.F);
            if (@base is COSStream) {
                return new PDEmbeddedFile((COSStream)@base);
            }
            return null;
        }
        set {
            var ef = EFDictionary;
            if (ef == null && value != null) {
                ef = new COSDictionary();
                this.fs.SetItem(COSName.Ef, ef);
            }
            if (ef != null) {
                ef.SetItem(COSName.F, value);
            }
        }
    }

    public virtual PDEmbeddedFile EmbeddedFileDos {
        get {
            var @base = GetObjectFromEFDictionary(COSName.Dos);
            if (@base is COSStream) {
                return new PDEmbeddedFile((COSStream)@base);
            }
            return null;
        }
    }

    public virtual PDEmbeddedFile EmbeddedFileMac {
        get {
            var @base = GetObjectFromEFDictionary(COSName.Mac);
            if (@base is COSStream) {
                return new PDEmbeddedFile((COSStream)@base);
            }
            return null;
        }
    }

    public virtual PDEmbeddedFile EmbeddedFileUnix {
        get {
            var @base = GetObjectFromEFDictionary(COSName.Unix);
            if (@base is COSStream) {
                return new PDEmbeddedFile((COSStream)@base);
            }
            return null;
        }
    }

    public virtual PDEmbeddedFile EmbeddedFileUnicode {
        get {
            var @base = GetObjectFromEFDictionary(COSName.Uf);
            if (@base is COSStream) {
                return new PDEmbeddedFile((COSStream)@base);
            }
            return null;
        }
        set {
            var ef = EFDictionary;
            if (ef == null && value != null) {
                ef = new COSDictionary();
                this.fs.SetItem(COSName.Ef, ef);
            }
            if (ef != null) {
                ef.SetItem(COSName.Uf, value);
            }
        }
    }

    public virtual string FileDescription {
        get => this.fs.GetString(COSName.Desc);
        set => this.fs.SetString(COSName.Desc, value);
    }
}
