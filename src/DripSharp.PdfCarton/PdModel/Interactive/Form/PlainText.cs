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
            foreach (var __foreachValue_part in parts) {
                var part = __foreachValue_part;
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
            while (end != LineBreakIterator.DONE) {
                var word = this.textContent.Substring(start, end - start);
                var wordWidth = font.GetStringWidth(word) * scale;
                bool wordNeedsSplit = false;
                var splitOffset = end - start;
                lineWidth = lineWidth + wordWidth;
                if (lineWidth >= width && JavaCompat.IsWhitespace(word[word.Length - 1])) {
                    var whitespaceWidth =
                        font.GetStringWidth(word.Substring(word.Length - 1)) * scale;
                    lineWidth = lineWidth - whitespaceWidth;
                }
                if (lineWidth >= width && textLine.Words.Count > 0) {
                    textLine.Width = textLine.CalculateWidth(font, fontSize);
                    textLines.Add(textLine);
                    textLine = new Line();
                    lineWidth = font.GetStringWidth(word) * scale;
                }
                if (word.Length > 1 && wordWidth > width && textLine.Words.Count == 0) {
                    wordNeedsSplit = true;
                    var prefixWidth = BuildPrefixWidths(word, font, scale);
                    splitOffset = FindMaxFittingChars(prefixWidth, width);
                    word = word.Substring(0, splitOffset);
                    wordWidth = prefixWidth[splitOffset];
                    lineWidth = wordWidth;
                }
                var @as = new AttributedString(word);
                @as.AddAttribute(TextAttribute.Width, wordWidth);
                var wordInstance = new Word(word);
                wordInstance.Attributes = @as;
                textLine.AddWord(wordInstance);
                if (wordNeedsSplit) {
                    start = start + splitOffset;
                } else {
                    start = end;
                    end = iterator.Next();
                }
            }
            textLine.Width = textLine.CalculateWidth(font, fontSize);
            textLines.Add(textLine);
            return textLines;
        }

        internal static float[] BuildPrefixWidths(string word, PDFont font, float scale) {
            var wordLen = word.Length;
            var prefixWidth = new float[(wordLen + 1)];
            int i = 0;
            while (i < wordLen) {
                var codePoint = JavaCompat.CodePointAt(word, i);
                var charCount = JavaCompat.CharacterCharCount(codePoint);
                var cpWidth = font.GetStringWidth(word.Substring(i, i + charCount - i)) * scale;
                for (int j = 0; j < charCount; j++) {
                    prefixWidth[i + j + 1] = prefixWidth[i + j] + (j == 0 ? cpWidth : 0.0F);
                }
                i += charCount;
            }
            return prefixWidth;
        }

        internal static int FindMaxFittingChars(float[] prefixWidth, float width) {
            int lo = 1;
            var hi = prefixWidth.Length - 1;
            while (lo < hi) {
                var mid = (lo + hi + 1) >>> 1;
                if (prefixWidth[mid] < width) {
                    lo = mid;
                } else {
                    hi = mid - 1;
                }
            }
            return lo;
        }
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
