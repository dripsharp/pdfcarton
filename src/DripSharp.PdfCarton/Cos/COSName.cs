// Mechanically translated from: org/apache/pdfbox/cos/COSName.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cos;

public sealed class COSName : COSBase, IComparable<COSName>, IJavaSeededKey {
    // The names of files, by the first bits of their hash. More than one, so that threads seldom wait.
    static readonly WeakNames[] fileNames;

    static readonly IDictionary<JavaByteBuffer, COSName> commonNameMap;

    public static readonly COSName A;

    public static readonly COSName Aa;

    public static readonly COSName AbsoluteColorimetric;

    public static readonly COSName Ac;

    public static readonly COSName AcroForm;

    public static readonly COSName ActualText;

    public static readonly COSName Adbe;

    public static readonly COSName AdbePkcs7Detached;

    public static readonly COSName AdbePkcs7Sha1;

    public static readonly COSName AdbeX509RsaSha1;

    public static readonly COSName AdobePpklite;

    public static readonly COSName Aesv2;

    public static readonly COSName Aesv3;

    public static readonly COSName Af;

    public static readonly COSName AfRelationship;

    public static readonly COSName After;

    public static readonly COSName AiMetaData;

    public static readonly COSName Ais;

    public static readonly COSName AllOff;

    public static readonly COSName AllOn;

    public static readonly COSName Alt;

    public static readonly COSName Alpha;

    public static readonly COSName Alternate;

    public static readonly COSName Annot;

    public static readonly COSName Annots;

    public static readonly COSName AntiAlias;

    public static readonly COSName AnyOff;

    public static readonly COSName AnyOn;

    public static readonly COSName Ap;

    public static readonly COSName ApRef;

    public static readonly COSName App;

    public static readonly COSName ArtBox;

    public static readonly COSName Artifact;

    public static readonly COSName As;

    public static readonly COSName Ascent;

    public static readonly COSName AsciiHexDecode;

    public static readonly COSName AsciiHexDecodeAbbreviation;

    public static readonly COSName Ascii85Decode;

    public static readonly COSName Ascii85DecodeAbbreviation;

    public static readonly COSName Attached;

    public static readonly COSName Author;

    public static readonly COSName AvgWidth;

    public static readonly COSName B;

    public static readonly COSName Background;

    public static readonly COSName BaseEncoding;

    public static readonly COSName BaseFont;

    public static readonly COSName BaseState;

    public static readonly COSName BaseVersion;

    public static readonly COSName Bbox;

    public static readonly COSName Bc;

    public static readonly COSName Be;

    public static readonly COSName Bead;

    public static readonly COSName Before;

    public static readonly COSName Bg;

    public static readonly COSName BitsPerComponent;

    public static readonly COSName BitsPerCoordinate;

    public static readonly COSName BitsPerFlag;

    public static readonly COSName BitsPerSample;

    public static readonly COSName Bl;

    public static readonly COSName BlackIs1;

    public static readonly COSName BlackPoint;

    public static readonly COSName BleedBox;

    public static readonly COSName Bm;

    public static readonly COSName Border;

    public static readonly COSName Bounds;

    public static readonly COSName Bpc;

    public static readonly COSName Bs;

    public static readonly COSName Btn;

    public static readonly COSName Byterange;

    public static readonly COSName C;

    public static readonly COSName C0;

    public static readonly COSName C1;

    public static readonly COSName Ca;

    public static readonly COSName CaNs;

    public static readonly COSName Calgray;

    public static readonly COSName Calrgb;

    public static readonly COSName Cap;

    public static readonly COSName CapHeight;

    public static readonly COSName Catalog;

    public static readonly COSName CcittfaxDecode;

    public static readonly COSName CcittfaxDecodeAbbreviation;

    public static readonly COSName CenterWindow;

    public static readonly COSName Cert;

    public static readonly COSName Certs;

    public static readonly COSName Cf;

    public static readonly COSName Cfm;

    public static readonly COSName Ch;

    public static readonly COSName CharProcs;

    public static readonly COSName CharSet;

    public static readonly COSName CheckSum;

    public static readonly COSName Ci;

    public static readonly COSName CiciSignit;

    public static readonly COSName CidFontType0;

    public static readonly COSName CidFontType2;

    public static readonly COSName CidToGidMap;

    public static readonly COSName CidSet;

    public static readonly COSName Cidsysteminfo;

    public static readonly COSName Cl;

    public static readonly COSName ClassMap;

    public static readonly COSName ClrF;

    public static readonly COSName ClrFf;

    public static readonly COSName Cmap;

    public static readonly COSName Cmapname;

    public static readonly COSName Cmyk;

    public static readonly COSName Co;

    public static readonly COSName Color;

    public static readonly COSName Collection;

    public static readonly COSName CollectionItem;

    public static readonly COSName CollectionField;

    public static readonly COSName CollectionSchema;

    public static readonly COSName CollectionSort;

    public static readonly COSName CollectionSubitem;

    public static readonly COSName ColorBurn;

    public static readonly COSName ColorDodge;

    public static readonly COSName Colorants;

    public static readonly COSName Colors;

    public static readonly COSName Colorspace;

    public static readonly COSName Columns;

    public static readonly COSName Compatible;

    public static readonly COSName Components;

    public static readonly COSName ContactInfo;

    public static readonly COSName Contents;

    public static readonly COSName Coords;

    public static readonly COSName Count;

    public static readonly COSName Cp;

    public static readonly COSName CreationDate;

    public static readonly COSName Creator;

    public static readonly COSName Crl;

    public static readonly COSName Crls;

    public static readonly COSName CropBox;

    public static readonly COSName Crypt;

    public static readonly COSName Cs;

    public static readonly COSName Cyx;

    public static readonly COSName D;

    public static readonly COSName Da;

    public static readonly COSName Darken;

    public static readonly COSName Date;

    public static readonly COSName DctDecode;

    public static readonly COSName DctDecodeAbbreviation;

    public static readonly COSName Decode;

    public static readonly COSName DecodeParms;

    public static readonly COSName Default;

    public static readonly COSName DefaultCmyk;

    public static readonly COSName DefaultCryptFilter;

    public static readonly COSName DefaultGray;

    public static readonly COSName DefaultRgb;

    public static readonly COSName Desc;

    public static readonly COSName DescendantFonts;

    public static readonly COSName Descent;

    public static readonly COSName Dest;

    public static readonly COSName DestOutputProfile;

    public static readonly COSName Dests;

    public static readonly COSName Devicecmyk;

    public static readonly COSName Devicegray;

    public static readonly COSName Devicen;

    public static readonly COSName Devicergb;

    public static readonly COSName Di;

    public static readonly COSName Difference;

    public static readonly COSName Differences;

    public static readonly COSName DigestMethod;

    public static readonly COSName DigestRipemd160;

    public static readonly COSName DigestSha1;

    public static readonly COSName DigestSha256;

    public static readonly COSName DigestSha384;

    public static readonly COSName DigestSha512;

    public static readonly COSName Direction;

    public static readonly COSName DisplayDocTitle;

    public static readonly COSName Dl;

    public static readonly COSName Dm;

    public static readonly COSName Doc;

    public static readonly COSName DocChecksum;

    public static readonly COSName DocTimeStamp;

    public static readonly COSName Docmdp;

    public static readonly COSName Document;

    public static readonly COSName Domain;

    public static readonly COSName Dos;

    public static readonly COSName Dp;

    public static readonly COSName Dr;

    public static readonly COSName Ds;

    public static readonly COSName Dss;

    public static readonly COSName Duplex;

    public static readonly COSName Dur;

    public static readonly COSName Dv;

    public static readonly COSName Dw;

    public static readonly COSName Dw2;

    public static readonly COSName E;

    public static readonly COSName EarlyChange;

    public static readonly COSName Ef;

    public static readonly COSName EmbeddedFdfs;

    public static readonly COSName EmbeddedFile;

    public static readonly COSName EmbeddedFiles;

    public static readonly COSName Empty;

    public static readonly COSName Encode;

    public static readonly COSName EncodedByteAlign;

    public static readonly COSName Encoding;

    public static readonly COSName Encoding90msRksjH;

    public static readonly COSName Encoding90msRksjV;

    public static readonly COSName EncodingEtenB5H;

    public static readonly COSName EncodingEtenB5V;

    public static readonly COSName Encrypt;

    public static readonly COSName EncryptMetaData;

    public static readonly COSName EncryptedPayload;

    public static readonly COSName EndOfLine;

    public static readonly COSName EntrustPpkef;

    public static readonly COSName Exclusion;

    public static readonly COSName Extensions;

    public static readonly COSName ExtensionLevel;

    public static readonly COSName ExData;

    public static readonly COSName Export;

    public static readonly COSName ExportState;

    public static readonly COSName ExtGState;

    public static readonly COSName Extend;

    public static readonly COSName Extends;

    public static readonly COSName F;

    public static readonly COSName FDecodeParms;

    public static readonly COSName FFilter;

    public static readonly COSName Fb;

    public static readonly COSName Fdf;

    public static readonly COSName Ff;

    public static readonly COSName Fields;

    public static readonly COSName Filespec;

    public static readonly COSName Filter;

    public static readonly COSName First;

    public static readonly COSName FirstChar;

    public static readonly COSName FitWindow;

    public static readonly COSName Fl;

    public static readonly COSName Flags;

    public static readonly COSName FlateDecode;

    public static readonly COSName FlateDecodeAbbreviation;

    public static readonly COSName Fo;

    public static readonly COSName Folders;

    public static readonly COSName Font;

    public static readonly COSName FontBbox;

    public static readonly COSName FontDesc;

    public static readonly COSName FontFamily;

    public static readonly COSName FontFile;

    public static readonly COSName FontFile2;

    public static readonly COSName FontFile3;

    public static readonly COSName FontMatrix;

    public static readonly COSName FontName;

    public static readonly COSName FontStretch;

    public static readonly COSName FontWeight;

    public static readonly COSName Form;

    public static readonly COSName Formtype;

    public static readonly COSName Frm;

    public static readonly COSName Fs;

    public static readonly COSName Ft;

    public static readonly COSName Function;

    public static readonly COSName FunctionType;

    public static readonly COSName Functions;

    public static readonly COSName G;

    public static readonly COSName Gamma;

    public static readonly COSName Group;

    public static readonly COSName GtsPdfa1;

    public static readonly COSName H;

    public static readonly COSName HardLight;

    public static readonly COSName Height;

    public static readonly COSName Helv;

    public static readonly COSName HideMenubar;

    public static readonly COSName HideToolbar;

    public static readonly COSName HideWindowui;

    public static readonly COSName Hue;

    public static readonly COSName I;

    public static readonly COSName Ic;

    public static readonly COSName Iccbased;

    public static readonly COSName Id;

    public static readonly COSName IdTree;

    public static readonly COSName Identity;

    public static readonly COSName IdentityH;

    public static readonly COSName IdentityV;

    public static readonly COSName If;

    public static readonly COSName Illustrator;

    public static readonly COSName Im;

    public static readonly COSName Image;

    public static readonly COSName ImageMask;

    public static readonly COSName Index;

    public static readonly COSName Indexed;

    public static readonly COSName Info;

    public static readonly COSName Inklist;

    public static readonly COSName Intent;

    public static readonly COSName Interpolate;

    public static readonly COSName Irt;

    public static readonly COSName It;

    public static readonly COSName ItalicAngle;

    public static readonly COSName Issuer;

    public static readonly COSName Ix;

    public static readonly COSName JavaScript;

    public static readonly COSName Jbig2Decode;

    public static readonly COSName Jbig2Globals;

    public static readonly COSName JpxDecode;

    public static readonly COSName Js;

    public static readonly COSName K;

    public static readonly COSName Keywords;

    public static readonly COSName KeyUsage;

    public static readonly COSName Kids;

    public static readonly COSName L;

    public static readonly COSName Lab;

    public static readonly COSName Lang;

    public static readonly COSName Last;

    public static readonly COSName LastChar;

    public static readonly COSName LastModified;

    public static readonly COSName Lc;

    public static readonly COSName Le;

    public static readonly COSName Leading;

    public static readonly COSName LegalAttestation;

    public static readonly COSName Length;

    public static readonly COSName Length1;

    public static readonly COSName Length2;

    public static readonly COSName Length3;

    public static readonly COSName Lighten;

    public static readonly COSName Limits;

    public static readonly COSName Linearized;

    public static readonly COSName Link;

    public static readonly COSName Lj;

    public static readonly COSName Ll;

    public static readonly COSName Lle;

    public static readonly COSName Llo;

    public static readonly COSName Location;

    public static readonly COSName Luminosity;

    public static readonly COSName Lw;

    public static readonly COSName LzwDecode;

    public static readonly COSName LzwDecodeAbbreviation;

    public static readonly COSName M;

    public static readonly COSName Mac;

    public static readonly COSName MacExpertEncoding;

    public static readonly COSName MacRomanEncoding;

    public static readonly COSName MarkInfo;

    public static readonly COSName Mask;

    public static readonly COSName Matrix;

    public static readonly COSName Matte;

    public static readonly COSName MaxLen;

    public static readonly COSName MaxWidth;

    public static readonly COSName Mcid;

    public static readonly COSName Mcr;

    public static readonly COSName Mdp;

    public static readonly COSName MediaBox;

    public static readonly COSName Measure;

    public static readonly COSName Metadata;

    public static readonly COSName MissingWidth;

    public static readonly COSName Mix;

    public static readonly COSName Mk;

    public static readonly COSName Ml;

    public static readonly COSName MmType1;

    public static readonly COSName ModDate;

    public static readonly COSName Multiply;

    public static readonly COSName N;

    public static readonly COSName Name;

    public static readonly COSName Names;

    public static readonly COSName Navigator;

    public static readonly COSName NeedAppearances;

    public static readonly COSName NewWindow;

    public static readonly COSName Next;

    public static readonly COSName Nm;

    public static readonly COSName NonEfontNoWarn;

    public static readonly COSName NonFullScreenPageMode;

    public static readonly COSName None;

    public static readonly COSName Normal;

    public static readonly COSName Nums;

    public static readonly COSName O;

    public static readonly COSName Obj;

    public static readonly COSName Objr;

    public static readonly COSName ObjStm;

    public static readonly COSName Oc;

    public static readonly COSName Ocg;

    public static readonly COSName Ocgs;

    public static readonly COSName Ocmd;

    public static readonly COSName Ocproperties;

    public static readonly COSName Ocsp;

    public static readonly COSName Ocsps;

    public static readonly COSName Oe;

    public static readonly COSName Oid;

    public static readonly COSName OFF;

    public static readonly COSName Off;

    public static readonly COSName On;

    public static readonly COSName Op;

    public static readonly COSName OpNs;

    public static readonly COSName OpenAction;

    public static readonly COSName OpenType;

    public static readonly COSName Opm;

    public static readonly COSName Opt;

    public static readonly COSName Order;

    public static readonly COSName Ordering;

    public static readonly COSName Os;

    public static readonly COSName Outlines;

    public static readonly COSName OutputCondition;

    public static readonly COSName OutputConditionIdentifier;

    public static readonly COSName OutputIntent;

    public static readonly COSName OutputIntents;

    public static readonly COSName Overlay;

    public static readonly COSName P;

    public static readonly COSName Pa;

    public static readonly COSName Page;

    public static readonly COSName PageLabels;

    public static readonly COSName PageLayout;

    public static readonly COSName PageMode;

    public static readonly COSName Pages;

    public static readonly COSName PaintType;

    public static readonly COSName Panose;

    public static readonly COSName Params;

    public static readonly COSName Parent;

    public static readonly COSName ParentTree;

    public static readonly COSName ParentTreeNextKey;

    public static readonly COSName Part;

    public static readonly COSName Path;

    public static readonly COSName Pattern;

    public static readonly COSName PatternType;

    public static readonly COSName Pc;

    public static readonly COSName PdfDocEncoding;

    public static readonly COSName Perms;

    public static readonly COSName Perceptual;

    public static readonly COSName PieceInfo;

    public static readonly COSName Pg;

    public static readonly COSName Pi;

    public static readonly COSName Po;

    public static readonly COSName Popup;

    public static readonly COSName PreRelease;

    public static readonly COSName Predictor;

    public static readonly COSName Prev;

    public static readonly COSName Print;

    public static readonly COSName PrintArea;

    public static readonly COSName PrintClip;

    public static readonly COSName PrintScaling;

    public static readonly COSName PrintState;

    public static readonly COSName Private;

    public static readonly COSName ProcSet;

    public static readonly COSName Process;

    public static readonly COSName Producer;

    public static readonly COSName PropBuild;

    public static readonly COSName Properties;

    public static readonly COSName Ps;

    public static readonly COSName PubSec;

    public static readonly COSName Pv;

    public static readonly COSName Q;

    public static readonly COSName Quadpoints;

    public static readonly COSName R;

    public static readonly COSName Range;

    public static readonly COSName Rc;

    public static readonly COSName Rd;

    public static readonly COSName Reason;

    public static readonly COSName Reasons;

    public static readonly COSName Recipients;

    public static readonly COSName Rect;

    public static readonly COSName Reference;

    public static readonly COSName Registry;

    public static readonly COSName RegistryName;

    public static readonly COSName RelativeColorimetric;

    public static readonly COSName Rename;

    public static readonly COSName Repeat;

    public static readonly COSName ResFork;

    public static readonly COSName Resources;

    public static readonly COSName Rgb;

    public static readonly COSName Ri;

    public static readonly COSName RoleMap;

    public static readonly COSName Root;

    public static readonly COSName Rotate;

    public static readonly COSName Rows;

    public static readonly COSName Rt;

    public static readonly COSName RunLengthDecode;

    public static readonly COSName RunLengthDecodeAbbreviation;

    public static readonly COSName Rv;

    public static readonly COSName S;

    public static readonly COSName Sa;

    public static readonly COSName Saturation;

    public static readonly COSName Schema;

    public static readonly COSName Screen;

    public static readonly COSName Se;

    public static readonly COSName Separation;

    public static readonly COSName SetF;

    public static readonly COSName SetFf;

    public static readonly COSName Shading;

    public static readonly COSName ShadingType;

    public static readonly COSName Sig;

    public static readonly COSName SigFlags;

    public static readonly COSName SigRef;

    public static readonly COSName Size;

    public static readonly COSName Sm;

    public static readonly COSName Smask;

    public static readonly COSName SmaskInData;

    public static readonly COSName SoftLight;

    public static readonly COSName Sort;

    public static readonly COSName Sound;

    public static readonly COSName Split;

    public static readonly COSName Ss;

    public static readonly COSName St;

    public static readonly COSName StandardEncoding;

    public static readonly COSName State;

    public static readonly COSName StateModel;

    public static readonly COSName Status;

    public static readonly COSName StdCf;

    public static readonly COSName StemH;

    public static readonly COSName StemV;

    public static readonly COSName StmF;

    public static readonly COSName StrF;

    public static readonly COSName StructElem;

    public static readonly COSName StructParent;

    public static readonly COSName StructParents;

    public static readonly COSName StructTreeRoot;

    public static readonly COSName Style;

    public static readonly COSName SubFilter;

    public static readonly COSName Subj;

    public static readonly COSName Subject;

    public static readonly COSName SubjectDn;

    public static readonly COSName Subtype;

    public static readonly COSName Supplement;

    public static readonly COSName Sv;

    public static readonly COSName SvCert;

    public static readonly COSName Sw;

    public static readonly COSName Sy;

    public static readonly COSName Synchronous;

    public static readonly COSName T;

    public static readonly COSName Target;

    public static readonly COSName Templates;

    public static readonly COSName Thread;

    public static readonly COSName Threads;

    public static readonly COSName ThreeDd;

    public static readonly COSName Thumb;

    public static readonly COSName Ti;

    public static readonly COSName TilingType;

    public static readonly COSName TimeStamp;

    public static readonly COSName Title;

    public static readonly COSName Tk;

    public static readonly COSName Tm;

    public static readonly COSName ToUnicode;

    public static readonly COSName Tr;

    public static readonly COSName Tr2;

    public static readonly COSName Trapped;

    public static readonly COSName Trans;

    public static readonly COSName TransformMethod;

    public static readonly COSName TransformParams;

    public static readonly COSName Transparency;

    public static readonly COSName Tref;

    public static readonly COSName TrimBox;

    public static readonly COSName TrueType;

    public static readonly COSName TrustedMode;

    public static readonly COSName Tu;

    public static readonly COSName Tx;

    public static readonly COSName Type;

    public static readonly COSName Type0;

    public static readonly COSName Type1;

    public static readonly COSName Type3;

    public static readonly COSName U;

    public static readonly COSName Ue;

    public static readonly COSName Uf;

    public static readonly COSName Unchanged;

    public static readonly COSName Unix;

    public static readonly COSName Uri;

    public static readonly COSName Url;

    public static readonly COSName UrlType;

    public static readonly COSName Usage;

    public static readonly COSName UseCmap;

    public static readonly COSName UserUnit;

    public static readonly COSName V;

    public static readonly COSName Ve;

    public static readonly COSName VerisignPpkvs;

    public static readonly COSName Version;

    public static readonly COSName Vertices;

    public static readonly COSName VerticesPerRow;

    public static readonly COSName View;

    public static readonly COSName ViewArea;

    public static readonly COSName ViewClip;

    public static readonly COSName ViewState;

    public static readonly COSName ViewerPreferences;

    public static readonly COSName Volume;

    public static readonly COSName Vp;

    public static readonly COSName Vri;

    public static readonly COSName W;

    public static readonly COSName W2;

    public static readonly COSName Wc;

    public static readonly COSName WhitePoint;

    public static readonly COSName Widget;

    public static readonly COSName Width;

    public static readonly COSName Widths;

    public static readonly COSName Win;

    public static readonly COSName WinAnsiEncoding;

    public static readonly COSName Wmode;

    public static readonly COSName Wp;

    public static readonly COSName Ws;

    public static readonly COSName X;

    public static readonly COSName Xfa;

    public static readonly COSName XStep;

    public static readonly COSName Xheight;

    public static readonly COSName Xobject;

    public static readonly COSName Xref;

    public static readonly COSName XrefStm;

    public static readonly COSName Y;

    public static readonly COSName YStep;

    public static readonly COSName Yes;

    public static readonly COSName ZaDb;

    readonly byte[] nameBytes = null;

    readonly int hash;

    // Names of a file can have any hash code its author wants, but not this one.
    internal readonly int BucketHash;

    int IJavaSeededKey.SeededHash => this.BucketHash;

    string name;

    public static COSName GetPDFName(string aName) {
        return GetPDFName(JavaCompat.StringGetBytes(aName, JavaStandardCharsets.UTF8));
    }

    // The names parsed lately, each in the slot of its hash, so that a name seen before is
    // found without allocating. Any thread may read or replace a slot; names never change.
    static readonly COSName[] recentNames = new COSName[1024];

    internal static COSName GetPDFName(ReadOnlySpan<byte> bytes) {
        // As JavaCompat.ArrayHash of the signed bytes.
        int hash = 1;
        foreach (var b in bytes) {
            hash = 31 * hash + (sbyte)b;
        }
        ref COSName slot = ref recentNames[(int)((uint)hash * 2654435769u >> 22)];
        var recent = slot;
        if (recent != null && recent.hash == hash && recent.HasBytes(bytes)) {
            return recent;
        }
        var name = Find(bytes.ToArray());
        // The slots keep their names alive, so none may be large.
        if (bytes.Length <= 64) {
            slot = name;
        }
        return name;
    }

    public static COSName GetPDFName(byte[] bytes) {
        return bytes == null ? null : GetPDFName(new ReadOnlySpan<byte>(bytes));
    }

    static COSName Find(byte[] ownBytes) {
        var name = JavaCompat.MapGet(commonNameMap, JavaByteBuffer.wrap(ownBytes));
        if (name == null) {
            var bucketHash = SeededHash.Of(ownBytes);
            name = fileNames[(uint)bucketHash >> 27].GetOrAdd(ownBytes, bucketHash);
        }
        return name;
    }

    // Only for WeakNames and the names below, so that equal names are one object.
    internal COSName(byte[] ownBytes, int bucketHash) {
        this.nameBytes = ownBytes;
        this.hash = JavaCompat.ArrayHash(ownBytes);
        this.BucketHash = bucketHash;
    }

    COSName(byte[] ownBytes) : this(ownBytes, SeededHash.Of(ownBytes)) {
        commonNameMap[JavaByteBuffer.wrap(ownBytes)] = this;
    }

    COSName(string aName) : this(JavaCompat.StringGetBytes(aName, JavaStandardCharsets.UTF8)) { }

    internal bool HasBytes(ReadOnlySpan<byte> bytes) => bytes.SequenceEqual(this.nameBytes);

    public byte[] GetBytes() {
        return JavaCompat.CopyOf(this.nameBytes, this.nameBytes.Length);
    }

    public string Value => this.name ??= DecodeName();

    string DecodeName() {
        var utf8String = JavaCompat.NewString(this.nameBytes, JavaStandardCharsets.UTF8);
        if (JavaCompat.StringIndexOf(utf8String, (int)'\uFFFD') >= 0) {
            return JavaCompat.NewString(this.nameBytes, JavaStandardCharsets.ISO88591);
        }
        return utf8String;
    }

    public override string ToString() {
        return $"COSName{{{Value}}}";
    }

    public override bool Equals(object @object) {
        return ReferenceEquals(this, @object)
            || (@object is COSName
                && this.hash == ((COSName)@object).hash
                && JavaCompat.ArrayEquals(this.nameBytes, ((COSName)@object).nameBytes)
            );
    }

    public override int GetHashCode() {
        return this.hash;
    }

    public int CompareTo(COSName other) {
        if (other == null) {
            return 1;
        }
        if (this.nameBytes == other.nameBytes) {
            return 0;
        }
        if (this.nameBytes == null || other.nameBytes == null) {
            return this.nameBytes == null ? -1 : 1;
        }
        var len = Math.Min(this.nameBytes.Length, other.nameBytes.Length);
        for (int i = 0; i < len; i++) {
            var diff = JavaCompat.ToUnsignedInt(this.nameBytes[i])
                - JavaCompat.ToUnsignedInt(other.nameBytes[i]);
            if (diff != 0) {
                return diff;
            }
        }
        return this.nameBytes.Length - other.nameBytes.Length;
    }

    public bool IsEmpty => this.nameBytes.Length == 0;

    public override void Accept(ICOSVisitor visitor) {
        visitor.VisitFromName(this);
    }

    public void WritePDF(Stream output) {
        output.WriteByte((byte)(int)'/');
        var bytes = GetBytes();
        foreach (var b in bytes) {
            var current = (int)b;
            if ((current >= (int)'A' && current <= (int)'Z')
                || (current >= (int)'a' && current <= (int)'z')
                || (current >= (int)'0' && current <= (int)'9')
                || current == (int)'+'
                || current == (int)'-'
                || current == (int)'_'
                || current == (int)'@'
                || current == (int)'*'
                || current == (int)'$'
                || current == (int)';'
                || current == (int)'.'
            ) {
                output.WriteByte((byte)current);
            } else {
                output.WriteByte((byte)(int)'#');
                Hex.WriteHexByte(b, output);
            }
        }
    }

    /// <summary>
    /// Forgets the names parsed lately. There is no need to call this: they are few and short,
    /// and all other names of a file can be collected once nothing uses them.
    /// </summary>
    public static void ClearResources() {
        Array.Clear(recentNames, 0, recentNames.Length);
    }

    static COSName() {
        fileNames = new WeakNames[32];
        for (var i = 0; i < fileNames.Length; i++) {
            fileNames[i] = new WeakNames();
        }
        commonNameMap = JavaCompat.NewJavaDictionary<JavaByteBuffer, COSName>(768);
        A = new COSName("A");
        Aa = new COSName("AA");
        AbsoluteColorimetric = new COSName("AbsoluteColorimetric");
        Ac = new COSName("AC");
        AcroForm = new COSName("AcroForm");
        ActualText = new COSName("ActualText");
        Adbe = new COSName("ADBE");
        AdbePkcs7Detached = new COSName("adbe.pkcs7.detached");
        AdbePkcs7Sha1 = new COSName("adbe.pkcs7.sha1");
        AdbeX509RsaSha1 = new COSName("adbe.x509.rsa_sha1");
        AdobePpklite = new COSName("Adobe.PPKLite");
        Aesv2 = new COSName("AESV2");
        Aesv3 = new COSName("AESV3");
        Af = new COSName("AF");
        AfRelationship = new COSName("AFRelationship");
        After = new COSName("After");
        AiMetaData = new COSName("AIMetaData");
        Ais = new COSName("AIS");
        AllOff = new COSName("AllOff");
        AllOn = new COSName("AllOn");
        Alt = new COSName("Alt");
        Alpha = new COSName("Alpha");
        Alternate = new COSName("Alternate");
        Annot = new COSName("Annot");
        Annots = new COSName("Annots");
        AntiAlias = new COSName("AntiAlias");
        AnyOff = new COSName("AnyOff");
        AnyOn = new COSName("AnyOn");
        Ap = new COSName("AP");
        ApRef = new COSName("APRef");
        App = new COSName("App");
        ArtBox = new COSName("ArtBox");
        Artifact = new COSName("Artifact");
        As = new COSName("AS");
        Ascent = new COSName("Ascent");
        AsciiHexDecode = new COSName("ASCIIHexDecode");
        AsciiHexDecodeAbbreviation = new COSName("AHx");
        Ascii85Decode = new COSName("ASCII85Decode");
        Ascii85DecodeAbbreviation = new COSName("A85");
        Attached = new COSName("Attached");
        Author = new COSName("Author");
        AvgWidth = new COSName("AvgWidth");
        B = new COSName("B");
        Background = new COSName("Background");
        BaseEncoding = new COSName("BaseEncoding");
        BaseFont = new COSName("BaseFont");
        BaseState = new COSName("BaseState");
        BaseVersion = new COSName("BaseVersion");
        Bbox = new COSName("BBox");
        Bc = new COSName("BC");
        Be = new COSName("BE");
        Bead = new COSName("BEAD");
        Before = new COSName("Before");
        Bg = new COSName("BG");
        BitsPerComponent = new COSName("BitsPerComponent");
        BitsPerCoordinate = new COSName("BitsPerCoordinate");
        BitsPerFlag = new COSName("BitsPerFlag");
        BitsPerSample = new COSName("BitsPerSample");
        Bl = new COSName("Bl");
        BlackIs1 = new COSName("BlackIs1");
        BlackPoint = new COSName("BlackPoint");
        BleedBox = new COSName("BleedBox");
        Bm = new COSName("BM");
        Border = new COSName("Border");
        Bounds = new COSName("Bounds");
        Bpc = new COSName("BPC");
        Bs = new COSName("BS");
        Btn = new COSName("Btn");
        Byterange = new COSName("ByteRange");
        C = new COSName("C");
        C0 = new COSName("C0");
        C1 = new COSName("C1");
        Ca = new COSName("CA");
        CaNs = new COSName("ca");
        Calgray = new COSName("CalGray");
        Calrgb = new COSName("CalRGB");
        Cap = new COSName("Cap");
        CapHeight = new COSName("CapHeight");
        Catalog = new COSName("Catalog");
        CcittfaxDecode = new COSName("CCITTFaxDecode");
        CcittfaxDecodeAbbreviation = new COSName("CCF");
        CenterWindow = new COSName("CenterWindow");
        Cert = new COSName("Cert");
        Certs = new COSName("Certs");
        Cf = new COSName("CF");
        Cfm = new COSName("CFM");
        Ch = new COSName("Ch");
        CharProcs = new COSName("CharProcs");
        CharSet = new COSName("CharSet");
        CheckSum = new COSName("CheckSum");
        Ci = new COSName("CI");
        CiciSignit = new COSName("CICI.SignIt");
        CidFontType0 = new COSName("CIDFontType0");
        CidFontType2 = new COSName("CIDFontType2");
        CidToGidMap = new COSName("CIDToGIDMap");
        CidSet = new COSName("CIDSet");
        Cidsysteminfo = new COSName("CIDSystemInfo");
        Cl = new COSName("CL");
        ClassMap = new COSName("ClassMap");
        ClrF = new COSName("ClrF");
        ClrFf = new COSName("ClrFf");
        Cmap = new COSName("CMap");
        Cmapname = new COSName("CMapName");
        Cmyk = new COSName("CMYK");
        Co = new COSName("CO");
        Color = new COSName("Color");
        Collection = new COSName("Collection");
        CollectionItem = new COSName("CollectionItem");
        CollectionField = new COSName("CollectionField");
        CollectionSchema = new COSName("CollectionSchema");
        CollectionSort = new COSName("CollectionSort");
        CollectionSubitem = new COSName("CollectionSubitem");
        ColorBurn = new COSName("ColorBurn");
        ColorDodge = new COSName("ColorDodge");
        Colorants = new COSName("Colorants");
        Colors = new COSName("Colors");
        Colorspace = new COSName("ColorSpace");
        Columns = new COSName("Columns");
        Compatible = new COSName("Compatible");
        Components = new COSName("Components");
        ContactInfo = new COSName("ContactInfo");
        Contents = new COSName("Contents");
        Coords = new COSName("Coords");
        Count = new COSName("Count");
        Cp = new COSName("CP");
        CreationDate = new COSName("CreationDate");
        Creator = new COSName("Creator");
        Crl = new COSName("CRL");
        Crls = new COSName("CRLs");
        CropBox = new COSName("CropBox");
        Crypt = new COSName("Crypt");
        Cs = new COSName("CS");
        Cyx = new COSName("CYX");
        D = new COSName("D");
        Da = new COSName("DA");
        Darken = new COSName("Darken");
        Date = new COSName("Date");
        DctDecode = new COSName("DCTDecode");
        DctDecodeAbbreviation = new COSName("DCT");
        Decode = new COSName("Decode");
        DecodeParms = new COSName("DecodeParms");
        Default = new COSName("default");
        DefaultCmyk = new COSName("DefaultCMYK");
        DefaultCryptFilter = new COSName("DefaultCryptFilter");
        DefaultGray = new COSName("DefaultGray");
        DefaultRgb = new COSName("DefaultRGB");
        Desc = new COSName("Desc");
        DescendantFonts = new COSName("DescendantFonts");
        Descent = new COSName("Descent");
        Dest = new COSName("Dest");
        DestOutputProfile = new COSName("DestOutputProfile");
        Dests = new COSName("Dests");
        Devicecmyk = new COSName("DeviceCMYK");
        Devicegray = new COSName("DeviceGray");
        Devicen = new COSName("DeviceN");
        Devicergb = new COSName("DeviceRGB");
        Di = new COSName("Di");
        Difference = new COSName("Difference");
        Differences = new COSName("Differences");
        DigestMethod = new COSName("DigestMethod");
        DigestRipemd160 = new COSName("RIPEMD160");
        DigestSha1 = new COSName("SHA1");
        DigestSha256 = new COSName("SHA256");
        DigestSha384 = new COSName("SHA384");
        DigestSha512 = new COSName("SHA512");
        Direction = new COSName("Direction");
        DisplayDocTitle = new COSName("DisplayDocTitle");
        Dl = new COSName("DL");
        Dm = new COSName("Dm");
        Doc = new COSName("Doc");
        DocChecksum = new COSName("DocChecksum");
        DocTimeStamp = new COSName("DocTimeStamp");
        Docmdp = new COSName("DocMDP");
        Document = new COSName("Document");
        Domain = new COSName("Domain");
        Dos = new COSName("DOS");
        Dp = new COSName("DP");
        Dr = new COSName("DR");
        Ds = new COSName("DS");
        Dss = new COSName("DSS");
        Duplex = new COSName("Duplex");
        Dur = new COSName("Dur");
        Dv = new COSName("DV");
        Dw = new COSName("DW");
        Dw2 = new COSName("DW2");
        E = new COSName("E");
        EarlyChange = new COSName("EarlyChange");
        Ef = new COSName("EF");
        EmbeddedFdfs = new COSName("EmbeddedFDFs");
        EmbeddedFile = new COSName("EmbeddedFile");
        EmbeddedFiles = new COSName("EmbeddedFiles");
        Empty = new COSName("");
        Encode = new COSName("Encode");
        EncodedByteAlign = new COSName("EncodedByteAlign");
        Encoding = new COSName("Encoding");
        Encoding90msRksjH = new COSName("90ms-RKSJ-H");
        Encoding90msRksjV = new COSName("90ms-RKSJ-V");
        EncodingEtenB5H = new COSName("ETen-B5-H");
        EncodingEtenB5V = new COSName("ETen-B5-V");
        Encrypt = new COSName("Encrypt");
        EncryptMetaData = new COSName("EncryptMetadata");
        EncryptedPayload = new COSName("EncryptedPayload");
        EndOfLine = new COSName("EndOfLine");
        EntrustPpkef = new COSName("Entrust.PPKEF");
        Exclusion = new COSName("Exclusion");
        Extensions = new COSName("Extensions");
        ExtensionLevel = new COSName("ExtensionLevel");
        ExData = new COSName("ExData");
        Export = new COSName("Export");
        ExportState = new COSName("ExportState");
        ExtGState = new COSName("ExtGState");
        Extend = new COSName("Extend");
        Extends = new COSName("Extends");
        F = new COSName("F");
        FDecodeParms = new COSName("FDecodeParms");
        FFilter = new COSName("FFilter");
        Fb = new COSName("FB");
        Fdf = new COSName("FDF");
        Ff = new COSName("Ff");
        Fields = new COSName("Fields");
        Filespec = new COSName("Filespec");
        Filter = new COSName("Filter");
        First = new COSName("First");
        FirstChar = new COSName("FirstChar");
        FitWindow = new COSName("FitWindow");
        Fl = new COSName("FL");
        Flags = new COSName("Flags");
        FlateDecode = new COSName("FlateDecode");
        FlateDecodeAbbreviation = new COSName("Fl");
        Fo = new COSName("Fo");
        Folders = new COSName("Folders");
        Font = new COSName("Font");
        FontBbox = new COSName("FontBBox");
        FontDesc = new COSName("FontDescriptor");
        FontFamily = new COSName("FontFamily");
        FontFile = new COSName("FontFile");
        FontFile2 = new COSName("FontFile2");
        FontFile3 = new COSName("FontFile3");
        FontMatrix = new COSName("FontMatrix");
        FontName = new COSName("FontName");
        FontStretch = new COSName("FontStretch");
        FontWeight = new COSName("FontWeight");
        Form = new COSName("Form");
        Formtype = new COSName("FormType");
        Frm = new COSName("FRM");
        Fs = new COSName("FS");
        Ft = new COSName("FT");
        Function = new COSName("Function");
        FunctionType = new COSName("FunctionType");
        Functions = new COSName("Functions");
        G = new COSName("G");
        Gamma = new COSName("Gamma");
        Group = new COSName("Group");
        GtsPdfa1 = new COSName("GTS_PDFA1");
        H = new COSName("H");
        HardLight = new COSName("HardLight");
        Height = new COSName("Height");
        Helv = new COSName("Helv");
        HideMenubar = new COSName("HideMenubar");
        HideToolbar = new COSName("HideToolbar");
        HideWindowui = new COSName("HideWindowUI");
        Hue = new COSName("Hue");
        I = new COSName("I");
        Ic = new COSName("IC");
        Iccbased = new COSName("ICCBased");
        Id = new COSName("ID");
        IdTree = new COSName("IDTree");
        Identity = new COSName("Identity");
        IdentityH = new COSName("Identity-H");
        IdentityV = new COSName("Identity-V");
        If = new COSName("IF");
        Illustrator = new COSName("Illustrator");
        Im = new COSName("IM");
        Image = new COSName("Image");
        ImageMask = new COSName("ImageMask");
        Index = new COSName("Index");
        Indexed = new COSName("Indexed");
        Info = new COSName("Info");
        Inklist = new COSName("InkList");
        Intent = new COSName("Intent");
        Interpolate = new COSName("Interpolate");
        Irt = new COSName("IRT");
        It = new COSName("IT");
        ItalicAngle = new COSName("ItalicAngle");
        Issuer = new COSName("Issuer");
        Ix = new COSName("IX");
        JavaScript = new COSName("JavaScript");
        Jbig2Decode = new COSName("JBIG2Decode");
        Jbig2Globals = new COSName("JBIG2Globals");
        JpxDecode = new COSName("JPXDecode");
        Js = new COSName("JS");
        K = new COSName("K");
        Keywords = new COSName("Keywords");
        KeyUsage = new COSName("KeyUsage");
        Kids = new COSName("Kids");
        L = new COSName("L");
        Lab = new COSName("Lab");
        Lang = new COSName("Lang");
        Last = new COSName("Last");
        LastChar = new COSName("LastChar");
        LastModified = new COSName("LastModified");
        Lc = new COSName("LC");
        Le = new COSName("LE");
        Leading = new COSName("Leading");
        LegalAttestation = new COSName("LegalAttestation");
        Length = new COSName("Length");
        Length1 = new COSName("Length1");
        Length2 = new COSName("Length2");
        Length3 = new COSName("Length3");
        Lighten = new COSName("Lighten");
        Limits = new COSName("Limits");
        Linearized = new COSName("Linearized");
        Link = GetPDFName("Link");
        Lj = new COSName("LJ");
        Ll = new COSName("LL");
        Lle = new COSName("LLE");
        Llo = new COSName("LLO");
        Location = new COSName("Location");
        Luminosity = new COSName("Luminosity");
        Lw = new COSName("LW");
        LzwDecode = new COSName("LZWDecode");
        LzwDecodeAbbreviation = new COSName("LZW");
        M = new COSName("M");
        Mac = new COSName("Mac");
        MacExpertEncoding = new COSName("MacExpertEncoding");
        MacRomanEncoding = new COSName("MacRomanEncoding");
        MarkInfo = new COSName("MarkInfo");
        Mask = new COSName("Mask");
        Matrix = new COSName("Matrix");
        Matte = new COSName("Matte");
        MaxLen = new COSName("MaxLen");
        MaxWidth = new COSName("MaxWidth");
        Mcid = new COSName("MCID");
        Mcr = GetPDFName("MCR");
        Mdp = new COSName("MDP");
        MediaBox = new COSName("MediaBox");
        Measure = new COSName("Measure");
        Metadata = new COSName("Metadata");
        MissingWidth = new COSName("MissingWidth");
        Mix = new COSName("Mix");
        Mk = new COSName("MK");
        Ml = new COSName("ML");
        MmType1 = new COSName("MMType1");
        ModDate = new COSName("ModDate");
        Multiply = new COSName("Multiply");
        N = new COSName("N");
        Name = new COSName("Name");
        Names = new COSName("Names");
        Navigator = new COSName("Navigator");
        NeedAppearances = new COSName("NeedAppearances");
        NewWindow = new COSName("NewWindow");
        Next = new COSName("Next");
        Nm = new COSName("NM");
        NonEfontNoWarn = new COSName("NonEFontNoWarn");
        NonFullScreenPageMode = new COSName("NonFullScreenPageMode");
        None = new COSName("None");
        Normal = new COSName("Normal");
        Nums = new COSName("Nums");
        O = new COSName("O");
        Obj = new COSName("Obj");
        Objr = new COSName("OBJR");
        ObjStm = new COSName("ObjStm");
        Oc = new COSName("OC");
        Ocg = new COSName("OCG");
        Ocgs = new COSName("OCGs");
        Ocmd = new COSName("OCMD");
        Ocproperties = new COSName("OCProperties");
        Ocsp = new COSName("OCSP");
        Ocsps = new COSName("OCSPs");
        Oe = new COSName("OE");
        Oid = new COSName("OID");
        OFF = new COSName("OFF");
        Off = new COSName("Off");
        On = new COSName("ON");
        Op = new COSName("OP");
        OpNs = new COSName("op");
        OpenAction = new COSName("OpenAction");
        OpenType = new COSName("OpenType");
        Opm = new COSName("OPM");
        Opt = new COSName("Opt");
        Order = new COSName("Order");
        Ordering = new COSName("Ordering");
        Os = new COSName("OS");
        Outlines = new COSName("Outlines");
        OutputCondition = new COSName("OutputCondition");
        OutputConditionIdentifier = new COSName("OutputConditionIdentifier");
        OutputIntent = new COSName("OutputIntent");
        OutputIntents = new COSName("OutputIntents");
        Overlay = new COSName("Overlay");
        P = new COSName("P");
        Pa = new COSName("PA");
        Page = new COSName("Page");
        PageLabels = new COSName("PageLabels");
        PageLayout = new COSName("PageLayout");
        PageMode = new COSName("PageMode");
        Pages = new COSName("Pages");
        PaintType = new COSName("PaintType");
        Panose = new COSName("Panose");
        Params = new COSName("Params");
        Parent = new COSName("Parent");
        ParentTree = new COSName("ParentTree");
        ParentTreeNextKey = new COSName("ParentTreeNextKey");
        Part = new COSName("Part");
        Path = new COSName("Path");
        Pattern = new COSName("Pattern");
        PatternType = new COSName("PatternType");
        Pc = new COSName("PC");
        PdfDocEncoding = new COSName("PDFDocEncoding");
        Perms = new COSName("Perms");
        Perceptual = new COSName("Perceptual");
        PieceInfo = new COSName("PieceInfo");
        Pg = new COSName("Pg");
        Pi = new COSName("PI");
        Po = new COSName("PO");
        Popup = new COSName("Popup");
        PreRelease = new COSName("PreRelease");
        Predictor = new COSName("Predictor");
        Prev = new COSName("Prev");
        Print = new COSName("Print");
        PrintArea = new COSName("PrintArea");
        PrintClip = new COSName("PrintClip");
        PrintScaling = new COSName("PrintScaling");
        PrintState = new COSName("PrintState");
        Private = new COSName("Private");
        ProcSet = new COSName("ProcSet");
        Process = new COSName("Process");
        Producer = new COSName("Producer");
        PropBuild = new COSName("Prop_Build");
        Properties = new COSName("Properties");
        Ps = new COSName("PS");
        PubSec = new COSName("PubSec");
        Pv = new COSName("PV");
        Q = new COSName("Q");
        Quadpoints = new COSName("QuadPoints");
        R = new COSName("R");
        Range = new COSName("Range");
        Rc = new COSName("RC");
        Rd = new COSName("RD");
        Reason = new COSName("Reason");
        Reasons = new COSName("Reasons");
        Recipients = new COSName("Recipients");
        Rect = new COSName("Rect");
        Reference = new COSName("Reference");
        Registry = new COSName("Registry");
        RegistryName = new COSName("RegistryName");
        RelativeColorimetric = new COSName("RelativeColorimetric");
        Rename = new COSName("Rename");
        Repeat = new COSName("Repeat");
        ResFork = new COSName("ResFork");
        Resources = new COSName("Resources");
        Rgb = new COSName("RGB");
        Ri = new COSName("RI");
        RoleMap = new COSName("RoleMap");
        Root = new COSName("Root");
        Rotate = new COSName("Rotate");
        Rows = new COSName("Rows");
        Rt = new COSName("RT");
        RunLengthDecode = new COSName("RunLengthDecode");
        RunLengthDecodeAbbreviation = new COSName("RL");
        Rv = new COSName("RV");
        S = new COSName("S");
        Sa = new COSName("SA");
        Saturation = new COSName("Saturation");
        Schema = new COSName("Schema");
        Screen = new COSName("Screen");
        Se = new COSName("SE");
        Separation = new COSName("Separation");
        SetF = new COSName("SetF");
        SetFf = new COSName("SetFf");
        Shading = new COSName("Shading");
        ShadingType = new COSName("ShadingType");
        Sig = new COSName("Sig");
        SigFlags = new COSName("SigFlags");
        SigRef = new COSName("SigRef");
        Size = new COSName("Size");
        Sm = new COSName("SM");
        Smask = new COSName("SMask");
        SmaskInData = new COSName("SMaskInData");
        SoftLight = new COSName("SoftLight");
        Sort = new COSName("Sort");
        Sound = new COSName("Sound");
        Split = new COSName("Split");
        Ss = new COSName("SS");
        St = new COSName("St");
        StandardEncoding = new COSName("StandardEncoding");
        State = new COSName("State");
        StateModel = new COSName("StateModel");
        Status = new COSName("Status");
        StdCf = new COSName("StdCF");
        StemH = new COSName("StemH");
        StemV = new COSName("StemV");
        StmF = new COSName("StmF");
        StrF = new COSName("StrF");
        StructElem = new COSName("StructElem");
        StructParent = new COSName("StructParent");
        StructParents = new COSName("StructParents");
        StructTreeRoot = new COSName("StructTreeRoot");
        Style = new COSName("Style");
        SubFilter = new COSName("SubFilter");
        Subj = new COSName("Subj");
        Subject = new COSName("Subject");
        SubjectDn = new COSName("SubjectDN");
        Subtype = new COSName("Subtype");
        Supplement = new COSName("Supplement");
        Sv = new COSName("SV");
        SvCert = new COSName("SVCert");
        Sw = new COSName("SW");
        Sy = new COSName("Sy");
        Synchronous = new COSName("Synchronous");
        T = new COSName("T");
        Target = new COSName("Target");
        Templates = new COSName("Templates");
        Thread = new COSName("Thread");
        Threads = new COSName("Threads");
        ThreeDd = new COSName("3DD");
        Thumb = new COSName("Thumb");
        Ti = new COSName("TI");
        TilingType = new COSName("TilingType");
        TimeStamp = new COSName("TimeStamp");
        Title = new COSName("Title");
        Tk = new COSName("TK");
        Tm = new COSName("TM");
        ToUnicode = new COSName("ToUnicode");
        Tr = new COSName("TR");
        Tr2 = new COSName("TR2");
        Trapped = new COSName("Trapped");
        Trans = new COSName("Trans");
        TransformMethod = new COSName("TransformMethod");
        TransformParams = new COSName("TransformParams");
        Transparency = new COSName("Transparency");
        Tref = new COSName("TRef");
        TrimBox = new COSName("TrimBox");
        TrueType = new COSName("TrueType");
        TrustedMode = new COSName("TrustedMode");
        Tu = new COSName("TU");
        Tx = new COSName("Tx");
        Type = new COSName("Type");
        Type0 = new COSName("Type0");
        Type1 = new COSName("Type1");
        Type3 = new COSName("Type3");
        U = new COSName("U");
        Ue = new COSName("UE");
        Uf = new COSName("UF");
        Unchanged = new COSName("Unchanged");
        Unix = new COSName("Unix");
        Uri = new COSName("URI");
        Url = new COSName("URL");
        UrlType = new COSName("URLType");
        Usage = new COSName("Usage");
        UseCmap = new COSName("UseCMap");
        UserUnit = new COSName("UserUnit");
        V = new COSName("V");
        Ve = new COSName("VE");
        VerisignPpkvs = new COSName("VeriSign.PPKVS");
        Version = new COSName("Version");
        Vertices = new COSName("Vertices");
        VerticesPerRow = new COSName("VerticesPerRow");
        View = new COSName("View");
        ViewArea = new COSName("ViewArea");
        ViewClip = new COSName("ViewClip");
        ViewState = new COSName("ViewState");
        ViewerPreferences = new COSName("ViewerPreferences");
        Volume = new COSName("Volume");
        Vp = new COSName("VP");
        Vri = new COSName("VRI");
        W = new COSName("W");
        W2 = new COSName("W2");
        Wc = new COSName("WC");
        WhitePoint = new COSName("WhitePoint");
        Widget = new COSName("Widget");
        Width = new COSName("Width");
        Widths = new COSName("Widths");
        Win = new COSName("Win");
        WinAnsiEncoding = new COSName("WinAnsiEncoding");
        Wmode = new COSName("WMode");
        Wp = new COSName("WP");
        Ws = new COSName("WS");
        X = new COSName("X");
        Xfa = new COSName("XFA");
        XStep = new COSName("XStep");
        Xheight = new COSName("XHeight");
        Xobject = new COSName("XObject");
        Xref = new COSName("XRef");
        XrefStm = new COSName("XRefStm");
        Y = new COSName("Y");
        YStep = new COSName("YStep");
        Yes = new COSName("Yes");
        ZaDb = new COSName("ZaDb");
    }
}
