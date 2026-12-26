// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotation.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public abstract class PDAnnotation : COSObjectable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDAnnotation));

    const int FLAG_INVISIBLE = 1 << 0;

    const int FLAG_HIDDEN = 1 << 1;

    const int FLAG_PRINTED = 1 << 2;

    const int FLAG_NO_ZOOM = 1 << 3;

    const int FLAG_NO_ROTATE = 1 << 4;

    const int FLAG_NO_VIEW = 1 << 5;

    const int FLAG_READ_ONLY = 1 << 6;

    const int FLAG_LOCKED = 1 << 7;

    const int FLAG_TOGGLE_NO_VIEW = 1 << 8;

    const int FLAG_LOCKED_CONTENTS = 1 << 9;

    readonly COSDictionary dictionary = null;

    public static PDAnnotation CreateAnnotation(COSBase @base) {
        if (@base is COSDictionary) {
            var annotDic = (COSDictionary)@base;
            var subtype = annotDic.GetNameAsString(COSName.Subtype);
            if (null == subtype) {
                LOG.LogDebug("Unknown annotation subtype");
                return new PDAnnotationUnknown(annotDic);
            }
            switch (subtype) {
                case var __case_119_22_0
                    when object.Equals(__case_119_22_0, PDAnnotationFileAttachment.SubType):
                    return new PDAnnotationFileAttachment(annotDic);
                case var __case_121_22_0
                    when object.Equals(__case_121_22_0, PDAnnotationLine.SubType):
                    return new PDAnnotationLine(annotDic);
                case var __case_123_22_0
                    when object.Equals(__case_123_22_0, PDAnnotationLink.SubType):
                    return new PDAnnotationLink(annotDic);
                case var __case_125_22_0
                    when object.Equals(__case_125_22_0, PDAnnotationPopup.SubType):
                    return new PDAnnotationPopup(annotDic);
                case var __case_127_22_0
                    when object.Equals(__case_127_22_0, PDAnnotationRubberStamp.SubType):
                    return new PDAnnotationRubberStamp(annotDic);
                case var __case_129_22_0
                    when object.Equals(__case_129_22_0, PDAnnotationSquare.SubType):
                    return new PDAnnotationSquare(annotDic);
                case var __case_131_22_0
                    when object.Equals(__case_131_22_0, PDAnnotationCircle.SubType):
                    return new PDAnnotationCircle(annotDic);
                case var __case_133_22_0
                    when object.Equals(__case_133_22_0, PDAnnotationPolygon.SubType):
                    return new PDAnnotationPolygon(annotDic);
                case var __case_135_22_0
                    when object.Equals(__case_135_22_0, PDAnnotationPolyline.SubType):
                    return new PDAnnotationPolyline(annotDic);
                case var __case_137_22_0
                    when object.Equals(__case_137_22_0, PDAnnotationInk.SubType):
                    return new PDAnnotationInk(annotDic);
                case var __case_139_22_0
                    when object.Equals(__case_139_22_0, PDAnnotationText.SubType):
                    return new PDAnnotationText(annotDic);
                case var __case_141_22_0
                    when object.Equals(__case_141_22_0, PDAnnotationHighlight.SubType):
                    return new PDAnnotationHighlight(annotDic);
                case var __case_143_22_0
                    when object.Equals(__case_143_22_0, PDAnnotationUnderline.SubType):
                    return new PDAnnotationUnderline(annotDic);
                case var __case_145_22_0
                    when object.Equals(__case_145_22_0, PDAnnotationStrikeout.SubType):
                    return new PDAnnotationStrikeout(annotDic);
                case var __case_147_22_0
                    when object.Equals(__case_147_22_0, PDAnnotationSquiggly.SubType):
                    return new PDAnnotationSquiggly(annotDic);
                case var __case_149_22_0
                    when object.Equals(__case_149_22_0, PDAnnotationWidget.SubType):
                    return new PDAnnotationWidget(annotDic);
                case var __case_151_22_0
                    when object.Equals(__case_151_22_0, PDAnnotationFreeText.SubType):
                    return new PDAnnotationFreeText(annotDic);
                case var __case_153_22_0
                    when object.Equals(__case_153_22_0, PDAnnotationCaret.SubType):
                    return new PDAnnotationCaret(annotDic);
                case var __case_155_22_0
                    when object.Equals(__case_155_22_0, PDAnnotationSound.SubType):
                    return new PDAnnotationSound(annotDic);
                default:
                    LOG.LogDebug("Unknown or unsupported annotation subtype {Subtype}", subtype);
                    return new PDAnnotationUnknown(annotDic);
            }
        } else {
            throw new IOException($"Error: Unknown annotation type {@base}");
        }
    }

    public PDAnnotation() {
        this.dictionary = new COSDictionary();
        this.dictionary.SetItem(COSName.Type, COSName.Annot);
    }

    public PDAnnotation(COSDictionary dict) {
        this.dictionary = dict;
        var type = dict.GetDictionaryObject(COSName.Type);
        if (type == null) {
            this.dictionary.SetItem(COSName.Type, COSName.Annot);
        } else {
            if (!COSName.Annot.Equals(type)) {
                LOG.LogWarning("Annotation has type {Type}, further mayhem may follow", type);
            }
        }
    }

    public override bool Equals(object o) {
        if (o == this) {
            return true;
        }
        if (o is not PDAnnotation) {
            return false;
        }
        var toBeCompared = ((PDAnnotation)o).COSObject;
        return object.Equals(toBeCompared, COSObject);
    }

    public override int GetHashCode() {
        return JavaCompat.Hash(this.dictionary);
    }

    public string Subtype {
        get => COSObject.GetNameAsString(COSName.Subtype);
        protected internal set => COSObject.SetName(COSName.Subtype, value);
    }

    public virtual PDRectangle Rectangle {
        get {
            var rectArray = this.dictionary.GetCOSArray(COSName.Rect);
            PDRectangle rectangle = null;
            if (rectArray != null) {
                if (rectArray.Count == 4
                    && rectArray.GetObject(0) is COSNumber
                    && rectArray.GetObject(1) is COSNumber
                    && rectArray.GetObject(2) is COSNumber
                    && rectArray.GetObject(3) is COSNumber
                ) {
                    rectangle = new PDRectangle(rectArray);
                } else {
                    LOG.LogWarning(
                        "{RectArray} is not a rectangle array, returning null",
                        rectArray
                    );
                }
            }
            return rectangle;
        }
        set => this.dictionary.SetItem(COSName.Rect, value.COSArray);
    }

    public virtual int AnnotationFlags {
        get => COSObject.GetInt(COSName.F, 0);
        set => COSObject.SetInt(COSName.F, value);
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual COSName AppearanceState {
        get => COSObject.GetCOSName(COSName.As);
        set => COSObject.SetItem(COSName.As, value);
    }

    public virtual void SetAppearanceState(string @as) {
        COSObject.SetName(COSName.As, @as);
    }

    public virtual PDAppearanceDictionary Appearance {
        get {
            var appearance = this.dictionary.GetCOSDictionary(COSName.Ap);
            return appearance != null
                ? new PDAppearanceDictionary(appearance)
                : (PDAppearanceDictionary)null;
        }
        set => this.dictionary.SetItem(COSName.Ap, value);
    }

    public virtual PDAppearanceStream GetNormalAppearanceStream() {
        var appearanceDict = Appearance;
        if (appearanceDict == null) {
            return null;
        }
        var normalAppearance = appearanceDict.NormalAppearance;
        if (normalAppearance == null) {
            return null;
        }
        if (normalAppearance.IsSubDictionary) {
            var state = AppearanceState;
            return JavaCompat.MapGet(normalAppearance.GetSubDictionary(), state);
        } else {
            return normalAppearance.AppearanceStream;
        }
    }

    public virtual bool IsInvisible {
        get => COSObject.GetFlag(COSName.F, FLAG_INVISIBLE);
        set => COSObject.SetFlag(COSName.F, FLAG_INVISIBLE, value);
    }

    public virtual bool IsHidden {
        get => COSObject.GetFlag(COSName.F, FLAG_HIDDEN);
        set => COSObject.SetFlag(COSName.F, FLAG_HIDDEN, value);
    }

    public virtual bool IsPrinted {
        get => COSObject.GetFlag(COSName.F, FLAG_PRINTED);
        set => COSObject.SetFlag(COSName.F, FLAG_PRINTED, value);
    }

    public virtual bool IsNoZoom {
        get => COSObject.GetFlag(COSName.F, FLAG_NO_ZOOM);
        set => COSObject.SetFlag(COSName.F, FLAG_NO_ZOOM, value);
    }

    public virtual bool IsNoRotate {
        get => COSObject.GetFlag(COSName.F, FLAG_NO_ROTATE);
        set => COSObject.SetFlag(COSName.F, FLAG_NO_ROTATE, value);
    }

    public virtual bool IsNoView {
        get => COSObject.GetFlag(COSName.F, FLAG_NO_VIEW);
        set => COSObject.SetFlag(COSName.F, FLAG_NO_VIEW, value);
    }

    public virtual bool IsReadOnly {
        get => COSObject.GetFlag(COSName.F, FLAG_READ_ONLY);
        set => COSObject.SetFlag(COSName.F, FLAG_READ_ONLY, value);
    }

    public virtual bool IsLocked {
        get => COSObject.GetFlag(COSName.F, FLAG_LOCKED);
        set => COSObject.SetFlag(COSName.F, FLAG_LOCKED, value);
    }

    public virtual bool IsToggleNoView {
        get => COSObject.GetFlag(COSName.F, FLAG_TOGGLE_NO_VIEW);
        set => COSObject.SetFlag(COSName.F, FLAG_TOGGLE_NO_VIEW, value);
    }

    public virtual bool IsLockedContents {
        get => COSObject.GetFlag(COSName.F, FLAG_LOCKED_CONTENTS);
        set => COSObject.SetFlag(COSName.F, FLAG_LOCKED_CONTENTS, value);
    }

    public virtual string Contents {
        get => this.dictionary.GetString(COSName.Contents);
        set => this.dictionary.SetString(COSName.Contents, value);
    }

    public virtual string ModifiedDate {
        get => COSObject.GetString(COSName.M);
        set => COSObject.SetString(COSName.M, value);
    }

    public virtual void SetModifiedDate(DateTimeOffset? c) {
        COSObject.SetDate(COSName.M, c);
    }

    public virtual string AnnotationName {
        get => COSObject.GetString(COSName.Nm);
        set => COSObject.SetString(COSName.Nm, value);
    }

    public virtual int StructParent {
        get => COSObject.GetInt(COSName.StructParent);
        set => COSObject.SetInt(COSName.StructParent, value);
    }

    public virtual PDPropertyList OptionalContent {
        get {
            var optionalContent = COSObject.GetCOSDictionary(COSName.Oc);
            return optionalContent != null
                ? PDPropertyList.Create(optionalContent)
                : (PDPropertyList)null;
        }
        set => COSObject.SetItem(COSName.Oc, value);
    }

    public virtual COSArray Border {
        get {
            var border = COSObject.GetCOSArray(COSName.Border);
            if (border != null) {
                if (border.Count < 3) {
                    var newBorder = new COSArray();
                    newBorder.AddAll(border);
                    border = newBorder;
                    while (border.Count < 3) {
                        border.Add(COSInteger.Zero);
                    }
                }
            } else {
                border = new COSArray();
                border.Add(COSInteger.Zero);
                border.Add(COSInteger.Zero);
                border.Add(COSInteger.One);
            }
            return border;
        }
        set => COSObject.SetItem(COSName.Border, value);
    }

    public virtual PDColor Color {
        get => GetColor(COSName.C);
        set => COSObject.SetItem(COSName.C, value.ToCOSArray());
    }

    protected internal virtual PDColor GetColor(COSName itemName) {
        var cs = COSObject.GetCOSArray(itemName);
        if (cs != null) {
            PDColorSpace colorSpace = null;
            switch (cs.Count) {
                case var __case_819_18_0 when __case_819_18_0 == 1:
                    colorSpace = PDDeviceGray.Instance;
                    break;
                case var __case_822_18_0 when __case_822_18_0 == 3:
                    colorSpace = PDDeviceRGB.Instance;
                    break;
                case var __case_825_18_0 when __case_825_18_0 == 4:
                    colorSpace = PDDeviceCMYK.Instance;
                    break;
                default:
                    break;
            }
            return new PDColor(cs, colorSpace);
        }
        return null;
    }

    public virtual PDPage Page {
        get {
            var page = COSObject.GetCOSDictionary(COSName.P);
            return page != null ? new PDPage(page) : (PDPage)null;
        }
        set => COSObject.SetItem(COSName.P, value);
    }

    public virtual void ConstructAppearances(PDDocument document) { }

    public virtual void ConstructAppearances() { }

    COSBase COSObjectable.COSObject => COSObject;
}
