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
using System.Linq;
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

    // The destinations of the links on each imported page.
    Dictionary<COSDictionary, List<PDPageDestination>> destsToFix = null;

    // Of the source document, and made for the first link that needs it.
    DestinationNames destinationNames = null;

    // These are of the source document, and made for the first part that needs them.
    StructureTreeIndex structureTreeIndex = null;

    IDictionary<int, ICOSObjectable> srcNumberTreeAsMap = null;

    Dictionary<COSDictionary, List<(int Order, string Id)>> srcIds = null;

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
        this.destsToFix = [];
        this.destinationNames = null;
        this.structureTreeIndex = null;
        this.srcNumberTreeAsMap = null;
        this.srcIds = null;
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
        if (this.destsToFix.Count == 0) {
            return;
        }
        var pages = new HashSet<COSDictionary>();
        foreach (var page in destinationDocument.Pages) {
            pages.Add(page.COSObject);
        }
        foreach (var page in pages) {
            if (!this.destsToFix.TryGetValue(page, out var pageDestinations)) {
                continue;
            }
            foreach (var pageDestination in pageDestinations) {
                var srcPageDict = pageDestination.Page.COSObject;
                var dstPageDict = JavaCompat.MapGet(this.pageDictMap, srcPageDict);
                pageDestination.Page = dstPageDict != null && pages.Contains(dstPageDict)
                    ? new PDPage(dstPageDict)
                    : null;
            }
        }
    }

    void CloneStructureTree(PDDocument destinationDocument) {
        var srcStructureTreeRoot = this.sourceDocument.DocumentCatalog.StructureTreeRoot;
        if (srcStructureTreeRoot == null) {
            return;
        }
        this.structDictMap = JavaCompat.NewJavaDictionary<COSDictionary, COSDictionary>();
        // Of this part only. Java keeps those of the earlier parts too, and then names elements in the
        // ID tree that are not in the structure tree.
        this.idSet = new HashSet<string>();
        this.structureTreeIndex ??= new StructureTreeIndex(
            srcStructureTreeRoot.COSObject,
            [.. this.pageDictMaps.SelectMany(map => map.Keys)]
        );
        this.srcNumberTreeAsMap ??= PDFMergerUtility.GetNumberTreeAsMap(srcStructureTreeRoot.ParentTree);
        var dstPages = new HashSet<COSDictionary>();
        var structParents = new HashSet<int>();
        foreach (var page in destinationDocument.Pages) {
            dstPages.Add(page.COSObject);
            var sp1 = page.StructParents;
            if (sp1 != -1) {
                structParents.Add(sp1);
            }
            foreach (var ann in page.Annotations) {
                var sp2 = ann.StructParent;
                if (sp2 != -1) {
                    structParents.Add(sp2);
                }
                var normalAppearanceStream = ann.GetNormalAppearanceStream();
                if (normalAppearanceStream != null) {
                    ProcessResources(
                        normalAppearanceStream.Resources,
                        structParents,
                        new HashSet<COSDictionary>()
                    );
                }
            }
            ProcessResources(page.Resources, structParents, new HashSet<COSDictionary>());
        }
        var dstStructureTreeRoot = new PDStructureTreeRoot();
        var selection = this.structureTreeIndex.Select(
            this.pageDictMap.Keys,
            structParents.SelectMany(ParentTreeEntries)
        );
        dstStructureTreeRoot.K = new KCloner(dstPages, selection, this).CreateKidClone(
            srcStructureTreeRoot.COSObject,
            srcStructureTreeRoot.K,
            dstStructureTreeRoot.COSObject,
            (COSDictionary)null
        );
        IDictionary<int, ICOSObjectable> dstNumberTreeAsMap = new JavaLinkedHashMap<int, ICOSObjectable>();
        foreach (var sp in structParents) {
            CloneTreeElement(dstNumberTreeAsMap, sp);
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
        if (this.srcIds == null) {
            this.srcIds = [];
            var order = 0;
            foreach (var entry in PDFMergerUtility.GetIDTreeAsMap(srcIDTree)) {
                var element = entry.Value?.COSObject;
                if (element != null) {
                    if (!this.srcIds.TryGetValue(element, out var ids)) {
                        this.srcIds[element] = ids = [];
                    }
                    ids.Add((order++, entry.Key));
                }
            }
        }
        var found = new List<(int Order, string Id, COSDictionary Element)>();
        foreach (var entry in this.structDictMap) {
            if (this.srcIds.TryGetValue(entry.Key, out var ids)) {
                foreach (var (order, id) in ids) {
                    if (this.idSet.Contains(id)) {
                        found.Add((order, id, entry.Value));
                    }
                }
            }
        }
        IDictionary<string, PDStructureElement> destNames =
            JavaCompat.NewJavaDictionary<string, PDStructureElement>();
        foreach (var (_, id, element) in found.OrderBy(entry => entry.Order)) {
            destNames[id] = new PDStructureElement(element);
        }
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
        foreach (var role in this.roleSet) {
            dstDict.SetItem(role, srcDict.GetItem(role));
        }
        destStructTree.COSObject.SetItem(COSName.RoleMap, dstDict);
    }

    /// <summary>The structure elements that the source's parent tree has under this number.</summary>
    IEnumerable<COSBase> ParentTreeEntries(int sp) {
        var entry = JavaCompat.MapGet(this.srcNumberTreeAsMap, sp)?.COSObject;
        IEnumerable<COSBase> entries = entry is COSArray array
            ? Enumerable.Range(0, array.Count).Select(array.GetObject)
            : [entry];
        return entries.Where(element => element is COSDictionary);
    }

    void CloneTreeElement(IDictionary<int, ICOSObjectable> dstNumberTreeAsMap, int sp) {
        var srcObj = JavaCompat.MapGet(this.srcNumberTreeAsMap, sp);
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
        readonly HashSet<COSDictionary> dstPages;

        readonly StructureTreeIndex.Selection selection;

        // Null for an array that nothing is left of. What is left depends on the page as well: a
        // reference without one is kept only in an element that has its page.
        readonly Dictionary<
            (COSBase Array, bool IsBelowPage, bool ParentHasPage),
            COSArray
        > arrayClones = [];

        internal KCloner(
            HashSet<COSDictionary> dstPages,
            StructureTreeIndex.Selection selection,
            Splitter outer
        ) {
            this.outer = outer;

            this.dstPages = dstPages;
            this.selection = selection;
        }

        /// <summary>Clones the /K entry of a dictionary, unless nothing would be left of it.</summary>
        internal COSBase CreateKidClone(
            COSDictionary src,
            COSBase kid,
            COSDictionary dst,
            COSDictionary currentPageDict
        ) => Positions(src, currentPageDict).Count > 0
            ? CreateClone(kid, dst, currentPageDict)
            : null;

        IReadOnlyList<int> Positions(COSBase container, COSDictionary currentPageDict) =>
            this.outer.structureTreeIndex.Positions(
                container,
                this.selection,
                currentPageDict != null
            );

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
            var parentHasPage = (dstParent as COSDictionary)?.GetCOSDictionary(COSName.Pg) != null;
            var key = (src, currentPageDict != null, parentHasPage);
            if (this.arrayClones.TryGetValue(key, out var dst)) {
                if (dst != null) {
                    // Written out at each place, nested arrays could double the size at every level.
                    dst.IsDirect = false;
                }
                return dst;
            }
            dst = new COSArray();
            // First, because an array can contain itself further down.
            this.arrayClones[key] = dst;
            foreach (var position in Positions(src, currentPageDict)) {
                var base2 = ((COSArray)src).Get(position);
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
            if (dst.Count == 0) {
                this.arrayClones[key] = null;
                return null;
            }
            return dst;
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
                    if (!this.dstPages.Contains(dstPageDict)) {
                        return null;
                    }
                } else {
                    if (COSName.Mcr.Equals(type)
                        || COSName.Objr.Equals(type)
                        || this.outer.structureTreeIndex.HasMCIDs(kid)
                    ) {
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
            foreach (var entry in srcDict.Items) {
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
            var cloneKid = CreateKidClone(
                srcDict,
                kid,
                dstDict,
                dstPageDict != null ? dstPageDict : currentPageDict
            );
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

    void ProcessResources(PDResources res, ISet<int> structParents, ISet<COSDictionary> visited) {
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
                ProcessResources(((PDFormXObject)xObject).Resources, structParents, visited);
            } else {
                if (xObject is PDImageXObject) {
                    sp2 = ((PDImageXObject)xObject).StructParent;
                }
            }
            if (sp2 != -1) {
                structParents.Add(sp2);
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
        var pageDestinations = new List<PDPageDestination>();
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
                    srcDestination = FindNamedDestinationPage((PDNamedDestination)srcDestination);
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
                        pageDestinations.Add(dstDestination);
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
        if (pageDestinations.Count > 0) {
            this.destsToFix[imported.COSObject] = pageDestinations;
        }
    }

    PDPageDestination FindNamedDestinationPage(PDNamedDestination destination) {
        var catalog = this.sourceDocument.DocumentCatalog;
        if (this.destinationNames == null) {
            var root = catalog.Names?.Dests?.COSObject;
            if (root != null) {
                this.destinationNames = new DestinationNames(root);
            }
        }
        return catalog.FindNamedDestinationPage(destination, this.destinationNames);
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
