// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDAcroForm.java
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
using DripSharp.PdfCarton.PdModel.Fdf;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public sealed class PDAcroForm : ICOSObjectable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDAcroForm));

    const int FLAG_SIGNATURES_EXIST = 1;

    const int FLAG_APPEND_ONLY = 1 << 1;

    readonly PDDocument document = null;

    readonly COSDictionary dictionary = null;

    IDictionary<string, PDField> fieldCache = null;

    IScriptingHandler scriptingHandler = null;

    readonly IDictionary<COSName, JavaSoftReference<PDFont>> directFontCache =
        JavaCompat.NewJavaDictionary<COSName, JavaSoftReference<PDFont>>();

    public PDAcroForm(PDDocument doc) {
        this.document = doc;
        this.dictionary = new COSDictionary();
        this.dictionary.SetItem(COSName.Fields, new COSArray());
    }

    public PDAcroForm(PDDocument doc, COSDictionary form) {
        this.document = doc;
        this.dictionary = form;
    }

    internal PDDocument Document => this.document;

    public COSDictionary COSObject => this.dictionary;

    public void ImportFDF(FDFDocument fdf) {
        var fields = fdf.Catalog.FDF.Fields;
        if (fields != null) {
            using var budget = FormAppearanceBudget.Begin();
            foreach (var field in fields) {
                var fdfField = field;
                var docField = GetField(fdfField.PartialFieldName);
                if (docField != null) {
                    docField.ImportFDF(fdfField);
                }
            }
        }
    }

    public FDFDocument ExportFDF() {
        var fdf = new FDFDocument();
        var catalog = fdf.Catalog;
        var fdfDict = new FDFDictionary();
        catalog.FDF = fdfDict;
        var namedKids = new NamedKids();
        var fields = ReadFields(namedKids);
        IList<FDFField> fdfFields = new List<FDFField>(fields.Count);
        foreach (var field in fields) {
            fdfFields.Add(field.ExportFDF(namedKids));
        }
        fdfDict.ID = this.document.Document.DocumentID;
        if (fdfFields.Count > 0) {
            fdfDict.Fields = fdfFields;
        }
        return fdf;
    }

    public void Flatten() {
        if (IsXfaDynamic) {
            LOG.LogWarning("Flatten for a dynamix XFA form is not supported");
            return;
        }
        IList<PDField> fields = new List<PDField>();
        foreach (var field in FieldTree) {
            fields.Add(field);
        }
        Flatten(fields, false);
    }

    public void Flatten(IList<PDField> fields, bool refreshAppearances) {
        if (fields.Count == 0) {
            return;
        }
        if (!refreshAppearances && NeedAppearances) {
            LOG.LogWarning(
                "acroForm.getNeedAppearances() returns true, visual field appearances may not have been set"
            );
            LOG.LogWarning(
                "call acroForm.refreshAppearances() or use the flatten() method with refreshAppearances parameter"
            );
        }
        if (IsXfaDynamic) {
            LOG.LogWarning("Flatten for a dynamix XFA form is not supported");
            return;
        }
        if (refreshAppearances) {
            RefreshAppearances(fields);
        } else if (NeedAppearances && this.document.DocumentCatalog.LacksFieldAppearances) {
            // PDFBox removes a field without an appearance, and its value with it.
            throw FormAppearanceBudget.FlattenedWithoutAppearances();
        }
        var pages = this.document.Pages;
        var pagesWidgetsMap = BuildPagesWidgetsMap(fields, pages);
        foreach (var page in pages) {
            var widgetsForPageMap = JavaCompat.MapGet(pagesWidgetsMap, page.COSObject);
            bool isContentStreamWrapped = false;
            IList<PDAnnotation> annotations = new List<PDAnnotation>();
            foreach (var annotation in page.Annotations) {
                if (widgetsForPageMap == null || !widgetsForPageMap.Contains(annotation.COSObject)) {
                    annotations.Add(annotation);
                } else {
                    if (IsVisibleAnnotation(annotation)) {
                        using (var contentStream = new PDPageContentStream(
                            this.document,
                            page,
                            PDPageContentStream.AppendMode.Append,
                            true,
                            !isContentStreamWrapped
                        )) {
                            isContentStreamWrapped = true;
                            var appearanceStream = annotation.GetNormalAppearanceStream();
                            var fieldObject = new PDFormXObject(appearanceStream.COSObject);
                            contentStream.SaveGraphicsState();
                            var transformationMatrix =
                                ResolveTransformationMatrix(annotation, appearanceStream);
                            contentStream.Transform(transformationMatrix);
                            contentStream.DrawForm(fieldObject);
                            contentStream.RestoreGraphicsState();
                        }
                    }
                }
            }
            page.Annotations = annotations;
        }
        RemoveFields(fields);
        this.dictionary.RemoveItem(COSName.Xfa);
        if (this.document.GetSignatureDictionaries().Count == 0) {
            COSObject.RemoveItem(COSName.SigFlags);
        }
    }

    bool IsVisibleAnnotation(PDAnnotation annotation) {
        if (annotation.IsInvisible || annotation.IsHidden) {
            return false;
        }
        var normalAppearanceStream = annotation.GetNormalAppearanceStream();
        if (normalAppearanceStream == null) {
            return false;
        }
        var bbox = normalAppearanceStream.BBox;
        return bbox != null && bbox.Width > 0 && bbox.Height > 0;
    }

    public void RefreshAppearances() {
        using var budget = FormAppearanceBudget.Begin();
        foreach (var field in FieldTree) {
            if (field is PDTerminalField) {
                FormAppearanceBudget.Generate((PDTerminalField)field);
            }
        }
        this.document.DocumentCatalog.LacksFieldAppearances = false;
    }

    public void RefreshAppearances(IList<PDField> fields) {
        using var budget = FormAppearanceBudget.Begin();
        foreach (var field in fields) {
            if (field is PDTerminalField) {
                FormAppearanceBudget.Generate((PDTerminalField)field);
            }
        }
    }

    public IList<PDField> Fields {
        get => ReadFields(new NamedKids());
        set => this.dictionary.SetItem(COSName.Fields, new COSArray(value));
    }

    internal IList<PDField> ReadFields(NamedKids namedKids) {
        var cosFields = this.dictionary.GetCOSArray(COSName.Fields);
        if (cosFields == null) {
            return Array.Empty<PDField>();
        }
        IList<PDField> pdFields = new List<PDField>();
        for (int i = 0; i < cosFields.Count; i++) {
            var element = cosFields.GetObject(i);
            if (element is COSDictionary) {
                var formField = PDField.FromDictionary(
                    this,
                    (COSDictionary)element,
                    (PDNonTerminalField)null,
                    namedKids
                );
                if (formField != null) {
                    pdFields.Add(formField);
                }
            }
        }
        return new COSArrayList<PDField>(pdFields, cosFields);
    }

    internal IJavaIterator<PDField> FieldIterator => new PDFieldTree(this).Iterator();

    public PDFieldTree FieldTree => new PDFieldTree(this);

    public void SetCacheFields(bool cache) {
        if (cache) {
            this.fieldCache = JavaCompat.NewJavaDictionary<string, PDField>();
            foreach (var field in FieldTree) {
                this.fieldCache[field.FullyQualifiedName] = field;
            }
        } else {
            this.fieldCache = null;
        }
    }

    public bool IsCachingFields => this.fieldCache != null;

    public PDField GetField(string fullyQualifiedName) {
        if (this.fieldCache != null) {
            return JavaCompat.MapGet(this.fieldCache, fullyQualifiedName);
        }
        foreach (var field in FieldTree) {
            if (field.FullyQualifiedName == fullyQualifiedName) {
                return field;
            }
        }
        return null;
    }

    public string DefaultAppearance {
        get => this.dictionary.GetString(COSName.Da, "");
        set => this.dictionary.SetString(COSName.Da, value);
    }

    public bool NeedAppearances => this.dictionary.GetBoolean(COSName.NeedAppearances, false);

    public void SetNeedAppearances(bool? value) {
        this.dictionary.SetBoolean(COSName.NeedAppearances, value.Value);
    }

    public PDResources DefaultResources {
        get {
            var dr = this.dictionary.GetCOSDictionary(COSName.Dr);
            return dr != null
                ? new PDResources(dr, this.document.ResourceCache, this.directFontCache)
                : (PDResources)null;
        }
        set => this.dictionary.SetItem(COSName.Dr, value);
    }

    public bool HasXFA => this.dictionary.ContainsKey(COSName.Xfa);

    public bool IsXfaDynamic => HasXFA && Fields.Count == 0;

    public PDXFAResource XFA {
        get {
            var @base = this.dictionary.GetDictionaryObject(COSName.Xfa);
            return @base != null ? new PDXFAResource(@base) : (PDXFAResource)null;
        }
        set => this.dictionary.SetItem(COSName.Xfa, value);
    }

    public int Q {
        get => this.dictionary.GetInt(COSName.Q, 0);
        set => this.dictionary.SetInt(COSName.Q, value);
    }

    public bool IsSignaturesExist {
        get => this.dictionary.GetFlag(COSName.SigFlags, FLAG_SIGNATURES_EXIST);
        set => this.dictionary.SetFlag(COSName.SigFlags, FLAG_SIGNATURES_EXIST, value);
    }

    public bool IsAppendOnly {
        get => this.dictionary.GetFlag(COSName.SigFlags, FLAG_APPEND_ONLY);
        set => this.dictionary.SetFlag(COSName.SigFlags, FLAG_APPEND_ONLY, value);
    }

    public IScriptingHandler ScriptingHandler {
        get => this.scriptingHandler;
        set => this.scriptingHandler = value;
    }

    public IList<PDField> CalcOrder {
        get {
            var co = this.dictionary.GetCOSArray(COSName.Co);
            if (co == null) {
                return Array.Empty<PDField>();
            }
            IEnumerable<PDField> fields = IsCachingFields
                ? (IEnumerable<PDField>)this.fieldCache.Values
                : (IEnumerable<PDField>)FieldTree;
            IList<PDField> actuals = new List<PDField>();
            for (int i = 0; i < co.Count; i++) {
                var item = co.GetObject(i);
                foreach (var formField in fields) {
                    if (formField.COSObject == item) {
                        actuals.Add(formField);
                        break;
                    }
                }
            }
            return actuals;
        }
        set => this.dictionary.SetItem(COSName.Co, new COSArray(value));
    }

    Matrix ResolveTransformationMatrix(
        PDAnnotation annotation,
        PDAppearanceStream appearanceStream
    ) {
        var transformedAppearanceBox = GetTransformedAppearanceBBox(appearanceStream);
        var annotationRect = annotation.Rectangle;
        var transformationMatrix = new Matrix();
        transformationMatrix.Translate(
            annotationRect.LowerLeftX - transformedAppearanceBox.Left,
            annotationRect.LowerLeftY - transformedAppearanceBox.Top
        );
        transformationMatrix.Scale(
            (float)(annotationRect.Width / (double)transformedAppearanceBox.Width),
            (float)(annotationRect.Height / (double)transformedAppearanceBox.Height)
        );
        return transformationMatrix;
    }

    SKRect GetTransformedAppearanceBBox(PDAppearanceStream appearanceStream) {
        var appearanceStreamMatrix = appearanceStream.Matrix;
        var appearanceStreamBBox = appearanceStream.BBox;
        var transformedAppearanceBox = appearanceStreamBBox.Transform(appearanceStreamMatrix);
        return transformedAppearanceBox.Bounds;
    }

    IDictionary<COSDictionary, ISet<COSDictionary>> BuildPagesWidgetsMap(
        IList<PDField> fields,
        PDPageTree pages
    ) {
        IDictionary<COSDictionary, ISet<COSDictionary>> pagesAnnotationsMap =
            JavaCompat.NewJavaDictionary<COSDictionary, ISet<COSDictionary>>();
        bool hasMissingPageRef = false;
        foreach (var field in fields) {
            var widgets = field.Widgets;
            foreach (var widget in widgets) {
                var page = widget.Page;
                if (page != null) {
                    FillPagesAnnotationMap(pagesAnnotationsMap, page, widget);
                } else {
                    LOG.LogWarning(
                        "missing /P entry (page reference) in a widget for field: {Field}",
                        field
                    );
                    hasMissingPageRef = true;
                }
            }
        }
        if (!hasMissingPageRef) {
            return pagesAnnotationsMap;
        }
        LOG.LogWarning(
            "There has been a widget with a missing page reference, will check all page annotations"
        );
        var widgetDictionarySet = CreateWidgetDictionarySet(fields);
        foreach (var page in pages) {
            foreach (var annotation in page.Annotations) {
                if (widgetDictionarySet.Contains(annotation.COSObject)) {
                    FillPagesAnnotationMap(
                        pagesAnnotationsMap,
                        page,
                        (PDAnnotationWidget)annotation
                    );
                }
            }
        }
        return pagesAnnotationsMap;
    }

    ISet<COSDictionary> CreateWidgetDictionarySet(IList<PDField> fields) {
        ISet<COSDictionary> widgetDictionarySet = new HashSet<COSDictionary>();
        foreach (var field in fields) {
            var widgets = field.Widgets;
            foreach (var widget in widgets) {
                widgetDictionarySet.Add(widget.COSObject);
            }
        }
        return widgetDictionarySet;
    }

    void FillPagesAnnotationMap(
        IDictionary<COSDictionary, ISet<COSDictionary>> pagesAnnotationsMap,
        PDPage page,
        PDAnnotationWidget widget
    ) {
        var widgetsForPage = JavaCompat.MapGet(pagesAnnotationsMap, page.COSObject);
        if (widgetsForPage == null) {
            widgetsForPage = new HashSet<COSDictionary>();
            widgetsForPage.Add(widget.COSObject);
            pagesAnnotationsMap[page.COSObject] = widgetsForPage;
        } else {
            widgetsForPage.Add(widget.COSObject);
        }
    }

    void RemoveFields(IList<PDField> fields) {
        foreach (var field in fields) {
            COSArray array;
            if (field.Parent == null) {
                array = this.dictionary.GetCOSArray(COSName.Fields);
            } else {
                array = field.Parent.COSObject.GetCOSArray(COSName.Kids);
            }
            array.RemoveObject(field.COSObject);
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
