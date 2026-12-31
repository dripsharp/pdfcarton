// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PlainText.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Text;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

class PlainText {
    const float FONTSCALE = 1000.0F;

    readonly IList<Paragraph> paragraphs = null;

    internal PlainText(string textValue) {
        if (textValue.Length == 0) {
            this.paragraphs = new List<Paragraph>(1);
            this.paragraphs.Add(new Paragraph(""));
        } else {
            var parts = JavaCompat.StringSplit(textValue.Replace('\t', ' '), "\\R", 0);
            this.paragraphs = new List<Paragraph>(parts.Length);
            foreach (var part2 in parts) {
                var part = part2;
                {
                    if (part.Length == 0) {
                        part = " ";
                    }
                    this.paragraphs.Add(new Paragraph(part));
                }
            }
        }
    }

    internal PlainText(IList<string> listValue) {
        this.paragraphs = new List<Paragraph>(listValue.Count);
        JavaCompat.ForEach(
            listValue,
            (part) => JavaCompat.Add(this.paragraphs, new Paragraph(part))
        );
    }

    internal virtual IList<Paragraph> Paragraphs => this.paragraphs;

    internal class TextAttribute : AttributedCharacterAttribute {
        internal const long serialVersionUID = -3138885145941283005L;

        public static readonly AttributedCharacterAttribute Width;

        protected internal TextAttribute(string name) : base(name) { }

        static TextAttribute() {
            Width = new TextAttribute("width");
        }
    }

    internal class Paragraph {
        internal readonly string textContent = null;

        internal Paragraph(string text) {
            this.textContent = text;
        }

        internal virtual string Text => this.textContent;

        internal virtual IList<Line> GetLines(PDFont font, float fontSize, float width) {
            if (width <= 0) {
                return Array.Empty<Line>();
            }
            var iterator = new LineBreakIterator();
            iterator.SetText(this.textContent);
            var scale = fontSize / FONTSCALE;
            var start = iterator.First();
            var end = iterator.Next();
            float lineWidth = 0;
            IList<Line> textLines = new List<Line>();
            var textLine = new Line();
            bool isRestOfWord = false;
            while (end != LineBreakIterator.DONE) {
                PageBudget.Check();
                var wordWidth = isRestOfWord
                    ? MeasureRest(this.textContent, start, end, font, scale, width)
                    : font.GetStringWidth(this.textContent.Substring(start, end - start)) * scale;
                var wordEnd = end;
                lineWidth = lineWidth + wordWidth;
                if (lineWidth >= width && JavaCompat.IsWhitespace(this.textContent[end - 1])) {
                    var whitespaceWidth =
                        font.GetStringWidth(this.textContent.Substring(end - 1, 1)) * scale;
                    lineWidth = lineWidth - whitespaceWidth;
                }
                if (lineWidth >= width && textLine.Words.Count > 0) {
                    textLine.Width = textLine.CalculateWidth(font, fontSize);
                    textLines.Add(textLine);
                    textLine = new Line();
                    lineWidth = wordWidth;
                }
                if (end - start > 1 && wordWidth > width && textLine.Words.Count == 0) {
                    wordEnd =
                        FindSplit(this.textContent, start, end, font, scale, width, out wordWidth);
                    lineWidth = wordWidth;
                }
                var word = this.textContent.Substring(start, wordEnd - start);
                var @as = new AttributedString(word);
                @as.AddAttribute(TextAttribute.Width, wordWidth);
                var wordInstance = new Word(word);
                wordInstance.Attributes = @as;
                textLine.AddWord(wordInstance);
                isRestOfWord = wordEnd < end;
                start = wordEnd;
                if (!isRestOfWord) {
                    end = iterator.Next();
                }
            }
            textLine.Width = textLine.CalculateWidth(font, fontSize);
            textLines.Add(textLine);
            return textLines;
        }

        // The width of what is left of a word that was split. It is measured only until it is clearly
        // too wide for a line: measuring all of it for each line takes quadratic time. A space at
        // the end always counts, as the caller takes its width off again.
        static float MeasureRest(
            string text,
            int start,
            int end,
            PDFont font,
            float scale,
            float lineWidth
        ) {
            float width = 0;
            while (start < end) {
                var next = NextCodePoint(text, start, end);
                width += font.GetStringWidth(text.Substring(start, next - start));
                start = next;
                if (width * scale > 2 * lineWidth && start < end - 1) {
                    if (JavaCompat.IsWhitespace(text[end - 1])) {
                        width += font.GetStringWidth(text.Substring(end - 1, 1));
                    }
                    break;
                }
            }
            return width * scale;
        }

        // Where the part of a word ends that fits on a line. It has at least one character.
        static int FindSplit(
            string text,
            int start,
            int end,
            PDFont font,
            float scale,
            float lineWidth,
            out float width
        ) {
            width = 0;
            var split = start;
            while (split < end) {
                var next = NextCodePoint(text, split, end);
                var nextWidth =
                    width + font.GetStringWidth(text.Substring(split, next - split)) * scale;
                if (!(nextWidth < lineWidth)) {
                    if (split == start) {
                        width = nextWidth;
                        split++;
                    }
                    break;
                }
                width = nextWidth;
                split = next;
            }
            return split;
        }

        static int NextCodePoint(string text, int index, int end) => Math.Min(
            end,
            index + JavaCompat.CharacterCharCount(JavaCompat.CodePointAt(text, index))
        );
    }

    internal class Line {
        internal readonly IList<Word> words = new List<Word>();

        internal float lineWidth = default;

        internal virtual float Width {
            get => this.lineWidth;
            set => this.lineWidth = value;
        }

        internal virtual float CalculateWidth(PDFont font, float fontSize) {
            var scale = fontSize / FONTSCALE;
            float calculatedWidth = 0.0F;
            int indexOfWord = 0;
            foreach (var word in this.words) {
                calculatedWidth = calculatedWidth
                    + JavaCompat.UnboxObject<float>(
                        (float?)word.Attributes.Iterator.GetAttribute(TextAttribute.Width)
                    );
                var text = word.Text;
                if (indexOfWord == this.words.Count - 1
                    && JavaCompat.IsWhitespace(text[text.Length - 1])
                ) {
                    var whitespaceWidth =
                        font.GetStringWidth(text.Substring(text.Length - 1)) * scale;
                    calculatedWidth = calculatedWidth - whitespaceWidth;
                }
                ++indexOfWord;
            }
            return calculatedWidth;
        }

        internal virtual IList<Word> Words => this.words;

        internal virtual float GetInterWordSpacing(float width) {
            return (width - this.lineWidth) / (this.words.Count - 1);
        }

        internal virtual void AddWord(Word word) {
            this.words.Add(word);
        }
    }

    internal class Word {
        internal AttributedString attributedString = null;

        internal readonly string textContent = null;

        internal Word(string text) {
            this.textContent = text;
        }

        internal virtual string Text => this.textContent;

        internal virtual AttributedString Attributes {
            get => this.attributedString;
            set => this.attributedString = value;
        }
    }
}
