// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/visible/PDFTemplateCreator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdfWriter;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature.Visible;

public class PDFTemplateCreator {
    readonly IPDFTemplateBuilder pdfBuilder = null;

    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDFTemplateCreator));

    public PDFTemplateCreator(IPDFTemplateBuilder templateBuilder) {
        this.pdfBuilder = templateBuilder;
    }

    public virtual PDFTemplateStructure PdfStructure => this.pdfBuilder.Structure;

    public virtual Stream BuildPDF(PDVisibleSignDesigner properties) {
        LOG.LogInformation("pdf building has been started");
        var pdfStructure = this.pdfBuilder.Structure;
        this.pdfBuilder.CreateProcSetArray();
        this.pdfBuilder.CreatePage(properties);
        var page = pdfStructure.Page;
        this.pdfBuilder.CreateTemplate(page);
        using (var template = pdfStructure.Template) {
            this.pdfBuilder.CreateAcroForm(template);
            var acroForm = pdfStructure.AcroForm;
            this.pdfBuilder.CreateSignatureField(acroForm);
            var pdSignatureField = pdfStructure.SignatureField;
            this.pdfBuilder.CreateSignature(pdSignatureField, page, "");
            this.pdfBuilder.CreateAcroFormDictionary(acroForm, pdSignatureField);
            this.pdfBuilder.CreateAffineTransform(properties.Transform);
            var transform = pdfStructure.AffineTransform;
            this.pdfBuilder.CreateSignatureRectangle(pdSignatureField, properties);
            this.pdfBuilder.CreateFormatterRectangle(properties.FormatterRectangleParameters);
            var bbox = pdfStructure.FormatterRectangle;
            this.pdfBuilder.CreateSignatureImage(template, properties.Image);
            this.pdfBuilder.CreateHolderFormStream(template);
            var holderFormStream = pdfStructure.HolderFormStream;
            this.pdfBuilder.CreateHolderFormResources();
            var holderFormResources = pdfStructure.HolderFormResources;
            this.pdfBuilder.CreateHolderForm(holderFormResources, holderFormStream, bbox);
            this.pdfBuilder.CreateAppearanceDictionary(pdfStructure.HolderForm, pdSignatureField);
            this.pdfBuilder.CreateInnerFormStream(template);
            this.pdfBuilder.CreateInnerFormResource();
            var innerFormResource = pdfStructure.InnerFormResources;
            this.pdfBuilder.CreateInnerForm(innerFormResource, pdfStructure.InnerFormStream, bbox);
            var innerForm = pdfStructure.InnerForm;
            this.pdfBuilder.InsertInnerFormToHolderResources(innerForm, holderFormResources);
            this.pdfBuilder.CreateImageFormStream(template);
            var imageFormStream = pdfStructure.ImageFormStream;
            this.pdfBuilder.CreateImageFormResources();
            var imageFormResources = pdfStructure.ImageFormResources;
            this.pdfBuilder.CreateImageForm(
                imageFormResources,
                innerFormResource,
                imageFormStream,
                bbox,
                transform,
                pdfStructure.Image
            );
            this.pdfBuilder.CreateBackgroundLayerForm(innerFormResource, bbox);
            this.pdfBuilder.InjectProcSetArray(
                innerForm,
                page,
                innerFormResource,
                imageFormResources,
                holderFormResources,
                pdfStructure.ProcSet
            );
            var imageFormName = pdfStructure.ImageFormName;
            var imageName = pdfStructure.ImageName;
            var innerFormName = pdfStructure.InnerFormName;
            this.pdfBuilder.InjectAppearanceStreams(
                holderFormStream,
                imageFormStream,
                imageFormStream,
                imageFormName,
                imageName,
                innerFormName,
                properties
            );
            this.pdfBuilder.CreateVisualSignature(template);
            this.pdfBuilder.CreateWidgetDictionary(pdSignatureField, holderFormResources);
            var @in = GetVisualSignatureAsStream(pdfStructure.VisualSignature);
            LOG.LogInformation(
                "stream returning started, size= {In}",
                JavaCompat.InputStreamAvailable(@in)
            );
            return @in;
        }
    }

    Stream GetVisualSignatureAsStream(COSDocument visualSignature) {
        using (var baos = new JavaByteArrayOutputStream()) {
            var writer = new COSWriter(baos);
            writer.Write(visualSignature);
            return JavaCompat.NewMemoryStream(baos.ToArray());
        }
    }
}
