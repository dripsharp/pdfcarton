// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotation.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public abstract class FDFAnnotation : COSObjectable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(FDFAnnotation));

    const int FLAG_INVISIBLE = 1;

    const int FLAG_HIDDEN = 1 << 1;

    const int FLAG_PRINTED = 1 << 2;

    const int FLAG_NO_ZOOM = 1 << 3;

    const int FLAG_NO_ROTATE = 1 << 4;

    const int FLAG_NO_VIEW = 1 << 5;

    const int FLAG_READ_ONLY = 1 << 6;

    const int FLAG_LOCKED = 1 << 7;

    const int FLAG_TOGGLE_NO_VIEW = 1 << 8;

    const int FLAG_LOCKED_CONTENTS = 1 << 9;

    protected internal readonly COSDictionary Annot = null;

    public FDFAnnotation() {
        this.Annot = new COSDictionary();
        this.Annot.SetItem(COSName.Type, COSName.Annot);
    }

    public FDFAnnotation(COSDictionary a) {
        this.Annot = a;
    }

    public FDFAnnotation(XmlElement element) : this() {
        var page = element.GetAttribute("page");
        if (page == null || page.Length == 0) {
            throw new IOException("Error: missing required attribute 'page'");
        }
        SetPage(JavaCompat.ParseInt(page, 10));
        var color = element.GetAttribute("color");
        if (color != null && color.Length == 7 && (int)color[0] == (int)'#') {
            var colorValue = JavaCompat.ParseInt(color.Substring(1, 7 - 1), 16);
            Color = DrawingHelpers.ColorFromRgb(colorValue);
        }
        Date = element.GetAttribute("date");
        var flags = element.GetAttribute("flags");
        if (flags != null) {
            var flagTokens = JavaCompat.StringSplit(flags, ",", 0);
            foreach (var flagToken in flagTokens) {
                switch (flagToken) {
                    case var __case_158_26_0 when object.Equals(__case_158_26_0, "invisible"):
                        IsInvisible = true;
                        break;
                    case var __case_161_26_0 when object.Equals(__case_161_26_0, "hidden"):
                        IsHidden = true;
                        break;
                    case var __case_164_26_0 when object.Equals(__case_164_26_0, "print"):
                        IsPrinted = true;
                        break;
                    case var __case_167_26_0 when object.Equals(__case_167_26_0, "nozoom"):
                        IsNoZoom = true;
                        break;
                    case var __case_170_26_0 when object.Equals(__case_170_26_0, "norotate"):
                        IsNoRotate = true;
                        break;
                    case var __case_173_26_0 when object.Equals(__case_173_26_0, "noview"):
                        IsNoView = true;
                        break;
                    case var __case_176_26_0 when object.Equals(__case_176_26_0, "readonly"):
                        IsReadOnly = true;
                        break;
                    case var __case_179_26_0 when object.Equals(__case_179_26_0, "locked"):
                        IsLocked = true;
                        break;
                    case var __case_182_26_0 when object.Equals(__case_182_26_0, "togglenoview"):
                        IsToggleNoView = true;
                        break;
                    default:
                        break;
                }
            }
        }
        Name = element.GetAttribute("name");
        var rect = element.GetAttribute("rect");
        if (rect == null) {
            throw new IOException("Error: missing attribute 'rect'");
        }
        var values =
            ParseRectangleAttributes(rect, "Error: wrong amount of numbers in attribute 'rect'");
        var array = new COSArray();
        array.SetFloatArray(values);
        Rectangle = new PDRectangle(array);
        Title = element.GetAttribute("title");
        CreationDate = DateConverter.ToCalendar(element.GetAttribute("creationdate"));
        var opac = element.GetAttribute("opacity");
        if (opac != null && opac.Length != 0) {
            Opacity = JavaCompat.ParseFloat(opac);
        }
        Subject = element.GetAttribute("subject");
        var intent = element.GetAttribute("intent");
        if (intent.Length == 0) {
            intent = element.GetAttribute("IT");
        }
        if (intent.Length != 0) {
            Intent = intent;
        }
        var xpath = JavaXPathFactory.Instance.NewXPath();
        try {
            Contents = xpath.Evaluate("contents[1]", element);
        } catch (XPathException e) {
            LOG.LogDebug(e, "Error while evaluating XPath expression for richtext contents");
        }
        try {
            var richContents =
                (XmlNode)xpath.Evaluate("contents-richtext[1]", element, JavaXPathConstants.NODE);
            if (richContents != null) {
                RichContents = RichContentsToString(richContents, true);
                Contents = JavaCompat.StringTrim(richContents.InnerText);
            }
        } catch (XPathException e) {
            LOG.LogDebug(e, "Error while evaluating XPath expression for richtext contents");
        }
        var borderStyle = new PDBorderStyleDictionary();
        var width = element.GetAttribute("width");
        if (width != null && width.Length != 0) {
            borderStyle.Width = JavaCompat.ParseFloat(width);
        }
        if (borderStyle.Width > 0) {
            var style = element.GetAttribute("style");
            if (style != null && style.Length != 0) {
                switch (style) {
                    case var __case_266_26_0 when object.Equals(__case_266_26_0, "dash"):
                        borderStyle.Style = PDBorderStyleDictionary.StyleDashed;
                        break;
                    case var __case_269_26_0 when object.Equals(__case_269_26_0, "bevelled"):
                        borderStyle.Style = PDBorderStyleDictionary.StyleBeveled;
                        break;
                    case var __case_272_26_0 when object.Equals(__case_272_26_0, "inset"):
                        borderStyle.Style = PDBorderStyleDictionary.StyleInset;
                        break;
                    case var __case_275_26_0 when object.Equals(__case_275_26_0, "underline"):
                        borderStyle.Style = PDBorderStyleDictionary.StyleSolid;
                        break;
                    case var __case_278_26_0 when object.Equals(__case_278_26_0, "cloudy"):
                        borderStyle.Style = PDBorderStyleDictionary.StyleSolid;
                        var borderEffect = new PDBorderEffectDictionary();
                        borderEffect.Style = PDBorderEffectDictionary.StyleCloudy;
                        var intensity = element.GetAttribute("intensity");
                        if (intensity != null && intensity.Length != 0) {
                            borderEffect.Intensity =
                                JavaCompat.ParseFloat(element.GetAttribute("intensity"));
                        }
                        BorderEffect = borderEffect;
                        break;
                    default:
                        borderStyle.Style = PDBorderStyleDictionary.StyleSolid;
                        break;
                }
            }
            var dashes = element.GetAttribute("dashes");
            if (dashes != null && dashes.Length != 0) {
                var dashesValues = JavaCompat.StringSplit(dashes, ",", 0);
                var dashPattern = new COSArray();
                foreach (var dashesValue in dashesValues) {
                    dashPattern.Add(COSNumber.Get(dashesValue));
                }
                borderStyle.SetDashStyle(dashPattern);
            }
        }
        BorderStyle = borderStyle;
    }

    internal float[] ParseRectangleAttributes(string rect, string errorMessage) {
        var rectValues = JavaCompat.StringSplit(rect, ",", 0);
        if (rectValues.Length != 4) {
            throw new IOException(errorMessage);
        }
        var values = new float[4];
        values[0] = JavaCompat.ParseFloat(rectValues[0]);
        values[1] = JavaCompat.ParseFloat(rectValues[1]);
        values[2] = JavaCompat.ParseFloat(rectValues[2]);
        values[3] = JavaCompat.ParseFloat(rectValues[3]);
        return values;
    }

    internal float[] ParseFloats(string[] srcValues) {
        var values = new float[srcValues.Length];
        for (int i = 0; i < srcValues.Length; i++) {
            values[i] = JavaCompat.ParseFloat(srcValues[i]);
        }
        return values;
    }

    internal PDRectangle CreateRectangleFromAttributes(string rect, string errorMessage) {
        var rectValues = JavaCompat.StringSplit(rect, ",", 0);
        if (rectValues.Length != 4) {
            throw new IOException(errorMessage);
        }
        var rectangle = new PDRectangle();
        rectangle.LowerLeftX = JavaCompat.ParseFloat(rectValues[0]);
        rectangle.LowerLeftY = JavaCompat.ParseFloat(rectValues[1]);
        rectangle.UpperRightX = JavaCompat.ParseFloat(rectValues[2]);
        rectangle.UpperRightY = JavaCompat.ParseFloat(rectValues[3]);
        return rectangle;
    }

    public static FDFAnnotation Create(COSDictionary fdfDic) {
        FDFAnnotation retval = null;
        if (fdfDic != null) {
            var fdfDicName = fdfDic.GetNameAsString(COSName.Subtype);
            if (FDFAnnotationText.Subtype == fdfDicName) {
                retval = new FDFAnnotationText(fdfDic);
            } else {
                if (FDFAnnotationCaret.Subtype == fdfDicName) {
                    retval = new FDFAnnotationCaret(fdfDic);
                } else {
                    if (FDFAnnotationFreeText.Subtype == fdfDicName) {
                        retval = new FDFAnnotationFreeText(fdfDic);
                    } else {
                        if (FDFAnnotationFileAttachment.Subtype == fdfDicName) {
                            retval = new FDFAnnotationFileAttachment(fdfDic);
                        } else {
                            if (FDFAnnotationHighlight.Subtype == fdfDicName) {
                                retval = new FDFAnnotationHighlight(fdfDic);
                            } else {
                                if (FDFAnnotationInk.Subtype == fdfDicName) {
                                    retval = new FDFAnnotationInk(fdfDic);
                                } else {
                                    if (FDFAnnotationLine.Subtype == fdfDicName) {
                                        retval = new FDFAnnotationLine(fdfDic);
                                    } else {
                                        if (FDFAnnotationLink.Subtype == fdfDicName) {
                                            retval = new FDFAnnotationLink(fdfDic);
                                        } else {
                                            if (FDFAnnotationCircle.Subtype == fdfDicName) {
                                                retval = new FDFAnnotationCircle(fdfDic);
                                            } else {
                                                if (FDFAnnotationSquare.Subtype == fdfDicName) {
                                                    retval = new FDFAnnotationSquare(fdfDic);
                                                } else {
                                                    if (FDFAnnotationPolygon.Subtype == fdfDicName) {
                                                        retval = new FDFAnnotationPolygon(fdfDic);
                                                    } else {
                                                        if (FDFAnnotationPolyline.Subtype == fdfDicName) {
                                                            retval = new FDFAnnotationPolyline(fdfDic);
                                                        } else {
                                                            if (FDFAnnotationSound.Subtype == fdfDicName) {
                                                                retval = new FDFAnnotationSound(fdfDic);
                                                            } else {
                                                                if (FDFAnnotationSquiggly.Subtype
                                                                    == fdfDicName
                                                                ) {
                                                                    retval = new FDFAnnotationSquiggly(
                                                                        fdfDic
                                                                    );
                                                                } else {
                                                                    if (FDFAnnotationStamp.Subtype
                                                                        == fdfDicName
                                                                    ) {
                                                                        retval = new FDFAnnotationStamp(
                                                                            fdfDic
                                                                        );
                                                                    } else {
                                                                        if (FDFAnnotationStrikeOut.Subtype
                                                                            == fdfDicName
                                                                        ) {
                                                                            retval = new FDFAnnotationStrikeOut(
                                                                                fdfDic
                                                                            );
                                                                        } else {
                                                                            if (FDFAnnotationUnderline.Subtype
                                                                                == fdfDicName
                                                                            ) {
                                                                                retval = new FDFAnnotationUnderline(
                                                                                    fdfDic
                                                                                );
                                                                            } else {
                                                                                LOG.LogWarning(
                                                                                    "Unknown or unsupported annotation type '{FdfDicName}'",
                                                                                    fdfDicName
                                                                                );
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        return retval;
    }

    public virtual COSDictionary COSObject => this.Annot;

    public virtual int? Page {
        get {
            int? retval = null;
            var page = (COSNumber)this.Annot.GetDictionaryObject(COSName.Page);
            if (page != null) {
                retval = page.IntValue;
            }
            return retval;
        }
    }

    public void SetPage(int page) {
        this.Annot.SetInt(COSName.Page, page);
    }

    public virtual RgbColor Color {
        get => GetColor(COSName.C);
        set {
            COSArray color = null;
            if (value != null) {
                var colors = DrawingHelpers.GetRgbColorComponents(value, (float[])null);
                color = new COSArray();
                color.SetFloatArray(colors);
            }
            this.Annot.SetItem(COSName.C, color);
        }
    }

    internal RgbColor GetColor(COSName colorName) {
        RgbColor retval = null;
        var array = this.Annot.GetCOSArray(colorName);
        if (array != null) {
            var rgb = array.ToFloatArray();
            if (rgb.Length >= 3) {
                retval = DrawingHelpers.ColorFromFractions(rgb[0], rgb[1], rgb[2]);
            }
        }
        return retval;
    }

    public virtual string Date {
        get => this.Annot.GetString(COSName.M);
        set => this.Annot.SetString(COSName.M, value);
    }

    public virtual bool IsInvisible {
        get => this.Annot.GetFlag(COSName.F, FLAG_INVISIBLE);
        set => this.Annot.SetFlag(COSName.F, FLAG_INVISIBLE, value);
    }

    public virtual bool IsHidden {
        get => this.Annot.GetFlag(COSName.F, FLAG_HIDDEN);
        set => this.Annot.SetFlag(COSName.F, FLAG_HIDDEN, value);
    }

    public virtual bool IsPrinted {
        get => this.Annot.GetFlag(COSName.F, FLAG_PRINTED);
        set => this.Annot.SetFlag(COSName.F, FLAG_PRINTED, value);
    }

    public virtual bool IsNoZoom {
        get => this.Annot.GetFlag(COSName.F, FLAG_NO_ZOOM);
        set => this.Annot.SetFlag(COSName.F, FLAG_NO_ZOOM, value);
    }

    public virtual bool IsNoRotate {
        get => this.Annot.GetFlag(COSName.F, FLAG_NO_ROTATE);
        set => this.Annot.SetFlag(COSName.F, FLAG_NO_ROTATE, value);
    }

    public virtual bool IsNoView {
        get => this.Annot.GetFlag(COSName.F, FLAG_NO_VIEW);
        set => this.Annot.SetFlag(COSName.F, FLAG_NO_VIEW, value);
    }

    public virtual bool IsReadOnly {
        get => this.Annot.GetFlag(COSName.F, FLAG_READ_ONLY);
        set => this.Annot.SetFlag(COSName.F, FLAG_READ_ONLY, value);
    }

    public virtual bool IsLocked {
        get => this.Annot.GetFlag(COSName.F, FLAG_LOCKED);
        set => this.Annot.SetFlag(COSName.F, FLAG_LOCKED, value);
    }

    public virtual bool IsToggleNoView {
        get => this.Annot.GetFlag(COSName.F, FLAG_TOGGLE_NO_VIEW);
        set => this.Annot.SetFlag(COSName.F, FLAG_TOGGLE_NO_VIEW, value);
    }

    public virtual bool IsLockedContents {
        get => this.Annot.GetFlag(COSName.F, FLAG_LOCKED_CONTENTS);
        set => this.Annot.SetFlag(COSName.F, FLAG_LOCKED_CONTENTS, value);
    }

    public virtual string Name {
        get => this.Annot.GetString(COSName.Nm);
        set => this.Annot.SetString(COSName.Nm, value);
    }

    public virtual PDRectangle Rectangle {
        get {
            var rectArray = this.Annot.GetCOSArray(COSName.Rect);
            return rectArray != null ? new PDRectangle(rectArray) : (PDRectangle)null;
        }
        set => this.Annot.SetItem(COSName.Rect, value);
    }

    public virtual string Contents {
        get => this.Annot.GetString(COSName.Contents);
        set => this.Annot.SetString(COSName.Contents, value);
    }

    public virtual string Title {
        get => this.Annot.GetString(COSName.T);
        set => this.Annot.SetString(COSName.T, value);
    }

    public virtual DateTimeOffset? CreationDate {
        get => this.Annot.GetDate(COSName.CreationDate);
        set => this.Annot.SetDate(COSName.CreationDate, value);
    }

    public virtual float Opacity {
        get => this.Annot.GetFloat(COSName.Ca, 1.0F);
        set => this.Annot.SetFloat(COSName.Ca, value);
    }

    public virtual string Subject {
        get => this.Annot.GetString(COSName.Subj);
        set => this.Annot.SetString(COSName.Subj, value);
    }

    public virtual string Intent {
        get => this.Annot.GetNameAsString(COSName.It);
        set => this.Annot.SetName(COSName.It, value);
    }

    public virtual string RichContents {
        get => GetStringOrStream(this.Annot.GetDictionaryObject(COSName.Rc));
        set => this.Annot.SetItem(COSName.Rc, new COSString(value));
    }

    public virtual PDBorderStyleDictionary BorderStyle {
        get {
            var bs = this.Annot.GetCOSDictionary(COSName.Bs);
            return bs != null ? new PDBorderStyleDictionary(bs) : (PDBorderStyleDictionary)null;
        }
        set => this.Annot.SetItem(COSName.Bs, value);
    }

    public virtual PDBorderEffectDictionary BorderEffect {
        get {
            var be = this.Annot.GetCOSDictionary(COSName.Be);
            return be != null ? new PDBorderEffectDictionary(be) : (PDBorderEffectDictionary)null;
        }
        set => this.Annot.SetItem(COSName.Be, value);
    }

    protected internal string GetStringOrStream(COSBase @base) {
        if (@base == null) {
            return "";
        } else {
            if (@base is COSString) {
                return ((COSString)@base).String;
            } else {
                if (@base is COSStream) {
                    return ((COSStream)@base).ToTextString();
                } else {
                    return "";
                }
            }
        }
    }

    string RichContentsToString(XmlNode node, bool root) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var sb = new StringBuilder();
        var nodelist = node.ChildNodes;
        for (int i = 0; i < nodelist.Count; i++) {
            var child = nodelist.Item(i);
            if (child is XmlElement) {
                sb.Append(RichContentsToString(child, false));
            } else {
                if (child is XmlCDataSection) {
                    sb.Append("<![CDATA[").Append(((XmlCDataSection)child).Data).Append("]]>");
                } else {
                    if (child is XmlText) {
                        var cdata = ((XmlText)child).Data;
                        if (cdata != null) {
                            cdata = JavaCompat.ReplaceOrdinal(
                                JavaCompat.ReplaceOrdinal(cdata, "&", "&amp;"),
                                "<",
                                "&lt;"
                            );
                        }
                        sb.Append(cdata);
                    }
                }
            }
        }
        if (root) {
            return sb.ToString();
        }
        var attributes = node.Attributes;
        var builder = new StringBuilder();
        for (int i = 0; i < attributes.Count; i++) {
            XmlNode attribute = JavaCompat.XmlAttributeItem(attributes, i);
            var attributeNodeValue = attribute.Value;
            if (attributeNodeValue != null) {
                attributeNodeValue = JavaCompat.ReplaceOrdinal(attributeNodeValue, "\"", "&quot;");
            }
            builder.Append(
                JavaCompat.JavaStringFormat(" %s=\"%s\"", attribute.Name, attributeNodeValue)
            );
        }
        return JavaCompat.JavaStringFormat("<%s%s>%s</%s>", node.Name, builder, sb, node.Name);
    }

    COSBase COSObjectable.COSObject => COSObject;
}
