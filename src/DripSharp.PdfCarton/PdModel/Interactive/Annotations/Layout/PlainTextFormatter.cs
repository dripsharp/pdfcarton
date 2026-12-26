// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/layout/PlainTextFormatter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Layout;

public class PlainTextFormatter {
    public sealed class TextAlign {
        [JavaEnumName("LEFT")]
        [JavaEnumOrdinal(0)]
        public static readonly TextAlign Left = new TextAlign(0);

        [JavaEnumName("CENTER")]
        [JavaEnumOrdinal(1)]
        public static readonly TextAlign Center = new TextAlign(1);

        [JavaEnumName("RIGHT")]
        [JavaEnumOrdinal(2)]
        public static readonly TextAlign Right = new TextAlign(2);

        [JavaEnumName("JUSTIFY")]
        [JavaEnumOrdinal(3)]
        public static readonly TextAlign Justify = new TextAlign(4);

        internal readonly int alignment = default;

        internal TextAlign(int alignment) {
            this.alignment = alignment;
        }

        internal int Alignment => this.alignment;

        public static TextAlign ValueOf(int alignment) {
            foreach (var textAlignment in Values()) {
                if (textAlignment.Alignment == alignment) {
                    return textAlignment;
                }
            }
            return Left;
        }

        public static TextAlign[] Values() => JavaCompat.EnumValues<TextAlign>();

        public static TextAlign ValueOf(string name) => JavaCompat.EnumValueOf<TextAlign>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }

    const int FONTSCALE = 1000;

    readonly AppearanceStyle appearanceStyle = null;

    readonly bool wrapLines = default;

    readonly float width = default;

    readonly PDAppearanceContentStream contents = null;

    readonly PlainText textContent = null;

    readonly TextAlign textAlignment = null;

    float horizontalOffset = default;

    float verticalOffset = default;

    public class Builder {
        internal readonly PDAppearanceContentStream contents = null;

        internal AppearanceStyle appearanceStyle = null;

        internal bool wrapLines = false;

        internal float width = 0.0F;

        internal PlainText textContent = null;

        internal TextAlign textAlignment = PlainTextFormatter.TextAlign.Left;

        internal float horizontalOffset = 0.0F;

        internal float verticalOffset = 0.0F;

        public Builder(PDAppearanceContentStream contents) {
            this.contents = contents;
        }

        public virtual Builder Style(AppearanceStyle appearanceStyle) {
            this.appearanceStyle = appearanceStyle;
            return this;
        }

        public virtual Builder WrapLines(bool wrapLines) {
            this.wrapLines = wrapLines;
            return this;
        }

        public virtual Builder Width(float width) {
            this.width = width;
            return this;
        }

        public virtual Builder TextAlign(int alignment) {
            this.textAlignment = PlainTextFormatter.TextAlign.ValueOf(alignment);
            return this;
        }

        public virtual Builder TextAlign(TextAlign alignment) {
            this.textAlignment = alignment;
            return this;
        }

        public virtual Builder Text(PlainText textContent) {
            this.textContent = textContent;
            return this;
        }

        public virtual Builder InitialOffset(float horizontalOffset, float verticalOffset) {
            this.horizontalOffset = horizontalOffset;
            this.verticalOffset = verticalOffset;
            return this;
        }

        public virtual PlainTextFormatter Build() {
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
                        switch (JavaCompat.EnumOrdinal(this.textAlignment)) {
                            case 1:
                                startOffset = (this.width - lineWidth) / 2;
                                break;
                            case 2:
                                startOffset = this.width - lineWidth;
                                break;
                            case 3:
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
        foreach (var line in lines) {
            switch (JavaCompat.EnumOrdinal(this.textAlignment)) {
                case 1:
                    startOffset = (this.width - line.Width) / 2;
                    break;
                case 2:
                    startOffset = this.width - line.Width;
                    break;
                case 3:
                    if (JavaCompat.ListIndexOf(lines, line) != lines.Count - 1) {
                        interWordSpacing = line.GetInterWordSpacing(this.width);
                    }
                    break;
                default:
                    startOffset = 0.0F;
                    break;
            }
            var offset = -lastPos + startOffset + this.horizontalOffset;
            if (JavaCompat.ListIndexOf(lines, line) == 0 && isFirstParagraph) {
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
