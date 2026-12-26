// Mechanically translated from: org/apache/fontbox/cff/CFFCharsetCID.java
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

class CFFCharsetCID : ICFFCharset {
    const string EXCEPTION_MESSAGE = "Not a Type 1-equivalent font";

    readonly IDictionary<int, int> sidOrCidToGid = JavaCompat.NewJavaDictionary<int, int>(250);

    readonly IDictionary<int, int> gidToCid = JavaCompat.NewJavaDictionary<int, int>();

    public virtual bool IsCIDFont => true;

    public virtual void AddSID(int gid, int sid, string name) {
        throw new InvalidOperationException(EXCEPTION_MESSAGE);
    }

    public virtual void AddCID(int gid, int cid) {
        this.sidOrCidToGid[cid] = gid;
        this.gidToCid[gid] = cid;
    }

    public virtual int GetSIDForGID(int sid) {
        throw new InvalidOperationException(EXCEPTION_MESSAGE);
    }

    public virtual int GetGIDForSID(int sid) {
        throw new InvalidOperationException(EXCEPTION_MESSAGE);
    }

    public virtual int GetGIDForCID(int cid) {
        var gid = JavaCompat.MapGetNullable(this.sidOrCidToGid, cid);
        if (gid == null) {
            return 0;
        }
        return JavaCompat.UnboxObject<int>(gid);
    }

    public virtual int GetSID(string name) {
        throw new InvalidOperationException(EXCEPTION_MESSAGE);
    }

    public virtual string GetNameForGID(int gid) {
        throw new InvalidOperationException(EXCEPTION_MESSAGE);
    }

    public virtual int GetCIDForGID(int gid) {
        var cid = JavaCompat.MapGetNullable(this.gidToCid, gid);
        if (cid != null) {
            return JavaCompat.UnboxObject<int>(cid);
        }
        return 0;
    }
}
