// Mechanically translated from: org/apache/xmpbox/XMPMetadata.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Xmp.Schema;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp;

public class XMPMetadata {
    string xpacketId = null;

    string xpacketBegin = null;

    string xpacketBytes = null;

    string xpacketEncoding = null;

    string xpacketEndData = XmpConstants.DefaultXpacketEnd;

    readonly IList<XMPSchema> schemas = null;

    readonly TypeMapping typeMapping = null;

    protected internal XMPMetadata()
        : this(
            XmpConstants.DefaultXpacketBegin,
            XmpConstants.DefaultXpacketId,
            XmpConstants.DefaultXpacketBytes,
            XmpConstants.DefaultXpacketEncoding) { }

    protected internal XMPMetadata(
        string xpacketBegin,
        string xpacketId,
        string xpacketBytes,
        string xpacketEncoding
    ) {
        this.schemas = new List<XMPSchema>();
        this.typeMapping = new TypeMapping(this);
        this.xpacketBegin = xpacketBegin;
        this.xpacketId = xpacketId;
        this.xpacketBytes = xpacketBytes;
        this.xpacketEncoding = xpacketEncoding;
    }

    public static XMPMetadata CreateXMPMetadata() {
        return new XMPMetadata();
    }

    public static XMPMetadata CreateXMPMetadata(
        string xpacketBegin,
        string xpacketId,
        string xpacketBytes,
        string xpacketEncoding
    ) {
        return new XMPMetadata(xpacketBegin, xpacketId, xpacketBytes, xpacketEncoding);
    }

    public virtual TypeMapping TypeMapping => this.typeMapping;

    public virtual string XpacketBytes => this.xpacketBytes;

    public virtual string XpacketEncoding => this.xpacketEncoding;

    public virtual string XpacketBegin => this.xpacketBegin;

    public virtual string XpacketId => this.xpacketId;

    public virtual IList<XMPSchema> AllSchemas => new List<XMPSchema>(this.schemas);

    public virtual string EndXPacket {
        get => this.xpacketEndData;
        set => this.xpacketEndData = value;
    }

    public virtual XMPSchema GetSchema(string nsURI) {
        var it = JavaCompat.Iterator(this.schemas);
        XMPSchema tmp;
        while (it.HasNext) {
            tmp = it.Next();
            if (tmp.Namespace == nsURI) {
                return tmp;
            }
        }
        return null;
    }

    public virtual XMPSchema GetSchema(Type clz) {
        var st = JavaCompat.ClassGetAnnotation<IStructuredType>(clz, typeof(IStructuredType));
        return GetSchema(st.@Namespace());
    }

    public virtual XMPSchema GetSchema(string prefix, string nsURI) {
        var it = JavaCompat.Iterator(AllSchemas);
        XMPSchema tmp;
        while (it.HasNext) {
            tmp = it.Next();
            if (tmp.Namespace == nsURI && tmp.Prefix == prefix) {
                return tmp;
            }
        }
        return null;
    }

    public virtual XMPSchema CreateAndAddDefaultSchema(string nsPrefix, string nsURI) {
        var schem = new XMPSchema(this, nsURI, nsPrefix);
        schem.SetAboutAsSimple("");
        AddSchema(schem);
        return schem;
    }

    public virtual PDFAExtensionSchema CreateAndAddPDFAExtensionSchemaWithDefaultNS() {
        var pdfAExt = new PDFAExtensionSchema(this);
        pdfAExt.SetAboutAsSimple("");
        AddSchema(pdfAExt);
        return pdfAExt;
    }

    public virtual PDFAExtensionSchema CreateAndAddPDFAExtensionSchemaWithNS(
        IDictionary<string, string> namespaces
    ) {
        var pdfAExt = new PDFAExtensionSchema(this);
        pdfAExt.SetAboutAsSimple("");
        AddSchema(pdfAExt);
        return pdfAExt;
    }

    public virtual PDFAExtensionSchema PDFExtensionSchema =>
        (PDFAExtensionSchema)GetSchema(typeof(PDFAExtensionSchema));

    public virtual PDFAIdentificationSchema CreateAndAddPDFAIdentificationSchema() {
        var pdfAId = new PDFAIdentificationSchema(this);
        pdfAId.SetAboutAsSimple("");
        AddSchema(pdfAId);
        return pdfAId;
    }

    public virtual PDFAIdentificationSchema PDFAIdentificationSchema =>
        (PDFAIdentificationSchema)GetSchema(typeof(PDFAIdentificationSchema));

    public virtual DublinCoreSchema CreateAndAddDublinCoreSchema() {
        var dc = new DublinCoreSchema(this);
        dc.SetAboutAsSimple("");
        AddSchema(dc);
        return dc;
    }

    public virtual DublinCoreSchema DublinCoreSchema =>
        (DublinCoreSchema)GetSchema(typeof(DublinCoreSchema));

    public virtual XMPBasicJobTicketSchema CreateAndAddBasicJobTicketSchema() {
        var sc = new XMPBasicJobTicketSchema(this);
        sc.SetAboutAsSimple("");
        AddSchema(sc);
        return sc;
    }

    public virtual XMPBasicJobTicketSchema BasicJobTicketSchema =>
        (XMPBasicJobTicketSchema)GetSchema(typeof(XMPBasicJobTicketSchema));

    public virtual XMPRightsManagementSchema CreateAndAddXMPRightsManagementSchema() {
        var rights = new XMPRightsManagementSchema(this);
        rights.SetAboutAsSimple("");
        AddSchema(rights);
        return rights;
    }

    public virtual XMPRightsManagementSchema XMPRightsManagementSchema =>
        (XMPRightsManagementSchema)GetSchema(typeof(XMPRightsManagementSchema));

    public virtual XMPBasicSchema CreateAndAddXMPBasicSchema() {
        var xmpB = new XMPBasicSchema(this);
        xmpB.SetAboutAsSimple("");
        AddSchema(xmpB);
        return xmpB;
    }

    public virtual XMPBasicSchema XMPBasicSchema =>
        (XMPBasicSchema)GetSchema(typeof(XMPBasicSchema));

    public virtual XMPMediaManagementSchema CreateAndAddXMPMediaManagementSchema() {
        var xmpMM = new XMPMediaManagementSchema(this);
        xmpMM.SetAboutAsSimple("");
        AddSchema(xmpMM);
        return xmpMM;
    }

    public virtual PhotoshopSchema CreateAndAddPhotoshopSchema() {
        var photoshop = new PhotoshopSchema(this);
        photoshop.SetAboutAsSimple("");
        AddSchema(photoshop);
        return photoshop;
    }

    public virtual PhotoshopSchema PhotoshopSchema =>
        (PhotoshopSchema)GetSchema(typeof(PhotoshopSchema));

    public virtual XMPMediaManagementSchema XMPMediaManagementSchema =>
        (XMPMediaManagementSchema)GetSchema(typeof(XMPMediaManagementSchema));

    public virtual AdobePDFSchema CreateAndAddAdobePDFSchema() {
        var pdf = new AdobePDFSchema(this);
        pdf.SetAboutAsSimple("");
        AddSchema(pdf);
        return pdf;
    }

    public virtual AdobePDFSchema AdobePDFSchema =>
        (AdobePDFSchema)GetSchema(typeof(AdobePDFSchema));

    public virtual void AddSchema(XMPSchema obj) {
        this.schemas.Add(obj);
    }

    public virtual void RemoveSchema(XMPSchema schema) {
        JavaCompat.CollectionRemove(this.schemas, schema);
    }

    public virtual void ClearSchemas() {
        this.schemas.Clear();
    }

    public virtual XMPageTextSchema CreateAndAddPageTextSchema() {
        var pageText = new XMPageTextSchema(this);
        pageText.SetAboutAsSimple("");
        AddSchema(pageText);
        return pageText;
    }

    public virtual XMPageTextSchema PageTextSchema =>
        (XMPageTextSchema)GetSchema(typeof(XMPageTextSchema));
}
