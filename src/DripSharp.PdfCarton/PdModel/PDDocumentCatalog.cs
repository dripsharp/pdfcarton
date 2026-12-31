// Mechanically translated from: org/apache/pdfbox/pdmodel/PDDocumentCatalog.java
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
using DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;
using DripSharp.PdfCarton.PdModel.Fixup;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.OptionalContent;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;
using DripSharp.PdfCarton.PdModel.Interactive.ViewerPreferences;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel;

public class PDDocumentCatalog : ICOSObjectable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDDocumentCatalog));

    readonly COSDictionary root = null;

    readonly PDDocument document = null;

    IPDDocumentFixup acroFormFixupApplied = null;

    PDAcroForm cachedAcroForm = null;

    COSDictionary defaultFixupApplied = null;

    // Whether the default fixup left out appearances of the form's fields because of a limit.
    internal bool LacksFieldAppearances { get; set; }

    protected internal PDDocumentCatalog(PDDocument doc) {
        this.document = doc;
        this.root = new COSDictionary();
        this.root.SetItem(COSName.Type, COSName.Catalog);
        this.document.Document.Trailer.SetItem(COSName.Root, this.root);
    }

    protected internal PDDocumentCatalog(PDDocument doc, COSDictionary rootDictionary) {
        this.document = doc;
        this.root = rootDictionary;
    }

    public virtual COSDictionary COSObject => this.root;

    public virtual PDAcroForm AcroForm {
        get {
            // PDFBox applies the default fixup on every call, which generates the appearances of all
            // fields again if that failed before. Here it is applied once to each form.
            var form = this.root.GetCOSDictionary(COSName.AcroForm);
            if (form != null && form == this.defaultFixupApplied) {
                return GetAcroForm((IPDDocumentFixup)null);
            }
            this.cachedAcroForm = null;
            this.defaultFixupApplied = form;
            this.LacksFieldAppearances = false;
            try {
                return GetAcroForm(new AcroFormDefaultFixup(this.document));
            } catch (PageLimitException) {
                // The page that this was part of ran out of time. The next call tries again.
                this.defaultFixupApplied = null;
                throw;
            }
        }
        set {
            this.root.SetItem(COSName.AcroForm, value);
            this.cachedAcroForm = null;
            this.defaultFixupApplied = null;
            this.LacksFieldAppearances = false;
        }
    }

    public virtual PDAcroForm GetAcroForm(IPDDocumentFixup acroFormFixup) {
        if (acroFormFixup != null && acroFormFixup != this.acroFormFixupApplied) {
            acroFormFixup.Apply();
            this.cachedAcroForm = null;
            this.acroFormFixupApplied = acroFormFixup;
        } else {
            if (this.acroFormFixupApplied != null) {
                LOG.LogDebug(
                    "AcroForm content has already been retrieved with fixes applied - original content changed because of that"
                );
            }
        }
        if (this.cachedAcroForm == null) {
            var dict = this.root.GetCOSDictionary(COSName.AcroForm);
            this.cachedAcroForm =
                dict == null ? (PDAcroForm)null : new PDAcroForm(this.document, dict);
        }
        return this.cachedAcroForm;
    }

    public virtual PDPageTree Pages =>
        new PDPageTree(this.root.GetCOSDictionary(COSName.Pages), this.document);

    public virtual PDViewerPreferences ViewerPreferences {
        get {
            var viewerPref = this.root.GetCOSDictionary(COSName.ViewerPreferences);
            return viewerPref != null
                ? new PDViewerPreferences(viewerPref)
                : (PDViewerPreferences)null;
        }
        set => this.root.SetItem(COSName.ViewerPreferences, value);
    }

    public virtual PDDocumentOutline DocumentOutline {
        get {
            var outlineDict = this.root.GetCOSDictionary(COSName.Outlines);
            return outlineDict != null
                ? new PDDocumentOutline(outlineDict)
                : (PDDocumentOutline)null;
        }
        set => this.root.SetItem(COSName.Outlines, value);
    }

    public virtual IList<PDThread> Threads {
        get {
            var array = this.root.GetCOSArray(COSName.Threads);
            if (array == null) {
                array = new COSArray();
                array.IsDirect = false;
                this.root.SetItem(COSName.Threads, array);
            }
            IList<PDThread> pdObjects = new List<PDThread>(array.Count);
            for (int i = 0; i < array.Count; i++) {
                pdObjects.Add(new PDThread((COSDictionary)array.GetObject(i)));
            }
            return new COSArrayList<PDThread>(pdObjects, array);
        }
        set {
            if (value == null) {
                this.root.RemoveItem(COSName.Threads);
                return;
            }
            var threadsArray = new COSArray(value);
            threadsArray.IsDirect = false;
            this.root.SetItem(COSName.Threads, threadsArray);
        }
    }

    public virtual PDMetadata Metadata {
        get {
            var metaObj = this.root.GetCOSStream(COSName.Metadata);
            return metaObj != null ? new PDMetadata(metaObj) : (PDMetadata)null;
        }
        set => this.root.SetItem(COSName.Metadata, value);
    }

    public virtual IPDDestinationOrAction OpenAction {
        get {
            var openAction = this.root.GetDictionaryObject(COSName.OpenAction);
            if (openAction is COSDictionary) {
                return PDActionFactory.CreateAction((COSDictionary)openAction);
            } else {
                if (openAction is COSArray) {
                    return PDDestination.Create(openAction);
                } else {
                    return null;
                }
            }
        }
        set => this.root.SetItem(COSName.OpenAction, value);
    }

    public virtual PDDocumentCatalogAdditionalActions Actions {
        get {
            var addAction = this.root.GetCOSDictionary(COSName.Aa);
            if (addAction == null) {
                addAction = new COSDictionary();
                this.root.SetItem(COSName.Aa, addAction);
            }
            return new PDDocumentCatalogAdditionalActions(addAction);
        }
        set => this.root.SetItem(COSName.Aa, value);
    }

    public virtual PDDocumentNameDictionary Names {
        get {
            var names = this.root.GetCOSDictionary(COSName.Names);
            return names == null
                ? (PDDocumentNameDictionary)null
                : new PDDocumentNameDictionary(this, names);
        }
        set => this.root.SetItem(COSName.Names, value);
    }

    public virtual PDDocumentNameDestinationDictionary Dests {
        get {
            var dests = this.root.GetCOSDictionary(COSName.Dests);
            return dests != null
                ? new PDDocumentNameDestinationDictionary(dests)
                : (PDDocumentNameDestinationDictionary)null;
        }
    }

    public virtual PDPageDestination FindNamedDestinationPage(PDNamedDestination namedDest) =>
        FindNamedDestinationPage(namedDest, Names?.Dests);

    /// <summary>Looks in this name tree, which can be null, and then in the /Dests dictionary.</summary>
    internal PDPageDestination FindNamedDestinationPage(
        PDNamedDestination namedDest,
        PDDestinationNameTreeNode destsTree
    ) {
        var pageDestination = destsTree?.GetValue(namedDest.NamedDestination);
        if (pageDestination == null) {
            var nameDestDict = Dests;
            if (nameDestDict != null) {
                var name = namedDest.NamedDestination;
                pageDestination = (PDPageDestination)nameDestDict.GetDestination(name);
            }
        }
        return pageDestination;
    }

    public virtual PDMarkInfo MarkInfo {
        get {
            var dic = this.root.GetCOSDictionary(COSName.MarkInfo);
            return dic == null ? (PDMarkInfo)null : new PDMarkInfo(dic);
        }
        set => this.root.SetItem(COSName.MarkInfo, value);
    }

    public virtual IList<PDOutputIntent> OutputIntents {
        get {
            IList<PDOutputIntent> retval;
            var array = this.root.GetCOSArray(COSName.OutputIntents);
            if (array != null) {
                retval = new List<PDOutputIntent>(array.Count);
                foreach (var cosBase2 in array) {
                    var cosBase = cosBase2;
                    {
                        if (cosBase is COSObject) {
                            cosBase = ((COSObject)cosBase).GetObject();
                        }
                        var oi = new PDOutputIntent((COSDictionary)cosBase);
                        retval.Add(oi);
                    }
                }
            } else {
                retval = new List<PDOutputIntent>();
            }
            return retval;
        }
        set {
            var array = new COSArray();
            foreach (var intent in value) {
                array.Add(intent.COSObject);
            }
            this.root.SetItem(COSName.OutputIntents, array);
        }
    }

    public virtual void AddOutputIntent(PDOutputIntent outputIntent) {
        var array = this.root.GetCOSArray(COSName.OutputIntents);
        if (array == null) {
            array = new COSArray();
            this.root.SetItem(COSName.OutputIntents, array);
        }
        array.Add(outputIntent.COSObject);
    }

    public virtual PageMode PageMode {
        get {
            var name = this.root.GetNameAsString(COSName.PageMode);
            if (PageModeExtensions.TryParse(name, out var mode)) {
                return mode;
            }
            if (name != null) {
                LOG.LogDebug("Invalid PageMode used '{Mode}' - using UseNone", name);
            }
            return PageMode.UseNone;
        }
        set => this.root.SetName(COSName.PageMode, value.ToPdfName());
    }

    public virtual PageLayout PageLayout {
        get {
            var name = this.root.GetNameAsString(COSName.PageLayout);
            if (EnumNames.TryParse(name, out PageLayout layout)) {
                return layout;
            }
            if (!string.IsNullOrEmpty(name)) {
                LOG.LogWarning("Invalid PageLayout used '{Mode}' - using SinglePage", name);
            }
            return PageLayout.SinglePage;
        }
        set => this.root.SetName(COSName.PageLayout, value.ToString());
    }

    public virtual PDURIDictionary URI {
        get {
            var uri = this.root.GetCOSDictionary(COSName.Uri);
            return uri == null ? (PDURIDictionary)null : new PDURIDictionary(uri);
        }
        set => this.root.SetItem(COSName.Uri, value);
    }

    public virtual PDStructureTreeRoot StructureTreeRoot {
        get {
            var dict = this.root.GetCOSDictionary(COSName.StructTreeRoot);
            return dict == null ? (PDStructureTreeRoot)null : new PDStructureTreeRoot(dict);
        }
        set => this.root.SetItem(COSName.StructTreeRoot, value);
    }

    public virtual string Language {
        get => this.root.GetString(COSName.Lang);
        set => this.root.SetString(COSName.Lang, value);
    }

    public virtual string Version {
        get => this.root.GetNameAsString(COSName.Version);
        set => this.root.SetName(COSName.Version, value);
    }

    public virtual PDPageLabels PageLabels {
        get {
            var dict = this.root.GetCOSDictionary(COSName.PageLabels);
            return dict == null ? (PDPageLabels)null : new PDPageLabels(this.document, dict);
        }
        set => this.root.SetItem(COSName.PageLabels, value);
    }

    public virtual PDOptionalContentProperties OCProperties {
        get {
            var dict = this.root.GetCOSDictionary(COSName.Ocproperties);
            return dict == null
                ? (PDOptionalContentProperties)null
                : new PDOptionalContentProperties(dict);
        }
        set {
            this.root.SetItem(COSName.Ocproperties, value);
            if (value != null && this.document.Version < 1.5D) {
                this.document.Version = 1.5F;
            }
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
