// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/PDEncryption.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Encryption;

public class PDEncryption : ICOSObjectable {
    public const int Version0UndocumentedUnsupported = 0;

    public const int Version140BitAlgorithm = 1;

    public const int Version2VariableLengthAlgorithm = 2;

    public const int Version3UnpublishedAlgorithm = 3;

    public const int Version4SecurityHandler = 4;

    public const string DefaultName = "Standard";

    public const int DefaultLength = 40;

    public static readonly int DefaultVersion = Version0UndocumentedUnsupported;

    readonly COSDictionary dictionary = null;

    ISecurityHandler securityHandler = null;

    public PDEncryption() {
        this.dictionary = new COSDictionary();
    }

    public PDEncryption(COSDictionary dictionary) {
        this.dictionary = dictionary;
        this.securityHandler = SecurityHandlerFactory.Instance.NewSecurityHandlerForFilter(Filter);
    }

    public virtual ISecurityHandler SecurityHandler {
        get {
            if (this.securityHandler == null) {
                throw new IOException($"No security handler for filter {Filter}");
            }
            return this.securityHandler;
        }
        set => this.securityHandler = value;
    }

    /// <summary>
    /// Whether a security handler is set, so that <see cref="SecurityHandler"/> can be read.
    /// Java PDFBox returns the opposite.
    /// </summary>
    public virtual bool HasSecurityHandler => this.securityHandler != null;

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual string Filter {
        get => this.dictionary.GetNameAsString(COSName.Filter);
        set => this.dictionary.SetItem(COSName.Filter, COSName.GetPDFName(value));
    }

    public virtual string SubFilter {
        get => this.dictionary.GetNameAsString(COSName.SubFilter);
        set => this.dictionary.SetName(COSName.SubFilter, value);
    }

    public virtual int Version {
        get => this.dictionary.GetInt(COSName.V, 0);
        set => this.dictionary.SetInt(COSName.V, value);
    }

    public virtual int Length {
        get => this.dictionary.GetInt(COSName.Length, 40);
        set => this.dictionary.SetInt(COSName.Length, value);
    }

    public virtual int Revision {
        get => this.dictionary.GetInt(COSName.R, DefaultVersion);
        set => this.dictionary.SetInt(COSName.R, value);
    }

    public virtual byte[] OwnerKey {
        get {
            var o = GetBytes(COSName.O);
            if (o != null) {
                var r = Revision;
                if (r <= 4) {
                    o = JavaCompat.CopyOf(o, 32);
                } else {
                    if (r == 5 || r == 6) {
                        o = JavaCompat.CopyOf(o, 48);
                    }
                }
            }
            return o;
        }
        set => this.dictionary.SetItem(COSName.O, new COSString(value));
    }

    public virtual byte[] UserKey {
        get {
            var u = GetBytes(COSName.U);
            if (u != null) {
                var r = Revision;
                if (r <= 4) {
                    u = JavaCompat.CopyOf(u, 32);
                } else {
                    if (r == 5 || r == 6) {
                        u = JavaCompat.CopyOf(u, 48);
                    }
                }
            }
            return u;
        }
        set => this.dictionary.SetItem(COSName.U, new COSString(value));
    }

    public virtual byte[] OwnerEncryptionKey {
        get {
            var oe = GetBytes(COSName.Oe);
            return oe == null ? null : JavaCompat.CopyOf(oe, 32);
        }
        set => this.dictionary.SetItem(COSName.Oe, new COSString(value));
    }

    public virtual byte[] UserEncryptionKey {
        get {
            var ue = GetBytes(COSName.Ue);
            return ue == null ? null : JavaCompat.CopyOf(ue, 32);
        }
        set => this.dictionary.SetItem(COSName.Ue, new COSString(value));
    }

    public virtual int Permissions {
        get => this.dictionary.GetInt(COSName.P, 0);
        set => this.dictionary.SetInt(COSName.P, value);
    }

    public virtual bool IsEncryptMetaData =>
        this.dictionary.GetBoolean(COSName.EncryptMetaData, true);

    public virtual void SetRecipients(byte[][] recipients) {
        var array = new COSArray();
        foreach (var recipient in recipients) {
            var recip = new COSString(recipient);
            array.Add(recip);
        }
        this.dictionary.SetItem(COSName.Recipients, array);
        array.IsDirect = true;
    }

    public virtual int RecipientsLength {
        get {
            var array = (COSArray)this.dictionary.GetItem(COSName.Recipients);
            return array.Count;
        }
    }

    public virtual COSString GetRecipientStringAt(int i) {
        var array = (COSArray)this.dictionary.GetItem(COSName.Recipients);
        return (COSString)array.Get(i);
    }

    public virtual PDCryptFilterDictionary StdCryptFilterDictionary {
        get => GetCryptFilterDictionary(COSName.StdCf);
        set {
            value.COSObject.IsDirect = true;
            SetCryptFilterDictionary(COSName.StdCf, value);
        }
    }

    public virtual PDCryptFilterDictionary DefaultCryptFilterDictionary {
        get => GetCryptFilterDictionary(COSName.DefaultCryptFilter);
        set {
            value.COSObject.IsDirect = true;
            SetCryptFilterDictionary(COSName.DefaultCryptFilter, value);
        }
    }

    public virtual PDCryptFilterDictionary GetCryptFilterDictionary(COSName cryptFilterName) {
        var cfDict = this.dictionary.GetCOSDictionary(COSName.Cf);
        if (cfDict != null) {
            var cryptDict = cfDict.GetCOSDictionary(cryptFilterName);
            if (cryptDict != null) {
                return new PDCryptFilterDictionary(cryptDict);
            }
        }
        return null;
    }

    public virtual void SetCryptFilterDictionary(
        COSName cryptFilterName,
        PDCryptFilterDictionary cryptFilterDictionary
    ) {
        var cfDictionary = this.dictionary.GetCOSDictionary(COSName.Cf);
        if (cfDictionary == null) {
            cfDictionary = new COSDictionary();
            this.dictionary.SetItem(COSName.Cf, cfDictionary);
        }
        cfDictionary.IsDirect = true;
        cfDictionary.SetItem(cryptFilterName, cryptFilterDictionary.COSObject);
    }

    public virtual COSName StreamFilterName {
        get {
            var stmF = this.dictionary.GetCOSName(COSName.StmF);
            return stmF == null ? COSName.Identity : stmF;
        }
        set => this.dictionary.SetItem(COSName.StmF, value);
    }

    public virtual COSName StringFilterName {
        get {
            var strF = this.dictionary.GetCOSName(COSName.StrF);
            return strF == null ? COSName.Identity : strF;
        }
        set => this.dictionary.SetItem(COSName.StrF, value);
    }

    public virtual byte[] Perms {
        get => GetBytes(COSName.Perms);
        set => this.dictionary.SetItem(COSName.Perms, new COSString(value));
    }

    /// <summary>The bytes of a string as the file has them, or null if there is no such entry.</summary>
    internal byte[] GetBytes(COSName key) => this.dictionary.GetDictionaryObject(key) switch {
        null => null,
        COSString value => value.GetBytes(),
        _ => throw new IOException($"/Encrypt/{key.Value} entry is not a string"),
    };

    /// <summary>
    /// The bytes of a string that decryption cannot do without. The properties fill up a short
    /// one with zeros.
    /// </summary>
    internal byte[] GetRequiredBytes(COSName key, int minimumLength) {
        var bytes = GetBytes(key);
        if (bytes == null) {
            throw new IOException($"/Encrypt/{key.Value} entry is missing");
        }
        if (bytes.Length < minimumLength) {
            throw new IOException(
                $"/Encrypt/{key.Value} entry has {bytes.Length} bytes instead of {minimumLength}"
            );
        }
        return bytes;
    }

    public virtual void RemoveV45filters() {
        this.dictionary.SetItem(COSName.Cf, (COSBase)null);
        this.dictionary.SetItem(COSName.StmF, (COSBase)null);
        this.dictionary.SetItem(COSName.StrF, (COSBase)null);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
