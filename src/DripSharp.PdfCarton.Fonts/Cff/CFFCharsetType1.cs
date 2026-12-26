// Mechanically translated from: org/apache/fontbox/cff/CFFCharsetType1.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class CFFCharsetType1 : ICFFCharset {
    const string EXCEPTION_MESSAGE = "Not a CIDFont";

    readonly IDictionary<int, int> sidOrCidToGid = JavaCompat.NewJavaDictionary<int, int>(250);

    readonly IDictionary<int, int> gidToSid = JavaCompat.NewJavaDictionary<int, int>(250);

    readonly IDictionary<string, int> nameToSid = JavaCompat.NewJavaDictionary<string, int>(250);

    readonly IDictionary<int, string> gidToName = JavaCompat.NewJavaDictionary<int, string>(250);

    public virtual bool IsCIDFont => false;

    public virtual void AddSID(int gid, int sid, string name) {
        this.sidOrCidToGid[sid] = gid;
        this.gidToSid[gid] = sid;
        this.nameToSid[name] = sid;
        this.gidToName[gid] = name;
    }

    public virtual void AddCID(int gid, int cid) {
        throw new InvalidOperationException(EXCEPTION_MESSAGE);
    }

    public virtual int GetSIDForGID(int gid) {
        var sid = JavaCompat.MapGetNullable(this.gidToSid, gid);
        if (sid == null) {
            return 0;
        }
        return JavaCompat.UnboxObject<int>(sid);
    }

    public virtual int GetGIDForSID(int sid) {
        var gid = JavaCompat.MapGetNullable(this.sidOrCidToGid, sid);
        if (gid == null) {
            return 0;
        }
        return JavaCompat.UnboxObject<int>(gid);
    }

    public virtual int GetGIDForCID(int cid) {
        throw new InvalidOperationException(EXCEPTION_MESSAGE);
    }

    public virtual int GetSID(string name) {
        var sid = JavaCompat.MapGetNullable(this.nameToSid, name);
        if (sid == null) {
            return 0;
        }
        return JavaCompat.UnboxObject<int>(sid);
    }

    public virtual string GetNameForGID(int gid) {
        return JavaCompat.MapGet(this.gidToName, gid);
    }

    public virtual int GetCIDForGID(int gid) {
        throw new InvalidOperationException(EXCEPTION_MESSAGE);
    }

    internal CFFCharsetType1() { }
}
