// Mechanically translated from: org/apache/pdfbox/multipdf/Splitter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.MultiPdf;

public class Splitter {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(Splitter));

    PDDocument sourceDocument = null;

    PDDocument currentDestinationDocument = null;

    int splitLength;

    int startPage;

    int endPage;

    IList<PDDocument> destinationDocuments = null;

    IDictionary<COSDictionary, COSDictionary> pageDictMap = null;

    IList<IDictionary<COSDictionary, COSDictionary>> pageDictMaps = null;

    IDictionary<COSDictionary, COSDictionary> structDictMap = null;

    IList<IDictionary<COSDictionary, COSDictionary>> annotDictMaps = null;

    IDictionary<COSDictionary, COSDictionary> annotDictMap = null;

    IDictionary<PDPageDestination, PDPage> destToFixMap = null;

    ISet<string> idSet = null;

    ISet<COSName> roleSet = null;

    int currentPageNumber = default;

    StreamCacheCreateFunction streamCacheCreateFunction;

    public virtual StreamCacheCreateFunction StreamCacheCreateFunction {
        get => this.streamCacheCreateFunction;
        set => this.streamCacheCreateFunction = value;
    }

    public virtual IList<PDDocument> Split(PDDocument document) {
        this.currentPageNumber = 0;
        this.destinationDocuments = new List<PDDocument>();
        this.sourceDocument = document;
        this.pageDictMaps = new List<IDictionary<COSDictionary, COSDictionary>>();
        this.annotDictMaps = new List<IDictionary<COSDictionary, COSDictionary>>();
        this.destToFixMap = JavaCompat.NewJavaDictionary<PDPageDestination, PDPage>();
        this.idSet = new HashSet<string>();
        this.roleSet = new HashSet<COSName>();
        ProcessPages();
        for (int i = 0; i < this.destinationDocuments.Count; ++i) {
            var destinationDocument = this.destinationDocuments[i];
            this.pageDictMap = this.pageDictMaps[i];
            this.annotDictMap = this.annotDictMaps[i];
            CloneStructureTree(destinationDocument);
            FixDestinations(destinationDocument);
        }
        return this.destinationDocuments;
    }

    void FixDestinations(PDDocument destinationDocument) {
        var pageTree = destinationDocument.Pages;
        foreach (var entry in JavaCompat.MapEntrySet(this.destToFixMap)) {
            var pageDestination = entry.Key;
            var srcPage = entry.Value;
            if (pageTree.IndexOf(srcPage) < 0) {
                continue;
            }
            var srcPageDict = pageDestination.Page.COSObject;
            var dstPageDict = JavaCompat.MapGet(this.pageDictMap, srcPageDict);
            var dstPage = new PDPage(dstPageDict);
            if (pageTree.IndexOf(dstPage) >= 0) {
                pageDestination.Page = dstPage;
            } else {
                pageDestination.Page = (PDPage)null;
            }
        }
    }

    void CloneStructureTree(PDDocument destinationDocument) {
        var srcStructureTreeRoot = this.sourceDocument.DocumentCatalog.StructureTreeRoot;
        if (srcStructureTreeRoot == null) {
            return;
        }
        this.structDictMap = JavaCompat.NewJavaDictionary<COSDictionary, COSDictionary>();
        var dstStructureTreeRoot = new PDStructureTreeRoot();
        var dstPageTree = destinationDocument.Pages;
        var k1 = srcStructureTreeRoot.K;
        var k2 = new KCloner(dstPageTree, this).CreateClone(
            k1,
            dstStructureTreeRoot.COSObject,
            (COSDictionary)null
        );
        dstStructureTreeRoot.K = k2;
        var srcParentTree = srcStructureTreeRoot.ParentTree;
        var srcNumberTreeAsMap = PDFMergerUtility.GetNumberTreeAsMap(srcParentTree);
        IDictionary<int, ICOSObjectable> dstNumberTreeAsMap = new JavaLinkedHashMap<int, ICOSObjectable>();
        var dstPageTreeCount = dstPageTree.Count;
        for (int p = 0; p < dstPageTreeCount; ++p) {
            var page = dstPageTree.Get(p);
            var sp1 = page.StructParents;
            if (sp1 != -1) {
                CloneTreeElement(srcNumberTreeAsMap, dstNumberTreeAsMap, sp1);
            }
            foreach (var ann in page.Annotations) {
                var sp2 = ann.StructParent;
                if (sp2 != -1) {
                    CloneTreeElement(srcNumberTreeAsMap, dstNumberTreeAsMap, sp2);
                }
                var normalAppearanceStream = ann.GetNormalAppearanceStream();
                if (normalAppearanceStream != null) {
                    ProcessResources(
                        normalAppearanceStream.Resources,
                        srcNumberTreeAsMap,
                        dstNumberTreeAsMap,
                        new HashSet<COSDictionary>()
                    );
                }
            }
            ProcessResources(
                page.Resources,
                srcNumberTreeAsMap,
                dstNumberTreeAsMap,
                new HashSet<COSDictionary>()
            );
        }
        var dstNumberTreeNode = new PDNumberTreeNode(typeof(PDParentTreeValue));
        dstNumberTreeNode.Numbers = JavaCompat.CastDictionary<int, ICOSObjectable>(dstNumberTreeAsMap);
        dstStructureTreeRoot.ParentTree = dstNumberTreeNode;
        var upperLimit = dstNumberTreeNode.UpperLimit;
        if (upperLimit != null) {
            dstStructureTreeRoot.ParentTreeNextKey = upperLimit.Value + 1;
        }
        dstStructureTreeRoot.ClassMap = srcStructureTreeRoot.ClassMap;
        CloneRoleMap(srcStructureTreeRoot, dstStructureTreeRoot);
        CloneIDTree(srcStructureTreeRoot, dstStructureTreeRoot);
        destinationDocument.DocumentCatalog.StructureTreeRoot = dstStructureTreeRoot;
    }

    void CloneIDTree(PDStructureTreeRoot srcStructTree, PDStructureTreeRoot destStructTree) {
        var srcIDTree = srcStructTree.IDTree;
        if (srcIDTree == null) {
            return;
        }
        var srcIDTreeAsMap = PDFMergerUtility.GetIDTreeAsMap(srcIDTree);
        IDictionary<string, PDStructureElement> destNames =
            JavaCompat.NewJavaDictionary<string, PDStructureElement>();
        JavaCompat.ForEach(
            srcIDTreeAsMap,
            (key, val) => {
                if (!this.idSet.Contains(key)) {
                    return;
                }
                var dstDict = JavaCompat.MapGet(this.structDictMap, val.COSObject);
                if (dstDict != null) {
                    destNames[key] = new PDStructureElement(dstDict);
                }
            }
        );
        PDNameTreeNode<PDStructureElement> destIDTree = new PDStructureElementNameTreeNode();
        destIDTree.Names = destNames;
        destStructTree.IDTree = destIDTree;
    }

    void CloneRoleMap(PDStructureTreeRoot srcStructTree, PDStructureTreeRoot destStructTree) {
        var srcDict = srcStructTree.COSObject.GetCOSDictionary(COSName.RoleMap);
        if (srcDict == null) {
            return;
        }
        var dstDict = new COSDictionary();
        foreach (var entry in srcDict.EntrySet()) {
            if (this.roleSet.Contains(entry.Key)) {
                dstDict.SetItem(entry.Key, entry.Value);
            }
        }
        destStructTree.COSObject.SetItem(COSName.RoleMap, dstDict);
    }

    void CloneTreeElement(
        IDictionary<int, ICOSObjectable> srcNumberTreeAsMap,
        IDictionary<int, ICOSObjectable> dstNumberTreeAsMap,
        int sp
    ) {
        var srcObj = JavaCompat.MapGet(srcNumberTreeAsMap, sp);
        ICOSObjectable dstObj = null;
        if (srcObj != null) {
            var actualSrcObj = srcObj.COSObject;
            if (actualSrcObj is COSArray) {
                var srcArray = (COSArray)actualSrcObj;
                var dstArray = new COSArray();
                for (int i = 0; i < srcArray.Count; ++i) {
                    var srcElement = srcArray.GetObject(i);
                    dstArray.Add(JavaCompat.MapGet(this.structDictMap, srcElement));
                }
                dstObj = dstArray;
            } else {
                if (actualSrcObj is COSDictionary) {
                    dstObj = JavaCompat.MapGet(this.structDictMap, actualSrcObj);
                    if (dstObj == null) {
                        LOG.LogWarning("ParentTree index {Sp} dictionary not found in /K", sp);
                    }
                } else {
                    LOG.LogWarning(
                        "tree element neither dictionary nor array, but {Value}",
                        actualSrcObj == null ? "(null)" : ((object)actualSrcObj).GetType().Name
                    );
                }
            }
            if (dstObj != null) {
                dstNumberTreeAsMap[sp] = dstObj;
            }
        }
    }

    internal class KCloner {
        internal PDPageTree dstPageTree = null;

        internal KCloner(PDPageTree dstPageTree, Splitter outer) {
            this.outer = outer;

            this.dstPageTree = dstPageTree;
        }

        internal virtual COSBase CreateClone(
            COSBase src,
            COSBase dstParent,
            COSDictionary currentPageDict
        ) {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            if (src is COSArray) {
                return CreateArrayClone(src, dstParent, currentPageDict);
            } else {
                if (src is COSDictionary) {
                    return CreateDictionaryClone(src, dstParent, currentPageDict);
                } else {
                    return src;
                }
            }
        }

        internal COSBase CreateArrayClone(
            COSBase src,
            COSBase dstParent,
            COSDictionary currentPageDict
        ) {
            var dst = new COSArray();
            foreach (var base2 in (COSArray)src) {
                COSBase rc;
                if (base2 is COSObject) {
                    rc = CreateClone(((COSObject)base2).GetObject(), dstParent, currentPageDict);
                } else {
                    rc = CreateClone(base2, dstParent, currentPageDict);
                }
                if (rc != null) {
                    dst.Add(rc);
                }
            }
            return dst.Count > 0 ? (COSBase)dst : (COSBase)null;
        }

        internal COSBase CreateDictionaryClone(
            COSBase src,
            COSBase dstParent,
            COSDictionary currentPageDict
        ) {
            var srcDict = (COSDictionary)src;
            var dstDict = JavaCompat.MapGet(this.outer.structDictMap, srcDict);
            if (dstDict != null) {
                return dstDict;
            }
            var srcPageDict = srcDict.GetCOSDictionary(COSName.Pg);
            COSDictionary dstPageDict = null;
            var kid = srcDict.GetDictionaryObject(COSName.K);
            var type = srcDict.GetCOSName(COSName.Type);
            if (srcPageDict != null) {
                dstPageDict = JavaCompat.MapGet(this.outer.pageDictMap, srcPageDict);
                if (dstPageDict != null) {
                    var dstPage = new PDPage(dstPageDict);
                    if (this.dstPageTree.IndexOf(dstPage) == -1) {
                        return null;
                    }
                } else {
                    if (COSName.Mcr.Equals(type) || COSName.Objr.Equals(type) || HasMCIDs(kid)) {
                        return null;
                    }
                }
            }
            if (COSName.Mcr.Equals(type)
                && dstPageDict == null
                && dstParent is COSDictionary
                && ((COSDictionary)dstParent).GetCOSDictionary(COSName.Pg) == null
            ) {
                return null;
            }
            dstDict = new COSDictionary();
            this.outer.structDictMap[srcDict] = dstDict;
            foreach (var entry in srcDict.EntrySet()) {
                var key = entry.Key;
                if (!COSName.K.Equals(key) && !COSName.Pg.Equals(key) && !COSName.P.Equals(key)) {
                    dstDict.SetItem(key, entry.Value);
                }
            }
            if (COSName.Objr.Equals(type)) {
                var srcObj = srcDict.GetCOSDictionary(COSName.Obj);
                var dstObj = JavaCompat.MapGet(this.outer.annotDictMap, srcObj);
                if (dstObj != null) {
                    dstDict.SetItem(COSName.Obj, dstObj);
                } else {
                    if (srcObj != null) {
                        RemovePossibleOrphanAnnotation(srcObj, srcDict, currentPageDict, dstDict);
                    }
                }
                if (dstDict.Count == 1) {
                    return null;
                }
                if (dstPageDict == null
                    && dstParent is COSDictionary
                    && ((COSDictionary)dstParent).GetCOSDictionary(COSName.Pg) == null
                ) {
                    return null;
                }
            }
            if (!COSName.Objr.Equals(type) && !COSName.Mcr.Equals(type)) {
                dstDict.SetItem(COSName.P, dstParent);
            }
            dstDict.SetItem(COSName.Pg, dstPageDict);
            var cloneKid =
                CreateClone(kid, dstDict, dstPageDict != null ? dstPageDict : currentPageDict);
            if (cloneKid == null && kid != null) {
                return null;
            }
            if (dstPageDict == null && cloneKid == null && currentPageDict == null) {
                return null;
            }
            dstDict.SetItem(COSName.K, cloneKid);
            var id = dstDict.GetString(COSName.Id);
            if (id != null) {
                this.outer.idSet.Add(id);
            }
            var s = dstDict.GetCOSName(COSName.S);
            if (s != null) {
                this.outer.roleSet.Add(s);
            }
            return dstDict;
        }

        internal bool HasMCIDs(COSBase kid) {
            if (kid is COSInteger) {
                return true;
            }
            if (kid is COSArray) {
                var ar = (COSArray)kid;
                for (int i = 0; i < ar.Count; ++i) {
                    if (ar.GetObject(i) is COSInteger) {
                        return true;
                    }
                }
            }
            return false;
        }

        internal void RemovePossibleOrphanAnnotation(
            COSDictionary srcObj,
            COSDictionary srcDict,
            COSDictionary currentPageDict,
            COSDictionary dstDict
        ) {
            var objType = srcObj.GetDictionaryObject(COSName.Type);
            var objSubtype = srcObj.GetDictionaryObject(COSName.Subtype);
            if (COSName.Annot.Equals(objType) || COSName.Link.Equals(objSubtype)) {
                var srcPageDict = srcDict.GetCOSDictionary(COSName.Pg);
                if (srcPageDict == null) {
                    srcPageDict = currentPageDict;
                }
                if (srcPageDict != null) {
                    var annotationArray = srcPageDict.GetCOSArray(COSName.Annots);
                    if (annotationArray == null || annotationArray.IndexOfObject(srcObj) == -1) {
                        LOG.LogWarning(
                            "An annotation OBJ that isn't in the page has been removed from the structure tree"
                        );
                        dstDict.RemoveItem(COSName.Obj);
                    }
                }
            }
        }

        readonly Splitter outer;
    }

    void ProcessResources(
        PDResources res,
        IDictionary<int, ICOSObjectable> srcNumberTreeAsMap,
        IDictionary<int, ICOSObjectable> dstNumberTreeAsMap,
        ISet<COSDictionary> visited
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (res == null) {
            return;
        }
        if (visited.Contains(res.COSObject)) {
            return;
        }
        visited.Add(res.COSObject);
        foreach (var name in res.XObjectNames) {
            var xObject = res.GetXObject(name);
            int sp2 = -1;
            if (xObject is PDFormXObject) {
                sp2 = ((PDFormXObject)xObject).StructParents;
                ProcessResources(
                    ((PDFormXObject)xObject).Resources,
                    srcNumberTreeAsMap,
                    dstNumberTreeAsMap,
                    visited
                );
            } else {
                if (xObject is PDImageXObject) {
                    sp2 = ((PDImageXObject)xObject).StructParent;
                }
            }
            if (sp2 != -1) {
                CloneTreeElement(srcNumberTreeAsMap, dstNumberTreeAsMap, sp2);
            }
        }
    }

    public virtual void SetSplitAtPage(int split) {
        if (split <= 0) {
            throw new ArgumentException("Number of pages is smaller than one");
        }
        this.splitLength = split;
    }

    public virtual void SetStartPage(int start) {
        if (start <= 0) {
            throw new ArgumentException("Start page is smaller than one");
        }
        this.startPage = start;
    }

    public virtual void SetEndPage(int end) {
        if (end <= 0) {
            throw new ArgumentException("End page is smaller than one");
        }
        if (end < this.startPage) {
            throw new ArgumentException("End page is smaller than startPage");
        }
        this.endPage = end;
    }

    void ProcessPages() {
        foreach (var page in this.sourceDocument.Pages) {
            if (this.currentPageNumber + 1 >= this.startPage
                && this.currentPageNumber + 1 <= this.endPage
            ) {
                ProcessPage(page);
                this.currentPageNumber++;
            } else {
                if (this.currentPageNumber > this.endPage) {
                    break;
                } else {
                    this.currentPageNumber++;
                }
            }
        }
    }

    void CreateNewDocumentIfNecessary() {
        if (SplitAtPage(this.currentPageNumber) || this.currentDestinationDocument == null) {
            this.currentDestinationDocument = CreateNewDocument();
            this.destinationDocuments.Add(this.currentDestinationDocument);
            this.pageDictMap = JavaCompat.NewJavaDictionary<COSDictionary, COSDictionary>();
            this.pageDictMaps.Add(this.pageDictMap);
            this.annotDictMap = JavaCompat.NewJavaDictionary<COSDictionary, COSDictionary>();
            this.annotDictMaps.Add(this.annotDictMap);
        }
    }

    protected internal virtual bool SplitAtPage(int pageNumber) {
        return JavaCompat.IntegralRemainder(
                pageNumber + 1 - Math.Max(1, this.startPage),
                this.splitLength
            ) == 0;
    }

    protected internal virtual PDDocument CreateNewDocument() {
        PDDocument document = this.streamCacheCreateFunction != null
            ? new PDDocument(this.streamCacheCreateFunction)
            : new PDDocument();
        document.Document.Version = SourceDocument.Version;
        var sourceDocumentInformation = SourceDocument.DocumentInformation;
        if (sourceDocumentInformation != null) {
            var sourceDocumentInformationDictionary = sourceDocumentInformation.COSObject;
            var destDocumentInformationDictionary = new COSDictionary();
            foreach (var key in sourceDocumentInformationDictionary.KeySet()) {
                var value = sourceDocumentInformationDictionary.GetDictionaryObject(key);
                if (value is COSDictionary) {
                    LOG.LogWarning(
                        "Nested entry for key '{KeyValue}' skipped in document information dictionary",
                        key.Value
                    );
                    if (this.sourceDocument.DocumentCatalog.COSObject
                        == this.sourceDocument.DocumentInformation.COSObject
                    ) {
                        LOG.LogWarning("/Root and /Info share the same dictionary");
                    }
                    continue;
                }
                if (COSName.Type.Equals(key)) {
                    continue;
                }
                destDocumentInformationDictionary.SetItem(key, value);
            }
            document.DocumentInformation = new PDDocumentInformation(destDocumentInformationDictionary);
        }
        var destCatalog = document.DocumentCatalog;
        var sourceCatalog = SourceDocument.DocumentCatalog;
        destCatalog.ViewerPreferences = sourceCatalog.ViewerPreferences;
        destCatalog.Language = sourceCatalog.Language;
        destCatalog.MarkInfo = sourceCatalog.MarkInfo;
        destCatalog.Metadata = sourceCatalog.Metadata;
        destCatalog.COSObject.ResetImportedObjectKeys();
        return document;
    }

    protected internal virtual void ProcessPage(PDPage page) {
        CreateNewDocumentIfNecessary();
        var imported = DestinationDocument.ImportPage(page);
        if (page.Resources != null && !page.COSObject.ContainsKey(COSName.Resources)) {
            imported.Resources = page.Resources;
            LOG.LogInformation("Resources imported in Splitter");
        }
        if (imported.COSObject.ContainsKey(COSName.B)) {
            imported.COSObject.RemoveItem(COSName.B);
            LOG.LogWarning("/B entry (beads) removed by splitter");
        }
        ProcessAnnotations(imported);
        this.pageDictMap[page.COSObject] = imported.COSObject;
    }

    void ProcessAnnotations(PDPage imported) {
        var annotations = imported.Annotations;
        if (annotations.Count == 0) {
            return;
        }
        IList<PDAnnotation> clonedAnnotations = new List<PDAnnotation>(annotations.Count);
        foreach (var annotation in annotations) {
            var clonedDict = new COSDictionary(annotation.COSObject);
            var annotationClone = PDAnnotation.CreateAnnotation(clonedDict);
            this.annotDictMap[annotation.COSObject] = clonedDict;
            clonedAnnotations.Add(annotationClone);
            if (annotationClone is PDAnnotationLink) {
                var link = (PDAnnotationLink)annotationClone;
                PDDestination srcDestination = null;
                try {
                    srcDestination = link.Destination;
                } catch (IOException ex) {
                    LOG.LogWarning(
                        ex,
                        "Incorrect destination in link annotation on page {Value} is removed",
                        this.currentPageNumber + 1
                    );
                    link.Destination = (PDDestination)null;
                }
                PDAction action = null;
                if (srcDestination == null) {
                    action = link.Action;
                    if (action is PDActionGoTo) {
                        var goToAction = (PDActionGoTo)action;
                        try {
                            srcDestination = goToAction.Destination;
                        } catch (IOException ex) {
                            LOG.LogWarning(
                                ex,
                                "GoToAction with incorrect destination in link annotation on page {Value} is removed",
                                this.currentPageNumber + 1
                            );
                            link.Action = (PDAction)null;
                        }
                    }
                }
                if (srcDestination is PDNamedDestination) {
                    srcDestination = this.sourceDocument.DocumentCatalog.FindNamedDestinationPage(
                        (PDNamedDestination)srcDestination
                    );
                }
                if (srcDestination is PDPageDestination) {
                    var destinationPage = ((PDPageDestination)srcDestination).Page;
                    if (destinationPage != null) {
                        var clonedDestinationArray = new COSArray(
                            JavaCompat.ToListValues(
                                ((COSArray)((PDPageDestination)srcDestination).COSObject).ToList()
                            )
                        );
                        var dstDestination =
                            (PDPageDestination)PDDestination.Create(clonedDestinationArray);
                        this.destToFixMap[dstDestination] = imported;
                        if (action != null) {
                            var clonedActionDict = new COSDictionary(action.COSObject);
                            var dstAction = (PDActionGoTo)PDActionFactory.CreateAction(clonedActionDict);
                            dstAction.Destination = dstDestination;
                            link.Action = dstAction;
                        } else {
                            link.Destination = dstDestination;
                        }
                    }
                }
            }
            if (annotationClone is PDAnnotationWidget
                && annotationClone.COSObject.ContainsKey(COSName.Parent)
            ) {
                annotationClone.COSObject.RemoveItem(COSName.Parent);
            }
            if (annotation.Page != null) {
                annotationClone.Page = imported;
            }
        }
        foreach (var annotation in clonedAnnotations) {
            if (annotation is PDAnnotationMarkup) {
                var annotationPopup = ((PDAnnotationMarkup)annotation).Popup;
                if (annotationPopup == null) {
                    continue;
                }
                var clonedPopupDict =
                    JavaCompat.MapGet(this.annotDictMap, annotationPopup.COSObject);
                if (clonedPopupDict != null) {
                    annotation.COSObject.SetItem(COSName.Popup, clonedPopupDict);
                } else {
                    clonedPopupDict = new COSDictionary(annotationPopup.COSObject);
                    this.annotDictMap[annotationPopup.COSObject] = clonedPopupDict;
                    var annotationPopupClone =
                        (PDAnnotationPopup)PDAnnotation.CreateAnnotation(clonedPopupDict);
                    annotationPopupClone.Parent = (PDAnnotationMarkup)annotation;
                    ((PDAnnotationMarkup)annotation).Popup = annotationPopupClone;
                    if (annotationPopupClone.Page != null) {
                        annotationPopupClone.Page = imported;
                    }
                }
            }
            if (annotation is PDAnnotationPopup) {
                var annotationMarkup = ((PDAnnotationPopup)annotation).Parent;
                if (annotationMarkup == null) {
                    continue;
                }
                var clonedMarkupDict =
                    JavaCompat.MapGet(this.annotDictMap, annotationMarkup.COSObject);
                annotation.COSObject.SetItem(COSName.Parent, clonedMarkupDict);
            }
        }
        imported.Annotations = clonedAnnotations;
    }

    protected internal PDDocument SourceDocument => this.sourceDocument;

    protected internal PDDocument DestinationDocument => this.currentDestinationDocument;

    public Splitter() {
        this.splitLength = 1;
        this.startPage = int.MinValue;
        this.endPage = int.MaxValue;
        this.streamCacheCreateFunction = null;
    }
}
