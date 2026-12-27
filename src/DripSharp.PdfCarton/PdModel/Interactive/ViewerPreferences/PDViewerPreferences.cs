// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/viewerpreferences/PDViewerPreferences.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.ViewerPreferences;

/// <summary>How to show the document after leaving full-screen mode.</summary>
public enum NonFullScreenPageMode {
    UseNone,
    UseOutlines,
    UseThumbs,
    UseOC,
}

/// <summary>The main reading order of the text.</summary>
public enum ReadingDirection {
    L2R,
    R2L,
}

/// <summary>One of the boxes of a page.</summary>
public enum PageBoundary {
    MediaBox,
    CropBox,
    BleedBox,
    TrimBox,
    ArtBox,
}

/// <summary>The paper handling to offer when printing.</summary>
public enum Duplex {
    Simplex,
    DuplexFlipShortEdge,
    DuplexFlipLongEdge,
}

/// <summary>The page scaling to offer when printing.</summary>
public enum PrintScaling {
    None,
    AppDefault,
}

/// <summary>
/// How a viewer should show the document. Preferences that are missing or unknown read as the
/// default of the PDF specification.
/// </summary>
public class PDViewerPreferences : ICOSObjectable {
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

    public virtual NonFullScreenPageMode NonFullScreenPageMode {
        get => Get(COSName.NonFullScreenPageMode, NonFullScreenPageMode.UseNone);
        set => this.prefs.SetName(COSName.NonFullScreenPageMode, value.ToString());
    }

    public virtual ReadingDirection ReadingDirection {
        get => Get(COSName.Direction, ReadingDirection.L2R);
        set => this.prefs.SetName(COSName.Direction, value.ToString());
    }

    public virtual PageBoundary ViewArea {
        get => Get(COSName.ViewArea, PageBoundary.CropBox);
        set => this.prefs.SetName(COSName.ViewArea, value.ToString());
    }

    public virtual PageBoundary ViewClip {
        get => Get(COSName.ViewClip, PageBoundary.CropBox);
        set => this.prefs.SetName(COSName.ViewClip, value.ToString());
    }

    public virtual PageBoundary PrintArea {
        get => Get(COSName.PrintArea, PageBoundary.CropBox);
        set => this.prefs.SetName(COSName.PrintArea, value.ToString());
    }

    public virtual PageBoundary PrintClip {
        get => Get(COSName.PrintClip, PageBoundary.CropBox);
        set => this.prefs.SetName(COSName.PrintClip, value.ToString());
    }

    /// <summary>The paper handling; null if the document does not say.</summary>
    public virtual Duplex? Duplex {
        get => EnumNames.TryParse(this.prefs.GetNameAsString(COSName.Duplex), out Duplex duplex)
            ? duplex
            : null;
        set => this.prefs.SetName(COSName.Duplex, value?.ToString());
    }

    public virtual PrintScaling PrintScaling {
        get => Get(COSName.PrintScaling, PrintScaling.AppDefault);
        set => this.prefs.SetName(COSName.PrintScaling, value.ToString());
    }

    T Get<T>(COSName key, T defaultValue)
        where T : struct, Enum =>
        EnumNames.TryParse(this.prefs.GetNameAsString(key), out T value) ? value : defaultValue;

    COSBase ICOSObjectable.COSObject => COSObject;
}
