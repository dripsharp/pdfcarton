// Mechanically translated from: org/apache/pdfbox/multipdf/PDFMergerUtility.java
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
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.PdfCarton.PdModel.Interactive.ViewerPreferences;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.MultiPdf;

public class PDFMergerUtility {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDFMergerUtility));

    readonly IList<object> sources = null;

    string destinationFileName = null;

    Stream destinationStream = null;

    bool ignoreAcroFormErrors = false;

    PDDocumentInformation destinationDocumentInformation = null;

    PDMetadata destinationMetadata = null;

    DocumentMergeMode documentMergeMode = DocumentMergeMode.PdfboxLegacyMode;

    AcroFormMergeMode acroFormMergeMode = AcroFormMergeMode.PdfboxLegacyMode;

    public PDFMergerUtility() {
        this.sources = new List<object>();
    }

    public virtual AcroFormMergeMode AcroFormMergeMode {
        get => this.acroFormMergeMode;
        set => this.acroFormMergeMode = value;
    }

    public virtual DocumentMergeMode DocumentMergeMode {
        get => this.documentMergeMode;
        set => this.documentMergeMode = value;
    }

    public virtual string DestinationFileName {
        get => this.destinationFileName;
        set => this.destinationFileName = value;
    }

    public virtual Stream DestinationStream {
        get => this.destinationStream;
        set => this.destinationStream = value;
    }

    public virtual PDDocumentInformation DestinationDocumentInformation {
        get => this.destinationDocumentInformation;
        set => this.destinationDocumentInformation = value;
    }

    public virtual PDMetadata DestinationMetadata {
        get => this.destinationMetadata;
        set => this.destinationMetadata = value;
    }

    public virtual void AddSource(string source) {
        AddSource(JavaCompat.NewJavaFile(source));
    }

    public virtual void AddSource(FileInfo source) {
        this.sources.Add(source);
    }

    public virtual void AddSource(IRandomAccessRead source) {
        this.sources.Add(source);
    }

    public virtual void AddSources(IList<IRandomAccessRead> sourcesList) {
        JavaCompat.AddAll(this.sources, sourcesList);
    }

    public virtual void MergeDocuments(StreamCacheCreateFunction streamCacheCreateFunction) {
        MergeDocuments(streamCacheCreateFunction, CompressParameters.DefaultCompression);
    }

    public virtual void MergeDocuments(
        StreamCacheCreateFunction streamCacheCreateFunction,
        CompressParameters compressParameters
    ) {
        if (this.documentMergeMode == DocumentMergeMode.PdfboxLegacyMode) {
            LegacyMergeDocuments(streamCacheCreateFunction, compressParameters);
        } else {
            if (this.documentMergeMode == DocumentMergeMode.OptimizeResourcesMode) {
                OptimizedMergeDocuments(streamCacheCreateFunction, compressParameters);
            }
        }
    }

    void OptimizedMergeDocuments(
        StreamCacheCreateFunction streamCacheCreateFunction,
        CompressParameters compressParameters
    ) {
        StreamCacheCreateFunction strmCacheFunc = streamCacheCreateFunction != null
            ? streamCacheCreateFunction
            : IOUtils.CreateMemoryOnlyStreamCache();
        using (var destination = new PDDocument(strmCacheFunc)) {
            var cloner = new PDFCloneUtility(destination);
            var destinationPageTree = destination.Pages;
            foreach (var sourceObject in this.sources) {
                PDDocument sourceDoc = null;
                try {
                    if (sourceObject is FileInfo) {
                        sourceDoc = Loader.LoadPDF((FileInfo)sourceObject);
                    } else {
                        sourceDoc = Loader.LoadPDF((IRandomAccessRead)sourceObject);
                    }
                    foreach (var page in sourceDoc.Pages) {
                        var newPage = new PDPage(cloner.CloneForNewDocument(page.COSObject));
                        newPage.CropBox = page.CropBox;
                        newPage.MediaBox = page.MediaBox;
                        newPage.Rotation = page.Rotation;
                        var resources = page.Resources;
                        if (resources != null) {
                            newPage.Resources =
                                new PDResources(cloner.CloneForNewDocument(resources.COSObject));
                        } else {
                            newPage.Resources = new PDResources();
                        }
                        destinationPageTree.Add(newPage);
                    }
                } finally {
                    IOUtils.CloseQuietly(sourceDoc);
                }
            }
            if (this.destinationStream == null) {
                destination.Save(this.destinationFileName, compressParameters);
            } else {
                destination.Save(this.destinationStream, compressParameters);
            }
        }
    }

    void LegacyMergeDocuments(
        StreamCacheCreateFunction streamCacheCreateFunction,
        CompressParameters compressParameters
    ) {
        if (this.sources.Count > 0) {
            StreamCacheCreateFunction strmCacheFunc = streamCacheCreateFunction != null
                ? streamCacheCreateFunction
                : IOUtils.CreateMemoryOnlyStreamCache();
            using (var destination = new PDDocument(strmCacheFunc)) {
                foreach (var sourceObject in this.sources) {
                    PDDocument sourceDoc;
                    if (sourceObject is FileInfo) {
                        sourceDoc = Loader.LoadPDF((FileInfo)sourceObject);
                    } else {
                        sourceDoc = Loader.LoadPDF((IRandomAccessRead)sourceObject);
                    }
                    try {
                        AppendDocument(destination, sourceDoc);
                    } finally {
                        IOUtils.CloseAndLogException(
                            sourceDoc,
                            LOG,
                            "PDDocument",
                            (IOException)null
                        );
                    }
                }
                if (this.destinationDocumentInformation != null) {
                    destination.DocumentInformation = this.destinationDocumentInformation;
                }
                if (this.destinationMetadata != null) {
                    destination.DocumentCatalog.Metadata = this.destinationMetadata;
                }
                if (this.destinationStream == null) {
                    destination.Save(this.destinationFileName, compressParameters);
                } else {
                    destination.Save(this.destinationStream, compressParameters);
                }
            }
        }
    }

    public virtual void AppendDocument(PDDocument destination, PDDocument source) {
        var cloner = new PDFCloneUtility(destination);
        if (source.Document.IsClosed) {
            throw new IOException("Error: source PDF is closed.");
        }
        if (destination.Document.IsClosed) {
            throw new IOException("Error: destination PDF is closed.");
        }
        var srcCatalog = source.DocumentCatalog;
        if (IsDynamicXfa(srcCatalog.AcroForm)) {
            throw new IOException(
                "Error: can't merge source document containing dynamic XFA form content."
            );
        }
        var destInfo = destination.DocumentInformation;
        var srcInfo = source.DocumentInformation;
        MergeInto(srcInfo.COSObject, destInfo.COSObject, cloner, JavaCompat.EmptySet<COSName>());
        var destVersion = destination.Version;
        var srcVersion = source.Version;
        if (destVersion < srcVersion) {
            destination.Version = srcVersion;
        }
        var destCatalog = destination.DocumentCatalog;
        MergeAcroForm(cloner, destCatalog, srcCatalog);
        var destThreads = destCatalog.COSObject.GetCOSArray(COSName.Threads);
        var srcThreads =
            cloner.CloneForNewDocument(destCatalog.COSObject.GetCOSArray(COSName.Threads));
        if (destThreads == null) {
            destCatalog.COSObject.SetItem(COSName.Threads, srcThreads);
        } else {
            destThreads.AddAll(srcThreads);
        }
        var destNames = destCatalog.Names;
        var srcNames = srcCatalog.Names;
        if (srcNames != null) {
            if (destNames == null) {
                destCatalog.COSObject.SetItem(
                    COSName.Names,
                    cloner.CloneForNewDocument(srcNames.COSObject)
                );
            } else {
                cloner.CloneMerge(srcNames, destNames);
            }
        }
        if (destNames != null && destNames.COSObject.ContainsKey(COSName.IdTree)) {
            destNames.COSObject.RemoveItem(COSName.IdTree);
            LOG.LogWarning("Removed /IDTree from /Names dictionary, doesn't belong there");
        }
        var srcDests = srcCatalog.Dests;
        if (srcDests != null) {
            var destDests = destCatalog.Dests;
            if (destDests == null) {
                destCatalog.COSObject.SetItem(
                    COSName.Dests,
                    cloner.CloneForNewDocument(srcDests.COSObject)
                );
            } else {
                cloner.CloneMerge(srcDests, destDests);
            }
        }
        var srcOutline = srcCatalog.DocumentOutline;
        if (srcOutline != null) {
            var destOutline = destCatalog.DocumentOutline;
            if (destOutline == null || destOutline.FirstChild == null) {
                var cloned = new PDDocumentOutline(cloner.CloneForNewDocument(srcOutline.COSObject));
                destCatalog.DocumentOutline = cloned;
            } else {
                ISet<COSDictionary> visited = new HashSet<COSDictionary>();
                var destLastOutlineItem = destOutline.FirstChild;
                while (true) {
                    if (!visited.Add(destLastOutlineItem.COSObject)) {
                        LOG.LogWarning(
                            "Outline ignored: {COSObject}",
                            destLastOutlineItem.COSObject
                        );
                        break;
                    }
                    var outlineItem = destLastOutlineItem.NextSibling;
                    if (outlineItem == null) {
                        break;
                    }
                    destLastOutlineItem = outlineItem;
                }
                foreach (var item in srcOutline.Children()) {
                    var clonedDict = cloner.CloneForNewDocument(item.COSObject);
                    clonedDict.RemoveItem(COSName.Prev);
                    clonedDict.RemoveItem(COSName.Next);
                    var clonedItem = new PDOutlineItem(clonedDict);
                    destLastOutlineItem.InsertSiblingAfter(clonedItem);
                    destLastOutlineItem = destLastOutlineItem.NextSibling;
                }
            }
        }
        var srcLabels = srcCatalog.COSObject.GetCOSDictionary(COSName.PageLabels);
        if (srcLabels != null) {
            var destPageCount = destination.NumberOfPages;
            COSArray destNums;
            var destLabels = destCatalog.COSObject.GetCOSDictionary(COSName.PageLabels);
            if (destLabels == null) {
                destLabels = new COSDictionary();
                destNums = new COSArray();
                destLabels.SetItem(COSName.Nums, destNums);
                destCatalog.COSObject.SetItem(COSName.PageLabels, destLabels);
            } else {
                destNums = destLabels.GetCOSArray(COSName.Nums);
            }
            var srcNums = srcLabels.GetCOSArray(COSName.Nums);
            if (srcNums != null) {
                var startSize = destNums.Count;
                for (int i = 0; i < srcNums.Count; i += 2) {
                    var @base = srcNums.GetObject(i);
                    if (@base is not COSNumber) {
                        LOG.LogError(
                            "page labels ignored, index {I} should be a number, but is {Base}",
                            i,
                            @base
                        );
                        while (destNums.Count > startSize) {
                            destNums.Remove(startSize);
                        }
                        break;
                    }
                    var labelIndex = (COSNumber)@base;
                    long labelIndexValue = labelIndex.IntValue;
                    destNums.Add(COSInteger.Get(labelIndexValue + destPageCount));
                    destNums.Add(cloner.CloneForNewDocument(srcNums.GetObject(i + 1)));
                }
            }
        }
        var destMetadata = destCatalog.COSObject.GetCOSStream(COSName.Metadata);
        var srcMetadata = srcCatalog.COSObject.GetCOSStream(COSName.Metadata);
        if (destMetadata == null && srcMetadata != null) {
            try {
                var newStream =
                    new PDStream(destination, srcMetadata.CreateInputStream(), (COSName)null);
                MergeInto(
                    srcMetadata,
                    newStream.COSObject,
                    cloner,
                    new HashSet<COSName>(JavaCompat.AsList(COSName.Filter, COSName.Length))
                );
                destCatalog.COSObject.SetItem(COSName.Metadata, newStream);
            } catch (IOException ex) {
                LOG.LogError(ex, "Metadata skipped because it could not be read");
            }
        }
        var destOCP = destCatalog.COSObject.GetCOSDictionary(COSName.Ocproperties);
        var srcOCP = srcCatalog.COSObject.GetCOSDictionary(COSName.Ocproperties);
        if (destOCP == null && srcOCP != null) {
            destCatalog.COSObject.SetItem(COSName.Ocproperties, cloner.CloneForNewDocument(srcOCP));
        } else {
            if (destOCP != null && srcOCP != null) {
                cloner.CloneMerge(srcOCP, destOCP);
            }
        }
        MergeOutputIntents(srcCatalog, destCatalog, cloner);
        bool mergeStructTree = false;
        int destParentTreeNextKey = -1;
        IDictionary<int, ICOSObjectable> srcNumberTreeAsMap = null;
        IDictionary<int, ICOSObjectable> destNumberTreeAsMap = null;
        var srcStructTree = srcCatalog.StructureTreeRoot;
        var destStructTree = destCatalog.StructureTreeRoot;
        if (destStructTree == null && srcStructTree != null) {
            destStructTree = new PDStructureTreeRoot();
            destCatalog.StructureTreeRoot = destStructTree;
            destStructTree.ParentTree = new PDNumberTreeNode(typeof(PDParentTreeValue));
            foreach (var page in destCatalog.Pages) {
                page.COSObject.RemoveItem(COSName.StructParents);
                foreach (var ann in page.Annotations) {
                    ann.COSObject.RemoveItem(COSName.StructParent);
                }
            }
        }
        if (destStructTree != null) {
            var destParentTree = destStructTree.ParentTree;
            destParentTreeNextKey = destStructTree.ParentTreeNextKey;
            if (destParentTree != null) {
                destNumberTreeAsMap = GetNumberTreeAsMap(destParentTree);
                if (destParentTreeNextKey < 0) {
                    if (destNumberTreeAsMap.Count == 0) {
                        destParentTreeNextKey = 0;
                    } else {
                        destParentTreeNextKey =
                            JavaCompat.CollectionMax(JavaCompat.MapKeySet(destNumberTreeAsMap)) + 1;
                    }
                }
                if (destParentTreeNextKey >= 0 && srcStructTree != null) {
                    var srcParentTree = srcStructTree.ParentTree;
                    if (srcParentTree != null) {
                        srcNumberTreeAsMap = GetNumberTreeAsMap(srcParentTree);
                        if (srcNumberTreeAsMap.Count > 0) {
                            mergeStructTree = true;
                        }
                    }
                }
            }
        }
        IDictionary<COSDictionary, COSDictionary> objMapping =
            JavaCompat.NewJavaDictionary<COSDictionary, COSDictionary>();
        var destinationPageTree = destination.Pages;
        foreach (var page in srcCatalog.Pages) {
            var newPage = new PDPage(cloner.CloneForNewDocument(page.COSObject));
            if (!mergeStructTree) {
                newPage.COSObject.RemoveItem(COSName.StructParents);
                foreach (var ann in newPage.Annotations) {
                    ann.COSObject.RemoveItem(COSName.StructParent);
                }
            }
            newPage.CropBox = page.CropBox;
            newPage.MediaBox = page.MediaBox;
            newPage.Rotation = page.Rotation;
            var resources = page.Resources;
            if (resources != null) {
                newPage.Resources = new PDResources(cloner.CloneForNewDocument(resources.COSObject));
            } else {
                newPage.Resources = new PDResources();
            }
            if (mergeStructTree) {
                UpdateStructParentEntries(newPage, destParentTreeNextKey);
                objMapping[page.COSObject] = newPage.COSObject;
                var oldAnnots = page.Annotations;
                var newAnnots = newPage.Annotations;
                for (int i = 0; i < oldAnnots.Count; i++) {
                    objMapping[oldAnnots[i].COSObject] = newAnnots[i].COSObject;
                }
            }
            destinationPageTree.Add(newPage);
        }
        MergeOpenAction(srcCatalog, destCatalog, cloner);
        if (mergeStructTree) {
            this.updatedReferences.Clear();
            UpdatePageReferences(cloner, srcNumberTreeAsMap, objMapping);
            this.updatedReferences.Clear();
            int maxSrcKey = -1;
            foreach (var entry in JavaCompat.MapEntrySet(srcNumberTreeAsMap)) {
                var srcKey = JavaCompat.UnboxObject<int>(entry.Key);
                maxSrcKey = Math.Max(srcKey, maxSrcKey);
                var value = entry.Value;
                if (value != null) {
                    value = cloner.CloneForNewDocument(value.COSObject);
                    destNumberTreeAsMap[destParentTreeNextKey + srcKey] = value;
                }
            }
            destParentTreeNextKey += maxSrcKey + 1;
            var newParentTreeNode = new PDNumberTreeNode(typeof(PDParentTreeValue));
            newParentTreeNode.Numbers =
                JavaCompat.CastDictionary<int, ICOSObjectable>(destNumberTreeAsMap);
            destStructTree.ParentTree = newParentTreeNode;
            destStructTree.ParentTreeNextKey = destParentTreeNextKey;
            MergeKEntries(cloner, srcStructTree, destStructTree);
            MergeRoleMap(srcStructTree, destStructTree, cloner);
            MergeIDTree(cloner, srcStructTree, destStructTree);
            MergeMarkInfo(destCatalog, srcCatalog);
            MergeLanguage(destCatalog, srcCatalog);
            MergeViewerPreferences(destCatalog, srcCatalog, cloner);
        }
    }

    void MergeOpenAction(
        PDDocumentCatalog srcCatalog,
        PDDocumentCatalog dstCatalog,
        PDFCloneUtility cloner
    ) {
        IPDDestinationOrAction srcOpenAction = null;
        IPDDestinationOrAction dstOpenAction = null;
        try {
            dstOpenAction = dstCatalog.OpenAction;
            srcOpenAction = srcCatalog.OpenAction;
        } catch (IOException ex) {
            LOG.LogError(ex, "Invalid OpenAction ignored");
        }
        if (dstOpenAction == null && srcOpenAction != null) {
            var clonedOpenActionBase = cloner.CloneForNewDocument(srcOpenAction.COSObject);
            PDDestination openActionDestination = null;
            if (clonedOpenActionBase is COSDictionary) {
                var action = PDActionFactory.CreateAction((COSDictionary)clonedOpenActionBase);
                if (action is PDActionGoTo) {
                    openActionDestination = ((PDActionGoTo)action).Destination;
                }
                dstCatalog.OpenAction = action;
            } else {
                if (clonedOpenActionBase is COSArray) {
                    openActionDestination = PDDestination.Create(clonedOpenActionBase);
                    dstCatalog.OpenAction = openActionDestination;
                }
            }
            if (openActionDestination is PDPageDestination) {
                var page = ((PDPageDestination)openActionDestination).Page;
                if (page != null && dstCatalog.Pages.IndexOf(page) == -1) {
                    LOG.LogWarning("OpenAction entry ignored because destination page doesn't exist");
                    dstCatalog.OpenAction = (IPDDestinationOrAction)null;
                }
            }
        }
    }

    void MergeViewerPreferences(
        PDDocumentCatalog destCatalog,
        PDDocumentCatalog srcCatalog,
        PDFCloneUtility cloner
    ) {
        var srcViewerPreferences = srcCatalog.ViewerPreferences;
        if (srcViewerPreferences == null) {
            return;
        }
        var destViewerPreferences = destCatalog.ViewerPreferences;
        if (destViewerPreferences == null) {
            destViewerPreferences = new PDViewerPreferences();
            destCatalog.ViewerPreferences = destViewerPreferences;
        }
        MergeInto(
            srcViewerPreferences.COSObject,
            destViewerPreferences.COSObject,
            cloner,
            JavaCompat.EmptySet<COSName>()
        );
        if (srcViewerPreferences.HideToolbar || destViewerPreferences.HideToolbar) {
            destViewerPreferences.HideToolbar = true;
        }
        if (srcViewerPreferences.HideMenubar || destViewerPreferences.HideMenubar) {
            destViewerPreferences.HideMenubar = true;
        }
        if (srcViewerPreferences.HideWindowUI || destViewerPreferences.HideWindowUI) {
            destViewerPreferences.HideWindowUI = true;
        }
        if (srcViewerPreferences.FitWindow || destViewerPreferences.FitWindow) {
            destViewerPreferences.FitWindow = true;
        }
        if (srcViewerPreferences.CenterWindow || destViewerPreferences.CenterWindow) {
            destViewerPreferences.CenterWindow = true;
        }
        if (srcViewerPreferences.DisplayDocTitle || destViewerPreferences.DisplayDocTitle) {
            destViewerPreferences.DisplayDocTitle = true;
        }
    }

    void MergeLanguage(PDDocumentCatalog destCatalog, PDDocumentCatalog srcCatalog) {
        if (destCatalog.Language == null) {
            var srcLanguage = srcCatalog.Language;
            if (srcLanguage != null) {
                destCatalog.Language = srcLanguage;
            }
        }
    }

    void MergeMarkInfo(PDDocumentCatalog destCatalog, PDDocumentCatalog srcCatalog) {
        var destMark = destCatalog.MarkInfo;
        var srcMark = srcCatalog.MarkInfo;
        if (destMark == null) {
            destMark = new PDMarkInfo();
        }
        if (srcMark == null) {
            srcMark = new PDMarkInfo();
        }
        destMark.IsMarked = true;
        destMark.IsSuspect = srcMark.IsSuspect || destMark.IsSuspect;
        destMark.IsSuspect = srcMark.UsesUserProperties || destMark.UsesUserProperties;
        destCatalog.MarkInfo = destMark;
    }

    void MergeKEntries(
        PDFCloneUtility cloner,
        PDStructureTreeRoot srcStructTree,
        PDStructureTreeRoot destStructTree
    ) {
        var srcKEntry = srcStructTree.K;
        var srcKArray = new COSArray();
        var clonedSrcKEntry = cloner.CloneForNewDocument(srcKEntry);
        if (clonedSrcKEntry is COSArray) {
            srcKArray.AddAll((COSArray)clonedSrcKEntry);
        } else {
            if (clonedSrcKEntry is COSDictionary) {
                srcKArray.Add(clonedSrcKEntry);
            }
        }
        if (srcKArray.Count == 0) {
            return;
        }
        var dstKArray = new COSArray();
        var dstKEntry = destStructTree.K;
        if (dstKEntry is COSArray) {
            dstKArray.AddAll((COSArray)dstKEntry);
        } else {
            if (dstKEntry is COSDictionary) {
                dstKArray.Add(dstKEntry);
            }
        }
        if (dstKArray.Count == 1 && dstKArray.GetObject(0) is COSDictionary) {
            var topKDict = (COSDictionary)dstKArray.GetObject(0);
            if (COSName.Document.Equals(topKDict.GetCOSName(COSName.S))) {
                var kLevelOneArray = topKDict.GetCOSArray(COSName.K);
                if (kLevelOneArray != null) {
                    var onlyDocuments = HasOnlyDocumentsOrParts(kLevelOneArray);
                    if (onlyDocuments) {
                        kLevelOneArray.AddAll(srcKArray);
                        UpdateParentEntry(kLevelOneArray, topKDict, COSName.Part);
                        return;
                    }
                }
            }
        }
        if (dstKArray.Count == 0) {
            UpdateParentEntry(srcKArray, destStructTree.COSObject, (COSName)null);
            destStructTree.K = srcKArray;
            return;
        }
        dstKArray.AddAll(srcKArray);
        var kLevelZeroDict = new COSDictionary();
        COSName newStructureType = HasOnlyDocumentsOrParts(dstKArray) ? COSName.Part : (COSName)null;
        UpdateParentEntry(dstKArray, kLevelZeroDict, newStructureType);
        kLevelZeroDict.SetItem(COSName.K, dstKArray);
        kLevelZeroDict.SetItem(COSName.P, destStructTree);
        kLevelZeroDict.SetItem(COSName.S, COSName.Document);
        destStructTree.K = kLevelZeroDict;
    }

    bool HasOnlyDocumentsOrParts(COSArray kLevelOneArray) {
        for (int i = 0; i < kLevelOneArray.Count; ++i) {
            var @base = kLevelOneArray.GetObject(i);
            if (@base is not COSDictionary) {
                return false;
            }
            var dict = (COSDictionary)@base;
            var sEntry = dict.GetCOSName(COSName.S);
            if (!COSName.Document.Equals(sEntry) && !COSName.Part.Equals(sEntry)) {
                return false;
            }
        }
        return true;
    }

    void UpdateParentEntry(COSArray kArray, COSDictionary newParent, COSName newStructureType) {
        for (int i = 0; i < kArray.Count; i++) {
            var subEntry = kArray.GetObject(i);
            if (subEntry is COSDictionary) {
                var dictEntry = (COSDictionary)subEntry;
                dictEntry.SetItem(COSName.P, newParent);
                if (newStructureType != null) {
                    dictEntry.SetItem(COSName.S, newStructureType);
                }
            }
        }
    }

    void MergeIDTree(
        PDFCloneUtility cloner,
        PDStructureTreeRoot srcStructTree,
        PDStructureTreeRoot destStructTree
    ) {
        if (srcStructTree == null) {
            return;
        }
        var srcIDTree = srcStructTree.IDTree;
        if (srcIDTree == null) {
            return;
        }
        var destIDTree = destStructTree.IDTree;
        if (destIDTree == null) {
            destIDTree = new PDStructureElementNameTreeNode();
        }
        var srcNames = GetIDTreeAsMap(srcIDTree);
        var destNames = GetIDTreeAsMap(destIDTree);
        foreach (var entry in JavaCompat.MapEntrySet(srcNames)) {
            if (JavaCompat.MapContainsKey(destNames, entry.Key)) {
                LOG.LogWarning("key '{Key}' already exists in destination IDTree", entry.Key);
            } else {
                if (entry.Value != null) {
                    var structureElement =
                        new PDStructureElement(cloner.CloneForNewDocument(entry.Value.COSObject));
                    destNames[entry.Key] = structureElement;
                }
            }
        }
        destIDTree = new PDStructureElementNameTreeNode();
        destIDTree.Names = destNames;
        destStructTree.IDTree = destIDTree;
    }

    internal static IDictionary<string, PDStructureElement> GetIDTreeAsMap(
        PDNameTreeNode<PDStructureElement> idTree,
        ISet<COSBase> visited = null
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        // Kids can name the same node many times, so each is read once.
        visited ??= new HashSet<COSBase>();
        if (idTree == null) {
            return new JavaLinkedHashMap<string, PDStructureElement>();
        }
        var names = idTree.Names;
        if (names == null) {
            names = new JavaLinkedHashMap<string, PDStructureElement>();
        } else {
            names = new JavaLinkedHashMap<string, PDStructureElement>(
                JavaCompat.CastDictionary<string, PDStructureElement>(names)
            );
        }
        var kids = idTree.Kids;
        if (kids != null) {
            foreach (var kid in kids) {
                if (!visited.Add(kid.COSObject)) {
                    continue;
                }
                JavaCompat.MapPutAll(
                    names,
                    JavaCompat.CastDictionary<string, PDStructureElement>(
                        GetIDTreeAsMap(kid, visited)
                    )
                );
            }
        }
        return names;
    }

    internal static IDictionary<int, ICOSObjectable> GetNumberTreeAsMap(
        PDNumberTreeNode tree,
        ISet<COSBase> visited = null
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        // Kids can name the same node many times, so each is read once.
        visited ??= new HashSet<COSBase>();
        if (tree == null) {
            return new JavaLinkedHashMap<int, ICOSObjectable>();
        }
        var numbers = tree.Numbers;
        if (numbers == null) {
            numbers = new JavaLinkedHashMap<int, ICOSObjectable>();
        } else {
            numbers = new JavaLinkedHashMap<int, ICOSObjectable>(
                JavaCompat.CastDictionary<int, ICOSObjectable>(numbers)
            );
        }
        var kids = tree.Kids;
        if (kids != null) {
            foreach (var kid in kids) {
                if (!visited.Add(kid.COSObject)) {
                    continue;
                }
                JavaCompat.MapPutAll(
                    numbers,
                    JavaCompat.CastDictionary<int, ICOSObjectable>(GetNumberTreeAsMap(kid, visited))
                );
            }
        }
        return numbers;
    }

    void MergeRoleMap(
        PDStructureTreeRoot srcStructTree,
        PDStructureTreeRoot destStructTree,
        PDFCloneUtility cloner
    ) {
        var srcDict = srcStructTree.COSObject.GetCOSDictionary(COSName.RoleMap);
        if (srcDict == null) {
            return;
        }
        var destDict = destStructTree.COSObject.GetCOSDictionary(COSName.RoleMap);
        if (destDict == null) {
            destStructTree.COSObject.SetItem(COSName.RoleMap, cloner.CloneForNewDocument(srcDict));
            return;
        }
        foreach (var entry in srcDict.Items) {
            var destValue = destDict.GetDictionaryObject(entry.Key);
            if (destValue != null && object.Equals(destValue, entry.Value)) {
                continue;
            }
            if (destDict.ContainsKey(entry.Key)) {
                LOG.LogWarning("key '{Key}' already exists in destination RoleMap", entry.Key);
            } else {
                destDict.SetItem(entry.Key, cloner.CloneForNewDocument(entry.Value));
            }
        }
    }

    void MergeAcroForm(
        PDFCloneUtility cloner,
        PDDocumentCatalog destCatalog,
        PDDocumentCatalog srcCatalog
    ) {
        try {
            var destAcroForm = destCatalog.AcroForm;
            var srcAcroForm = srcCatalog.AcroForm;
            if (destAcroForm == null && srcAcroForm != null) {
                var form = cloner.CloneForNewDocument(srcAcroForm.COSObject);
                destCatalog.COSObject.SetItem(COSName.AcroForm, form);
                if (form.GetCOSArray(COSName.Fields) is COSArray fields) {
                    WriteSharedKidsOnce(fields);
                }
            } else {
                if (srcAcroForm != null) {
                    if (this.acroFormMergeMode == AcroFormMergeMode.PdfboxLegacyMode) {
                        AcroFormLegacyMode(cloner, destAcroForm, srcAcroForm);
                    } else {
                        if (this.acroFormMergeMode == AcroFormMergeMode.JoinFormFieldsMode) {
                            AcroFormJoinFieldsMode(cloner, destAcroForm, srcAcroForm);
                        }
                    }
                    if (srcCatalog.LacksFieldAppearances) {
                        destAcroForm.SetNeedAppearances(true);
                        destCatalog.LacksFieldAppearances = true;
                    }
                }
            }
        } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
            if (!this.ignoreAcroFormErrors) {
                throw new IOException(null, e);
            }
        }
    }

    void AcroFormJoinFieldsMode(
        PDFCloneUtility cloner,
        PDAcroForm destAcroForm,
        PDAcroForm srcAcroForm
    ) {
        AcroFormLegacyMode(cloner, destAcroForm, srcAcroForm);
    }

    internal void AcroFormLegacyMode(
        PDFCloneUtility cloner,
        PDAcroForm destAcroForm,
        PDAcroForm srcAcroForm
    ) {
        var srcFields = srcAcroForm.Fields;
        COSArray destFields;
        if (srcFields.Count > 0) {
            string prefix = "dummyFieldName";
            var prefixLength = prefix.Length;
            var usedNames = new UsedFieldNames(destAcroForm, srcFields);
            foreach (var fieldName in usedNames.AddDestinationFields()) {
                if (fieldName != null && fieldName.StartsWith(prefix, StringComparison.Ordinal)) {
                    var suffix = fieldName.Substring(prefixLength);
                    if (JavaCompat.StringMatches(suffix, "\\d+")) {
                        this.nextFieldNum =
                            Math.Max(this.nextFieldNum, JavaCompat.ParseInt(suffix, 10) + 1);
                    }
                }
            }
            var @base = destAcroForm.COSObject.GetItem(COSName.Fields);
            bool addsToForm = @base is COSArray;
            if (addsToForm) {
                destFields = (COSArray)@base;
            } else {
                destFields = new COSArray();
            }
            var dstFields = new List<COSBase>(srcFields.Count);
            foreach (var srcField in srcFields) {
                var dstField = cloner.CloneForNewDocument(srcField.COSObject);
                dstFields.Add(dstField);
                if (usedNames.Contains(srcField.FullyQualifiedName)) {
                    dstField.SetString(COSName.T, $"{prefix}{this.nextFieldNum++}");
                    usedNames.WasNamed(dstField);
                }
                destFields.Add(dstField);
                if (addsToForm) {
                    usedNames.Add(dstField);
                }
            }
            destAcroForm.COSObject.SetItem(COSName.Fields, destFields);
            WriteSharedKidsOnce(dstFields);
        }
    }

    // The copy of an array is written inside each object that has it. Many fields can share a long
    // array of kids, so such an array becomes an object of its own again.
    static void WriteSharedKidsOnce(IEnumerable<COSBase> copiedFields) {
        var seen = new HashSet<COSBase>();
        var open = new Stack<COSDictionary>();
        foreach (var copy in copiedFields) {
            if (copy is COSDictionary topField && seen.Add(topField)) {
                open.Push(topField);
            }
            while (open.Count > 0) {
                var kids = open.Pop().GetCOSArray(COSName.Kids);
                if (kids == null) {
                    continue;
                }
                if (!seen.Add(kids)) {
                    kids.IsDirect = false;
                    continue;
                }
                for (int i = 0; i < kids.Count; i++) {
                    if (kids.GetObject(i) is COSDictionary kid && seen.Add(kid)) {
                        open.Push(kid);
                    }
                }
            }
        }
    }

    // Which full names of the source's top fields the destination's fields already have. PDFBox looks
    // through all fields of the destination again for each field of the source. This looks at each
    // field once, and builds no full names, because those of nested fields can be far longer than the
    // file.
    sealed class UsedFieldNames {
        readonly PDAcroForm form;

        // The source's names, sorted, so that those with the same start are next to each other.
        readonly string[] names;

        readonly bool[] used;

        bool namelessUsed;

        // The dictionaries seen so far, and whether each is a field.
        readonly Dictionary<COSDictionary, bool> seen = new Dictionary<COSDictionary, bool>();

        // Fields can share an array of kids. Only the first field that gets to a kid has it, as in
        // PDFieldTree, so each array is read once.
        readonly Dictionary<COSArray, Kids> kidsOf = new Dictionary<COSArray, Kids>();

        // The merge gives new names to top fields, and those can be kids of others too.
        readonly NamedKids namedKids = new NamedKids(kidsGetNames: true);

        internal UsedFieldNames(PDAcroForm form, IEnumerable<PDField> sourceFields) {
            this.form = form;
            var distinct = new HashSet<string>(StringComparer.Ordinal);
            foreach (var field in sourceFields) {
                var name = field.FullyQualifiedName;
                if (name != null) {
                    distinct.Add(name);
                }
            }
            this.names = new string[distinct.Count];
            distinct.CopyTo(this.names);
            Array.Sort(this.names, StringComparer.Ordinal);
            this.used = new bool[this.names.Length];
        }

        internal bool Contains(string name) {
            if (name == null) {
                return this.namelessUsed;
            }
            int index = Array.BinarySearch(this.names, name, StringComparer.Ordinal);
            return index >= 0 && this.used[index];
        }

        // Adds the fields that the form has now, and returns their partial names.
        internal IEnumerable<string> AddDestinationFields() {
            var fields = this.form.COSObject.GetCOSArray(COSName.Fields);
            for (int i = 0; fields != null && i < fields.Count; i++) {
                if (fields.GetObject(i) is COSDictionary field) {
                    foreach (var name in AddTree(field)) {
                        yield return name;
                    }
                }
            }
        }

        internal void WasNamed(COSDictionary topField) => this.namedKids.WasNamed(topField);

        internal void Add(COSDictionary topField) {
            foreach (var _ in AddTree(topField)) { }
        }

        IEnumerable<string> AddTree(COSDictionary topField) {
            bool isNew = !this.seen.ContainsKey(topField);
            var field = isNew ? See(topField) : null;
            if (!this.seen[topField]) {
                yield break;
            }
            var partialName = topField.GetString(COSName.T);
            var start = Use(new NameStart(0, this.names.Length, -1), partialName);
            yield return partialName;
            var open = new Stack<(Kids Kids, NameStart Parent)>();
            Open(field, start, open);
            while (open.Count > 0) {
                var (kids, parent) = open.Peek();
                if (kids.Next >= kids.Array.Count) {
                    open.Pop();
                    continue;
                }
                if (kids.Array.GetObject(kids.Next++) is COSDictionary kid
                    && !this.seen.ContainsKey(kid)
                ) {
                    field = See(kid);
                    if (field != null) {
                        partialName = kid.GetString(COSName.T);
                        start = Use(parent, partialName);
                        yield return partialName;
                        Open(field, start, open);
                    }
                }
            }
        }

        PDField See(COSDictionary dictionary) {
            var field = PDField.FromDictionary(
                this.form,
                dictionary,
                (PDNonTerminalField)null,
                this.namedKids
            );
            this.seen[dictionary] = field != null;
            return field;
        }

        void Open(PDField field, NameStart name, Stack<(Kids, NameStart)> open) {
            if (field is PDNonTerminalField
                && field.COSObject.GetCOSArray(COSName.Kids) is COSArray array
            ) {
                if (!this.kidsOf.TryGetValue(array, out var kids)) {
                    this.kidsOf[array] = kids = new Kids(array);
                }
                open.Push((kids, name));
            }
        }

        // Marks the full name of a field as used. See PDField.FullyQualifiedName.
        NameStart Use(NameStart parent, string partialName) {
            var name = parent;
            if (partialName != null) {
                name = parent.Length < 0
                    ? new NameStart(parent.First, parent.End, 0)
                    : Append(parent, ".");
                name = Append(name, partialName);
            }
            if (name.Length < 0) {
                this.namelessUsed = true;
            } else if (name.First < name.End && this.names[name.First].Length == name.Length) {
                // The shortest of the names with the same start is the first.
                this.used[name.First] = true;
            }
            return name;
        }

        NameStart Append(NameStart start, string text) {
            if (start.First == start.End) {
                return start;
            }
            int first = Find(start.First, start.End, start.Length, text, 0);
            return new NameStart(
                first,
                Find(first, start.End, start.Length, text, 1),
                start.Length + text.Length
            );
        }

        // The first of the names whose part at an index compares to a text as given, or higher.
        int Find(int low, int high, int index, string text, int comparison) {
            while (low < high) {
                int middle = low + (high - low) / 2;
                if (string.CompareOrdinal(this.names[middle], index, text, 0, text.Length) < comparison) {
                    low = middle + 1;
                } else {
                    high = middle;
                }
            }
            return low;
        }

        // The full name of a field, as the names from First to End that start with it. Length is -1
        // if the field has no name.
        readonly struct NameStart {
            internal readonly int First;

            internal readonly int End;

            internal readonly int Length;

            internal NameStart(int first, int end, int length) {
                this.First = first;
                this.End = end;
                this.Length = length;
            }
        }

        sealed class Kids {
            internal readonly COSArray Array;

            internal int Next;

            internal Kids(COSArray array) {
                this.Array = array;
            }
        }
    }

    void MergeOutputIntents(
        PDDocumentCatalog srcCatalog,
        PDDocumentCatalog destCatalog,
        PDFCloneUtility cloner
    ) {
        var srcOutputIntents = srcCatalog.OutputIntents;
        var dstOutputIntents = destCatalog.OutputIntents;
        foreach (var srcOI in srcOutputIntents) {
            var srcOCI = srcOI.OutputConditionIdentifier;
            if (srcOCI != null && "Custom" != srcOCI) {
                bool skip = false;
                foreach (var dstOI in dstOutputIntents) {
                    if (srcOCI == dstOI.OutputConditionIdentifier) {
                        skip = true;
                        break;
                    }
                }
                if (skip) {
                    continue;
                }
            }
            destCatalog.AddOutputIntent(new PDOutputIntent(cloner.CloneForNewDocument(srcOI.COSObject)));
            dstOutputIntents.Add(srcOI);
        }
    }

    int nextFieldNum = 1;

    public virtual bool IsIgnoreAcroFormErrors {
        get => this.ignoreAcroFormErrors;
        set => this.ignoreAcroFormErrors = value;
    }

    // The structure elements updatePageReferences has seen. Each can be named many times.
    readonly HashSet<COSBase> updatedReferences = new HashSet<COSBase>();

    void UpdatePageReferences(
        PDFCloneUtility cloner,
        IDictionary<int, ICOSObjectable> numberTreeAsMap,
        IDictionary<COSDictionary, COSDictionary> objMapping
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        foreach (var obj in numberTreeAsMap.Values) {
            if (obj == null) {
                continue;
            }
            var val = (PDParentTreeValue)obj;
            var @base = val.COSObject;
            if (@base is COSArray) {
                UpdatePageReferences(cloner, (COSArray)@base, objMapping);
            } else {
                UpdatePageReferences(cloner, (COSDictionary)@base, objMapping);
            }
        }
    }

    void UpdatePageReferences(
        PDFCloneUtility cloner,
        COSDictionary parentTreeEntry,
        IDictionary<COSDictionary, COSDictionary> objMapping
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (!this.updatedReferences.Add(parentTreeEntry)) {
            return;
        }
        var pageDict = parentTreeEntry.GetCOSDictionary(COSName.Pg);
        if (JavaCompat.MapContainsKey(objMapping, pageDict)) {
            parentTreeEntry.SetItem(COSName.Pg, JavaCompat.MapGet(objMapping, pageDict));
        }
        var objDict = parentTreeEntry.GetCOSDictionary(COSName.Obj);
        if (objDict != null) {
            if (JavaCompat.MapContainsKey(objMapping, objDict)) {
                parentTreeEntry.SetItem(COSName.Obj, JavaCompat.MapGet(objMapping, objDict));
            } else {
                var item = parentTreeEntry.GetItem(COSName.Obj);
                if (item is COSObject) {
                    LOG.LogDebug(
                        "clone potential orphan object in structure tree: {Item}, Type: {NameAsString}, Subtype: {NameAsString2}, T: {NameAsString3}",
                        item,
                        objDict.GetNameAsString(COSName.Type),
                        objDict.GetNameAsString(COSName.Subtype),
                        objDict.GetNameAsString(COSName.T)
                    );
                } else {
                    LOG.LogDebug(
                        "clone potential orphan object in structure tree, Type: {NameAsString}, Subtype: {NameAsString2}, T: {NameAsString3}",
                        objDict.GetNameAsString(COSName.Type),
                        objDict.GetNameAsString(COSName.Subtype),
                        objDict.GetNameAsString(COSName.T)
                    );
                }
                parentTreeEntry.SetItem(COSName.Obj, cloner.CloneForNewDocument(objDict));
            }
        }
        var kSubEntry = parentTreeEntry.GetDictionaryObject(COSName.K);
        if (kSubEntry is COSArray) {
            UpdatePageReferences(cloner, (COSArray)kSubEntry, objMapping);
        } else {
            if (kSubEntry is COSDictionary) {
                UpdatePageReferences(cloner, (COSDictionary)kSubEntry, objMapping);
            }
        }
    }

    void UpdatePageReferences(
        PDFCloneUtility cloner,
        COSArray parentTreeEntry,
        IDictionary<COSDictionary, COSDictionary> objMapping
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (!this.updatedReferences.Add(parentTreeEntry)) {
            return;
        }
        for (int i = 0; i < parentTreeEntry.Count; i++) {
            var subEntry = parentTreeEntry.GetObject(i);
            if (subEntry is COSArray) {
                UpdatePageReferences(cloner, (COSArray)subEntry, objMapping);
            } else {
                if (subEntry is COSDictionary) {
                    UpdatePageReferences(cloner, (COSDictionary)subEntry, objMapping);
                }
            }
        }
    }

    void UpdateStructParentEntries(PDPage page, int structParentOffset) {
        var structParents = page.StructParents;
        if (structParents >= 0) {
            page.StructParents = structParents + structParentOffset;
        }
        var annots = page.Annotations;
        IList<PDAnnotation> newannots = new List<PDAnnotation>(annots.Count);
        JavaCompat.ForEach(
            annots,
            (annot) => {
                var structParent = annot.StructParent;
                if (structParent >= 0) {
                    annot.StructParent = structParent + structParentOffset;
                }
                newannots.Add(annot);
            }
        );
        page.Annotations = newannots;
    }

    bool IsDynamicXfa(PDAcroForm acroForm) {
        return acroForm != null && acroForm.IsXfaDynamic;
    }

    void MergeInto(
        COSDictionary src,
        COSDictionary dst,
        PDFCloneUtility cloner,
        ISet<COSName> exclude
    ) {
        foreach (var entry in src.Items) {
            if (!exclude.Contains(entry.Key) && !dst.ContainsKey(entry.Key)) {
                dst.SetItem(entry.Key, cloner.CloneForNewDocument(entry.Value));
            }
        }
    }
}

public enum AcroFormMergeMode {
    JoinFormFieldsMode,
    PdfboxLegacyMode,
}

public enum DocumentMergeMode {
    OptimizeResourcesMode,
    PdfboxLegacyMode,
}
