// Mechanically translated from: org/apache/pdfbox/pdmodel/PDDocument.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdfWriter;
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.PdfCarton.PdModel.Fixup;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel;

public class PDDocument : IDisposable {
    static readonly int[] RESERVE_BYTE_RANGE;

    static readonly ILogger LOG;

    static PDDocument() {
        RESERVE_BYTE_RANGE = new int[] { 0, 1000000000, 1000000000, 1000000000 };
        LOG = PdfCartonLogger.For(typeof(PDDocument));
        {
            try {
                var raster = DrawingHelpers.CreateBandedRaster(
                    DrawingHelpers.DATA_BUFFER_TYPE_BYTE,
                    1,
                    1,
                    3,
                    new PixelPoint(0, 0)
                );
                PDDeviceRGB.Instance.ToRGBImage(raster);
            } catch (IOException ex) {
                LOG.LogDebug(ex, "voodoo error");
            } catch (DllNotFoundException ex) {
                LOG.LogDebug(ex, "UnsatisfiedLinkError");
            }
        }
    }

    readonly COSDocument document = null;

    PDDocumentInformation documentInformation = null;

    PDDocumentCatalog documentCatalog = null;

    PDEncryption encryption = null;

    bool allSecurityToBeRemoved = default;

    long? documentId = null;

    readonly IRandomAccessRead pdfSource = null;

    AccessPermission accessPermission = null;

    readonly ISet<PDFont> fontsToSubset = new HashSet<PDFont>();

    readonly ISet<TrueTypeFont> fontsToClose = new HashSet<TrueTypeFont>();

    ISignatureInterface signInterface = null;

    SigningSupport signingSupport = null;

    IResourceCache resourceCache = ResourceCacheFactory.CreateResourceCache();

    bool signatureAdded = false;

    public PDDocument() : this(IOUtils.CreateMemoryOnlyStreamCache()) { }

    public PDDocument(StreamCacheCreateFunction streamCacheCreateFunction) {
        this.document = new COSDocument(streamCacheCreateFunction);
        this.document.DocumentState.SetParsing(false);
        this.pdfSource = null;
        var trailer = new COSDictionary();
        this.document.Trailer = trailer;
        var rootDictionary = new COSDictionary();
        trailer.SetItem(COSName.Root, rootDictionary);
        rootDictionary.SetItem(COSName.Type, COSName.Catalog);
        rootDictionary.SetItem(COSName.Version, COSName.GetPDFName("1.4"));
        var pages = new COSDictionary();
        rootDictionary.SetItem(COSName.Pages, pages);
        pages.SetItem(COSName.Type, COSName.Pages);
        var kidsArray = new COSArray();
        pages.SetItem(COSName.Kids, kidsArray);
        pages.SetItem(COSName.Count, COSInteger.Zero);
    }

    public PDDocument(COSDocument doc) : this(doc, (IRandomAccessRead)null) { }

    public PDDocument(COSDocument doc, IRandomAccessRead source)
        : this(doc, source, (AccessPermission)null) { }

    public PDDocument(COSDocument doc, IRandomAccessRead source, AccessPermission permission) {
        this.document = doc;
        this.document.DocumentState.SetParsing(false);
        this.pdfSource = source;
        this.accessPermission = permission;
    }

    public virtual void AddPage(PDPage page) {
        Pages.Add(page);
    }

    public virtual void AddSignature(PDSignature sigObject) {
        AddSignature(sigObject, new SignatureOptions());
    }

    public virtual void AddSignature(PDSignature sigObject, SignatureOptions options) {
        AddSignature(sigObject, (ISignatureInterface)null, options);
    }

    public virtual void AddSignature(
        PDSignature sigObject,
        ISignatureInterface signatureInterface
    ) {
        AddSignature(sigObject, signatureInterface, new SignatureOptions());
    }

    public virtual void AddSignature(
        PDSignature sigObject,
        ISignatureInterface signatureInterface,
        SignatureOptions options
    ) {
        if (this.signatureAdded) {
            throw new InvalidOperationException("Only one signature may be added in a document");
        }
        this.signatureAdded = true;
        var preferredSignatureSize = options.PreferredSignatureSize;
        if (preferredSignatureSize > 0) {
            sigObject.Contents = new byte[preferredSignatureSize];
        } else {
            sigObject.Contents = new byte[SignatureOptions.DefaultSignatureSize];
        }
        sigObject.ByteRange = RESERVE_BYTE_RANGE;
        this.signInterface = signatureInterface;
        var pageTree = Pages;
        var pageCount = pageTree.Count;
        if (pageCount == 0) {
            throw new InvalidOperationException("Cannot sign an empty document");
        }
        var catalog = DocumentCatalog;
        var acroForm = catalog.GetAcroForm((IPDDocumentFixup)null);
        ((ICOSUpdateInfo)catalog.COSObject).IsNeedToBeUpdated = true;
        if (acroForm == null) {
            acroForm = new PDAcroForm(this);
            catalog.AcroForm = acroForm;
        } else {
            ((ICOSUpdateInfo)acroForm.COSObject).IsNeedToBeUpdated = true;
        }
        PDSignatureField signatureField = null;
        var fieldArray = acroForm.COSObject.GetCOSArray(COSName.Fields);
        if (fieldArray != null) {
            ((ICOSUpdateInfo)fieldArray).IsNeedToBeUpdated = true;
            signatureField = FindSignatureField(acroForm.FieldIterator, sigObject);
        } else {
            acroForm.COSObject.SetItem(COSName.Fields, new COSArray());
        }
        PDAnnotationWidget firstWidget;
        PDPage page;
        if (signatureField == null) {
            signatureField = new PDSignatureField(acroForm);
            signatureField.Value = sigObject;
            firstWidget = signatureField.Widgets[0];
            var startIndex = Math.Min(Math.Max(options.Page, 0), pageCount - 1);
            page = pageTree.Get(startIndex);
            firstWidget.Page = page;
        } else {
            firstWidget = signatureField.Widgets[0];
            ((ICOSUpdateInfo)sigObject.COSObject).IsNeedToBeUpdated = true;
            page = null;
        }
        firstWidget.IsPrinted = true;
        var acroFormFields = acroForm.Fields;
        acroForm.COSObject.IsDirect = true;
        acroForm.IsSignaturesExist = true;
        acroForm.IsAppendOnly = true;
        var checkFields = CheckSignatureField(acroForm.FieldIterator, signatureField);
        if (checkFields) {
            ((ICOSUpdateInfo)signatureField.COSObject).IsNeedToBeUpdated = true;
        } else {
            acroFormFields.Add(signatureField);
        }
        var visualSignature = options.VisualSignature;
        if (visualSignature == null) {
            PrepareNonVisibleSignature(firstWidget);
        } else {
            PrepareVisibleSignature(firstWidget, acroForm, visualSignature);
        }
        if (page != null) {
            var annotations = page.Annotations;
            if (!(checkFields
                && annotations is COSArrayList<PDAnnotation>
                && acroFormFields is COSArrayList<PDField>
                && JavaCompat.Equals(
                    ((COSArrayList<object>)annotations).ToList(),
                    ((COSArrayList<object>)acroFormFields).ToList()
                )
            )) {
                if (CheckSignatureAnnotation(annotations, firstWidget)) {
                    ((ICOSUpdateInfo)firstWidget.COSObject).IsNeedToBeUpdated = true;
                } else {
                    annotations.Add(firstWidget);
                }
            }
            page.Annotations = annotations;
            ((ICOSUpdateInfo)page.COSObject).IsNeedToBeUpdated = true;
        }
    }

    PDSignatureField FindSignatureField(
        IJavaIterator<PDField> fieldIterator,
        PDSignature sigObject
    ) {
        PDSignatureField signatureField = null;
        while (fieldIterator.HasNext) {
            var pdField = fieldIterator.Next();
            if (pdField is PDSignatureField) {
                var signature = ((PDSignatureField)pdField).Signature;
                if (signature != null && object.Equals(signature.COSObject, sigObject.COSObject)) {
                    signatureField = (PDSignatureField)pdField;
                    break;
                }
            }
        }
        return signatureField;
    }

    bool CheckSignatureField(
        IJavaIterator<PDField> fieldIterator,
        PDSignatureField signatureField
    ) {
        while (fieldIterator.HasNext) {
            var field = fieldIterator.Next();
            if (field is PDSignatureField && object.Equals(field.COSObject, signatureField.COSObject)) {
                return true;
            }
        }
        return false;
    }

    bool CheckSignatureAnnotation(IList<PDAnnotation> annotations, PDAnnotationWidget widget) {
        foreach (var annotation in annotations) {
            if (object.Equals(annotation.COSObject, widget.COSObject)) {
                return true;
            }
        }
        return false;
    }

    void PrepareNonVisibleSignature(PDAnnotationWidget firstWidget) {
        firstWidget.Rectangle = new PDRectangle();
        var appearanceDictionary = new PDAppearanceDictionary();
        var appearanceStream = new PDAppearanceStream(this);
        appearanceStream.BBox = new PDRectangle();
        appearanceDictionary.SetNormalAppearance(appearanceStream);
        firstWidget.Appearance = appearanceDictionary;
    }

    void PrepareVisibleSignature(
        PDAnnotationWidget firstWidget,
        PDAcroForm acroForm,
        COSDocument visualSignature
    ) {
        bool annotFound = false;
        bool sigFieldFound = false;
        var cosObjects = JavaCompat.ToListValues(
            JavaCompat.Map(
                JavaCompat.Stream(JavaCompat.MapKeySet(visualSignature.XrefTable)),
                visualSignature.GetObjectFromPool
            )
        );
        foreach (var cosObject in cosObjects) {
            var @base = cosObject.GetObject();
            if (@base is COSDictionary) {
                var cosBaseDict = (COSDictionary)@base;
                if (!annotFound && COSName.Annot.Equals(cosBaseDict.GetCOSName(COSName.Type))) {
                    AssignSignatureRectangle(firstWidget, cosBaseDict);
                    annotFound = true;
                }
                var apDict = cosBaseDict.GetCOSDictionary(COSName.Ap);
                if (apDict != null
                    && !sigFieldFound
                    && COSName.Sig.Equals(cosBaseDict.GetCOSName(COSName.Ft))
                ) {
                    AssignAppearanceDictionary(firstWidget, apDict);
                    AssignAcroFormDefaultResource(acroForm, cosBaseDict);
                    sigFieldFound = true;
                }
                if (annotFound && sigFieldFound) {
                    break;
                }
            }
        }
        if (!annotFound || !sigFieldFound) {
            throw new ArgumentException("Template is missing required objects");
        }
    }

    void AssignSignatureRectangle(PDAnnotationWidget firstWidget, COSDictionary annotDict) {
        var existingRectangle = firstWidget.Rectangle;
        if (existingRectangle == null || existingRectangle.COSArray.Count != 4) {
            var rectArray = annotDict.GetCOSArray(COSName.Rect);
            var rect = new PDRectangle(rectArray);
            firstWidget.Rectangle = rect;
        }
    }

    void AssignAppearanceDictionary(PDAnnotationWidget firstWidget, COSDictionary apDict) {
        var ap = new PDAppearanceDictionary(apDict);
        apDict.IsDirect = true;
        firstWidget.Appearance = ap;
    }

    void AssignAcroFormDefaultResource(PDAcroForm acroForm, COSDictionary newDict) {
        var newDR = newDict.GetCOSDictionary(COSName.Dr);
        if (newDR != null) {
            var defaultResources = acroForm.DefaultResources;
            if (defaultResources == null) {
                acroForm.COSObject.SetItem(COSName.Dr, newDR);
                newDR.IsDirect = true;
                ((ICOSUpdateInfo)newDR).IsNeedToBeUpdated = true;
            } else {
                var oldDR = defaultResources.COSObject;
                var newXObject = newDR.GetCOSDictionary(COSName.Xobject);
                var oldXObject = oldDR.GetCOSDictionary(COSName.Xobject);
                if (newXObject != null && oldXObject != null) {
                    oldXObject.AddAll(newXObject);
                    ((ICOSUpdateInfo)oldDR).IsNeedToBeUpdated = true;
                }
            }
        }
    }

    public virtual void RemovePage(PDPage page) {
        Pages.Remove(page);
    }

    public virtual void RemovePage(int pageNumber) {
        Pages.Remove(pageNumber);
    }

    public virtual PDPage ImportPage(PDPage page) {
        var importedPage = new PDPage(new COSDictionary(page.COSObject), this.resourceCache);
        importedPage.COSObject.RemoveItem(COSName.Parent);
        var dest = new PDStream(this, page.GetContents(), COSName.FlateDecode);
        importedPage.SetContents(dest);
        importedPage.COSObject.ResetImportedObjectKeys();
        AddPage(importedPage);
        importedPage.CropBox = new PDRectangle(page.CropBox.COSArray);
        importedPage.MediaBox = new PDRectangle(page.MediaBox.COSArray);
        importedPage.Rotation = page.Rotation;
        if (page.Resources != null && !page.COSObject.ContainsKey(COSName.Resources)) {
            LOG.LogWarning("inherited resources of source document are not imported to destination page");
            LOG.LogWarning("call importedPage.setResources(page.getResources()) to do this");
        }
        return importedPage;
    }

    public virtual COSDocument Document => this.document;

    public virtual PDDocumentInformation DocumentInformation {
        get {
            if (this.documentInformation == null) {
                var trailer = this.document.Trailer;
                var infoDic = trailer.GetCOSDictionary(COSName.Info);
                if (infoDic == null) {
                    infoDic = new COSDictionary();
                    trailer.SetItem(COSName.Info, infoDic);
                }
                this.documentInformation = new PDDocumentInformation(infoDic);
            }
            return this.documentInformation;
        }
        set {
            this.documentInformation = value;
            this.document.Trailer.SetItem(COSName.Info, value.COSObject);
        }
    }

    public virtual PDDocumentCatalog DocumentCatalog {
        get {
            if (this.documentCatalog == null) {
                var trailer = this.document.Trailer;
                var dictionary = trailer.GetCOSDictionary(COSName.Root);
                if (dictionary != null) {
                    this.documentCatalog = new PDDocumentCatalog(this, dictionary);
                } else {
                    this.documentCatalog = new PDDocumentCatalog(this);
                }
            }
            return this.documentCatalog;
        }
    }

    public virtual bool IsEncrypted => this.document.IsEncrypted;

    public virtual PDEncryption Encryption {
        get {
            if (this.encryption == null && IsEncrypted) {
                this.encryption = new PDEncryption(this.document.EncryptionDictionary);
            }
            return this.encryption;
        }
    }

    public virtual void SetEncryptionDictionary(PDEncryption encryption) {
        this.encryption = encryption;
    }

    public virtual PDSignature LastSignatureDictionary {
        get {
            var signatureDictionaries = GetSignatureDictionaries();
            var size = signatureDictionaries.Count;
            if (size > 0) {
                return signatureDictionaries[size - 1];
            }
            return null;
        }
    }

    public virtual IList<PDSignatureField> GetSignatureFields() {
        IList<PDSignatureField> fields = new List<PDSignatureField>();
        var acroForm = DocumentCatalog.GetAcroForm((IPDDocumentFixup)null);
        if (acroForm != null) {
            foreach (var field in acroForm.FieldTree) {
                if (field is PDSignatureField) {
                    fields.Add((PDSignatureField)field);
                }
            }
        }
        return fields;
    }

    public virtual IList<PDSignature> GetSignatureDictionaries() {
        IList<PDSignature> signatures = new List<PDSignature>();
        foreach (var field in GetSignatureFields()) {
            var value = field.COSObject.GetCOSDictionary(COSName.V);
            if (value != null) {
                signatures.Add(new PDSignature(value));
            }
        }
        return signatures;
    }

    public virtual void RegisterTrueTypeFontForClosing(TrueTypeFont ttf) {
        this.fontsToClose.Add(ttf);
    }

    internal virtual ISet<PDFont> FontsToSubset => this.fontsToSubset;

    public virtual void Save(string fileName) {
        Save(JavaCompat.NewJavaFile(fileName));
    }

    public virtual void Save(FileInfo file) {
        Save(file, CompressParameters.DefaultCompression);
    }

    public virtual void Save(Stream output) {
        Save(output, CompressParameters.DefaultCompression);
    }

    public virtual void Save(FileInfo file, CompressParameters compressParameters) {
        if (JavaCompat.FileExists(file) && ((JavaFile)file).Length > 0) {
            LOG.LogWarning(
                "You are overwriting the existing file {FileName}, this will produce a corrupted file if you're also reading from it",
                file.Name
            );
        }
        using (var bufferedOutputStream = new BufferedStream(JavaCompat.OpenFileOutput(file))) {
            Save(bufferedOutputStream, compressParameters);
        }
    }

    public virtual void Save(string fileName, CompressParameters compressParameters) {
        Save(JavaCompat.NewJavaFile(fileName), compressParameters);
    }

    public virtual void Save(Stream output, CompressParameters compressParameters) {
        if (this.document.IsClosed) {
            throw new IOException("Cannot save a document which has been closed");
        }
        this.document.IsXRefStream =
            compressParameters != null && CompressParameters.NoCompression != compressParameters;
        SubsetDesignatedFonts();
        var writer = new COSWriter(output, compressParameters);
        writer.Write(this);
    }

    void SubsetDesignatedFonts() {
        foreach (var font in this.fontsToSubset) {
            font.Subset();
        }
        this.fontsToSubset.Clear();
    }

    public virtual void SaveIncremental(Stream output) {
        SubsetDesignatedFonts();
        if (this.pdfSource == null) {
            throw new InvalidOperationException("document was not loaded from a file or a stream");
        }
        var writer = new COSWriter(output, this.pdfSource);
        writer.Write(this, this.signInterface);
    }

    public virtual void SaveIncremental(Stream output, ISet<COSDictionary> objectsToWrite) {
        SubsetDesignatedFonts();
        if (this.pdfSource == null) {
            throw new InvalidOperationException("document was not loaded from a file or a stream");
        }
        var writer = new COSWriter(output, this.pdfSource, objectsToWrite);
        writer.Write(this, this.signInterface);
    }

    public virtual IExternalSigningSupport SaveIncrementalForExternalSigning(Stream output) {
        SubsetDesignatedFonts();
        if (this.pdfSource == null) {
            throw new InvalidOperationException("document was not loaded from a file or a stream");
        }
        PDSignature foundSignature = null;
        foreach (var sig in GetSignatureDictionaries()) {
            foundSignature = sig;
            if (((ICOSUpdateInfo)sig.COSObject).IsNeedToBeUpdated) {
                break;
            }
        }
        if (foundSignature == null) {
            throw new InvalidOperationException("document does not contain signature fields");
        }
        var byteRange = foundSignature.ByteRange;
        if (!JavaCompat.ArrayEquals(byteRange, RESERVE_BYTE_RANGE)) {
            throw new InvalidOperationException(
                "signature reserve byte range has been changed after addSignature(), please set the byte range that existed after addSignature()"
            );
        }
        var writer = new COSWriter(output, this.pdfSource);
        writer.Write(this);
        this.signingSupport = new SigningSupport(writer);
        return this.signingSupport;
    }

    public virtual PDPage GetPage(int pageIndex) {
        return DocumentCatalog.Pages.Get(pageIndex);
    }

    public virtual PDPageTree Pages => DocumentCatalog.Pages;

    public virtual int NumberOfPages => DocumentCatalog.Pages.Count;

    public virtual void Dispose() {
        if (!this.document.IsClosed) {
            IOException firstException = null;
            if (this.signingSupport != null) {
                firstException = IOUtils.CloseAndLogException(
                    this.signingSupport,
                    LOG,
                    "SigningSupport",
                    firstException
                );
            }
            firstException =
                IOUtils.CloseAndLogException(this.document, LOG, "COSDocument", firstException);
            if (this.pdfSource != null) {
                firstException = IOUtils.CloseAndLogException(
                    this.pdfSource,
                    LOG,
                    "RandomAccessRead pdfSource",
                    firstException
                );
            }
            foreach (var ttf in this.fontsToClose) {
                firstException =
                    IOUtils.CloseAndLogException(ttf, LOG, "TrueTypeFont", firstException);
            }
            if (firstException != null) {
                throw firstException;
            }
        }
    }

    public virtual void Protect(ProtectionPolicy policy) {
        if (IsAllSecurityToBeRemoved) {
            LOG.LogWarning(
                "do not call setAllSecurityToBeRemoved(true) before calling protect(), as protect() implies setAllSecurityToBeRemoved(false)"
            );
            IsAllSecurityToBeRemoved = false;
        }
        if (!IsEncrypted) {
            this.encryption = new PDEncryption();
        }
        var securityHandler = SecurityHandlerFactory.Instance.NewSecurityHandlerForPolicy(policy);
        if (securityHandler == null) {
            throw new IOException($"No security handler for policy {policy}");
        }
        Encryption.SecurityHandler = securityHandler;
    }

    public virtual AccessPermission CurrentAccessPermission {
        get {
            if (this.accessPermission == null) {
                this.accessPermission = AccessPermission.OwnerAccessPermission;
            }
            return this.accessPermission;
        }
    }

    public virtual bool IsAllSecurityToBeRemoved {
        get => this.allSecurityToBeRemoved;
        set => this.allSecurityToBeRemoved = value;
    }

    public virtual long? DocumentId {
        get => this.documentId;
        set => this.documentId = value;
    }

    public virtual float Version {
        get {
            var headerVersionFloat = Document.Version;
            if (headerVersionFloat >= 1.4F) {
                var catalogVersion = DocumentCatalog.Version;
                float catalogVersionFloat = -1;
                if (catalogVersion != null) {
                    try {
                        catalogVersionFloat = JavaCompat.ParseFloat(catalogVersion);
                    } catch (JavaNumberFormatException exception) {
                        LOG.LogError(
                            exception,
                            "Can't extract the version number of the document catalog."
                        );
                    }
                }
                return Math.Max(catalogVersionFloat, headerVersionFloat);
            } else {
                return headerVersionFloat;
            }
        }
        set {
            var currentVersion = Version;
            if (JavaCompat.CompareFloat(value, currentVersion) == 0) {
                return;
            }
            if (value < currentVersion) {
                LOG.LogError("It's not allowed to downgrade the version of a pdf.");
                return;
            }
            if (Document.Version >= 1.4F) {
                DocumentCatalog.Version = JavaCompat.StringValueOf(value);
            } else {
                Document.Version = value;
            }
        }
    }

    public virtual IResourceCache ResourceCache {
        get => this.resourceCache;
        set => this.resourceCache = value;
    }
}
