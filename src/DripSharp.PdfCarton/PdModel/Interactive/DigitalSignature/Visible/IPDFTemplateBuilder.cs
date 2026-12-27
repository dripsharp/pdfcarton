// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/visible/PDFTemplateBuilder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature.Visible;

public interface IPDFTemplateBuilder {
    public void CreateAffineTransform(SKMatrix affineTransform);

    public void CreatePage(PDVisibleSignDesigner properties);

    public void CreateTemplate(PDPage page);

    public void CreateAcroForm(PDDocument template);

    public void CreateSignatureField(PDAcroForm acroForm);

    public void CreateSignature(PDSignatureField pdSignatureField, PDPage page, string signerName);

    public void CreateAcroFormDictionary(PDAcroForm acroForm, PDSignatureField signatureField);

    public void CreateSignatureRectangle(
        PDSignatureField signatureField,
        PDVisibleSignDesigner properties
    );

    public void CreateProcSetArray();

    public void CreateSignatureImage(PDDocument template, Bitmap image);

    public void CreateFormatterRectangle(int[] @params);

    public void CreateHolderFormStream(PDDocument template);

    public void CreateHolderFormResources();

    public void CreateHolderForm(
        PDResources holderFormResources,
        PDStream holderFormStream,
        PDRectangle bbox
    );

    public void CreateAppearanceDictionary(
        PDFormXObject holderForm,
        PDSignatureField signatureField
    );

    public void CreateInnerFormStream(PDDocument template);

    public void CreateInnerFormResource();

    public void CreateInnerForm(
        PDResources innerFormResources,
        PDStream innerFormStream,
        PDRectangle bbox
    );

    public void InsertInnerFormToHolderResources(
        PDFormXObject innerForm,
        PDResources holderFormResources
    );

    public void CreateImageFormStream(PDDocument template);

    public void CreateImageFormResources();

    public void CreateImageForm(
        PDResources imageFormResources,
        PDResources innerFormResource,
        PDStream imageFormStream,
        PDRectangle bbox,
        SKMatrix affineTransform,
        PDImageXObject img
    );

    public void CreateBackgroundLayerForm(PDResources innerFormResource, PDRectangle bbox);

    public void InjectProcSetArray(
        PDFormXObject innerForm,
        PDPage page,
        PDResources innerFormResources,
        PDResources imageFormResources,
        PDResources holderFormResources,
        COSArray procSet
    );

    public void InjectAppearanceStreams(
        PDStream holderFormStream,
        PDStream innerFormStream,
        PDStream imageFormStream,
        COSName imageFormName,
        COSName imageName,
        COSName innerFormName,
        PDVisibleSignDesigner properties
    );

    public void CreateVisualSignature(PDDocument template);

    public void CreateWidgetDictionary(
        PDSignatureField signatureField,
        PDResources holderFormResources
    );

    public PDFTemplateStructure Structure { get; }

    public void CloseTemplate(PDDocument template);
}
