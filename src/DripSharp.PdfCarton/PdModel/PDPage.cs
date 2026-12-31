// Mechanically translated from: org/apache/pdfbox/pdmodel/PDPage.java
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
using DripSharp.PdfCarton.ContentStream;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.PdModel.Interactive.Measurement;
using DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel;

public class PDPage : IPDContentStream, ICOSObjectable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDPage));

    static readonly byte[] DELIMITER = new byte[] { unchecked((byte)'\n') };

    readonly COSDictionary page = null;

    PDResources pageResources = null;

    IResourceCache resourceCache = null;

    PDRectangle mediaBox = null;

    public PDPage() : this(PDRectangle.Letter) { }

    public PDPage(PDRectangle mediaBox) {
        this.page = new COSDictionary();
        this.page.SetItem(COSName.Type, COSName.Page);
        this.page.SetItem(COSName.MediaBox, mediaBox);
    }

    public PDPage(COSDictionary pageDictionary) {
        this.page = pageDictionary;
    }

    internal PDPage(COSDictionary pageDictionary, IResourceCache resourceCache) {
        this.page = pageDictionary;
        this.resourceCache = resourceCache;
    }

    public virtual void RemovePageResourceFromCache() {
        if (this.resourceCache == null) {
            return;
        }
        RemoveResources(this.page.GetCOSDictionary(COSName.Resources));
    }

    void RemoveResources(COSDictionary resources) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (resources == null) {
            return;
        }
        JavaCompat.ForEach(
            GetIndirectResourceObjects(resources, COSName.Colorspace),
            (value0) => { this.resourceCache.RemoveColorSpace(value0); }
        );
        JavaCompat.ForEach(
            GetIndirectResourceObjects(resources, COSName.ExtGState),
            (value0) => { this.resourceCache.RemoveExtState(value0); }
        );
        JavaCompat.ForEach(
            GetIndirectResourceObjects(resources, COSName.Pattern),
            (value0) => { this.resourceCache.RemovePattern(value0); }
        );
        JavaCompat.ForEach(
            GetIndirectResourceObjects(resources, COSName.Properties),
            (value0) => { this.resourceCache.RemoveProperties(value0); }
        );
        JavaCompat.ForEach(
            GetIndirectResourceObjects(resources, COSName.Shading),
            (value0) => { this.resourceCache.RemoveShading(value0); }
        );
        JavaCompat.ForEach(
            GetIndirectResourceObjects(resources, COSName.Font),
            (value0) => { this.resourceCache.RemoveFont(value0); }
        );
        foreach (var cosObject in GetIndirectResourceObjects(resources, COSName.Xobject)) {
            var removedXObject = this.resourceCache.RemoveXObject(cosObject);
            if (removedXObject is PDFormXObject) {
                var cosStream = removedXObject.COSObject;
                RemoveResources(cosStream.GetCOSDictionary(COSName.Resources));
            }
        }
    }

    IList<COSObject> GetIndirectResourceObjects(COSDictionary pageResources, COSName kind) {
        var resourcesDictionary = pageResources.GetCOSDictionary(kind);
        if (resourcesDictionary == null) {
            return Array.Empty<COSObject>();
        }
        return JavaCompat.ToListValues(
            JavaCompat.StreamFilter(
                JavaCompat.Map(
                    JavaCompat.StreamFilter(
                        JavaCompat.Stream(resourcesDictionary.Values),
                        (value0) => typeof(COSObject).IsInstanceOfType(value0)
                    ),
                    (value0) => JavaCompat.ClassCast<COSObject>(typeof(COSObject), value0)
                ),
                (value0) => value0.IsDereferenced
            )
        );
    }

    public virtual COSDictionary COSObject => this.page;

    public virtual IReadOnlyList<PDStream> GetContentStreams() {
        var @base = this.page.GetDictionaryObject(COSName.Contents);
        if (@base is COSStream) {
            return new[] { new PDStream((COSStream)@base) };
        } else {
            if (@base is COSArray) {
                var array = (COSArray)@base;
                var streams = new List<PDStream>(array.Count);
                for (int i = 0; i < array.Count; i++) {
                    var stream = (COSStream)array.GetObject(i);
                    streams.Add(new PDStream(stream));
                }
                return streams;
            }
        }
        return Array.Empty<PDStream>();
    }

    public virtual Stream GetContents() {
        var contentsForRandomAccess = GetContentsForRandomAccess();
        if (contentsForRandomAccess != null) {
            return new RandomAccessInputStream(contentsForRandomAccess);
        }
        return JavaCompat.NewMemoryStream(new byte[0]);
    }

    public virtual IRandomAccessRead GetContentsForStreamParsing() {
        var contentStream = this.page.GetCOSStream(COSName.Contents);
        if (contentStream != null && COSName.FlateDecode.Equals(contentStream.Filters)) {
            try {
                var encoded = contentStream.CreateRawInputStream();
                var allowed =
                    PdfCartonSettings.AllowedDecodedBytes(DecodeLimit.EncodedLength(encoded));
                var decoderStream = new FlateFilterDecoderStream(encoded);
                return new NonSeekableRandomAccessReadInputStream(
                    new LimitedInputStream(decoderStream, allowed, LOG)
                );
            } catch (IOException e) {
                LOG.LogWarning(e, "skipped malformed content stream");
                return new RandomAccessReadBuffer(DELIMITER);
            }
        }
        return GetContentsForRandomAccess();
    }

    public virtual IRandomAccessRead GetContentsForRandomAccess() {
        var contentStream = this.page.GetCOSStream(COSName.Contents);
        if (contentStream != null) {
            try {
                return contentStream.CreateView();
            } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
                LOG.LogWarning(e, "skipped malformed content stream");
                return new RandomAccessReadBuffer(DELIMITER);
            }
        }
        var array = this.page.GetCOSArray(COSName.Contents);
        if (array != null) {
            var streams = JavaCompat.ToListValues(
                JavaCompat.Map(
                    JavaCompat.StreamFilter(
                        JavaCompat.Map(
                            JavaCompat.Stream(array.ToList()),
                            (o) => o is COSObject
                                ? JavaCompat.CastReference<COSObject>(o).GetObject()
                                : o
                        ),
                        (value0) => typeof(COSStream).IsInstanceOfType(value0)
                    ),
                    (b) => (COSStream)b
                )
            );
            IList<IRandomAccessRead> inputStreams = new List<IRandomAccessRead>(streams.Count * 2);
            var limit = new CombinedDecodeLimit();
            foreach (var stream in streams) {
                try {
                    var view = stream.CreateView();
                    try {
                        limit.Add(stream, view.Length);
                    } catch (IOException) {
                        view.Dispose();
                        throw;
                    }
                    inputStreams.Add(view);
                    inputStreams.Add(new RandomAccessReadBuffer(DELIMITER));
                } catch (LimitExceededException e) {
                    // The rest can be the same stream, thousands of times: do not decode it.
                    LOG.LogWarning(e, "Page contents cut off");
                    break;
                } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
                    LOG.LogWarning(e, "malformed substream of content stream skipped");
                }
            }
            if (inputStreams.Count > 0) {
                return new SequenceRandomAccessRead(inputStreams);
            }
        }
        return new RandomAccessReadBuffer(new byte[0]);
    }

    public virtual bool HasContents {
        get {
            var contents = this.page.GetDictionaryObject(COSName.Contents);
            if (contents is COSStream) {
                return ((COSStream)contents).Count > 0;
            } else {
                if (contents is COSArray) {
                    return ((COSArray)contents).Count > 0;
                }
            }
            return false;
        }
    }

    public virtual PDResources Resources {
        get {
            if (this.pageResources == null) {
                var @base = PDPageTree.GetInheritableAttribute(this.page, COSName.Resources);
                if (@base is COSDictionary) {
                    this.pageResources = new PDResources((COSDictionary)@base, this.resourceCache);
                }
            }
            return this.pageResources;
        }
        set {
            this.pageResources = value;
            if (value != null) {
                this.page.SetItem(COSName.Resources, value);
            } else {
                this.page.RemoveItem(COSName.Resources);
            }
        }
    }

    public virtual int StructParents {
        get => this.page.GetInt(COSName.StructParents);
        set => this.page.SetInt(COSName.StructParents, value);
    }

    public virtual PDRectangle BBox => CropBox;

    public virtual Matrix Matrix => new Matrix();

    public virtual PDRectangle MediaBox {
        get {
            if (this.mediaBox == null) {
                var @base = PDPageTree.GetInheritableAttribute(this.page, COSName.MediaBox);
                if (@base is COSArray) {
                    this.mediaBox = new PDRectangle((COSArray)@base);
                } else {
                    LOG.LogDebug("Can't find MediaBox, will use U.S. Letter");
                    this.mediaBox = PDRectangle.Letter;
                }
            }
            return this.mediaBox;
        }
        set {
            this.mediaBox = value;
            if (value == null) {
                this.page.RemoveItem(COSName.MediaBox);
            } else {
                this.page.SetItem(COSName.MediaBox, value);
            }
        }
    }

    public virtual PDRectangle CropBox {
        get {
            var @base = PDPageTree.GetInheritableAttribute(this.page, COSName.CropBox);
            if (@base is COSArray) {
                return ClipToMediaBox(new PDRectangle((COSArray)@base));
            } else {
                return MediaBox;
            }
        }
        set {
            if (value == null) {
                this.page.RemoveItem(COSName.CropBox);
            } else {
                this.page.SetItem(COSName.CropBox, value.COSArray);
            }
        }
    }

    public virtual PDRectangle BleedBox {
        get {
            var bleedBox = this.page.GetCOSArray(COSName.BleedBox);
            return bleedBox != null ? ClipToMediaBox(new PDRectangle(bleedBox)) : CropBox;
        }
        set {
            if (value == null) {
                this.page.RemoveItem(COSName.BleedBox);
            } else {
                this.page.SetItem(COSName.BleedBox, value);
            }
        }
    }

    public virtual PDRectangle TrimBox {
        get {
            var trimBox = this.page.GetCOSArray(COSName.TrimBox);
            return trimBox != null ? ClipToMediaBox(new PDRectangle(trimBox)) : CropBox;
        }
        set {
            if (value == null) {
                this.page.RemoveItem(COSName.TrimBox);
            } else {
                this.page.SetItem(COSName.TrimBox, value);
            }
        }
    }

    public virtual PDRectangle ArtBox {
        get {
            var artBox = this.page.GetCOSArray(COSName.ArtBox);
            return artBox != null ? ClipToMediaBox(new PDRectangle(artBox)) : CropBox;
        }
        set {
            if (value == null) {
                this.page.RemoveItem(COSName.ArtBox);
            } else {
                this.page.SetItem(COSName.ArtBox, value);
            }
        }
    }

    PDRectangle ClipToMediaBox(PDRectangle box) {
        var mediaBox = MediaBox;
        var result = new PDRectangle();
        result.LowerLeftX = Math.Max(mediaBox.LowerLeftX, box.LowerLeftX);
        result.LowerLeftY = Math.Max(mediaBox.LowerLeftY, box.LowerLeftY);
        result.UpperRightX = Math.Min(mediaBox.UpperRightX, box.UpperRightX);
        result.UpperRightY = Math.Min(mediaBox.UpperRightY, box.UpperRightY);
        return result;
    }

    public virtual int Rotation {
        get {
            var obj = PDPageTree.GetInheritableAttribute(this.page, COSName.Rotate);
            if (obj is COSNumber) {
                var rotationAngle = ((COSNumber)obj).IntValue;
                if ((rotationAngle % 90) == 0) {
                    return ((rotationAngle % 360) + 360) % 360;
                }
            }
            return 0;
        }
        set => this.page.SetInt(COSName.Rotate, value);
    }

    public virtual void SetContents(PDStream contents) {
        this.page.SetItem(COSName.Contents, contents);
    }

    public virtual void SetContents(IList<PDStream> contents) {
        this.page.SetItem(COSName.Contents, new COSArray(contents));
    }

    public virtual IList<PDThreadBead> ThreadBeads {
        get {
            var beads = this.page.GetCOSArray(COSName.B);
            if (beads == null) {
                beads = new COSArray();
            }
            IList<PDThreadBead> pdObjects = new List<PDThreadBead>(beads.Count);
            for (int i = 0; i < beads.Count; i++) {
                var @base = beads.GetObject(i);
                PDThreadBead bead = null;
                if (@base is COSDictionary) {
                    bead = new PDThreadBead((COSDictionary)@base);
                }
                pdObjects.Add(bead);
            }
            return new COSArrayList<PDThreadBead>(pdObjects, beads);
        }
        set {
            if (value == null) {
                this.page.RemoveItem(COSName.B);
                return;
            }
            this.page.SetItem(COSName.B, new COSArray(value));
        }
    }

    public virtual PDMetadata Metadata {
        get {
            var metadata = this.page.GetCOSStream(COSName.Metadata);
            return metadata != null ? new PDMetadata(metadata) : (PDMetadata)null;
        }
        set => this.page.SetItem(COSName.Metadata, value);
    }

    public virtual PDPageAdditionalActions Actions {
        get {
            var addAct = this.page.GetCOSDictionary(COSName.Aa);
            if (addAct == null) {
                addAct = new COSDictionary();
                this.page.SetItem(COSName.Aa, addAct);
            }
            return new PDPageAdditionalActions(addAct);
        }
        set => this.page.SetItem(COSName.Aa, value);
    }

    public virtual PDTransition Transition {
        get {
            var transition = this.page.GetCOSDictionary(COSName.Trans);
            return transition != null ? new PDTransition(transition) : (PDTransition)null;
        }
        set => this.page.SetItem(COSName.Trans, value);
    }

    public virtual void SetTransition(PDTransition transition, float duration) {
        this.page.SetItem(COSName.Trans, transition);
        this.page.SetItem(COSName.Dur, new COSFloat(duration));
    }

    public virtual IList<PDAnnotation> Annotations {
        get => GetAnnotations((annotation) => true);
        set => this.page.SetItem(COSName.Annots, new COSArray(value));
    }

    public virtual IList<PDAnnotation> GetAnnotations(AnnotationFilter annotationFilter) {
        var annots = this.page.GetCOSArray(COSName.Annots);
        if (annots == null) {
            return new COSArrayList<PDAnnotation>(this.page, COSName.Annots);
        }
        IList<PDAnnotation> actuals = new List<PDAnnotation>();
        for (int i = 0; i < annots.Count; i++) {
            var item = annots.GetObject(i);
            if (item == null) {
                continue;
            }
            try {
                var createdAnnotation = PDAnnotation.CreateAnnotation(item);
                if (annotationFilter(createdAnnotation)) {
                    actuals.Add(createdAnnotation);
                }
            } catch (IOException ex) when (ExceptionFilters.CanHandle(ex)) {
                LOG.LogError(ex, "{Message}", ex.Message);
            }
        }
        return new COSArrayList<PDAnnotation>(actuals, annots);
    }

    public override bool Equals(object other) {
        return other is PDPage && ((PDPage)other).COSObject == COSObject;
    }

    public override int GetHashCode() {
        return this.page.GetHashCode();
    }

    public virtual IResourceCache ResourceCache => this.resourceCache;

    public virtual IList<PDViewportDictionary> Viewports {
        get {
            var array = this.page.GetCOSArray(COSName.Vp);
            if (array == null) {
                return null;
            }
            IList<PDViewportDictionary> viewports = new List<PDViewportDictionary>(array.Count);
            for (int i = 0; i < array.Count; ++i) {
                var base2 = array.GetObject(i);
                if (base2 is COSDictionary) {
                    viewports.Add(new PDViewportDictionary((COSDictionary)base2));
                } else {
                    LOG.LogWarning(
                        "Array element {Base2} is skipped, must be a (viewport) dictionary",
                        base2
                    );
                }
            }
            return viewports;
        }
        set {
            if (value == null) {
                this.page.RemoveItem(COSName.Vp);
                return;
            }
            this.page.SetItem(COSName.Vp, new COSArray(value));
        }
    }

    public virtual float UserUnit {
        get {
            var userUnit = this.page.GetFloat(COSName.UserUnit, 1.0F);
            return userUnit > 0 ? userUnit : 1.0F;
        }
        set {
            if (value <= 0) {
                throw new ArgumentException("User unit must be positive");
            }
            this.page.SetFloat(COSName.UserUnit, value);
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
