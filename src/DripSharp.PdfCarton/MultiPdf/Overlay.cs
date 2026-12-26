// Mechanically translated from: org/apache/pdfbox/multipdf/Overlay.java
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
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.MultiPdf;

public class Overlay : IDisposable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(Overlay));

    public sealed class Position {
        [JavaEnumName("FOREGROUND")]
        [JavaEnumOrdinal(0)]
        public static readonly Position Foreground = new Position();

        [JavaEnumName("BACKGROUND")]
        [JavaEnumOrdinal(1)]
        public static readonly Position Background = new Position();

        Position() { }

        public static Position[] Values() => JavaCompat.EnumValues<Position>();

        public static Position ValueOf(string name) => JavaCompat.EnumValueOf<Position>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }

    LayoutPage defaultOverlayPage = null;

    readonly IDictionary<int, LayoutPage> rotatedDefaultOverlayPagesMap =
        JavaCompat.NewJavaDictionary<int, LayoutPage>();

    LayoutPage firstPageOverlayPage = null;

    LayoutPage lastPageOverlayPage = null;

    LayoutPage oddPageOverlayPage = null;

    LayoutPage evenPageOverlayPage = null;

    readonly ISet<PDDocument> openDocumentsSet = new HashSet<PDDocument>();

    IDictionary<int, LayoutPage> specificPageOverlayLayoutPageMap =
        JavaCompat.NewJavaDictionary<int, LayoutPage>();

    Position position = Position.Background;

    string inputFileName = null;

    PDDocument inputPDFDocument = null;

    string defaultOverlayFilename = null;

    PDDocument defaultOverlayDocument = null;

    string firstPageOverlayFilename = null;

    PDDocument firstPageOverlayDocument = null;

    string lastPageOverlayFilename = null;

    PDDocument lastPageOverlayDocument = null;

    string allPagesOverlayFilename = null;

    PDDocument allPagesOverlayDocument = null;

    string oddPageOverlayFilename = null;

    PDDocument oddPageOverlayDocument = null;

    string evenPageOverlayFilename = null;

    PDDocument evenPageOverlayDocument = null;

    int numberOfOverlayPages = 0;

    bool useAllOverlayPages = false;

    bool adjustRotation = false;

    public virtual PDDocument overlay(IDictionary<int, string> specificPageOverlayMap) {
        IDictionary<string, LayoutPage> layouts = JavaCompat.NewJavaDictionary<string, LayoutPage>();
        string path;
        LoadPDFs();
        foreach (var e in JavaCompat.MapEntrySet(specificPageOverlayMap)) {
            path = e.Value;
            var layoutPage = JavaCompat.MapGet(layouts, path);
            if (layoutPage == null) {
                var doc = LoadPDF(path);
                layoutPage = CreateLayoutPageFromDocument(doc);
                layouts[path] = layoutPage;
                this.openDocumentsSet.Add(doc);
            }
            this.specificPageOverlayLayoutPageMap[e.Key] = layoutPage;
        }
        ProcessPages(this.inputPDFDocument);
        return this.inputPDFDocument;
    }

    public virtual PDDocument OverlayDocuments(
        IDictionary<int, PDDocument> specificPageOverlayDocumentMap
    ) {
        LoadPDFs();
        foreach (var e in JavaCompat.MapEntrySet(specificPageOverlayDocumentMap)) {
            var doc = e.Value;
            if (doc != null) {
                this.specificPageOverlayLayoutPageMap[e.Key] = CreateLayoutPageFromDocument(doc);
            }
        }
        ProcessPages(this.inputPDFDocument);
        return this.inputPDFDocument;
    }

    public virtual void Dispose() {
        if (this.defaultOverlayDocument != null) {
            this.defaultOverlayDocument.Dispose();
        }
        if (this.firstPageOverlayDocument != null) {
            this.firstPageOverlayDocument.Dispose();
        }
        if (this.lastPageOverlayDocument != null) {
            this.lastPageOverlayDocument.Dispose();
        }
        if (this.allPagesOverlayDocument != null) {
            this.allPagesOverlayDocument.Dispose();
        }
        if (this.oddPageOverlayDocument != null) {
            this.oddPageOverlayDocument.Dispose();
        }
        if (this.evenPageOverlayDocument != null) {
            this.evenPageOverlayDocument.Dispose();
        }
        foreach (var doc in this.openDocumentsSet) {
            doc.Dispose();
        }
        this.openDocumentsSet.Clear();
        this.specificPageOverlayLayoutPageMap.Clear();
        this.rotatedDefaultOverlayPagesMap.Clear();
    }

    void LoadPDFs() {
        if (this.inputFileName != null) {
            this.inputPDFDocument = LoadPDF(this.inputFileName);
        }
        if (this.inputPDFDocument == null) {
            throw new ArgumentException("No input document");
        }
        if (this.defaultOverlayFilename != null) {
            this.defaultOverlayDocument = LoadPDF(this.defaultOverlayFilename);
        }
        if (this.defaultOverlayDocument != null) {
            this.defaultOverlayPage = CreateLayoutPageFromDocument(this.defaultOverlayDocument);
        }
        if (this.firstPageOverlayFilename != null) {
            this.firstPageOverlayDocument = LoadPDF(this.firstPageOverlayFilename);
        }
        if (this.firstPageOverlayDocument != null) {
            this.firstPageOverlayPage = CreateLayoutPageFromDocument(this.firstPageOverlayDocument);
        }
        if (this.lastPageOverlayFilename != null) {
            this.lastPageOverlayDocument = LoadPDF(this.lastPageOverlayFilename);
        }
        if (this.lastPageOverlayDocument != null) {
            this.lastPageOverlayPage = CreateLayoutPageFromDocument(this.lastPageOverlayDocument);
        }
        if (this.oddPageOverlayFilename != null) {
            this.oddPageOverlayDocument = LoadPDF(this.oddPageOverlayFilename);
        }
        if (this.oddPageOverlayDocument != null) {
            this.oddPageOverlayPage = CreateLayoutPageFromDocument(this.oddPageOverlayDocument);
        }
        if (this.evenPageOverlayFilename != null) {
            this.evenPageOverlayDocument = LoadPDF(this.evenPageOverlayFilename);
        }
        if (this.evenPageOverlayDocument != null) {
            this.evenPageOverlayPage = CreateLayoutPageFromDocument(this.evenPageOverlayDocument);
        }
        if (this.allPagesOverlayFilename != null) {
            this.allPagesOverlayDocument = LoadPDF(this.allPagesOverlayFilename);
        }
        if (this.allPagesOverlayDocument != null) {
            this.specificPageOverlayLayoutPageMap =
                CreatePageOverlayLayoutPageMap(this.allPagesOverlayDocument);
            this.useAllOverlayPages = true;
            this.numberOfOverlayPages = this.specificPageOverlayLayoutPageMap.Count;
        }
    }

    PDDocument LoadPDF(string pdfName) {
        return Loader.LoadPDF(JavaCompat.NewJavaFile(pdfName));
    }

    internal sealed class LayoutPage {
        internal readonly PDRectangle overlayMediaBox = null;

        internal readonly COSStream overlayCOSStream = null;

        internal readonly COSDictionary overlayResources = null;

        internal int overlayRotation = default;

        internal LayoutPage(
            PDRectangle mediaBox,
            COSStream contentStream,
            COSDictionary resources,
            int rotation
        ) {
            this.overlayMediaBox = mediaBox;
            this.overlayCOSStream = contentStream;
            this.overlayResources = resources;
            this.overlayRotation = rotation;
        }
    }

    LayoutPage CreateLayoutPageFromDocument(PDDocument doc) {
        return CreateLayoutPage(doc.GetPage(0));
    }

    LayoutPage CreateLayoutPage(PDPage page) {
        var contents = page.COSObject.GetDictionaryObject(COSName.Contents);
        var resources = page.Resources;
        if (resources == null) {
            resources = new PDResources();
        }
        return new LayoutPage(
            page.MediaBox,
            CreateCombinedContentStream(contents),
            resources.COSObject,
            page.Rotation
        );
    }

    IDictionary<int, LayoutPage> CreatePageOverlayLayoutPageMap(PDDocument doc) {
        int i = 0;
        var pageTree = doc.Pages;
        IDictionary<int, LayoutPage> layoutPages =
            JavaCompat.NewJavaDictionary<int, LayoutPage>(pageTree.Count);
        foreach (var page in pageTree) {
            layoutPages[i] = CreateLayoutPage(page);
            i++;
        }
        return layoutPages;
    }

    COSStream CreateCombinedContentStream(COSBase contents) {
        var contentStreams = CreateContentStreamList(contents);
        var concatStream = this.inputPDFDocument.Document.CreateCOSStream();
        using (var @out = concatStream.CreateOutputStream(COSName.FlateDecode)) {
            foreach (var contentStream in contentStreams) {
                using (Stream @in = contentStream.CreateInputStream()) {
                    IOUtils.Copy(@in, @out);
                    @out.Flush();
                }
            }
        }
        return concatStream;
    }

    IList<COSStream> CreateContentStreamList(COSBase contents) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (contents == null) {
            return Array.Empty<COSStream>();
        }
        if (contents is COSStream) {
            return JavaCompat.ListOf((COSStream)contents);
        }
        IList<COSStream> contentStreams = new List<COSStream>();
        if (contents is COSArray) {
            foreach (var item in (COSArray)contents) {
                JavaCompat.AddAll(contentStreams, CreateContentStreamList(item));
            }
        } else {
            if (contents is COSObject) {
                JavaCompat.AddAll(
                    contentStreams,
                    CreateContentStreamList(((COSObject)contents).GetObject())
                );
            } else {
                throw new IOException(
                    $"Unknown content type: {JavaCompat.ClassName(((object)contents).GetType(),
          "DripSharp.PdfCarton", "org.apache.pdfbox")}"
                );
            }
        }
        return contentStreams;
    }

    void ProcessPages(PDDocument document) {
        int pageCounter = 0;
        var cloner = new PDFCloneUtility(document);
        var pageTree = document.Pages;
        var numberOfPages = pageTree.Count;
        foreach (var page in pageTree) {
            pageCounter++;
            var layoutPage = GetLayoutPage(pageCounter, numberOfPages);
            if (layoutPage == null) {
                continue;
            }
            var pageDictionary = page.COSObject;
            var originalContent = pageDictionary.GetDictionaryObject(COSName.Contents);
            var newContentArray = new COSArray();
            switch (JavaCompat.EnumOrdinal(this.position)) {
                case 0:
                    newContentArray.Add(CreateStream("q\n"));
                    AddOriginalContent(originalContent, newContentArray);
                    newContentArray.Add(CreateStream("Q\n"));
                    OverlayPage(page, layoutPage, newContentArray, cloner);
                    break;
                case 1:
                    OverlayPage(page, layoutPage, newContentArray, cloner);
                    AddOriginalContent(originalContent, newContentArray);
                    break;
                default:
                    throw new IOException($"Unknown type of position:{this.position}");
            }
            pageDictionary.SetItem(COSName.Contents, newContentArray);
        }
    }

    void AddOriginalContent(COSBase contents, COSArray contentArray) {
        if (contents == null) {
            return;
        }
        if (contents is COSStream) {
            contentArray.Add(contents);
        } else {
            if (contents is COSArray) {
                contentArray.AddAll((COSArray)contents);
            } else {
                throw new IOException(
                    $"Unknown content type: {JavaCompat.ClassName(((object)contents).GetType(),
          "DripSharp.PdfCarton", "org.apache.pdfbox")}"
                );
            }
        }
    }

    void OverlayPage(PDPage page, LayoutPage layoutPage, COSArray array, PDFCloneUtility cloner) {
        var resources = page.Resources;
        if (resources == null) {
            resources = new PDResources();
            page.Resources = resources;
        }
        var overlayFormXObject = CreateOverlayFormXObject(layoutPage, cloner);
        var formXObjectId = resources.Add(overlayFormXObject, "OL");
        array.Add(CreateOverlayStream(page, layoutPage, formXObjectId));
    }

    LayoutPage GetLayoutPage(int pageNumber, int numberOfPages) {
        LayoutPage layoutPage = null;
        if (!this.useAllOverlayPages && this.specificPageOverlayLayoutPageMap.ContainsKey(pageNumber)) {
            layoutPage = JavaCompat.MapGet(this.specificPageOverlayLayoutPageMap, pageNumber);
        } else {
            if (pageNumber == 1 && this.firstPageOverlayPage != null) {
                layoutPage = this.firstPageOverlayPage;
            } else {
                if (pageNumber == numberOfPages && this.lastPageOverlayPage != null) {
                    layoutPage = this.lastPageOverlayPage;
                } else {
                    if ((pageNumber % 2) == 1 && this.oddPageOverlayPage != null) {
                        layoutPage = this.oddPageOverlayPage;
                    } else {
                        if ((pageNumber % 2) == 0 && this.evenPageOverlayPage != null) {
                            layoutPage = this.evenPageOverlayPage;
                        } else {
                            if (this.defaultOverlayPage != null) {
                                layoutPage = this.defaultOverlayPage;
                                if (this.adjustRotation) {
                                    var page = this.inputPDFDocument.GetPage(pageNumber - 1);
                                    var rotation = page.Rotation;
                                    if (rotation != 0) {
                                        return CreateAdjustedLayoutPage(rotation);
                                    }
                                }
                            } else {
                                if (this.useAllOverlayPages) {
                                    var usePageNum = JavaCompat.IntegralRemainder(
                                        pageNumber - 1,
                                        this.numberOfOverlayPages
                                    );
                                    layoutPage = JavaCompat.MapGet(
                                        this.specificPageOverlayLayoutPageMap,
                                        usePageNum
                                    );
                                }
                            }
                        }
                    }
                }
            }
        }
        return layoutPage;
    }

    LayoutPage CreateAdjustedLayoutPage(int rotation) {
        var rotatedLayoutPage = JavaCompat.MapGet(this.rotatedDefaultOverlayPagesMap, rotation);
        if (rotatedLayoutPage == null) {
            rotatedLayoutPage = CreateLayoutPage(this.defaultOverlayDocument.GetPage(0));
            var newRotation = (rotatedLayoutPage.overlayRotation - rotation + 360) % 360;
            rotatedLayoutPage.overlayRotation = newRotation;
            this.rotatedDefaultOverlayPagesMap[rotation] = rotatedLayoutPage;
        }
        return rotatedLayoutPage;
    }

    PDFormXObject CreateOverlayFormXObject(LayoutPage layoutPage, PDFCloneUtility cloner) {
        var xobjForm = new PDFormXObject(layoutPage.overlayCOSStream);
        xobjForm.Resources = new PDResources(cloner.CloneForNewDocument(layoutPage.overlayResources));
        xobjForm.FormType = 1;
        xobjForm.BBox = layoutPage.overlayMediaBox.CreateRetranslatedRectangle();
        var at = DrawingHelpers.Identity();
        switch (layoutPage.overlayRotation) {
            case var __case_549_18_0 when __case_549_18_0 == 90:
                DrawingHelpers.TranslateInPlace(ref at, 0, layoutPage.overlayMediaBox.Width);
                DrawingHelpers.QuadrantRotateInPlace(ref at, 3);
                break;
            case var __case_553_18_0 when __case_553_18_0 == 180:
                DrawingHelpers.TranslateInPlace(
                    ref at,
                    layoutPage.overlayMediaBox.Width,
                    layoutPage.overlayMediaBox.Height
                );
                DrawingHelpers.QuadrantRotateInPlace(ref at, 2);
                break;
            case var __case_557_18_0 when __case_557_18_0 == 270:
                DrawingHelpers.TranslateInPlace(ref at, layoutPage.overlayMediaBox.Height, 0);
                DrawingHelpers.QuadrantRotateInPlace(ref at, 1);
                break;
            default:
                break;
        }
        xobjForm.SetMatrix(at);
        return xobjForm;
    }

    COSStream CreateOverlayStream(PDPage page, LayoutPage layoutPage, COSName xObjectId) {
        var overlayStream = new StringBuilder();
        overlayStream.Append("q\nq\n");
        var overlayMediaBox = new PDRectangle(layoutPage.overlayMediaBox.COSArray);
        if (layoutPage.overlayRotation == 90 || layoutPage.overlayRotation == 270) {
            overlayMediaBox.LowerLeftX = layoutPage.overlayMediaBox.LowerLeftY;
            overlayMediaBox.LowerLeftY = layoutPage.overlayMediaBox.LowerLeftX;
            overlayMediaBox.UpperRightX = layoutPage.overlayMediaBox.UpperRightY;
            overlayMediaBox.UpperRightY = layoutPage.overlayMediaBox.UpperRightX;
        }
        var at = CalculateAffineTransform(page, overlayMediaBox);
        var flatmatrix = new double[6];
        DrawingHelpers.GetMatrix(at, flatmatrix);
        foreach (var v in flatmatrix) {
            overlayStream.Append(Float2String((float)v));
            overlayStream.Append(' ');
        }
        overlayStream.Append(" cm\n");
        overlayStream.Append(" /");
        overlayStream.Append(xObjectId.Value);
        overlayStream.Append(" Do Q\nQ\n");
        return CreateStream(overlayStream.ToString());
    }

    protected internal virtual SKMatrix CalculateAffineTransform(
        PDPage page,
        PDRectangle overlayMediaBox
    ) {
        var at = DrawingHelpers.Identity();
        var pageMediaBox = page.MediaBox;
        var hShift = (pageMediaBox.Width - overlayMediaBox.Width) / 2.0F;
        var vShift = (pageMediaBox.Height - overlayMediaBox.Height) / 2.0F;
        if (LOG.IsEnabled(LogLevel.Debug)) {
            LOG.LogDebug("Overlay position: ({HShift},{VShift})", hShift, vShift);
        }
        DrawingHelpers.TranslateInPlace(ref at, hShift, vShift);
        return at;
    }

    string Float2String(float floatValue) {
        var value = JavaCompat.JavaBigDecimalParse(JavaCompat.StringValueOf(floatValue));
        var stringValue = JavaCompat.JavaBigDecimalToPlainString(value);
        if (JavaCompat.StringIndexOf(stringValue, (int)'.') > -1
            && !stringValue.EndsWith(".0", StringComparison.Ordinal)
        ) {
            while (stringValue.EndsWith("0", StringComparison.Ordinal)
                && !stringValue.EndsWith(".0", StringComparison.Ordinal)
            ) {
                stringValue = stringValue.Substring(0, stringValue.Length - 1);
            }
        }
        return stringValue;
    }

    COSStream CreateStream(string content) {
        var stream = this.inputPDFDocument.Document.CreateCOSStream();
        using (var @out = stream.CreateOutputStream(
            content.Length > 20 ? (COSBase)COSName.FlateDecode : (COSBase)null
        )) {
            JavaCompat.OutputStreamWrite(
                @out,
                JavaCompat.StringGetBytes(content, JavaStandardCharsets.ISO88591)
            );
        }
        return stream;
    }

    public virtual void SetOverlayPosition(Position overlayPosition) {
        this.position = overlayPosition;
    }

    public virtual void SetInputPDF(PDDocument inputPDF) {
        this.inputPDFDocument = inputPDF;
    }

    public virtual string InputFile {
        get => this.inputFileName;
        set => this.inputFileName = value;
    }

    public virtual void SetDefaultOverlayPDF(PDDocument defaultOverlayPDF) {
        this.defaultOverlayDocument = defaultOverlayPDF;
    }

    public virtual string DefaultOverlayFile {
        get => this.defaultOverlayFilename;
        set => this.defaultOverlayFilename = value;
    }

    public virtual void SetFirstPageOverlayFile(string firstPageOverlayFile) {
        this.firstPageOverlayFilename = firstPageOverlayFile;
    }

    public virtual void SetFirstPageOverlayPDF(PDDocument firstPageOverlayPDF) {
        this.firstPageOverlayDocument = firstPageOverlayPDF;
    }

    public virtual void SetLastPageOverlayFile(string lastPageOverlayFile) {
        this.lastPageOverlayFilename = lastPageOverlayFile;
    }

    public virtual void SetLastPageOverlayPDF(PDDocument lastPageOverlayPDF) {
        this.lastPageOverlayDocument = lastPageOverlayPDF;
    }

    public virtual void SetAllPagesOverlayFile(string allPagesOverlayFile) {
        this.allPagesOverlayFilename = allPagesOverlayFile;
    }

    public virtual void SetAllPagesOverlayPDF(PDDocument allPagesOverlayPDF) {
        this.allPagesOverlayDocument = allPagesOverlayPDF;
    }

    public virtual void SetOddPageOverlayFile(string oddPageOverlayFile) {
        this.oddPageOverlayFilename = oddPageOverlayFile;
    }

    public virtual void SetOddPageOverlayPDF(PDDocument oddPageOverlayPDF) {
        this.oddPageOverlayDocument = oddPageOverlayPDF;
    }

    public virtual void SetEvenPageOverlayFile(string evenPageOverlayFile) {
        this.evenPageOverlayFilename = evenPageOverlayFile;
    }

    public virtual void SetEvenPageOverlayPDF(PDDocument evenPageOverlayPDF) {
        this.evenPageOverlayDocument = evenPageOverlayPDF;
    }

    public virtual void SetAdjustRotation(bool adjustRotation) {
        this.adjustRotation = adjustRotation;
    }
}
