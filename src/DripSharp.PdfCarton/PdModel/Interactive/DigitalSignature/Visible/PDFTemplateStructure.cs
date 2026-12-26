// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/visible/PDFTemplateStructure.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature.Visible;

public class PDFTemplateStructure {
    PDPage page = null;

    PDDocument template = null;

    PDAcroForm acroForm = null;

    PDSignatureField signatureField = null;

    PDSignature pdSignature = null;

    COSDictionary acroFormDictionary = null;

    PDRectangle signatureRectangle = null;

    SKMatrix affineTransform = default;

    COSArray procSet = null;

    PDImageXObject image = null;

    PDRectangle formatterRectangle = null;

    PDStream holderFormStream = null;

    PDResources holderFormResources = null;

    PDFormXObject holderForm = null;

    PDAppearanceDictionary appearanceDictionary = null;

    PDStream innerFormStream = null;

    PDResources innerFormResources = null;

    PDFormXObject innerForm = null;

    PDStream imageFormStream = null;

    PDResources imageFormResources = null;

    IList<PDField> acroFormFields = null;

    COSName innerFormName = null;

    COSName imageFormName = null;

    COSName imageName = null;

    COSDocument visualSignature = null;

    PDFormXObject imageForm = null;

    COSDictionary widgetDictionary = null;

    public virtual PDPage Page {
        get => this.page;
        set => this.page = value;
    }

    public virtual PDDocument Template {
        get => this.template;
        set => this.template = value;
    }

    public virtual PDAcroForm AcroForm {
        get => this.acroForm;
        set => this.acroForm = value;
    }

    public virtual PDSignatureField SignatureField {
        get => this.signatureField;
        set => this.signatureField = value;
    }

    public virtual PDSignature PdSignature {
        get => this.pdSignature;
        set => this.pdSignature = value;
    }

    public virtual COSDictionary AcroFormDictionary {
        get => this.acroFormDictionary;
        set => this.acroFormDictionary = value;
    }

    public virtual PDRectangle SignatureRectangle {
        get => this.signatureRectangle;
        set => this.signatureRectangle = value;
    }

    public virtual SKMatrix AffineTransform {
        get => this.affineTransform;
        set => this.affineTransform = value;
    }

    public virtual COSArray ProcSet {
        get => this.procSet;
        set => this.procSet = value;
    }

    public virtual PDImageXObject Image {
        get => this.image;
        set => this.image = value;
    }

    public virtual PDRectangle FormatterRectangle {
        get => this.formatterRectangle;
        set => this.formatterRectangle = value;
    }

    public virtual PDStream HolderFormStream {
        get => this.holderFormStream;
        set => this.holderFormStream = value;
    }

    public virtual PDFormXObject HolderForm {
        get => this.holderForm;
        set => this.holderForm = value;
    }

    public virtual PDResources HolderFormResources {
        get => this.holderFormResources;
        set => this.holderFormResources = value;
    }

    public virtual PDAppearanceDictionary AppearanceDictionary {
        get => this.appearanceDictionary;
        set => this.appearanceDictionary = value;
    }

    public virtual PDStream InnerFormStream => this.innerFormStream;

    public virtual void SetInnterFormStream(PDStream innerFormStream) {
        this.innerFormStream = innerFormStream;
    }

    public virtual PDResources InnerFormResources {
        get => this.innerFormResources;
        set => this.innerFormResources = value;
    }

    public virtual PDFormXObject InnerForm {
        get => this.innerForm;
        set => this.innerForm = value;
    }

    public virtual COSName InnerFormName {
        get => this.innerFormName;
        set => this.innerFormName = value;
    }

    public virtual PDStream ImageFormStream {
        get => this.imageFormStream;
        set => this.imageFormStream = value;
    }

    public virtual PDResources ImageFormResources {
        get => this.imageFormResources;
        set => this.imageFormResources = value;
    }

    public virtual PDFormXObject ImageForm {
        get => this.imageForm;
        set => this.imageForm = value;
    }

    public virtual COSName ImageFormName {
        get => this.imageFormName;
        set => this.imageFormName = value;
    }

    public virtual COSName ImageName {
        get => this.imageName;
        set => this.imageName = value;
    }

    public virtual COSDocument VisualSignature {
        get => this.visualSignature;
        set => this.visualSignature = value;
    }

    public virtual IList<PDField> AcroFormFields {
        get => this.acroFormFields;
        set => this.acroFormFields = value;
    }

    public virtual COSDictionary WidgetDictionary {
        get => this.widgetDictionary;
        set => this.widgetDictionary = value;
    }
}
