// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/PDSeedValue.java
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

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;

public class PDSeedValue : ICOSObjectable {
    static readonly IList<string> allowedDigestNames = JavaCompat.AsList(
        COSName.DigestSha1.Value,
        COSName.DigestSha256.Value,
        COSName.DigestSha384.Value,
        COSName.DigestSha512.Value,
        COSName.DigestRipemd160.Value
    );

    public const int FlagFilter = 1;

    public const int FlagSubfilter = 1 << 1;

    public const int FlagV = 1 << 2;

    public const int FlagReason = 1 << 3;

    public const int FlagLegalAttestation = 1 << 4;

    public const int FlagAddRevInfo = 1 << 5;

    public const int FlagDigestMethod = 1 << 6;

    readonly COSDictionary dictionary = null;

    public PDSeedValue() {
        this.dictionary = new COSDictionary();
        this.dictionary.SetItem(COSName.Type, COSName.Sv);
        this.dictionary.IsDirect = true;
    }

    public PDSeedValue(COSDictionary dict) {
        this.dictionary = dict;
        this.dictionary.IsDirect = true;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual bool IsFilterRequired {
        get => COSObject.GetFlag(COSName.Ff, FlagFilter);
        set => COSObject.SetFlag(COSName.Ff, FlagFilter, value);
    }

    public virtual bool IsSubFilterRequired {
        get => COSObject.GetFlag(COSName.Ff, FlagSubfilter);
        set => COSObject.SetFlag(COSName.Ff, FlagSubfilter, value);
    }

    public virtual bool IsDigestMethodRequired {
        get => COSObject.GetFlag(COSName.Ff, FlagDigestMethod);
        set => COSObject.SetFlag(COSName.Ff, FlagDigestMethod, value);
    }

    public virtual bool IsVRequired {
        get => COSObject.GetFlag(COSName.Ff, FlagV);
        set => COSObject.SetFlag(COSName.Ff, FlagV, value);
    }

    public virtual bool IsReasonRequired {
        get => COSObject.GetFlag(COSName.Ff, FlagReason);
        set => COSObject.SetFlag(COSName.Ff, FlagReason, value);
    }

    public virtual bool IsLegalAttestationRequired {
        get => COSObject.GetFlag(COSName.Ff, FlagLegalAttestation);
        set => COSObject.SetFlag(COSName.Ff, FlagLegalAttestation, value);
    }

    public virtual bool IsAddRevInfoRequired {
        get => COSObject.GetFlag(COSName.Ff, FlagAddRevInfo);
        set => COSObject.SetFlag(COSName.Ff, FlagAddRevInfo, value);
    }

    public virtual string Filter => this.dictionary.GetNameAsString(COSName.Filter);

    public virtual void SetFilter(COSName filter) {
        this.dictionary.SetItem(COSName.Filter, filter);
    }

    public virtual IList<string> SubFilter {
        get {
            var fields = this.dictionary.GetCOSArray(COSName.SubFilter);
            return fields != null ? fields.ToCOSNameStringList() : Array.Empty<string>();
        }
        set => this.dictionary.SetItem(COSName.SubFilter, COSArray.OfCOSNames(value));
    }

    public virtual IList<string> DigestMethod {
        get {
            var fields = this.dictionary.GetCOSArray(COSName.DigestMethod);
            return fields != null ? fields.ToCOSNameStringList() : Array.Empty<string>();
        }
        set {
            foreach (var digestName in value) {
                if (!allowedDigestNames.Contains(digestName)) {
                    throw new ArgumentException($"Specified digest {digestName} isn't allowed.");
                }
            }
            this.dictionary.SetItem(COSName.DigestMethod, COSArray.OfCOSNames(value));
        }
    }

    public virtual float V {
        get => this.dictionary.GetFloat(COSName.V);
        set => this.dictionary.SetFloat(COSName.V, value);
    }

    public virtual IList<string> Reasons {
        get {
            var fields = this.dictionary.GetCOSArray(COSName.Reasons);
            return fields != null ? fields.ToCOSNameStringList() : Array.Empty<string>();
        }
        set => this.dictionary.SetItem(COSName.Reasons, COSArray.OfCOSStrings(value));
    }

    public virtual PDSeedValueMDP MDP {
        get {
            var dict = this.dictionary.GetCOSDictionary(COSName.Mdp);
            return dict != null ? new PDSeedValueMDP(dict) : (PDSeedValueMDP)null;
        }
    }

    public virtual void SetMPD(PDSeedValueMDP mdp) {
        if (mdp != null) {
            this.dictionary.SetItem(COSName.Mdp, mdp.COSObject);
        }
    }

    public virtual PDSeedValueCertificate SeedValueCertificate {
        get {
            var certificate = this.dictionary.GetCOSDictionary(COSName.Cert);
            return certificate != null
                ? new PDSeedValueCertificate(certificate)
                : (PDSeedValueCertificate)null;
        }
        set => this.dictionary.SetItem(COSName.Cert, value);
    }

    public virtual PDSeedValueTimeStamp TimeStamp {
        get {
            var dict = this.dictionary.GetCOSDictionary(COSName.TimeStamp);
            return dict != null ? new PDSeedValueTimeStamp(dict) : (PDSeedValueTimeStamp)null;
        }
        set {
            if (value != null) {
                this.dictionary.SetItem(COSName.TimeStamp, value.COSObject);
            }
        }
    }

    public virtual IList<string> LegalAttestation {
        get {
            var fields = this.dictionary.GetCOSArray(COSName.LegalAttestation);
            return fields != null ? fields.ToCOSNameStringList() : Array.Empty<string>();
        }
        set => this.dictionary.SetItem(COSName.LegalAttestation, COSArray.OfCOSStrings(value));
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
