// Mechanically translated from: org/apache/pdfbox/multipdf/LayerUtility.java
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
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.OptionalContent;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.MultiPdf;

public class LayerUtility {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(LayerUtility));

    const bool DEBUG = true;

    readonly PDDocument targetDoc = null;

    readonly PDFCloneUtility cloner = null;

    public LayerUtility(PDDocument targetDoc) {
        this.targetDoc = targetDoc;
        this.cloner = new PDFCloneUtility(targetDoc);
    }

    public virtual PDDocument Document => this.targetDoc;

    public virtual void WrapInSaveRestore(PDPage page) {
        var saveGraphicsStateStream = Document.Document.CreateCOSStream();
        using (var saveStream = saveGraphicsStateStream.CreateOutputStream()) {
            JavaCompat.OutputStreamWrite(
                saveStream,
                JavaCompat.StringGetBytes("q\n", JavaStandardCharsets.ISO88591)
            );
        }
        var restoreGraphicsStateStream = Document.Document.CreateCOSStream();
        using (var restoreStream = restoreGraphicsStateStream.CreateOutputStream()) {
            JavaCompat.OutputStreamWrite(
                restoreStream,
                JavaCompat.StringGetBytes("Q\n", JavaStandardCharsets.ISO88591)
            );
        }
        var pageDictionary = page.COSObject;
        var contents = pageDictionary.GetDictionaryObject(COSName.Contents);
        if (contents is COSStream) {
            var contentsStream = (COSStream)contents;
            var array = new COSArray();
            array.Add(saveGraphicsStateStream);
            array.Add(contentsStream);
            array.Add(restoreGraphicsStateStream);
            pageDictionary.SetItem(COSName.Contents, array);
        } else {
            if (contents is COSArray) {
                var contentsArray = (COSArray)contents;
                contentsArray.Add(0, saveGraphicsStateStream);
                contentsArray.Add(restoreGraphicsStateStream);
            } else {
                throw new IOException(
                    $"Contents are unknown type: {JavaCompat.ClassName(((object)contents).GetType(),
          "DripSharp.PdfCarton", "org.apache.pdfbox")}"
                );
            }
        }
    }

    public virtual PDFormXObject ImportPageAsForm(PDDocument sourceDoc, int pageNumber) {
        var page = sourceDoc.GetPage(pageNumber);
        return ImportPageAsForm(sourceDoc, page);
    }

    static readonly ISet<string> PAGE_TO_FORM_FILTER =
        new HashSet<string>(JavaCompat.AsList("Group", "LastModified", "Metadata"));

    public virtual PDFormXObject ImportPageAsForm(PDDocument sourceDoc, PDPage page) {
        ImportOcProperties(sourceDoc);
        var newStream = new PDStream(this.targetDoc, page.GetContents(), COSName.FlateDecode);
        var form = new PDFormXObject(newStream);
        var pageRes = page.Resources;
        var formRes = new PDResources();
        this.cloner.CloneMerge(pageRes, formRes);
        form.Resources = formRes;
        TransferDict(page.COSObject, form.COSObject, PAGE_TO_FORM_FILTER);
        var matrix = form.Matrix;
        var at = matrix.CreateAffineTransform();
        var mediaBox = page.MediaBox;
        var cropBox = page.CropBox;
        PDRectangle viewBox = cropBox != null ? cropBox : mediaBox;
        var rotation = page.Rotation;
        DrawingHelpers.TranslateInPlace(
            ref at,
            mediaBox.LowerLeftX - viewBox.LowerLeftX,
            mediaBox.LowerLeftY - viewBox.LowerLeftY
        );
        switch (rotation) {
            case var __case_195_14_0 when __case_195_14_0 == 90:
                DrawingHelpers.ScaleInPlace(
                    ref at,
                    viewBox.Width / viewBox.Height,
                    viewBox.Height / viewBox.Width
                );
                DrawingHelpers.TranslateInPlace(ref at, 0, viewBox.Width);
                DrawingHelpers.QuadrantRotateInPlace(ref at, 3);
                break;
            case var __case_200_14_0 when __case_200_14_0 == 180:
                DrawingHelpers.TranslateInPlace(ref at, viewBox.Width, viewBox.Height);
                DrawingHelpers.QuadrantRotateInPlace(ref at, 2);
                break;
            case var __case_204_14_0 when __case_204_14_0 == 270:
                DrawingHelpers.ScaleInPlace(
                    ref at,
                    viewBox.Width / viewBox.Height,
                    viewBox.Height / viewBox.Width
                );
                DrawingHelpers.TranslateInPlace(ref at, viewBox.Height, 0);
                DrawingHelpers.QuadrantRotateInPlace(ref at, 1);
                break;
            default:
                break;
        }
        DrawingHelpers.TranslateInPlace(ref at, -viewBox.LowerLeftX, -viewBox.LowerLeftY);
        if (!DrawingHelpers.IsIdentity(at)) {
            form.SetMatrix(at);
        }
        var bbox = new BoundingBox();
        bbox.LowerLeftX = viewBox.LowerLeftX;
        bbox.LowerLeftY = viewBox.LowerLeftY;
        bbox.UpperRightX = viewBox.UpperRightX;
        bbox.UpperRightY = viewBox.UpperRightY;
        form.BBox = new PDRectangle(bbox);
        return form;
    }

    public virtual PDOptionalContentGroup AppendFormAsLayer(
        PDPage targetPage,
        PDFormXObject form,
        SKMatrix transform,
        string layerName
    ) {
        var catalog = this.targetDoc.DocumentCatalog;
        var ocprops = catalog.OCProperties;
        if (ocprops == null) {
            ocprops = new PDOptionalContentProperties();
            catalog.OCProperties = ocprops;
        }
        if (ocprops.HasGroup(layerName)) {
            throw new ArgumentException($"Optional group (layer) already exists: {layerName}");
        }
        var cropBox = targetPage.CropBox;
        if ((cropBox.LowerLeftX < 0 || cropBox.LowerLeftY < 0) && DrawingHelpers.IsIdentity(transform)) {
            LOG.LogWarning(
                "Negative cropBox {CropBox} and identity transform may make your form invisible",
                cropBox
            );
        }
        var layer = new PDOptionalContentGroup(layerName);
        ocprops.AddGroup(layer);
        using (var contentStream = new PDPageContentStream(
            this.targetDoc,
            targetPage,
            PDPageContentStream.AppendMode.Append,
            !DEBUG
        )) {
            contentStream.BeginMarkedContent(COSName.Oc, layer);
            contentStream.SaveGraphicsState();
            contentStream.Transform(new Matrix(transform));
            contentStream.DrawForm(form);
            contentStream.RestoreGraphicsState();
            contentStream.EndMarkedContent();
        }
        return layer;
    }

    void TransferDict(COSDictionary orgDict, COSDictionary targetDict, ISet<string> filter) {
        foreach (var entry in orgDict.EntrySet()) {
            var key = entry.Key;
            if (filter.Contains(key.Value)) {
                targetDict.SetItem(key, this.cloner.CloneForNewDocument(entry.Value));
            }
        }
    }

    void ImportOcProperties(PDDocument srcDoc) {
        var srcCatalog = srcDoc.DocumentCatalog;
        var srcOCProperties = srcCatalog.OCProperties;
        if (srcOCProperties == null) {
            return;
        }
        var dstCatalog = this.targetDoc.DocumentCatalog;
        var dstOCProperties = dstCatalog.OCProperties;
        if (dstOCProperties == null) {
            dstCatalog.OCProperties = new PDOptionalContentProperties(
                this.cloner.CloneForNewDocument(srcOCProperties.COSObject)
            );
        } else {
            this.cloner.CloneMerge(srcOCProperties, dstOCProperties);
        }
    }
}
