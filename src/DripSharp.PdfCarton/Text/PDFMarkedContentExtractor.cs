// Mechanically translated from: org/apache/pdfbox/text/PDFMarkedContentExtractor.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.ContentStream.Operators.MarkedContent;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Text;

public class PDFMarkedContentExtractor : LegacyPDFStreamEngine {
    bool suppressDuplicateOverlappingText;

    readonly IList<PDMarkedContent> markedContents;

    readonly JavaDeque<PDMarkedContent> currentMarkedContents;

    readonly IDictionary<string, IList<TextPosition>> characterListMapping;

    public PDFMarkedContentExtractor() : this((string)null) { }

    public PDFMarkedContentExtractor(string encoding) {
        this.suppressDuplicateOverlappingText = true;
        this.markedContents = new List<PDMarkedContent>();
        this.currentMarkedContents = new JavaDeque<PDMarkedContent>();
        this.characterListMapping = JavaCompat.NewJavaDictionary<string, IList<TextPosition>>();

        AddOperator(new BeginMarkedContentSequenceWithProperties(this));
        AddOperator(new BeginMarkedContentSequence(this));
        AddOperator(new EndMarkedContentSequence(this));
        AddOperator(new DrawObject(this));
        AddOperator(new MarkedContentPoint(this));
        AddOperator(new MarkedContentPointWithProperties(this));
    }

    public virtual bool IsSuppressDuplicateOverlappingText {
        get => this.suppressDuplicateOverlappingText;
        set => this.suppressDuplicateOverlappingText = value;
    }

    bool Within(float first, float second, float variance) {
        return second > first - variance && second < first + variance;
    }

    public override void BeginMarkedContentSequence(COSName tag, COSDictionary properties) {
        var markedContent = PDMarkedContent.Create(tag, properties);
        if (this.currentMarkedContents.Count == 0) {
            this.markedContents.Add(markedContent);
        } else {
            var currentMarkedContent = JavaCompat.DequePeek(this.currentMarkedContents);
            if (currentMarkedContent != null) {
                currentMarkedContent.AddMarkedContent(markedContent);
            }
        }
        JavaCompat.DequePush(this.currentMarkedContents, markedContent);
    }

    public override void EndMarkedContentSequence() {
        if (this.currentMarkedContents.Count > 0) {
            this.currentMarkedContents.Pop();
        }
    }

    public override void MarkedContentPoint(COSName tag, COSDictionary properties) {
        base.MarkedContentPoint(tag, properties);
    }

    public virtual void Xobject(PDXObject xobject) {
        if (this.currentMarkedContents.Count > 0) {
            JavaCompat.DequePeek(this.currentMarkedContents).AddXObject(xobject);
        }
    }

    protected internal override void ProcessTextPosition(TextPosition text) {
        bool showCharacter = true;
        if (this.suppressDuplicateOverlappingText) {
            showCharacter = false;
            var textCharacter = text.Unicode;
            var textX = text.X;
            var textY = text.Y;
            var sameTextCharacters = JavaCompat.ComputeIfAbsent(
                this.characterListMapping,
                textCharacter,
                (k) => new List<TextPosition>()
            );
            bool suppressCharacter = false;
            var tolerance = text.Width / textCharacter.Length / 3.0F;
            foreach (var sameTextCharacter in sameTextCharacters) {
                var charCharacter = sameTextCharacter.Unicode;
                var charX = sameTextCharacter.X;
                var charY = sameTextCharacter.Y;
                if (charCharacter != null
                    && Within(charX, textX, tolerance)
                    && Within(charY, textY, tolerance)
                ) {
                    suppressCharacter = true;
                    break;
                }
            }
            if (!suppressCharacter) {
                sameTextCharacters.Add(text);
                showCharacter = true;
            }
        }
        if (showCharacter && this.currentMarkedContents.Count > 0) {
            JavaCompat.DequePeek(this.currentMarkedContents).AddText(text);
        }
    }

    public virtual IList<PDMarkedContent> MarkedContents => this.markedContents;
}
