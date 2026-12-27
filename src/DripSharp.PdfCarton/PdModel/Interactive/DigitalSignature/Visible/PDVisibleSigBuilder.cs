// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/visible/PDVisibleSigBuilder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature.Visible;

public class PDVisibleSigBuilder : IPDFTemplateBuilder {
    readonly PDFTemplateStructure pdfStructure = null;

    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDVisibleSigBuilder));

    public PDVisibleSigBuilder() {
        this.pdfStructure = new PDFTemplateStructure();
        LOG.LogInformation("PDF Structure has been created");
    }

    public virtual void CreatePage(PDVisibleSignDesigner properties) {
        var page = new PDPage(new PDRectangle(properties.PageWidth, properties.PageHeight));
        this.pdfStructure.Page = page;
        LOG.LogInformation("PDF page has been created");
    }

    public virtual void CreateTemplate(PDPage page) {
        var template = new PDDocument();
        template.AddPage(page);
        this.pdfStructure.Template = template;
    }

    public virtual void CreateAcroForm(PDDocument template) {
        var theAcroForm = new PDAcroForm(template);
        template.DocumentCatalog.AcroForm = theAcroForm;
        this.pdfStructure.AcroForm = theAcroForm;
        LOG.LogInformation("AcroForm has been created");
    }

    public virtual PDFTemplateStructure Structure => this.pdfStructure;

    public virtual void CreateSignatureField(PDAcroForm acroForm) {
        var sf = new PDSignatureField(acroForm);
        this.pdfStructure.SignatureField = sf;
        LOG.LogInformation("Signature field has been created");
    }

    public virtual void CreateSignature(
        PDSignatureField pdSignatureField,
        PDPage page,
        string signerName
    ) {
        var pdSignature = new PDSignature();
        var widget = pdSignatureField.Widgets[0];
        pdSignatureField.Value = pdSignature;
        widget.Page = page;
        page.Annotations.Add(widget);
        if (signerName.Length != 0) {
            pdSignature.Name = signerName;
        }
        this.pdfStructure.PdSignature = pdSignature;
        LOG.LogInformation("PDSignature has been created");
    }

    public virtual void CreateAcroFormDictionary(
        PDAcroForm acroForm,
        PDSignatureField signatureField
    ) {
        var acroFormFields = acroForm.Fields;
        var acroFormDict = acroForm.COSObject;
        acroForm.IsSignaturesExist = true;
        acroForm.IsAppendOnly = true;
        acroFormDict.IsDirect = true;
        acroFormFields.Add(signatureField);
        acroForm.DefaultAppearance = "/sylfaen 0 Tf 0 g";
        this.pdfStructure.AcroFormFields = acroFormFields;
        this.pdfStructure.AcroFormDictionary = acroFormDict;
        LOG.LogInformation("AcroForm dictionary has been created");
    }

    public virtual void CreateSignatureRectangle(
        PDSignatureField signatureField,
        PDVisibleSignDesigner properties
    ) {
        var rect = new PDRectangle();
        rect.UpperRightX = properties.XAxis + properties.Width;
        rect.UpperRightY = properties.TemplateHeight - properties.YAxis;
        rect.LowerLeftY = properties.TemplateHeight - properties.YAxis - properties.Height;
        rect.LowerLeftX = properties.XAxis;
        signatureField.Widgets[0].Rectangle = rect;
        this.pdfStructure.SignatureRectangle = rect;
        LOG.LogInformation("Signature rectangle has been created");
    }

    public virtual void CreateAffineTransform(SKMatrix affineTransform) {
        this.pdfStructure.AffineTransform = affineTransform;
        LOG.LogInformation("Matrix has been added");
    }

    public virtual void CreateProcSetArray() {
        var procSetArr = new COSArray();
        procSetArr.Add(COSName.GetPDFName("PDF"));
        procSetArr.Add(COSName.GetPDFName("Text"));
        procSetArr.Add(COSName.GetPDFName("ImageB"));
        procSetArr.Add(COSName.GetPDFName("ImageC"));
        procSetArr.Add(COSName.GetPDFName("ImageI"));
        this.pdfStructure.ProcSet = procSetArr;
        LOG.LogInformation("ProcSet array has been created");
    }

    public virtual void CreateSignatureImage(PDDocument template, Bitmap image) {
        this.pdfStructure.Image = LosslessFactory.CreateFromImage(template, image);
        LOG.LogInformation("Visible Signature Image has been created");
    }

    public virtual void CreateFormatterRectangle(int[] @params) {
        var formatterRectangle = new PDRectangle();
        formatterRectangle.LowerLeftX = Math.Min(@params[0], @params[2]);
        formatterRectangle.LowerLeftY = Math.Min(@params[1], @params[3]);
        formatterRectangle.UpperRightX = Math.Max(@params[0], @params[2]);
        formatterRectangle.UpperRightY = Math.Max(@params[1], @params[3]);
        this.pdfStructure.FormatterRectangle = formatterRectangle;
        LOG.LogInformation("Formatter rectangle has been created");
    }

    public virtual void CreateHolderFormStream(PDDocument template) {
        var holderForm = new PDStream(template);
        this.pdfStructure.HolderFormStream = holderForm;
        LOG.LogInformation("Holder form stream has been created");
    }

    public virtual void CreateHolderFormResources() {
        var holderFormResources = new PDResources();
        this.pdfStructure.HolderFormResources = holderFormResources;
        LOG.LogInformation("Holder form resources have been created");
    }

    public virtual void CreateHolderForm(
        PDResources holderFormResources,
        PDStream holderFormStream,
        PDRectangle bbox
    ) {
        var holderForm = new PDFormXObject(holderFormStream);
        holderForm.Resources = holderFormResources;
        holderForm.BBox = bbox;
        holderForm.FormType = 1;
        this.pdfStructure.HolderForm = holderForm;
        LOG.LogInformation("Holder form has been created");
    }

    public virtual void CreateAppearanceDictionary(
        PDFormXObject holderForm,
        PDSignatureField signatureField
    ) {
        var appearance = new PDAppearanceDictionary();
        appearance.COSObject.IsDirect = true;
        var appearanceStream = new PDAppearanceStream(holderForm.COSObject);
        appearance.SetNormalAppearance(appearanceStream);
        signatureField.Widgets[0].Appearance = appearance;
        this.pdfStructure.AppearanceDictionary = appearance;
        LOG.LogInformation("PDF appearance dictionary has been created");
    }

    public virtual void CreateInnerFormStream(PDDocument template) {
        var innerFormStream = new PDStream(template);
        this.pdfStructure.SetInnterFormStream(innerFormStream);
        LOG.LogInformation(
            "Stream of another form (inner form - it will be inside holder form) has been created"
        );
    }

    public virtual void CreateInnerFormResource() {
        var innerFormResources = new PDResources();
        this.pdfStructure.InnerFormResources = innerFormResources;
        LOG.LogInformation(
            "Resources of another form (inner form - it will be inside holder form)have been created"
        );
    }

    public virtual void CreateInnerForm(
        PDResources innerFormResources,
        PDStream innerFormStream,
        PDRectangle bbox
    ) {
        var innerForm = new PDFormXObject(innerFormStream);
        innerForm.Resources = innerFormResources;
        innerForm.BBox = bbox;
        innerForm.FormType = 1;
        this.pdfStructure.InnerForm = innerForm;
        LOG.LogInformation("Another form (inner form - it will be inside holder form) has been created");
    }

    public virtual void InsertInnerFormToHolderResources(
        PDFormXObject innerForm,
        PDResources holderFormResources
    ) {
        holderFormResources.Put(COSName.Frm, innerForm);
        this.pdfStructure.InnerFormName = COSName.Frm;
        LOG.LogInformation("Now inserted inner form inside holder form");
    }

    public virtual void CreateImageFormStream(PDDocument template) {
        var imageFormStream = new PDStream(template);
        this.pdfStructure.ImageFormStream = imageFormStream;
        LOG.LogInformation("Created image form stream");
    }

    public virtual void CreateImageFormResources() {
        var imageFormResources = new PDResources();
        this.pdfStructure.ImageFormResources = imageFormResources;
        LOG.LogInformation("Created image form resources");
    }

    public virtual void CreateImageForm(
        PDResources imageFormResources,
        PDResources innerFormResource,
        PDStream imageFormStream,
        PDRectangle bbox,
        SKMatrix at,
        PDImageXObject img
    ) {
        var imageForm = new PDFormXObject(imageFormStream);
        imageForm.BBox = bbox;
        imageForm.SetMatrix(at);
        imageForm.Resources = imageFormResources;
        imageForm.FormType = 1;
        imageFormResources.COSObject.IsDirect = true;
        var imageFormName = COSName.GetPDFName("n2");
        innerFormResource.Put(imageFormName, imageForm);
        var imageName = imageFormResources.Add(img, "img");
        this.pdfStructure.ImageForm = imageForm;
        this.pdfStructure.ImageFormName = imageFormName;
        this.pdfStructure.ImageName = imageName;
        LOG.LogInformation("Created image form");
    }

    public virtual void CreateBackgroundLayerForm(PDResources innerFormResource, PDRectangle bbox) {
        var n0Form = new PDFormXObject(this.pdfStructure.Template.Document.CreateCOSStream());
        n0Form.BBox = bbox;
        n0Form.Resources = new PDResources();
        n0Form.FormType = 1;
        innerFormResource.Put(COSName.GetPDFName("n0"), n0Form);
        LOG.LogInformation("Created background layer form");
    }

    public virtual void InjectProcSetArray(
        PDFormXObject innerForm,
        PDPage page,
        PDResources innerFormResources,
        PDResources imageFormResources,
        PDResources holderFormResources,
        COSArray procSet
    ) {
        innerForm.Resources.COSObject.SetItem(COSName.ProcSet, procSet);
        page.COSObject.SetItem(COSName.ProcSet, procSet);
        innerFormResources.COSObject.SetItem(COSName.ProcSet, procSet);
        imageFormResources.COSObject.SetItem(COSName.ProcSet, procSet);
        holderFormResources.COSObject.SetItem(COSName.ProcSet, procSet);
        LOG.LogInformation("Inserted ProcSet to PDF");
    }

    public virtual void InjectAppearanceStreams(
        PDStream holderFormStream,
        PDStream innerFormStream,
        PDStream imageFormStream,
        COSName imageFormName,
        COSName imageName,
        COSName innerFormName,
        PDVisibleSignDesigner properties
    ) {
        var width = JavaCompat.NumberIntValue(Structure.FormatterRectangle.Width);
        var height = JavaCompat.NumberIntValue(Structure.FormatterRectangle.Height);
        var imgFormContent = $"q {width} 0 0 {height} 0 0 cm /{imageName.Value} Do Q\n";
        var holderFormContent = $"q 1 0 0 1 0 0 cm /{innerFormName.Value} Do Q\n";
        var innerFormContent = $"q 1 0 0 1 0 0 cm /n0 Do Q q 1 0 0 1 0 0 cm /{imageFormName.Value} Do Q\n";
        AppendRawCommands(
            this.pdfStructure.HolderFormStream.CreateOutputStream(),
            holderFormContent
        );
        AppendRawCommands(this.pdfStructure.InnerFormStream.CreateOutputStream(), innerFormContent);
        AppendRawCommands(this.pdfStructure.ImageFormStream.CreateOutputStream(), imgFormContent);
        LOG.LogInformation("Injected appearance stream to pdf");
    }

    public virtual void AppendRawCommands(Stream os, string commands) {
        JavaCompat.OutputStreamWrite(
            os,
            JavaCompat.StringGetBytes(commands, JavaStandardCharsets.UTF8)
        );
        os.Dispose();
    }

    public virtual void CreateVisualSignature(PDDocument template) {
        this.pdfStructure.VisualSignature = template.Document;
        LOG.LogInformation("Visible signature has been created");
    }

    public virtual void CreateWidgetDictionary(
        PDSignatureField signatureField,
        PDResources holderFormResources
    ) {
        var widgetDict = signatureField.Widgets[0].COSObject;
        ((ICOSUpdateInfo)widgetDict).IsNeedToBeUpdated = true;
        widgetDict.SetItem(COSName.Dr, holderFormResources.COSObject);
        this.pdfStructure.WidgetDictionary = widgetDict;
        LOG.LogInformation("WidgetDictionary has been created");
    }

    public virtual void CloseTemplate(PDDocument template) {
        template.Dispose();
        this.pdfStructure.Template.Dispose();
    }
}
