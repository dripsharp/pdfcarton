// Mechanically translated from: org/apache/fontbox/afm/FontMetrics.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Afm;

public class FontMetrics {
    float afmVersion = default;

    int metricSets = 0;

    string fontName = null;

    string fullName = null;

    string familyName = null;

    string weight = null;

    BoundingBox fontBBox = null;

    string fontVersion = null;

    string notice = null;

    string encodingScheme = null;

    int mappingScheme = 0;

    int escChar = 0;

    string characterSet = null;

    int characters = 0;

    bool isBaseFont = true;

    float[] vVector = null;

    bool? isFixedV = null;

    float capHeight = default;

    float xHeight = default;

    float ascender = default;

    float descender = default;

    readonly IList<string> comments = new List<string>();

    float underlinePosition = default;

    float underlineThickness = default;

    float italicAngle = default;

    float[] charWidth = null;

    bool isFixedPitch = default;

    float standardHorizontalWidth = default;

    float standardVerticalWidth = default;

    readonly IList<CharMetric> charMetrics = new List<CharMetric>();

    readonly IDictionary<string, CharMetric> charMetricsMap =
        JavaCompat.NewJavaDictionary<string, CharMetric>();

    readonly IList<TrackKern> trackKern = new List<TrackKern>();

    readonly IList<Composite> composites = new List<Composite>();

    readonly IList<KernPair> kernPairs = new List<KernPair>();

    readonly IList<KernPair> kernPairs0 = new List<KernPair>();

    readonly IList<KernPair> kernPairs1 = new List<KernPair>();

    public FontMetrics() { }

    public virtual float GetCharacterWidth(string name) {
        float result = 0;
        var metric = JavaCompat.MapGet(this.charMetricsMap, name);
        if (metric != null) {
            result = metric.Wx;
        }
        return result;
    }

    public virtual float GetCharacterHeight(string name) {
        float result = 0;
        var metric = JavaCompat.MapGet(this.charMetricsMap, name);
        if (metric != null) {
            result = metric.Wy;
            if (JavaCompat.CompareFloat(result, 0) == 0) {
                result = metric.BoundingBox.Height;
            }
        }
        return result;
    }

    public virtual float AverageCharacterWidth {
        get {
            float average = 0;
            float totalWidths = 0;
            float characterCount = 0;
            foreach (var metric in this.charMetrics) {
                if (metric.Wx > 0) {
                    totalWidths += metric.Wx;
                    characterCount += 1;
                }
            }
            if (totalWidths > 0) {
                average = totalWidths / characterCount;
            }
            return average;
        }
    }

    public virtual void AddComment(string comment) {
        this.comments.Add(comment);
    }

    public virtual IList<string> Comments => JavaCompat.UnmodifiableList(this.comments);

    public virtual float AFMVersion {
        get => this.afmVersion;
        set => this.afmVersion = value;
    }

    public virtual int MetricSets {
        get => this.metricSets;
        set {
            if (value < 0 || value > 2) {
                throw new ArgumentException(
                    $"The metricSets attribute must be in the set {{0,1,2}} and not '{value}'"
                );
            }
            this.metricSets = value;
        }
    }

    public virtual string FontName {
        get => this.fontName;
        set => this.fontName = value;
    }

    public virtual string FullName {
        get => this.fullName;
        set => this.fullName = value;
    }

    public virtual string FamilyName {
        get => this.familyName;
        set => this.familyName = value;
    }

    public virtual string Weight {
        get => this.weight;
        set => this.weight = value;
    }

    public virtual BoundingBox FontBBox {
        get => this.fontBBox;
        set => this.fontBBox = value;
    }

    public virtual string Notice {
        get => this.notice;
        set => this.notice = value;
    }

    public virtual string EncodingScheme {
        get => this.encodingScheme;
        set => this.encodingScheme = value;
    }

    public virtual int MappingScheme {
        get => this.mappingScheme;
        set => this.mappingScheme = value;
    }

    public virtual int EscChar {
        get => this.escChar;
        set => this.escChar = value;
    }

    public virtual string CharacterSet {
        get => this.characterSet;
        set => this.characterSet = value;
    }

    public virtual int Characters {
        get => this.characters;
        set => this.characters = value;
    }

    public virtual bool IsBaseFont {
        get => this.isBaseFont;
        set => this.isBaseFont = value;
    }

    public virtual float[] VVector {
        get => this.vVector;
        set => this.vVector = value;
    }

    public virtual bool IsFixedV {
        get => this.isFixedV == null ? this.vVector != null : this.isFixedV.Value;
        set => this.isFixedV = value;
    }

    public virtual float CapHeight {
        get => this.capHeight;
        set => this.capHeight = value;
    }

    public virtual float XHeight {
        get => this.xHeight;
        set => this.xHeight = value;
    }

    public virtual float Ascender {
        get => this.ascender;
        set => this.ascender = value;
    }

    public virtual float Descender {
        get => this.descender;
        set => this.descender = value;
    }

    public virtual string FontVersion {
        get => this.fontVersion;
        set => this.fontVersion = value;
    }

    public virtual float UnderlinePosition {
        get => this.underlinePosition;
        set => this.underlinePosition = value;
    }

    public virtual float UnderlineThickness {
        get => this.underlineThickness;
        set => this.underlineThickness = value;
    }

    public virtual float ItalicAngle {
        get => this.italicAngle;
        set => this.italicAngle = value;
    }

    public virtual float[] CharWidth {
        get => this.charWidth;
        set => this.charWidth = value;
    }

    public virtual bool IsFixedPitch => this.isFixedPitch;

    public virtual void SetFixedPitch(bool isFixedPitchValue) {
        this.isFixedPitch = isFixedPitchValue;
    }

    public virtual IList<CharMetric> CharMetrics => JavaCompat.UnmodifiableList(this.charMetrics);

    public virtual void AddCharMetric(CharMetric metric) {
        this.charMetrics.Add(metric);
        this.charMetricsMap[metric.Name] = metric;
    }

    public virtual IList<TrackKern> TrackKern => JavaCompat.UnmodifiableList(this.trackKern);

    public virtual void AddTrackKern(TrackKern kern) {
        this.trackKern.Add(kern);
    }

    public virtual IList<Composite> Composites => JavaCompat.UnmodifiableList(this.composites);

    public virtual void AddComposite(Composite composite) {
        this.composites.Add(composite);
    }

    public virtual IList<KernPair> KernPairs => JavaCompat.UnmodifiableList(this.kernPairs);

    public virtual void AddKernPair(KernPair kernPair) {
        this.kernPairs.Add(kernPair);
    }

    public virtual IList<KernPair> KernPairs0 => JavaCompat.UnmodifiableList(this.kernPairs0);

    public virtual void AddKernPair0(KernPair kernPair) {
        this.kernPairs0.Add(kernPair);
    }

    public virtual IList<KernPair> KernPairs1 => JavaCompat.UnmodifiableList(this.kernPairs1);

    public virtual void AddKernPair1(KernPair kernPair) {
        this.kernPairs1.Add(kernPair);
    }

    public virtual float StandardHorizontalWidth {
        get => this.standardHorizontalWidth;
        set => this.standardHorizontalWidth = value;
    }

    public virtual float StandardVerticalWidth {
        get => this.standardVerticalWidth;
        set => this.standardVerticalWidth = value;
    }
}
