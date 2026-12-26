// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDAbstractAppearanceHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.State;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

public abstract class PDAbstractAppearanceHandler : PDAppearanceHandler {
    readonly PDAnnotation annotation = null;

    PDFont defaultFont = null;

    protected internal readonly PDDocument Document = null;

    protected internal static readonly ISet<string> ShortStyles;

    internal static readonly double ARROW_ANGLE;

    protected internal static readonly ISet<string> InteriorColorStyles;

    protected internal static readonly ISet<string> AngledStyles;

    public PDAbstractAppearanceHandler(PDAnnotation annotation)
        : this(annotation, (PDDocument)null) { }

    public PDAbstractAppearanceHandler(PDAnnotation annotation, PDDocument document) {
        this.annotation = annotation;
        this.Document = document;
    }

    protected internal virtual PDFont DefaultFont {
        get {
            if (this.defaultFont == null) {
                this.defaultFont = new PDType1Font(Standard14Fonts.FontName.Helvetica);
            }
            return this.defaultFont;
        }
    }

    internal virtual PDAnnotation Annotation => this.annotation;

    internal virtual PDColor Color => this.annotation.Color;

    internal virtual PDRectangle Rectangle => this.annotation.Rectangle;

    protected internal virtual COSStream CreateCOSStream() {
        return this.Document == null ? new COSStream() : this.Document.Document.CreateCOSStream();
    }

    internal virtual PDAppearanceDictionary Appearance {
        get {
            var appearanceDictionary = this.annotation.Appearance;
            if (appearanceDictionary == null) {
                appearanceDictionary = new PDAppearanceDictionary();
                this.annotation.Appearance = appearanceDictionary;
            }
            return appearanceDictionary;
        }
    }

    internal virtual PDAppearanceContentStream GetNormalAppearanceAsContentStream() {
        return GetNormalAppearanceAsContentStream(false);
    }

    internal virtual PDAppearanceContentStream GetNormalAppearanceAsContentStream(bool compress) {
        var appearanceEntry = NormalAppearance;
        return GetAppearanceEntryAsContentStream(appearanceEntry, compress);
    }

    internal virtual PDAppearanceEntry DownAppearance {
        get {
            var appearanceDictionary = Appearance;
            var downAppearanceEntry = appearanceDictionary.DownAppearance;
            if (downAppearanceEntry.IsSubDictionary) {
                downAppearanceEntry = new PDAppearanceEntry(CreateCOSStream());
                appearanceDictionary.DownAppearance = downAppearanceEntry;
            }
            return downAppearanceEntry;
        }
    }

    internal virtual PDAppearanceEntry RolloverAppearance {
        get {
            var appearanceDictionary = Appearance;
            var rolloverAppearanceEntry = appearanceDictionary.RolloverAppearance;
            if (rolloverAppearanceEntry.IsSubDictionary) {
                rolloverAppearanceEntry = new PDAppearanceEntry(CreateCOSStream());
                appearanceDictionary.RolloverAppearance = rolloverAppearanceEntry;
            }
            return rolloverAppearanceEntry;
        }
    }

    internal virtual PDRectangle GetPaddedRectangle(PDRectangle rectangle, float padding) {
        return new PDRectangle(
            rectangle.LowerLeftX + padding,
            rectangle.LowerLeftY + padding,
            rectangle.Width - 2 * padding,
            rectangle.Height - 2 * padding
        );
    }

    internal virtual PDRectangle AddRectDifferences(PDRectangle rectangle, float[] differences) {
        if (differences == null || differences.Length != 4) {
            return rectangle;
        }
        return new PDRectangle(
            rectangle.LowerLeftX - differences[0],
            rectangle.LowerLeftY - differences[1],
            rectangle.Width + differences[0] + differences[2],
            rectangle.Height + differences[1] + differences[3]
        );
    }

    internal virtual PDRectangle ApplyRectDifferences(PDRectangle rectangle, float[] differences) {
        if (differences == null || differences.Length != 4) {
            return rectangle;
        }
        return new PDRectangle(
            rectangle.LowerLeftX + differences[0],
            rectangle.LowerLeftY + differences[1],
            rectangle.Width - differences[0] - differences[2],
            rectangle.Height - differences[1] - differences[3]
        );
    }

    internal virtual void SetOpacity(PDAppearanceContentStream contentStream, float opacity) {
        if (opacity < 1) {
            var gs = new PDExtendedGraphicsState();
            gs.StrokingAlphaConstant = (float?)opacity;
            gs.NonStrokingAlphaConstant = (float?)opacity;
            contentStream.SetGraphicsStateParameters(gs);
        }
    }

    internal virtual void DrawStyle(
        string style,
        PDAppearanceContentStream cs,
        float x,
        float y,
        float width,
        bool hasStroke,
        bool hasBackground,
        bool ending
    ) {
        int sign = ending ? -1 : 1;
        switch (style) {
            case var __case_306_18_0
                when object.Equals(__case_306_18_0, PDAnnotationLine.LeOpenArrow):
            case var __case_307_18_0
                when object.Equals(__case_307_18_0, PDAnnotationLine.LeClosedArrow):
                DrawArrow(cs, x + sign * width, y, sign * width * 9);
                break;
            case var __case_310_18_0 when object.Equals(__case_310_18_0, PDAnnotationLine.LeButt):
                cs.MoveTo(x, y - width * 3);
                cs.LineTo(x, y + width * 3);
                break;
            case var __case_314_18_0
                when object.Equals(__case_314_18_0, PDAnnotationLine.LeDiamond):
                DrawDiamond(cs, x, y, width * 3);
                break;
            case var __case_317_18_0 when object.Equals(__case_317_18_0, PDAnnotationLine.LeSquare):
                cs.AddRect(x - width * 3, y - width * 3, width * 6, width * 6);
                break;
            case var __case_320_18_0 when object.Equals(__case_320_18_0, PDAnnotationLine.LeCircle):
                DrawCircle(cs, x, y, width * 3);
                break;
            case var __case_323_18_0
                when object.Equals(__case_323_18_0, PDAnnotationLine.LeROpenArrow):
            case var __case_324_18_0
                when object.Equals(__case_324_18_0, PDAnnotationLine.LeRClosedArrow):
                DrawArrow(cs, x + -sign * width, y, -sign * width * 9);
                break;
            case var __case_327_18_0 when object.Equals(__case_327_18_0, PDAnnotationLine.LeSlash):
                var width9 = width * 9;
                cs.MoveTo(
                    x + (float)(Math.Cos(JavaCompat.ToRadians(60)) * width9),
                    y + (float)(Math.Sin(JavaCompat.ToRadians(60)) * width9)
                );
                cs.LineTo(
                    x + (float)(Math.Cos(JavaCompat.ToRadians(240)) * width9),
                    y + (float)(Math.Sin(JavaCompat.ToRadians(240)) * width9)
                );
                break;
            default:
                return;
        }
        if (PDAnnotationLine.LeRClosedArrow == style || PDAnnotationLine.LeClosedArrow == style) {
            cs.ClosePath();
        }
        cs.DrawShape(width, hasStroke, InteriorColorStyles.Contains(style) && hasBackground);
    }

    internal virtual void DrawArrow(PDAppearanceContentStream cs, float x, float y, float len) {
        var armX = x + (float)(Math.Cos(ARROW_ANGLE) * len);
        var armYdelta = (float)(Math.Sin(ARROW_ANGLE) * len);
        cs.MoveTo(armX, y + armYdelta);
        cs.LineTo(x, y);
        cs.LineTo(armX, y - armYdelta);
    }

    internal virtual void DrawDiamond(PDAppearanceContentStream cs, float x, float y, float r) {
        cs.MoveTo(x - r, y);
        cs.LineTo(x, y + r);
        cs.LineTo(x + r, y);
        cs.LineTo(x, y - r);
        cs.ClosePath();
    }

    internal virtual void DrawCircle(PDAppearanceContentStream cs, float x, float y, float r) {
        var magic = r * 0.551784F;
        cs.MoveTo(x, y + r);
        cs.CurveTo(x + magic, y + r, x + r, y + magic, x + r, y);
        cs.CurveTo(x + r, y - magic, x + magic, y - r, x, y - r);
        cs.CurveTo(x - magic, y - r, x - r, y - magic, x - r, y);
        cs.CurveTo(x - r, y + magic, x - magic, y + r, x, y + r);
        cs.ClosePath();
    }

    internal virtual void DrawCircle2(PDAppearanceContentStream cs, float x, float y, float r) {
        var magic = r * 0.551784F;
        cs.MoveTo(x, y + r);
        cs.CurveTo(x - magic, y + r, x - r, y + magic, x - r, y);
        cs.CurveTo(x - r, y - magic, x - magic, y - r, x, y - r);
        cs.CurveTo(x + magic, y - r, x + r, y - magic, x + r, y);
        cs.CurveTo(x + r, y + magic, x + magic, y + r, x, y + r);
        cs.ClosePath();
    }

    static ISet<string> CreateShortStyles() {
        ISet<string> shortStyles = new HashSet<string>();
        shortStyles.Add(PDAnnotationLine.LeOpenArrow);
        shortStyles.Add(PDAnnotationLine.LeClosedArrow);
        shortStyles.Add(PDAnnotationLine.LeSquare);
        shortStyles.Add(PDAnnotationLine.LeCircle);
        shortStyles.Add(PDAnnotationLine.LeDiamond);
        return JavaCompat.UnmodifiableSet(shortStyles);
    }

    static ISet<string> CreateInteriorColorStyles() {
        ISet<string> interiorColorStyles = new HashSet<string>();
        interiorColorStyles.Add(PDAnnotationLine.LeClosedArrow);
        interiorColorStyles.Add(PDAnnotationLine.LeCircle);
        interiorColorStyles.Add(PDAnnotationLine.LeDiamond);
        interiorColorStyles.Add(PDAnnotationLine.LeRClosedArrow);
        interiorColorStyles.Add(PDAnnotationLine.LeSquare);
        return JavaCompat.UnmodifiableSet(interiorColorStyles);
    }

    static ISet<string> CreateAngledStyles() {
        ISet<string> angledStyles = new HashSet<string>();
        angledStyles.Add(PDAnnotationLine.LeClosedArrow);
        angledStyles.Add(PDAnnotationLine.LeOpenArrow);
        angledStyles.Add(PDAnnotationLine.LeRClosedArrow);
        angledStyles.Add(PDAnnotationLine.LeROpenArrow);
        angledStyles.Add(PDAnnotationLine.LeButt);
        angledStyles.Add(PDAnnotationLine.LeSlash);
        return JavaCompat.UnmodifiableSet(angledStyles);
    }

    PDAppearanceEntry NormalAppearance {
        get {
            var appearanceDictionary = Appearance;
            var normalAppearanceEntry = appearanceDictionary.NormalAppearance;
            if (normalAppearanceEntry == null || normalAppearanceEntry.IsSubDictionary) {
                normalAppearanceEntry = new PDAppearanceEntry(CreateCOSStream());
                appearanceDictionary.NormalAppearance = normalAppearanceEntry;
            }
            return normalAppearanceEntry;
        }
    }

    PDAppearanceContentStream GetAppearanceEntryAsContentStream(
        PDAppearanceEntry appearanceEntry,
        bool compress
    ) {
        var appearanceStream = appearanceEntry.AppearanceStream;
        SetTransformationMatrix(appearanceStream);
        var resources = appearanceStream.Resources;
        if (resources == null) {
            resources = new PDResources();
            appearanceStream.Resources = resources;
        }
        return new PDAppearanceContentStream(appearanceStream, compress);
    }

    void SetTransformationMatrix(PDAppearanceStream appearanceStream) {
        var bbox = Rectangle;
        appearanceStream.BBox = bbox;
        var transform = PathHelpers.Translation(-bbox.LowerLeftX, -bbox.LowerLeftY);
        appearanceStream.SetMatrix(transform);
    }

    internal virtual PDRectangle HandleBorderBox(
        PDAnnotationSquareCircle annotation,
        float lineWidth
    ) {
        PDRectangle borderBox;
        var rectDifferences = annotation.RectDifferences;
        if (rectDifferences.Length == 0) {
            borderBox = GetPaddedRectangle(Rectangle, lineWidth / 2);
            annotation.SetRectDifferences(lineWidth / 2);
            annotation.Rectangle = AddRectDifferences(Rectangle, annotation.RectDifferences);
            var rect = Rectangle;
            var appearanceStream = annotation.GetNormalAppearanceStream();
            var transform = PathHelpers.Translation(-rect.LowerLeftX, -rect.LowerLeftY);
            appearanceStream.BBox = rect;
            appearanceStream.SetMatrix(transform);
        } else {
            borderBox = ApplyRectDifferences(Rectangle, rectDifferences);
            borderBox = GetPaddedRectangle(borderBox, lineWidth / 2);
        }
        return borderBox;
    }

    static PDAbstractAppearanceHandler() {
        ShortStyles = CreateShortStyles();
        ARROW_ANGLE = JavaCompat.ToRadians(30);
        InteriorColorStyles = CreateInteriorColorStyles();
        AngledStyles = CreateAngledStyles();
    }

    public virtual void GenerateAppearanceStreams() {
        GenerateNormalAppearance();
        GenerateRolloverAppearance();
        GenerateDownAppearance();
    }

    public abstract void GenerateDownAppearance();

    public abstract void GenerateNormalAppearance();

    public abstract void GenerateRolloverAppearance();
}
