// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFDictionary : COSObjectable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(FDFDictionary));

    readonly COSDictionary fdf = null;

    public FDFDictionary() {
        this.fdf = new COSDictionary();
    }

    public FDFDictionary(COSDictionary fdfDictionary) {
        this.fdf = fdfDictionary;
    }

    public FDFDictionary(XmlElement fdfXML) : this() {
        var nodeList = fdfXML.ChildNodes;
        for (int i = 0; i < nodeList.Count; i++) {
            var node = nodeList.Item(i);
            if (node is XmlElement) {
                var child = (XmlElement)node;
                switch (child.Name) {
                    case var __case_86_26_0 when object.Equals(__case_86_26_0, "f"):
                        var fs = new PDSimpleFileSpecification();
                        fs.File = child.GetAttribute("href");
                        File = fs;
                        break;
                    case var __case_91_26_0 when object.Equals(__case_91_26_0, "ids"):
                        var ids = new COSArray();
                        var original = child.GetAttribute("original");
                        var modified = child.GetAttribute("modified");
                        try {
                            ids.Add(COSString.ParseHex(original));
                        } catch (IOException e) {
                            LOG.LogWarning(
                                e,
                                "Error parsing ID entry for attribute 'original' [{Original}]. ID entry ignored.",
                                original
                            );
                        }
                        try {
                            ids.Add(COSString.ParseHex(modified));
                        } catch (IOException e) {
                            LOG.LogWarning(
                                e,
                                "Error parsing ID entry for attribute 'modified' [{Modified}]. ID entry ignored.",
                                modified
                            );
                        }
                        ID = ids;
                        break;
                    case var __case_115_26_0 when object.Equals(__case_115_26_0, "fields"):
                        var fields = child.ChildNodes;
                        IList<FDFField> fieldList = new List<FDFField>();
                        for (int f = 0; f < fields.Count; f++) {
                            var currentNode = fields.Item(f);
                            if (currentNode is XmlElement && ((XmlElement)currentNode).Name == "field") {
                                try {
                                    fieldList.Add(new FDFField((XmlElement)currentNode));
                                } catch (IOException e) {
                                    LOG.LogWarning(
                                        e,
                                        "Error parsing field entry [{CurrentNodeValue}]. Field ignored.",
                                        currentNode.Value
                                    );
                                }
                            }
                        }
                        Fields = fieldList;
                        break;
                    case var __case_137_26_0 when object.Equals(__case_137_26_0, "annots"):
                        var annots = child.ChildNodes;
                        IList<FDFAnnotation> annotList = new List<FDFAnnotation>();
                        for (int j = 0; j < annots.Count; j++) {
                            var annotNode = annots.Item(j);
                            if (annotNode is XmlElement) {
                                var annot = (XmlElement)annotNode;
                                var annotationName = annot.Name;
                                try {
                                    switch (annotationName) {
                                        case var __case_152_46_0
                                            when object.Equals(__case_152_46_0, "text"):
                                            annotList.Add(new FDFAnnotationText(annot));
                                            break;
                                        case var __case_155_46_0
                                            when object.Equals(__case_155_46_0, "caret"):
                                            annotList.Add(new FDFAnnotationCaret(annot));
                                            break;
                                        case var __case_158_46_0
                                            when object.Equals(__case_158_46_0, "freetext"):
                                            annotList.Add(new FDFAnnotationFreeText(annot));
                                            break;
                                        case var __case_161_46_0
                                            when object.Equals(__case_161_46_0, "fileattachment"):
                                            annotList.Add(new FDFAnnotationFileAttachment(annot));
                                            break;
                                        case var __case_164_46_0
                                            when object.Equals(__case_164_46_0, "highlight"):
                                            annotList.Add(new FDFAnnotationHighlight(annot));
                                            break;
                                        case var __case_167_46_0
                                            when object.Equals(__case_167_46_0, "ink"):
                                            annotList.Add(new FDFAnnotationInk(annot));
                                            break;
                                        case var __case_170_46_0
                                            when object.Equals(__case_170_46_0, "line"):
                                            annotList.Add(new FDFAnnotationLine(annot));
                                            break;
                                        case var __case_173_46_0
                                            when object.Equals(__case_173_46_0, "link"):
                                            annotList.Add(new FDFAnnotationLink(annot));
                                            break;
                                        case var __case_176_46_0
                                            when object.Equals(__case_176_46_0, "circle"):
                                            annotList.Add(new FDFAnnotationCircle(annot));
                                            break;
                                        case var __case_179_46_0
                                            when object.Equals(__case_179_46_0, "square"):
                                            annotList.Add(new FDFAnnotationSquare(annot));
                                            break;
                                        case var __case_182_46_0
                                            when object.Equals(__case_182_46_0, "polygon"):
                                            annotList.Add(new FDFAnnotationPolygon(annot));
                                            break;
                                        case var __case_185_46_0
                                            when object.Equals(__case_185_46_0, "polyline"):
                                            annotList.Add(new FDFAnnotationPolyline(annot));
                                            break;
                                        case var __case_188_46_0
                                            when object.Equals(__case_188_46_0, "sound"):
                                            annotList.Add(new FDFAnnotationSound(annot));
                                            break;
                                        case var __case_191_46_0
                                            when object.Equals(__case_191_46_0, "squiggly"):
                                            annotList.Add(new FDFAnnotationSquiggly(annot));
                                            break;
                                        case var __case_194_46_0
                                            when object.Equals(__case_194_46_0, "stamp"):
                                            annotList.Add(new FDFAnnotationStamp(annot));
                                            break;
                                        case var __case_197_46_0
                                            when object.Equals(__case_197_46_0, "strikeout"):
                                            annotList.Add(new FDFAnnotationStrikeOut(annot));
                                            break;
                                        case var __case_200_46_0
                                            when object.Equals(__case_200_46_0, "underline"):
                                            annotList.Add(new FDFAnnotationUnderline(annot));
                                            break;
                                        default:
                                            LOG.LogWarning(
                                                "Unknown or unsupported annotation type '{AnnotationName}'",
                                                annotationName
                                            );
                                            break;
                                    }
                                } catch (IOException e) {
                                    LOG.LogWarning(
                                        e,
                                        "Error parsing annotation information [{AnnotValue}]. Annotation ignored",
                                        annot.Value
                                    );
                                }
                            }
                        }
                        Annotations = annotList;
                        break;
                    default:
                        break;
                }
            }
        }
    }

    public virtual void WriteXML(TextWriter output) {
        var fs = File;
        if (fs != null) {
            output.Write($"<f href=\"{fs.File}\" />\n");
        }
        var ids = ID;
        if (ids != null) {
            var original = (COSString)ids.GetObject(0);
            var modified = (COSString)ids.GetObject(1);
            output.Write($"<ids original=\"{original.ToHexString()}\" ");
            output.Write($"modified=\"{modified.ToHexString()}\" />\n");
        }
        var fields = Fields;
        if (fields != null && fields.Count > 0) {
            output.Write("<fields>\n");
            foreach (var field in fields) {
                field.WriteXML(output);
            }
            output.Write("</fields>\n");
        }
    }

    public virtual COSDictionary COSObject => this.fdf;

    public virtual PDFileSpecification File {
        get => PDFileSpecification.CreateFS(this.fdf.GetDictionaryObject(COSName.F));
        set => this.fdf.SetItem(COSName.F, value);
    }

    public virtual COSArray ID {
        get => this.fdf.GetCOSArray(COSName.Id);
        set => this.fdf.SetItem(COSName.Id, value);
    }

    public virtual IList<FDFField> Fields {
        get {
            IList<FDFField> retval = null;
            var fieldArray = this.fdf.GetCOSArray(COSName.Fields);
            if (fieldArray != null) {
                IList<FDFField> fields = new List<FDFField>(fieldArray.Count);
                for (int i = 0; i < fieldArray.Count; i++) {
                    fields.Add(new FDFField((COSDictionary)fieldArray.GetObject(i)));
                }
                retval = new COSArrayList<FDFField>(fields, fieldArray);
            }
            return retval;
        }
        set => this.fdf.SetItem(COSName.Fields, new COSArray(value));
    }

    public virtual string Status {
        get => this.fdf.GetString(COSName.Status);
        set => this.fdf.SetString(COSName.Status, value);
    }

    public virtual IList<FDFPage> Pages {
        get {
            IList<FDFPage> retval = null;
            var pageArray = this.fdf.GetCOSArray(COSName.Pages);
            if (pageArray != null) {
                IList<FDFPage> pages = new List<FDFPage>(pageArray.Count);
                for (int i = 0; i < pageArray.Count; i++) {
                    pages.Add(new FDFPage((COSDictionary)pageArray.Get(i)));
                }
                retval = new COSArrayList<FDFPage>(pages, pageArray);
            }
            return retval;
        }
        set => this.fdf.SetItem(COSName.Pages, new COSArray(value));
    }

    public virtual string Encoding {
        get {
            var encoding = this.fdf.GetNameAsString(COSName.Encoding);
            if (encoding == null) {
                encoding = "PDFDocEncoding";
            }
            return encoding;
        }
        set => this.fdf.SetName(COSName.Encoding, value);
    }

    public virtual IList<FDFAnnotation> Annotations {
        get {
            IList<FDFAnnotation> retval = null;
            var annotArray = this.fdf.GetCOSArray(COSName.Annots);
            if (annotArray != null) {
                IList<FDFAnnotation> annots = new List<FDFAnnotation>(annotArray.Count);
                for (int i = 0; i < annotArray.Count; i++) {
                    annots.Add(FDFAnnotation.Create((COSDictionary)annotArray.GetObject(i)));
                }
                retval = new COSArrayList<FDFAnnotation>(annots, annotArray);
            }
            return retval;
        }
        set => this.fdf.SetItem(COSName.Annots, new COSArray(value));
    }

    public virtual COSStream Differences {
        get => this.fdf.GetCOSStream(COSName.Differences);
        set => this.fdf.SetItem(COSName.Differences, value);
    }

    public virtual string Target {
        get => this.fdf.GetString(COSName.Target);
        set => this.fdf.SetString(COSName.Target, value);
    }

    public virtual IList<PDFileSpecification> EmbeddedFDFs {
        get {
            IList<PDFileSpecification> retval = null;
            var embeddedArray = this.fdf.GetCOSArray(COSName.EmbeddedFdfs);
            if (embeddedArray != null) {
                IList<PDFileSpecification> embedded = new List<PDFileSpecification>(embeddedArray.Count);
                for (int i = 0; i < embeddedArray.Count; i++) {
                    embedded.Add(PDFileSpecification.CreateFS(embeddedArray.Get(i)));
                }
                retval = new COSArrayList<PDFileSpecification>(embedded, embeddedArray);
            }
            return retval;
        }
        set => this.fdf.SetItem(COSName.EmbeddedFdfs, new COSArray(value));
    }

    public virtual FDFJavaScript JavaScript {
        get {
            var dic = this.fdf.GetCOSDictionary(COSName.JavaScript);
            return dic != null ? new FDFJavaScript(dic) : (FDFJavaScript)null;
        }
        set => this.fdf.SetItem(COSName.JavaScript, value);
    }

    COSBase COSObjectable.COSObject => COSObject;
}
