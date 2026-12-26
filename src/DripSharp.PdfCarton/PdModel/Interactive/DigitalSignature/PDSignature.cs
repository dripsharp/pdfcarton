// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/PDSignature.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;

public class PDSignature : ICOSObjectable {
    readonly COSDictionary dictionary = null;

    public static readonly COSName FilterAdobePpklite = COSName.AdobePpklite;

    public static readonly COSName FilterEntrustPpkef = COSName.EntrustPpkef;

    public static readonly COSName FilterCiciSignit = COSName.CiciSignit;

    public static readonly COSName FilterVerisignPpkvs = COSName.VerisignPpkvs;

    public static readonly COSName SubfilterAdbeX509RsaSha1 = COSName.AdbeX509RsaSha1;

    public static readonly COSName SubfilterAdbePkcs7Detached = COSName.AdbePkcs7Detached;

    public static readonly COSName SubfilterEtsiCadesDetached = COSName.GetPDFName("ETSI.CAdES.detached");

    public static readonly COSName SubfilterAdbePkcs7Sha1 = COSName.AdbePkcs7Sha1;

    public PDSignature() {
        this.dictionary = new COSDictionary();
        this.dictionary.SetItem(COSName.Type, COSName.Sig);
    }

    public PDSignature(COSDictionary dict) {
        this.dictionary = dict;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual void SetType(COSName type) {
        this.dictionary.SetItem(COSName.Type, type);
    }

    public virtual void SetFilter(COSName filter) {
        this.dictionary.SetItem(COSName.Filter, filter);
    }

    public virtual void SetSubFilter(COSName subfilter) {
        this.dictionary.SetItem(COSName.SubFilter, subfilter);
    }

    public virtual string Filter => this.dictionary.GetNameAsString(COSName.Filter);

    public virtual string SubFilter => this.dictionary.GetNameAsString(COSName.SubFilter);

    public virtual string Name {
        get => this.dictionary.GetString(COSName.Name);
        set => this.dictionary.SetString(COSName.Name, value);
    }

    public virtual string Location {
        get => this.dictionary.GetString(COSName.Location);
        set => this.dictionary.SetString(COSName.Location, value);
    }

    public virtual string Reason {
        get => this.dictionary.GetString(COSName.Reason);
        set => this.dictionary.SetString(COSName.Reason, value);
    }

    public virtual string ContactInfo {
        get => this.dictionary.GetString(COSName.ContactInfo);
        set => this.dictionary.SetString(COSName.ContactInfo, value);
    }

    public virtual DateTimeOffset? SignDate {
        get => this.dictionary.GetDate(COSName.M);
        set => this.dictionary.SetDate(COSName.M, value);
    }

    public virtual int[] ByteRange {
        get {
            var byteRange = this.dictionary.GetCOSArray(COSName.Byterange);
            if (byteRange == null) {
                return new int[0];
            }
            var ary = new int[byteRange.Count];
            for (int i = 0; i < ary.Length; ++i) {
                ary[i] = byteRange.GetInt(i);
            }
            return ary;
        }
        set {
            if (value.Length != 4) {
                return;
            }
            var ary = new COSArray();
            foreach (var i in value) {
                ary.Add(COSInteger.Get(i));
            }
            this.dictionary.SetItem(COSName.Byterange, ary);
            ary.IsDirect = true;
        }
    }

    public virtual byte[] Contents {
        get {
            var @base = this.dictionary.GetDictionaryObject(COSName.Contents);
            if (@base is COSString) {
                return ((COSString)@base).GetBytes();
            }
            return new byte[0];
        }
        set {
            var @string = new COSString(value, true);
            this.dictionary.SetItem(COSName.Contents, @string);
        }
    }

    public virtual byte[] GetContents(Stream pdfFile) {
        var byteRange = ByteRange;
        var begin = byteRange[0] + byteRange[1] + 1;
        var len = byteRange[2] - begin;
        return GetConvertedContents(new COSFilterInputStream(pdfFile, new int[] { begin, len }));
    }

    public virtual byte[] GetContents(byte[] pdfFile) {
        var byteRange = ByteRange;
        var begin = byteRange[0] + byteRange[1] + 1;
        var len = byteRange[2] - begin - 1;
        return GetConvertedContents(JavaCompat.NewMemoryStream(pdfFile, begin, len));
    }

    byte[] GetConvertedContents(Stream @is) {
        var baos = new JavaByteArrayOutputStream(1024);
        var buffer = new byte[1024];
        int readLen;
        while ((readLen = JavaCompat.InputStreamRead(@is, buffer)) != -1) {
            var writeLen = readLen;
            int start = 0;
            if (buffer[0] == 60 || buffer[0] == 40) {
                ++start;
                --writeLen;
            }
            if (buffer[readLen - 1] == 62 || buffer[readLen - 1] == 41) {
                --writeLen;
            }
            baos.Write(buffer, start, writeLen);
        }
        @is.Dispose();
        return COSString
            .ParseHex(
                JavaCompat.MemoryStreamToString(
                    baos,
                    JavaCompat.CharsetName(JavaStandardCharsets.ISO88591)
                )
            )
            .GetBytes();
    }

    public virtual byte[] GetSignedContent(Stream pdfFile) {
        using (var fis = new COSFilterInputStream(pdfFile, ByteRange)) {
            return fis.ToByteArray();
        }
    }

    public virtual byte[] GetSignedContent(byte[] pdfFile) {
        using (var fis = new COSFilterInputStream(pdfFile, ByteRange)) {
            return fis.ToByteArray();
        }
    }

    public virtual PDPropBuild PropBuild {
        get {
            PDPropBuild propBuild = null;
            var propBuildDic = this.dictionary.GetCOSDictionary(COSName.PropBuild);
            if (propBuildDic != null) {
                propBuild = new PDPropBuild(propBuildDic);
            }
            return propBuild;
        }
        set => this.dictionary.SetItem(COSName.PropBuild, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
