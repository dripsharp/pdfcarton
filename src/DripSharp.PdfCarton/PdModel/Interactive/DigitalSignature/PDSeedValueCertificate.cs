// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/PDSeedValueCertificate.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;

public class PDSeedValueCertificate : ICOSObjectable {
    public const int FlagSubject = 1;

    public const int FlagIssuer = 1 << 1;

    public const int FlagOid = 1 << 2;

    public const int FlagSubjectDn = 1 << 3;

    public const int FlagKeyUsage = 1 << 5;

    public const int FlagUrl = 1 << 6;

    readonly COSDictionary dictionary = null;

    public PDSeedValueCertificate() {
        this.dictionary = new COSDictionary();
        this.dictionary.SetItem(COSName.Type, COSName.SvCert);
        this.dictionary.IsDirect = true;
    }

    public PDSeedValueCertificate(COSDictionary dict) {
        this.dictionary = dict;
        this.dictionary.IsDirect = true;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual bool IsSubjectRequired {
        get => this.dictionary.GetFlag(COSName.Ff, FlagSubject);
        set => this.dictionary.SetFlag(COSName.Ff, FlagSubject, value);
    }

    public virtual bool IsIssuerRequired {
        get => this.dictionary.GetFlag(COSName.Ff, FlagIssuer);
        set => this.dictionary.SetFlag(COSName.Ff, FlagIssuer, value);
    }

    public virtual bool IsOIDRequired {
        get => this.dictionary.GetFlag(COSName.Ff, FlagOid);
        set => this.dictionary.SetFlag(COSName.Ff, FlagOid, value);
    }

    public virtual bool IsSubjectDNRequired {
        get => this.dictionary.GetFlag(COSName.Ff, FlagSubjectDn);
        set => this.dictionary.SetFlag(COSName.Ff, FlagSubjectDn, value);
    }

    public virtual bool IsKeyUsageRequired {
        get => this.dictionary.GetFlag(COSName.Ff, FlagKeyUsage);
        set => this.dictionary.SetFlag(COSName.Ff, FlagKeyUsage, value);
    }

    public virtual bool IsURLRequired {
        get => this.dictionary.GetFlag(COSName.Ff, FlagUrl);
        set => this.dictionary.SetFlag(COSName.Ff, FlagUrl, value);
    }

    public virtual IList<byte[]> Subject {
        get {
            var array = this.dictionary.GetCOSArray(COSName.Subject);
            return array != null ? GetListOfByteArraysFromCOSArray(array) : (IList<byte[]>)null;
        }
        set => this.dictionary.SetItem(COSName.Subject, ConvertListOfByteArraysToCOSArray(value));
    }

    public virtual void AddSubject(byte[] subject) {
        var array = this.dictionary.GetCOSArray(COSName.Subject);
        if (array == null) {
            array = new COSArray();
        }
        array.Add(new COSString(subject));
        this.dictionary.SetItem(COSName.Subject, array);
    }

    public virtual void RemoveSubject(byte[] subject) {
        var array = this.dictionary.GetCOSArray(COSName.Subject);
        if (array != null) {
            array.Remove(new COSString(subject));
        }
    }

    public virtual IList<IDictionary<string, string>> SubjectDN {
        get {
            var cosArray = this.dictionary.GetCOSArray(COSName.SubjectDn);
            if (cosArray != null) {
                var subjectDNList = cosArray.ToList();
                IList<IDictionary<string, string>> result = new List<IDictionary<string, string>>();
                foreach (var subjectDNItem in subjectDNList) {
                    if (subjectDNItem is COSDictionary) {
                        var subjectDNItemDict = (COSDictionary)subjectDNItem;
                        IDictionary<string, string> subjectDNMap =
                            JavaCompat.NewJavaDictionary<string, string>();
                        foreach (var key in subjectDNItemDict.KeySet()) {
                            subjectDNMap[key.Value] = subjectDNItemDict.GetString(key);
                        }
                        result.Add(subjectDNMap);
                    }
                }
                return result;
            }
            return null;
        }
        set {
            IList<COSDictionary> subjectDNDict = new List<COSDictionary>();
            foreach (var subjectDNItem in value) {
                var dict = new COSDictionary();
                JavaCompat.ForEach(
                    subjectDNItem,
                    (key, item) => dict.SetItem(key, new COSString(item))
                );
                subjectDNDict.Add(dict);
            }
            this.dictionary.SetItem(COSName.SubjectDn, new COSArray(subjectDNDict));
        }
    }

    public virtual IList<string> KeyUsage {
        get {
            var array = this.dictionary.GetCOSArray(COSName.KeyUsage);
            if (array != null) {
                IList<string> keyUsageExtensions = new List<string>();
                foreach (var item in array) {
                    if (item is COSString) {
                        keyUsageExtensions.Add(((COSString)item).String);
                    }
                }
                return keyUsageExtensions;
            }
            return null;
        }
        set => this.dictionary.SetItem(COSName.KeyUsage, COSArray.OfCOSStrings(value));
    }

    public virtual void AddKeyUsage(string keyUsageExtension) {
        string allowedChars = "01X";
        for (int c = 0; c < keyUsageExtension.Length; c++) {
            if (JavaCompat.StringIndexOf(allowedChars, (int)keyUsageExtension[c]) == -1) {
                throw new ArgumentException("characters can only be 0, 1, X");
            }
        }
        var array = this.dictionary.GetCOSArray(COSName.KeyUsage);
        if (array == null) {
            array = new COSArray();
        }
        array.Add(new COSString(keyUsageExtension));
        this.dictionary.SetItem(COSName.KeyUsage, array);
    }

    public virtual void AddKeyUsage(
        char digitalSignature,
        char nonRepudiation,
        char keyEncipherment,
        char dataEncipherment,
        char keyAgreement,
        char keyCertSign,
        char cRLSign,
        char encipherOnly,
        char decipherOnly
    ) {
        var builder = new StringBuilder();
        builder.Append(digitalSignature);
        builder.Append(nonRepudiation);
        builder.Append(keyEncipherment);
        builder.Append(dataEncipherment);
        builder.Append(keyAgreement);
        builder.Append(keyCertSign);
        builder.Append(cRLSign);
        builder.Append(encipherOnly);
        builder.Append(decipherOnly);
        AddKeyUsage(builder.ToString());
    }

    public virtual void RemoveKeyUsage(string keyUsageExtension) {
        var array = this.dictionary.GetCOSArray(COSName.KeyUsage);
        if (array != null) {
            array.Remove(new COSString(keyUsageExtension));
        }
    }

    public virtual IList<byte[]> Issuer {
        get {
            var array = this.dictionary.GetCOSArray(COSName.Issuer);
            return array != null ? GetListOfByteArraysFromCOSArray(array) : (IList<byte[]>)null;
        }
        set => this.dictionary.SetItem(COSName.Issuer, ConvertListOfByteArraysToCOSArray(value));
    }

    public virtual void AddIssuer(byte[] issuer) {
        var array = this.dictionary.GetCOSArray(COSName.Issuer);
        if (array == null) {
            array = new COSArray();
        }
        array.Add(new COSString(issuer));
        this.dictionary.SetItem(COSName.Issuer, array);
    }

    public virtual void RemoveIssuer(byte[] issuer) {
        var array = this.dictionary.GetCOSArray(COSName.Issuer);
        if (array != null) {
            array.Remove(new COSString(issuer));
        }
    }

    public virtual IList<byte[]> OID {
        get {
            var array = this.dictionary.GetCOSArray(COSName.Oid);
            return array != null ? GetListOfByteArraysFromCOSArray(array) : (IList<byte[]>)null;
        }
        set => this.dictionary.SetItem(COSName.Oid, ConvertListOfByteArraysToCOSArray(value));
    }

    public virtual void AddOID(byte[] oid) {
        var array = this.dictionary.GetCOSArray(COSName.Oid);
        if (array == null) {
            array = new COSArray();
        }
        array.Add(new COSString(oid));
        this.dictionary.SetItem(COSName.Oid, array);
    }

    public virtual void RemoveOID(byte[] oid) {
        var array = this.dictionary.GetCOSArray(COSName.Oid);
        if (array != null) {
            array.Remove(new COSString(oid));
        }
    }

    public virtual string URL {
        get => this.dictionary.GetString(COSName.Url);
        set => this.dictionary.SetString(COSName.Url, value);
    }

    public virtual string URLType {
        get => this.dictionary.GetNameAsString(COSName.UrlType);
        set => this.dictionary.SetName(COSName.UrlType, value);
    }

    static IList<byte[]> GetListOfByteArraysFromCOSArray(COSArray array) {
        IList<byte[]> result = new List<byte[]>();
        foreach (var item in array) {
            if (item is COSString) {
                result.Add(((COSString)item).GetBytes());
            }
        }
        return result;
    }

    static COSArray ConvertListOfByteArraysToCOSArray(IList<byte[]> strings) {
        var array = new COSArray();
        JavaCompat.ForEach(strings, (s) => array.Add(new COSString(s)));
        return array;
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
