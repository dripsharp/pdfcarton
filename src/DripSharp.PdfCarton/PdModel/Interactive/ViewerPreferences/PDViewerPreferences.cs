// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/viewerpreferences/PDViewerPreferences.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.ViewerPreferences;

public class PDViewerPreferences : ICOSObjectable {
    public sealed class NON_FULL_SCREEN_PAGE_MODE {
        [JavaEnumName("UseNone")]
        [JavaEnumOrdinal(0)]
        public static readonly NON_FULL_SCREEN_PAGE_MODE UseNone = new NON_FULL_SCREEN_PAGE_MODE();

        [JavaEnumName("UseOutlines")]
        [JavaEnumOrdinal(1)]
        public static readonly NON_FULL_SCREEN_PAGE_MODE UseOutlines = new NON_FULL_SCREEN_PAGE_MODE();

        [JavaEnumName("UseThumbs")]
        [JavaEnumOrdinal(2)]
        public static readonly NON_FULL_SCREEN_PAGE_MODE UseThumbs = new NON_FULL_SCREEN_PAGE_MODE();

        [JavaEnumName("UseOC")]
        [JavaEnumOrdinal(3)]
        public static readonly NON_FULL_SCREEN_PAGE_MODE UseOC = new NON_FULL_SCREEN_PAGE_MODE();

        NON_FULL_SCREEN_PAGE_MODE() { }

        public static NON_FULL_SCREEN_PAGE_MODE[] Values() =>
            JavaCompat.EnumValues<NON_FULL_SCREEN_PAGE_MODE>();

        public static NON_FULL_SCREEN_PAGE_MODE ValueOf(string name) =>
            JavaCompat.EnumValueOf<NON_FULL_SCREEN_PAGE_MODE>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }

    public sealed class READING_DIRECTION {
        [JavaEnumName("L2R")]
        [JavaEnumOrdinal(0)]
        public static readonly READING_DIRECTION L2r = new READING_DIRECTION();

        [JavaEnumName("R2L")]
        [JavaEnumOrdinal(1)]
        public static readonly READING_DIRECTION R2l = new READING_DIRECTION();

        READING_DIRECTION() { }

        public static READING_DIRECTION[] Values() => JavaCompat.EnumValues<READING_DIRECTION>();

        public static READING_DIRECTION ValueOf(string name) =>
            JavaCompat.EnumValueOf<READING_DIRECTION>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }

    public sealed class BOUNDARY {
        [JavaEnumName("MediaBox")]
        [JavaEnumOrdinal(0)]
        public static readonly BOUNDARY MediaBox = new BOUNDARY();

        [JavaEnumName("CropBox")]
        [JavaEnumOrdinal(1)]
        public static readonly BOUNDARY CropBox = new BOUNDARY();

        [JavaEnumName("BleedBox")]
        [JavaEnumOrdinal(2)]
        public static readonly BOUNDARY BleedBox = new BOUNDARY();

        [JavaEnumName("TrimBox")]
        [JavaEnumOrdinal(3)]
        public static readonly BOUNDARY TrimBox = new BOUNDARY();

        [JavaEnumName("ArtBox")]
        [JavaEnumOrdinal(4)]
        public static readonly BOUNDARY ArtBox = new BOUNDARY();

        BOUNDARY() { }

        public static BOUNDARY[] Values() => JavaCompat.EnumValues<BOUNDARY>();

        public static BOUNDARY ValueOf(string name) => JavaCompat.EnumValueOf<BOUNDARY>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }

    public sealed class DUPLEX {
        [JavaEnumName("Simplex")]
        [JavaEnumOrdinal(0)]
        public static readonly DUPLEX Simplex = new DUPLEX();

        [JavaEnumName("DuplexFlipShortEdge")]
        [JavaEnumOrdinal(1)]
        public static readonly DUPLEX DuplexFlipShortEdge = new DUPLEX();

        [JavaEnumName("DuplexFlipLongEdge")]
        [JavaEnumOrdinal(2)]
        public static readonly DUPLEX DuplexFlipLongEdge = new DUPLEX();

        DUPLEX() { }

        public static DUPLEX[] Values() => JavaCompat.EnumValues<DUPLEX>();

        public static DUPLEX ValueOf(string name) => JavaCompat.EnumValueOf<DUPLEX>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }

    public sealed class PRINT_SCALING {
        [JavaEnumName("None")]
        [JavaEnumOrdinal(0)]
        public static readonly PRINT_SCALING None = new PRINT_SCALING();

        [JavaEnumName("AppDefault")]
        [JavaEnumOrdinal(1)]
        public static readonly PRINT_SCALING AppDefault = new PRINT_SCALING();

        PRINT_SCALING() { }

        public static PRINT_SCALING[] Values() => JavaCompat.EnumValues<PRINT_SCALING>();

        public static PRINT_SCALING ValueOf(string name) => JavaCompat.EnumValueOf<PRINT_SCALING>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }

    readonly COSDictionary prefs = null;

    public PDViewerPreferences() {
        this.prefs = new COSDictionary();
    }

    public PDViewerPreferences(COSDictionary dic) {
        this.prefs = dic;
    }

    public virtual COSDictionary COSObject => this.prefs;

    public virtual bool HideToolbar {
        get => this.prefs.GetBoolean(COSName.HideToolbar, false);
        set => this.prefs.SetBoolean(COSName.HideToolbar, value);
    }

    public virtual bool HideMenubar {
        get => this.prefs.GetBoolean(COSName.HideMenubar, false);
        set => this.prefs.SetBoolean(COSName.HideMenubar, value);
    }

    public virtual bool HideWindowUI {
        get => this.prefs.GetBoolean(COSName.HideWindowui, false);
        set => this.prefs.SetBoolean(COSName.HideWindowui, value);
    }

    public virtual bool FitWindow {
        get => this.prefs.GetBoolean(COSName.FitWindow, false);
        set => this.prefs.SetBoolean(COSName.FitWindow, value);
    }

    public virtual bool CenterWindow {
        get => this.prefs.GetBoolean(COSName.CenterWindow, false);
        set => this.prefs.SetBoolean(COSName.CenterWindow, value);
    }

    public virtual bool DisplayDocTitle {
        get => this.prefs.GetBoolean(COSName.DisplayDocTitle, false);
        set => this.prefs.SetBoolean(COSName.DisplayDocTitle, value);
    }

    public virtual string NonFullScreenPageMode => this.prefs.GetNameAsString(
        COSName.NonFullScreenPageMode,
        NON_FULL_SCREEN_PAGE_MODE.UseNone.ToString()
    );

    public virtual void SetNonFullScreenPageMode(NON_FULL_SCREEN_PAGE_MODE value) {
        this.prefs.SetName(COSName.NonFullScreenPageMode, value.ToString());
    }

    public virtual string ReadingDirection =>
        this.prefs.GetNameAsString(COSName.Direction, READING_DIRECTION.L2r.ToString());

    public virtual void SetReadingDirection(READING_DIRECTION value) {
        this.prefs.SetName(COSName.Direction, value.ToString());
    }

    public virtual string ViewArea =>
        this.prefs.GetNameAsString(COSName.ViewArea, BOUNDARY.CropBox.ToString());

    public virtual void SetViewArea(BOUNDARY value) {
        this.prefs.SetName(COSName.ViewArea, value.ToString());
    }

    public virtual string ViewClip =>
        this.prefs.GetNameAsString(COSName.ViewClip, BOUNDARY.CropBox.ToString());

    public virtual void SetViewClip(BOUNDARY value) {
        this.prefs.SetName(COSName.ViewClip, value.ToString());
    }

    public virtual string PrintArea =>
        this.prefs.GetNameAsString(COSName.PrintArea, BOUNDARY.CropBox.ToString());

    public virtual void SetPrintArea(BOUNDARY value) {
        this.prefs.SetName(COSName.PrintArea, value.ToString());
    }

    public virtual string PrintClip =>
        this.prefs.GetNameAsString(COSName.PrintClip, BOUNDARY.CropBox.ToString());

    public virtual void SetPrintClip(BOUNDARY value) {
        this.prefs.SetName(COSName.PrintClip, value.ToString());
    }

    public virtual string Duplex => this.prefs.GetNameAsString(COSName.Duplex);

    public virtual void SetDuplex(DUPLEX value) {
        this.prefs.SetName(COSName.Duplex, value.ToString());
    }

    public virtual string PrintScaling =>
        this.prefs.GetNameAsString(COSName.PrintScaling, PRINT_SCALING.AppDefault.ToString());

    public virtual void SetPrintScaling(PRINT_SCALING value) {
        this.prefs.SetName(COSName.PrintScaling, value.ToString());
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
