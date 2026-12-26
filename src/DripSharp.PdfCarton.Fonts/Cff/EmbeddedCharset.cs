// Mechanically translated from: org/apache/fontbox/cff/EmbeddedCharset.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Cff;

class EmbeddedCharset : ICFFCharset {
    readonly ICFFCharset charset = null;

    internal EmbeddedCharset(bool isCIDFont) {
        this.charset = isCIDFont ? (ICFFCharset)new CFFCharsetCID() : (ICFFCharset)new CFFCharsetType1();
    }

    public virtual int GetCIDForGID(int gid) {
        return this.charset.GetCIDForGID(gid);
    }

    public virtual bool IsCIDFont => this.charset.IsCIDFont;

    public virtual void AddSID(int gid, int sid, string name) {
        this.charset.AddSID(gid, sid, name);
    }

    public virtual void AddCID(int gid, int cid) {
        this.charset.AddCID(gid, cid);
    }

    public virtual int GetSIDForGID(int sid) {
        return this.charset.GetSIDForGID(sid);
    }

    public virtual int GetGIDForSID(int sid) {
        return this.charset.GetGIDForSID(sid);
    }

    public virtual int GetGIDForCID(int cid) {
        return this.charset.GetGIDForCID(cid);
    }

    public virtual int GetSID(string name) {
        return this.charset.GetSID(name);
    }

    public virtual string GetNameForGID(int gid) {
        return this.charset.GetNameForGID(gid);
    }
}
