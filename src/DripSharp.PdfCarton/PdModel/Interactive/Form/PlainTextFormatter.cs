// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PlainTextFormatter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

class PlainTextFormatter {
    internal enum TextAlign {
        Left = 0,
        Center = 1,
        Right = 2,
        Justify = 4,
    }

    const int FONTSCALE = 1000;

    readonly AppearanceStyle appearanceStyle = null;

    readonly bool wrapLines = default;

    readonly float width = default;

    readonly PDAppearanceContentStream contents = null;

    readonly PlainText textContent = null;

    readonly TextAlign textAlignment;

    float horizontalOffset = default;

    float verticalOffset = default;

    internal class Builder {
        internal readonly PDAppearanceContentStream contents = null;

        internal AppearanceStyle appearanceStyle = null;

        internal bool wrapLines = false;

        internal float width = 0.0F;

        internal PlainText textContent = null;

        internal TextAlign textAlignment = PlainTextFormatter.TextAlign.Left;

        internal float horizontalOffset = 0.0F;

        internal float verticalOffset = 0.0F;

        internal Builder(PDAppearanceContentStream contents) {
            this.contents = contents;
        }

        internal virtual Builder Style(AppearanceStyle appearanceStyle) {
            this.appearanceStyle = appearanceStyle;
            return this;
        }

        internal virtual Builder WrapLines(bool wrapLines) {
            this.wrapLines = wrapLines;
            return this;
        }

        internal virtual Builder Width(float width) {
            this.width = width;
            return this;
        }

        internal virtual Builder TextAlign(int alignment) {
            this.textAlignment = Enum.IsDefined(typeof(TextAlign), alignment)
                ? (TextAlign)alignment
                : PlainTextFormatter.TextAlign.Left;
            return this;
        }

        internal virtual Builder TextAlign(TextAlign alignment) {
            this.textAlignment = alignment;
            return this;
        }

        internal virtual Builder Text(PlainText textContent) {
            this.textContent = textContent;
            return this;
        }

        internal virtual Builder InitialOffset(float horizontalOffset, float verticalOffset) {
            this.horizontalOffset = horizontalOffset;
            this.verticalOffset = verticalOffset;
            return this;
        }

        internal virtual PlainTextFormatter Build() {
            return new PlainTextFormatter(this);
        }
    }

    PlainTextFormatter(Builder builder) {
        this.appearanceStyle = builder.appearanceStyle;
        this.wrapLines = builder.wrapLines;
        this.width = builder.width;
        this.contents = builder.contents;
        this.textContent = builder.textContent;
        this.textAlignment = builder.textAlignment;
        this.horizontalOffset = builder.horizontalOffset;
        this.verticalOffset = builder.verticalOffset;
    }

    public virtual void Format() {
        if (this.textContent != null && this.textContent.Paragraphs.Count > 0) {
            bool isFirstParagraph = true;
            foreach (var paragraph in this.textContent.Paragraphs) {
                if (this.wrapLines) {
                    var lines = paragraph.GetLines(
                        this.appearanceStyle.Font,
                        this.appearanceStyle.FontSize,
                        this.width
                    );
                    ProcessLines(lines, isFirstParagraph);
                    isFirstParagraph = false;
                } else {
                    float startOffset = 0.0F;
                    var lineWidth = this.appearanceStyle.Font.GetStringWidth(paragraph.Text)
                        * this.appearanceStyle.FontSize
                        / FONTSCALE;
                    if (lineWidth < this.width) {
                        switch (this.textAlignment) {
                            case TextAlign.Center:
                                startOffset = (this.width - lineWidth) / 2;
                                break;
                            case TextAlign.Right:
                                startOffset = this.width - lineWidth;
                                break;
                            case TextAlign.Justify:
                            default:
                                startOffset = 0.0F;
                                break;
                        }
                    }
                    this.contents.NewLineAtOffset(
                        this.horizontalOffset + startOffset,
                        this.verticalOffset
                    );
                    this.contents.ShowText(paragraph.Text);
                }
            }
        }
    }

    void ProcessLines(IList<PlainText.Line> lines, bool isFirstParagraph) {
        float wordWidth;
        float lastPos = 0.0F;
        float startOffset = 0.0F;
        float interWordSpacing = 0.0F;
        for (int lineIndex = 0; lineIndex < lines.Count; lineIndex++) {
            PageBudget.Check();
            var line = lines[lineIndex];
            switch (this.textAlignment) {
                case TextAlign.Center:
                    startOffset = (this.width - line.Width) / 2;
                    break;
                case TextAlign.Right:
                    startOffset = this.width - line.Width;
                    break;
                case TextAlign.Justify:
                    if (lineIndex != lines.Count - 1) {
                        interWordSpacing = line.GetInterWordSpacing(this.width);
                    }
                    break;
                default:
                    startOffset = 0.0F;
                    break;
            }
            var offset = -lastPos + startOffset + this.horizontalOffset;
            if (lineIndex == 0 && isFirstParagraph) {
                this.contents.NewLineAtOffset(offset, this.verticalOffset);
            } else {
                this.verticalOffset = this.verticalOffset - this.appearanceStyle.Leading;
                this.contents.NewLineAtOffset(offset, -this.appearanceStyle.Leading);
            }
            lastPos += offset;
            var words = line.Words;
            int wordIndex = 0;
            foreach (var word in words) {
                this.contents.ShowText(word.Text);
                wordWidth = ((float?)
                    word.Attributes.Iterator.GetAttribute(PlainText.TextAttribute.Width)).Value;
                if (wordIndex != words.Count - 1) {
                    this.contents.NewLineAtOffset(wordWidth + interWordSpacing, 0.0F);
                    lastPos = lastPos + wordWidth + interWordSpacing;
                }
                ++wordIndex;
            }
        }
        this.horizontalOffset = this.horizontalOffset - lastPos;
    }
}
