// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFField.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFField : ICOSObjectable {
    readonly COSDictionary field = null;

    public FDFField() {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        this.field = new COSDictionary();
    }

    public FDFField(COSDictionary f) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        this.field = f;
    }

    public FDFField(XmlElement fieldXML) : this() {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        PartialFieldName = fieldXML.GetAttribute("name");
        var nodeList = fieldXML.ChildNodes;
        IList<FDFField> kids = new List<FDFField>();
        foreach (XmlNode node in nodeList) {
            if (node is XmlElement) {
                var child = (XmlElement)node;
                switch (child.Name) {
                    case "value":
                        Value = XMLUtil.GetNodeValue(child);
                        break;
                    case "value-richtext":
                        SetRichText(new COSString(XMLUtil.GetNodeValue(child)));
                        break;
                    case "field":
                        kids.Add(new FDFField(child));
                        break;
                    default:
                        break;
                }
            }
        }
        if (kids.Count > 0) {
            Kids = kids;
        }
    }

    public virtual void WriteXML(TextWriter output) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        output.Write("<field name=\"");
        output.Write(EscapeXMLAttribute(PartialFieldName));
        output.Write("\">\n");
        var value = Value;
        if (value is string) {
            output.Write("<value>");
            output.Write(EscapeXML((string)value));
            output.Write("</value>\n");
        } else {
            if (value is IList) {
                var items = JavaCompat.CastList<string>(value);
                foreach (var item in items) {
                    output.Write("<value>");
                    output.Write(EscapeXML(item));
                    output.Write("</value>\n");
                }
            }
        }
        var rt = RichText;
        if (rt != null) {
            output.Write("<value-richtext>");
            output.Write(EscapeXML(rt));
            output.Write("</value-richtext>\n");
        }
        var kids = Kids;
        if (kids != null) {
            foreach (var kid in kids) {
                kid.WriteXML(output);
            }
        }
        output.Write("</field>\n");
    }

    public virtual COSDictionary COSObject => this.field;

    public virtual IList<FDFField> Kids {
        get {
            var kids = this.field.GetCOSArray(COSName.Kids);
            if (kids != null) {
                IList<FDFField> actuals = new List<FDFField>(kids.Count);
                for (int i = 0; i < kids.Count; i++) {
                    actuals.Add(new FDFField((COSDictionary)kids.GetObject(i)));
                }
                return new COSArrayList<FDFField>(actuals, kids);
            }
            return null;
        }
        set => this.field.SetItem(COSName.Kids, new COSArray(value));
    }

    public virtual string PartialFieldName {
        get => this.field.GetString(COSName.T);
        set => this.field.SetString(COSName.T, value);
    }

    public virtual object Value {
        get {
            var value = this.field.GetDictionaryObject(COSName.V);
            if (value is COSName) {
                return ((COSName)value).Value;
            } else {
                if (value is COSArray) {
                    return ((COSArray)value).ToCOSStringStringList();
                } else {
                    if (value is COSString) {
                        return ((COSString)value).String;
                    } else {
                        if (value is COSStream) {
                            return ((COSStream)value).ToTextString();
                        } else {
                            if (value != null) {
                                throw new IOException($"Error: Unknown type for field import: {value}");
                            } else {
                                return null;
                            }
                        }
                    }
                }
            }
        }
        set {
            COSBase cos = null;
            if (value is IList) {
                cos = COSArray.OfCOSStrings(JavaCompat.CastList<string>(value));
            } else {
                if (value is string) {
                    cos = new COSString((string)value);
                } else {
                    if (value is ICOSObjectable) {
                        cos = ((ICOSObjectable)value).COSObject;
                    } else {
                        if (value != null) {
                            throw new IOException(
                                $"Error: Unknown type for field import: {JavaCompat.StringValueOf(value)}"
                            );
                        }
                    }
                }
            }
            this.field.SetItem(COSName.V, cos);
        }
    }

    public virtual COSBase COSValue {
        get {
            var value = this.field.GetDictionaryObject(COSName.V);
            if (value is COSName || value is COSArray || value is COSString || value is COSStream) {
                return value;
            }
            if (value != null) {
                throw new IOException($"Error: Unknown type for field import: {value}");
            }
            return null;
        }
    }

    public virtual void SetValue(COSBase value) {
        this.field.SetItem(COSName.V, value);
    }

    public virtual int? FieldFlags {
        get {
            int? retval = null;
            var ff = (COSNumber)this.field.GetDictionaryObject(COSName.Ff);
            if (ff != null) {
                retval = ff.IntValue;
            }
            return retval;
        }
        set {
            COSInteger item = null;
            if (value != null) {
                item = COSInteger.Get(value.Value);
            }
            this.field.SetItem(COSName.Ff, item);
        }
    }

    public virtual void SetFieldFlags(int ff) {
        this.field.SetInt(COSName.Ff, ff);
    }

    public virtual int? GetSetFieldFlags() {
        int? retval = null;
        var ff = (COSNumber)this.field.GetDictionaryObject(COSName.SetFf);
        if (ff != null) {
            retval = ff.IntValue;
        }
        return retval;
    }

    public virtual void SetSetFieldFlags(int? ff) {
        COSInteger value = null;
        if (ff != null) {
            value = COSInteger.Get(ff.Value);
        }
        this.field.SetItem(COSName.SetFf, value);
    }

    public virtual void SetSetFieldFlags(int ff) {
        this.field.SetInt(COSName.SetFf, ff);
    }

    public virtual int? ClearFieldFlags {
        get {
            int? retval = null;
            var ff = (COSNumber)this.field.GetDictionaryObject(COSName.ClrFf);
            if (ff != null) {
                retval = ff.IntValue;
            }
            return retval;
        }
        set {
            COSInteger item = null;
            if (value != null) {
                item = COSInteger.Get(value.Value);
            }
            this.field.SetItem(COSName.ClrFf, item);
        }
    }

    public virtual void SetClearFieldFlags(int ff) {
        this.field.SetInt(COSName.ClrFf, ff);
    }

    public virtual int? WidgetFieldFlags {
        get {
            int? retval = null;
            var f = (COSNumber)this.field.GetDictionaryObject(COSName.F);
            if (f != null) {
                retval = f.IntValue;
            }
            return retval;
        }
        set {
            COSInteger item = null;
            if (value != null) {
                item = COSInteger.Get(value.Value);
            }
            this.field.SetItem(COSName.F, item);
        }
    }

    public virtual void SetWidgetFieldFlags(int f) {
        this.field.SetInt(COSName.F, f);
    }

    public virtual int? GetSetWidgetFieldFlags() {
        int? retval = null;
        var ff = (COSNumber)this.field.GetDictionaryObject(COSName.SetF);
        if (ff != null) {
            retval = ff.IntValue;
        }
        return retval;
    }

    public virtual void SetSetWidgetFieldFlags(int? ff) {
        COSInteger value = null;
        if (ff != null) {
            value = COSInteger.Get(ff.Value);
        }
        this.field.SetItem(COSName.SetF, value);
    }

    public virtual void SetSetWidgetFieldFlags(int ff) {
        this.field.SetInt(COSName.SetF, ff);
    }

    public virtual int? ClearWidgetFieldFlags {
        get {
            int? retval = null;
            var ff = (COSNumber)this.field.GetDictionaryObject(COSName.ClrF);
            if (ff != null) {
                retval = ff.IntValue;
            }
            return retval;
        }
        set {
            COSInteger item = null;
            if (value != null) {
                item = COSInteger.Get(value.Value);
            }
            this.field.SetItem(COSName.ClrF, item);
        }
    }

    public virtual void SetClearWidgetFieldFlags(int ff) {
        this.field.SetInt(COSName.ClrF, ff);
    }

    public virtual PDAppearanceDictionary AppearanceDictionary {
        get {
            var dict = this.field.GetCOSDictionary(COSName.Ap);
            return dict != null ? new PDAppearanceDictionary(dict) : (PDAppearanceDictionary)null;
        }
        set => this.field.SetItem(COSName.Ap, value);
    }

    public virtual FDFNamedPageReference AppearanceStreamReference {
        get {
            var @ref = this.field.GetCOSDictionary(COSName.ApRef);
            return @ref != null ? new FDFNamedPageReference(@ref) : (FDFNamedPageReference)null;
        }
        set => this.field.SetItem(COSName.ApRef, value);
    }

    public virtual FDFIconFit IconFit {
        get {
            var dic = this.field.GetCOSDictionary(COSName.If);
            return dic != null ? new FDFIconFit(dic) : (FDFIconFit)null;
        }
        set => this.field.SetItem(COSName.If, value);
    }

    public virtual IList<object> Options {
        get {
            var array = this.field.GetCOSArray(COSName.Opt);
            if (array != null) {
                IList<object> objects = new List<object>(array.Count);
                for (int i = 0; i < array.Count; i++) {
                    var next = array.GetObject(i);
                    if (next is COSString) {
                        objects.Add(((COSString)next).String);
                    } else {
                        var value = (COSArray)next;
                        objects.Add(new FDFOptionElement(value));
                    }
                }
                return new COSArrayList<object>(objects, array);
            }
            return null;
        }
        set {
            var item = COSArrayList<object>.ConverterToCOSArray(JavaCompat.CastObjects(value));
            this.field.SetItem(COSName.Opt, item);
        }
    }

    public virtual PDAction Action {
        get => PDActionFactory.CreateAction(this.field.GetCOSDictionary(COSName.A));
        set => this.field.SetItem(COSName.A, value);
    }

    public virtual PDAdditionalActions AdditionalActions {
        get {
            var dict = this.field.GetCOSDictionary(COSName.Aa);
            return dict != null ? new PDAdditionalActions(dict) : (PDAdditionalActions)null;
        }
        set => this.field.SetItem(COSName.Aa, value);
    }

    public virtual string RichText {
        get {
            var rv = this.field.GetDictionaryObject(COSName.Rv);
            if (rv == null) {
                return null;
            } else {
                if (rv is COSString) {
                    return ((COSString)rv).String;
                } else {
                    return ((COSStream)rv).ToTextString();
                }
            }
        }
    }

    public virtual void SetRichText(COSString rv) {
        this.field.SetItem(COSName.Rv, rv);
    }

    public virtual void SetRichText(COSStream rv) {
        this.field.SetItem(COSName.Rv, rv);
    }

    // Java writes the name of a field and of a file as they are, so they can add XML of their own.
    // A reader may turn a tab or line break in an attribute into a space, unless it is a reference.
    internal static string EscapeXMLAttribute(string input) => input == null
        ? ""
        : EscapeXML(input).Replace("\t", "&#9;").Replace("\n", "&#10;").Replace("\r", "&#13;");

    static string EscapeXML(string input) {
        var escapedXML = new StringBuilder();
        for (int i = 0; i < input.Length; i++) {
            var c = input[i];
            switch (c) {
                case '<':
                    escapedXML.Append("&lt;");
                    break;
                case '>':
                    escapedXML.Append("&gt;");
                    break;
                case '"':
                    escapedXML.Append("&quot;");
                    break;
                case '&':
                    escapedXML.Append("&amp;");
                    break;
                case '\'':
                    escapedXML.Append("&apos;");
                    break;
                default:
                    if (char.IsSurrogatePair(input, i)) {
                        // Java writes two references here, which is not valid XML.
                        escapedXML.Append("&#").Append(char.ConvertToUtf32(input, i)).Append(';');
                        i++;
                    } else if ((int)c > 126) {
                        escapedXML.Append("&#").Append((int)c).Append(';');
                    } else {
                        escapedXML.Append(c);
                    }
                    break;
            }
        }
        return escapedXML.ToString();
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
