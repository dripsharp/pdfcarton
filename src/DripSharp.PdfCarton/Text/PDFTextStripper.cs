// Mechanically translated from: org/apache/pdfbox/text/PDFTextStripper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using DripSharp.PdfCarton.ContentStream.Operators.MarkedContent;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;
using DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Text;

public class PDFTextStripper : LegacyPDFStreamEngine {
    static float defaultIndentThreshold;

    static float defaultDropThreshold;

    static readonly ILogger LOG;

    static PDFTextStripper() {
        defaultIndentThreshold = 2.0F;
        defaultDropThreshold = 2.5F;
        LOG = PdfCartonLogger.For(typeof(PDFTextStripper));
        {
            string strDrop = null;
            string strIndent = null;
            try {
                var className = typeof(PDFTextStripper).Name.ToLowerInvariant();
                var prop = $"{className}.indent";
                strIndent = JavaCompat.GetProperty(prop);
                prop = $"{className}.drop";
                strDrop = JavaCompat.GetProperty(prop);
            } catch (SecurityException e) {
                LOG.LogDebug(e, "Couldn't read system properties - using defaults");
            }
            if (strIndent != null && strIndent.Length != 0) {
                try {
                    defaultIndentThreshold = JavaCompat.ParseFloat(strIndent);
                } catch (JavaNumberFormatException) { }
            }
            if (strDrop != null && strDrop.Length != 0) {
                try {
                    defaultDropThreshold = JavaCompat.ParseFloat(strDrop);
                } catch (JavaNumberFormatException) { }
            }
        }
        DefaultLineSeparator = Environment.NewLine;
        MAX_Y_FOR_LINE_RESET_VALUE = -float.MaxValue;
        EXPECTED_START_OF_NEXT_WORD_X_RESET_VALUE = -float.MaxValue;
        MIN_Y_TOP_FOR_LINE_RESET_VALUE = float.MaxValue;
        LIST_ITEM_EXPRESSIONS = new string[] {
            "\\.",
            "\\d+\\.",
            "\\[\\d+\\]",
            "\\d+\\)",
            "[A-Z]\\.",
            "[a-z]\\.",
            "[A-Z]\\)",
            "[a-z]\\)",
            "[IVXL]+\\.",
            "[ivxl]+\\.",
        };
        MIRRORING_CHAR_MAP = JavaCompat.NewJavaDictionary<char, char>();
        {
            string path = "/org/apache/pdfbox/resources/text/BidiMirroring.txt";
            try {
                using (var resourceAsStream =
                    JavaCompat.ClassGetResourceAsStream(typeof(PDFTextStripper), path)
                )
                using (Stream input = new BufferedStream(resourceAsStream)) {
                    ParseBidiFile(input);
                }
            } catch (IOException e) {
                LOG.LogWarning(
                    e,
                    "Could not parse BidiMirroring.txt, mirroring char map will be empty: {Message}",
                    e.Message
                );
            }
        }
    }

    protected internal static readonly string DefaultLineSeparator;

    string lineSeparator;

    string wordSeparator;

    string paragraphStart;

    string paragraphEnd;

    string pageStart;

    string pageEnd;

    string articleStart;

    string articleEnd;

    int currentPageNo;

    int startPage;

    int endPage;

    PDOutlineItem startBookmark;

    int startBookmarkPageNumber;

    int endBookmarkPageNumber;

    PDOutlineItem endBookmark;

    bool suppressDuplicateOverlappingText;

    bool shouldSeparateByBeads;

    bool sortByPosition;

    bool addMoreFormatting;

    bool ignoreContentStreamSpaceGlyphs;

    float indentThreshold;

    float dropThreshold;

    float spacingTolerance;

    float averageCharTolerance;

    IList<PDRectangle> beadRectangles;

    readonly JavaDeque<PDMarkedContent> currentMarkedContents;

    bool firstActualTextPosition;

    string actualText;

    protected internal List<IList<TextPosition>> charactersByArticle;

    readonly Dictionary<string, GlyphPositions> characterListMapping;

    // From earlier pages.
    readonly Stack<GlyphPositions> spareGlyphPositions = new Stack<GlyphPositions>();

    protected internal PDDocument Document = null;

    protected internal TextWriter output = null;

    bool inParagraph = default;

    public PDFTextStripper() {
        this.lineSeparator = DefaultLineSeparator;
        this.wordSeparator = " ";
        this.paragraphStart = "";
        this.paragraphEnd = "";
        this.pageStart = "";
        this.pageEnd = DefaultLineSeparator;
        this.articleStart = "";
        this.articleEnd = "";
        this.currentPageNo = 1;
        this.startPage = 1;
        this.endPage = int.MaxValue;
        this.startBookmark = null;
        this.startBookmarkPageNumber = -1;
        this.endBookmarkPageNumber = -1;
        this.endBookmark = null;
        this.suppressDuplicateOverlappingText = true;
        this.shouldSeparateByBeads = true;
        this.sortByPosition = false;
        this.addMoreFormatting = false;
        this.ignoreContentStreamSpaceGlyphs = false;
        this.indentThreshold = defaultIndentThreshold;
        this.dropThreshold = defaultDropThreshold;
        this.spacingTolerance = 0.5F;
        this.averageCharTolerance = 0.3F;
        this.beadRectangles = null;
        this.currentMarkedContents = new JavaDeque<PDMarkedContent>();
        this.firstActualTextPosition = false;
        this.actualText = null;
        this.charactersByArticle = new List<IList<TextPosition>>();
        this.characterListMapping = new Dictionary<string, GlyphPositions>();
        this.listOfPatterns = null;

        AddOperator(new BeginMarkedContentSequenceWithProperties(this));
        AddOperator(new BeginMarkedContentSequence(this));
        AddOperator(new EndMarkedContentSequence(this));
    }

    public virtual string GetText(PDDocument doc) {
        var outputStream = new StringWriter();
        WriteText(doc, outputStream);
        return outputStream.ToString();
    }

    void ResetEngine() {
        this.currentPageNo = 1;
        this.Document = null;
        this.charactersByArticle.Clear();
        this.characterListMapping.Clear();
    }

    public virtual void WriteText(PDDocument doc, TextWriter outputStream) {
        ResetEngine();
        this.Document = doc;
        this.output = outputStream;
        if (AddMoreFormatting) {
            this.paragraphEnd = this.lineSeparator;
            this.pageStart = this.lineSeparator;
            this.articleStart = this.lineSeparator;
            this.articleEnd = this.lineSeparator;
        }
        OnStartDocument(this.Document);
        ProcessPages(this.Document.Pages);
        OnEndDocument(this.Document);
    }

    protected internal virtual void ProcessPages(PDPageTree pages) {
        PDPage startBookmarkPage = this.startBookmark == null
            ? (PDPage)null
            : this.startBookmark.FindDestinationPage(this.Document);
        if (startBookmarkPage != null) {
            this.startBookmarkPageNumber = pages.IndexOf(startBookmarkPage) + 1;
        } else {
            this.startBookmarkPageNumber = -1;
        }
        PDPage endBookmarkPage = this.endBookmark == null
            ? (PDPage)null
            : this.endBookmark.FindDestinationPage(this.Document);
        if (endBookmarkPage != null) {
            this.endBookmarkPageNumber = pages.IndexOf(endBookmarkPage) + 1;
        } else {
            this.endBookmarkPageNumber = -1;
        }
        if (this.startBookmarkPageNumber == -1
            && this.startBookmark != null
            && this.endBookmarkPageNumber == -1
            && this.endBookmark != null
            && this.startBookmark.COSObject == this.endBookmark.COSObject
        ) {
            this.startBookmarkPageNumber = 0;
            this.endBookmarkPageNumber = 0;
        }
        foreach (var page in pages) {
            if (page.HasContents) {
                ProcessPage(page);
            }
            this.currentPageNo++;
        }
    }

    protected internal virtual void OnStartDocument(PDDocument document) { }

    protected internal virtual void OnEndDocument(PDDocument document) { }

    public override void ProcessPage(PDPage page) {
        using var budget = PageBudget.Begin();
        if (this.currentPageNo >= this.startPage
            && this.currentPageNo <= this.endPage
            && (this.startBookmarkPageNumber == -1
                || this.currentPageNo >= this.startBookmarkPageNumber
            )
            && (
                this.endBookmarkPageNumber == -1 || this.currentPageNo <= this.endBookmarkPageNumber
            )
        ) {
            OnStartPage(page);
            int numberOfArticleSections = 1;
            if (this.shouldSeparateByBeads) {
                FillBeadRectangles(page);
                numberOfArticleSections += this.beadRectangles.Count * 2;
            }
            var originalSize = this.charactersByArticle.Count;
            JavaCompat.EnsureCapacity(this.charactersByArticle, numberOfArticleSections);
            var lastIndex = Math.Max(numberOfArticleSections, originalSize);
            for (int i = 0; i < lastIndex; i++) {
                if (i < originalSize) {
                    this.charactersByArticle[i].Clear();
                } else {
                    if (numberOfArticleSections < originalSize) {
                        JavaCompat.ListRemove(this.charactersByArticle, i);
                    } else {
                        this.charactersByArticle.Add(new List<TextPosition>());
                    }
                }
            }
            foreach (var positions in this.characterListMapping.Values) {
                if (this.spareGlyphPositions.Count < 256) {
                    positions.Clear();
                    this.spareGlyphPositions.Push(positions);
                }
            }
            this.characterListMapping.Clear();
            base.ProcessPage(page);
            WritePage();
            OnEndPage(page);
            page.RemovePageResourceFromCache();
            budget.Complete();
        }
    }

    // Each bead gets two lists for text, and each character is compared with every bead. A page has a few.
    const int MaxBeads = 1000;

    // Unlike Java, passes over beads without a rectangle: a small file can have millions of them.
    // PDPage.ThreadBeads would make an object for each entry.
    void FillBeadRectangles(PDPage page) {
        this.beadRectangles = new List<PDRectangle>();
        var beads = page.COSObject.GetCOSArray(COSName.B);
        for (int i = 0; beads != null && i < beads.Count; i++) {
            PageBudget.Check();
            var rect = beads.GetObject(i) is COSDictionary bead ? new PDThreadBead(bead).Rectangle : null;
            if (rect == null) {
                continue;
            }
            if (this.beadRectangles.Count == MaxBeads) {
                LOG.LogWarning(
                    "Page has more than {Limit} article beads; the rest do not separate its text",
                    MaxBeads
                );
                break;
            }
            var mediaBox = page.MediaBox;
            var upperRightY = mediaBox.UpperRightY - rect.LowerLeftY;
            var lowerLeftY = mediaBox.UpperRightY - rect.UpperRightY;
            rect.LowerLeftY = lowerLeftY;
            rect.UpperRightY = upperRightY;
            var cropBox = page.CropBox;
            if (JavaCompat.CompareFloat(cropBox.LowerLeftX, 0) != 0
                || JavaCompat.CompareFloat(cropBox.LowerLeftY, 0) != 0
            ) {
                rect.LowerLeftX = rect.LowerLeftX - cropBox.LowerLeftX;
                rect.LowerLeftY = rect.LowerLeftY - cropBox.LowerLeftY;
                rect.UpperRightX = rect.UpperRightX - cropBox.LowerLeftX;
                rect.UpperRightY = rect.UpperRightY - cropBox.LowerLeftY;
            }
            this.beadRectangles.Add(rect);
        }
    }

    protected internal virtual void OnStartArticle() {
        OnStartArticle(true);
    }

    protected internal virtual void OnStartArticle(bool isLTR) {
        this.output.Write(ArticleStart);
    }

    protected internal virtual void OnEndArticle() {
        this.output.Write(ArticleEnd);
    }

    protected internal virtual void OnStartPage(PDPage page) { }

    protected internal virtual void OnEndPage(PDPage page) { }

    const float END_OF_LAST_TEXT_X_RESET_VALUE = -1;

    static readonly float MAX_Y_FOR_LINE_RESET_VALUE;

    static readonly float EXPECTED_START_OF_NEXT_WORD_X_RESET_VALUE;

    const float MAX_HEIGHT_FOR_LINE_RESET_VALUE = -1;

    static readonly float MIN_Y_TOP_FOR_LINE_RESET_VALUE;

    const float LAST_WORD_SPACING_RESET_VALUE = -1;

    protected internal virtual void WritePage() {
        var maxYForLine = MAX_Y_FOR_LINE_RESET_VALUE;
        var minYTopForLine = MIN_Y_TOP_FOR_LINE_RESET_VALUE;
        float endOfLastTextX = END_OF_LAST_TEXT_X_RESET_VALUE;
        float lastWordSpacing = LAST_WORD_SPACING_RESET_VALUE;
        float maxHeightForLine = MAX_HEIGHT_FOR_LINE_RESET_VALUE;
        PositionWrapper lastPosition = null;
        PositionWrapper lastLineStartPosition = null;
        // One that no longer is the last one or the start of a line, for the next glyph.
        PositionWrapper spare = null;
        bool startOfPage = true;
        bool startOfArticle;
        if (this.charactersByArticle.Count > 0) {
            WritePageStart();
        }
        foreach (var textList in this.charactersByArticle) {
            if (SortByPosition) {
                var comparator = new TextPositionComparator();
                try {
                    JavaCompat.SortList(textList, comparator);
                } catch (ArgumentException) {
                    IterativeMergeSort.Sort(textList, comparator);
                }
                RemoveContainedSpaces(textList);
            }
            OnStartArticle();
            startOfArticle = true;
            var line = new List<LineItem>();
            var textIter = JavaCompat.Iterator(textList);
            float previousAveCharWidth = -1;
            while (textIter.HasNext) {
                var position = textIter.Next();
                var characterValue = position.Unicode;
                if (" " == characterValue && IgnoreContentStreamSpaceGlyphs) {
                    continue;
                }
                var current = spare;
                spare = null;
                if (current == null) {
                    current = new PositionWrapper(position);
                } else {
                    current.Reset(position);
                }
                if (lastPosition != null && HasFontOrSizeChanged(position, lastPosition.TextPosition)) {
                    previousAveCharWidth = -1;
                }
                float positionX;
                float positionY;
                float positionWidth;
                float positionHeight;
                if (SortByPosition) {
                    positionX = position.XDirAdj;
                    positionY = position.YDirAdj;
                    positionWidth = position.WidthDirAdj;
                    positionHeight = position.HeightDir;
                } else {
                    positionX = position.X;
                    positionY = position.Y;
                    positionWidth = position.Width;
                    positionHeight = position.Height;
                }
                var wordCharCount = position.IndividualWidthCount;
                var wordSpacing = position.WidthOfSpace;
                float deltaSpace;
                if (JavaCompat.CompareFloat(wordSpacing, 0) == 0 || float.IsNaN(wordSpacing)) {
                    deltaSpace = float.MaxValue;
                } else {
                    if (lastWordSpacing < 0) {
                        deltaSpace = wordSpacing * SpacingTolerance;
                    } else {
                        deltaSpace = (wordSpacing + lastWordSpacing) / 2.0F * SpacingTolerance;
                    }
                }
                float averageCharWidth;
                if (previousAveCharWidth < 0) {
                    averageCharWidth = positionWidth / wordCharCount;
                } else {
                    averageCharWidth = (previousAveCharWidth + positionWidth / wordCharCount) / 2.0F;
                }
                var deltaCharWidth = averageCharWidth * AverageCharTolerance;
                var expectedStartOfNextWordX = EXPECTED_START_OF_NEXT_WORD_X_RESET_VALUE;
                if (JavaCompat.CompareFloat(endOfLastTextX, END_OF_LAST_TEXT_X_RESET_VALUE) != 0) {
                    expectedStartOfNextWordX =
                        endOfLastTextX + Math.Min(deltaSpace, deltaCharWidth);
                }
                if (lastPosition != null) {
                    if (startOfArticle) {
                        lastPosition.SetArticleStart();
                        startOfArticle = false;
                    }
                    if (!Overlap(positionY, positionHeight, maxYForLine, maxHeightForLine)) {
                        WriteLine(Normalize(line));
                        line.Clear();
                        lastLineStartPosition = HandleLineSeparation(
                            current,
                            lastPosition,
                            lastLineStartPosition,
                            maxHeightForLine
                        );
                        expectedStartOfNextWordX = EXPECTED_START_OF_NEXT_WORD_X_RESET_VALUE;
                        maxYForLine = MAX_Y_FOR_LINE_RESET_VALUE;
                        maxHeightForLine = MAX_HEIGHT_FOR_LINE_RESET_VALUE;
                        minYTopForLine = MIN_Y_TOP_FOR_LINE_RESET_VALUE;
                    }
                    if (JavaCompat.CompareFloat(
                            expectedStartOfNextWordX,
                            EXPECTED_START_OF_NEXT_WORD_X_RESET_VALUE
                        ) != 0
                        && expectedStartOfNextWordX < positionX
                        && (this.wordSeparator.Length == 0
                            || (lastPosition.TextPosition.Unicode != null
                                && !lastPosition.TextPosition.Unicode.EndsWith(
                                    this.wordSeparator,
                                    StringComparison.Ordinal
                                )
                            )
                        )
                    ) {
                        line.Add(default);
                    }
                    if (Math.Abs(position.X - lastPosition.TextPosition.X) > wordSpacing + deltaSpace) {
                        maxYForLine = MAX_Y_FOR_LINE_RESET_VALUE;
                        maxHeightForLine = MAX_HEIGHT_FOR_LINE_RESET_VALUE;
                        minYTopForLine = MIN_Y_TOP_FOR_LINE_RESET_VALUE;
                    }
                }
                if (positionY >= maxYForLine) {
                    maxYForLine = positionY;
                }
                endOfLastTextX = positionX + positionWidth;
                if (characterValue != null) {
                    if (startOfPage && lastPosition == null) {
                        WriteParagraphStart();
                    }
                    line.Add(new LineItem(position));
                }
                maxHeightForLine = Math.Max(maxHeightForLine, positionHeight);
                minYTopForLine = Math.Min(minYTopForLine, positionY - positionHeight);
                if (lastPosition != lastLineStartPosition) {
                    spare = lastPosition;
                }
                lastPosition = current;
                if (startOfPage) {
                    lastPosition.SetParagraphStart();
                    lastPosition.SetLineStart();
                    lastLineStartPosition = lastPosition;
                    startOfPage = false;
                }
                lastWordSpacing = wordSpacing;
                previousAveCharWidth = averageCharWidth;
            }
            if (line.Count > 0) {
                WriteLine(Normalize(line));
                WriteParagraphEnd();
            }
            OnEndArticle();
        }
        WritePageEnd();
    }

    bool HasFontOrSizeChanged(TextPosition current, TextPosition last) {
        if (last == null) {
            return false;
        }
        if (JavaCompat.CompareFloat(current.FontSize, last.FontSize) != 0) {
            return true;
        }
        if (current.Font == last.Font) {
            return false;
        }
        var currentFontName = current.Font.Name;
        var lastFontName = last.Font.Name;
        if (currentFontName != null) {
            return currentFontName != lastFontName;
        }
        if (lastFontName != null) {
            return true;
        }
        return current.Font.GetHashCode() != last.Font.GetHashCode();
    }

    bool Overlap(float y1, float height1, float y2, float height2) {
        return Within(y1, y2, 0.1F)
            || (y2 <= y1 && y2 >= y1 - height1)
            || (y1 <= y2 && y1 >= y2 - height2);
    }

    void RemoveContainedSpaces(IList<TextPosition> textList) {
        var iterator = JavaCompat.Iterator(textList);
        if (!iterator.HasNext) {
            return;
        }
        var previousPosition = iterator.Next();
        while (iterator.HasNext) {
            var position = iterator.Next();
            if (" " == position.Unicode && previousPosition.CompletelyContains(position)) {
                iterator.Remove();
            } else {
                previousPosition = position;
            }
        }
    }

    protected internal virtual void WriteLineSeparator() {
        this.output.Write(LineSeparator);
    }

    protected internal virtual void WriteWordSeparator() {
        this.output.Write(WordSeparator);
    }

    protected internal virtual void WriteCharacters(TextPosition text) {
        this.output.Write(text.Unicode);
    }

    protected internal virtual void WriteString(string text, IList<TextPosition> textPositions) {
        WriteString(text);
    }

    protected internal virtual void WriteString(string text) {
        this.output.Write(text);
    }

    bool Within(float first, float second, float variance) {
        return second < first + variance && second > first - variance;
    }

    public override void BeginMarkedContentSequence(COSName tag, COSDictionary properties) {
        var markedContent = PDMarkedContent.Create(tag, properties);
        JavaCompat.DequePush(this.currentMarkedContents, markedContent);
        this.actualText = markedContent.ActualText;
        if (this.actualText != null) {
            this.actualText = JavaCompat.ReplaceOrdinal(this.actualText, "\u00AD", "");
            this.firstActualTextPosition = true;
        }
        base.BeginMarkedContentSequence(tag, properties);
    }

    public override void EndMarkedContentSequence() {
        var markedContent = JavaCompat.DequePeek(this.currentMarkedContents);
        if (markedContent != null) {
            if (markedContent.ActualText != null) {
                this.actualText = null;
            }
            this.currentMarkedContents.Pop();
        }
        base.EndMarkedContentSequence();
    }

    protected internal override void ProcessTextPosition(TextPosition text) {
        if (this.actualText != null) {
            if (this.firstActualTextPosition) {
                text.Unicode = this.actualText;
                CountCharacters(this.actualText.Length);
                this.firstActualTextPosition = false;
            } else {
                text.Unicode = "";
            }
        }
        bool showCharacter = true;
        if (this.suppressDuplicateOverlappingText && this.actualText == null) {
            showCharacter = false;
            var textCharacter = text.Unicode;
            var textX = text.X;
            var textY = text.Y;
            if (!this.characterListMapping.TryGetValue(textCharacter, out GlyphPositions sameTextCharacters)) {
                sameTextCharacters = this.spareGlyphPositions.Count > 0
                    ? this.spareGlyphPositions.Pop()
                    : new GlyphPositions();
                this.characterListMapping.Add(textCharacter, sameTextCharacters);
            }
            var tolerance = text.Width / textCharacter.Length / 3.0F;
            if (!sameTextCharacters.HasNear(textX, textY, tolerance)) {
                sameTextCharacters.Add(textX, textY);
                showCharacter = true;
            }
        }
        if (showCharacter) {
            int foundArticleDivisionIndex = -1;
            int notFoundButFirstLeftAndAboveArticleDivisionIndex = -1;
            int notFoundButFirstLeftArticleDivisionIndex = -1;
            int notFoundButFirstAboveArticleDivisionIndex = -1;
            var x = text.X;
            var y = text.Y;
            if (this.shouldSeparateByBeads) {
                for (int i = 0; i < this.beadRectangles.Count && foundArticleDivisionIndex == -1; i++) {
                    var rect = this.beadRectangles[i];
                    if (rect.Contains(x, y)) {
                        foundArticleDivisionIndex = i * 2 + 1;
                    } else {
                        if ((x < rect.LowerLeftX || y < rect.UpperRightY)
                            && notFoundButFirstLeftAndAboveArticleDivisionIndex == -1
                        ) {
                            notFoundButFirstLeftAndAboveArticleDivisionIndex = i * 2;
                        } else {
                            if (x < rect.LowerLeftX && notFoundButFirstLeftArticleDivisionIndex == -1) {
                                notFoundButFirstLeftArticleDivisionIndex = i * 2;
                            } else {
                                if (y < rect.UpperRightY
                                    && notFoundButFirstAboveArticleDivisionIndex == -1
                                ) {
                                    notFoundButFirstAboveArticleDivisionIndex = i * 2;
                                }
                            }
                        }
                    }
                }
            } else {
                foundArticleDivisionIndex = 0;
            }
            int articleDivisionIndex;
            if (foundArticleDivisionIndex != -1) {
                articleDivisionIndex = foundArticleDivisionIndex;
            } else {
                if (notFoundButFirstLeftAndAboveArticleDivisionIndex != -1) {
                    articleDivisionIndex = notFoundButFirstLeftAndAboveArticleDivisionIndex;
                } else {
                    if (notFoundButFirstLeftArticleDivisionIndex != -1) {
                        articleDivisionIndex = notFoundButFirstLeftArticleDivisionIndex;
                    } else {
                        if (notFoundButFirstAboveArticleDivisionIndex != -1) {
                            articleDivisionIndex = notFoundButFirstAboveArticleDivisionIndex;
                        } else {
                            articleDivisionIndex = this.charactersByArticle.Count - 1;
                        }
                    }
                }
            }
            var textList = this.charactersByArticle[articleDivisionIndex];
            if (textList.Count == 0) {
                textList.Add(text);
            } else {
                var previousTextPosition = textList[textList.Count - 1];
                if (text.IsDiacritic && previousTextPosition.Contains(text)) {
                    previousTextPosition.MergeDiacritic(text);
                } else {
                    if (previousTextPosition.IsDiacritic && text.Contains(previousTextPosition)) {
                        text.MergeDiacritic(previousTextPosition);
                        JavaCompat.ListRemove(textList, textList.Count - 1);
                        textList.Add(text);
                    } else {
                        textList.Add(text);
                    }
                }
            }
        }
    }

    public virtual int StartPage {
        get => this.startPage;
        set {
            if (value <= 0) {
                LOG.LogWarning("Parameter must be 1-based, but is {Value}", value);
            }
            this.startPage = value;
        }
    }

    public virtual int EndPage {
        get => this.endPage;
        set {
            if (value <= 0) {
                LOG.LogWarning("Parameter must be 1-based, but is {Value}", value);
            }
            this.endPage = value;
        }
    }

    public virtual string LineSeparator {
        get => this.lineSeparator;
        set => this.lineSeparator = value;
    }

    public virtual string WordSeparator {
        get => this.wordSeparator;
        set => this.wordSeparator = value;
    }

    public virtual bool SuppressDuplicateOverlappingText {
        get => this.suppressDuplicateOverlappingText;
        set => this.suppressDuplicateOverlappingText = value;
    }

    protected internal virtual int CurrentPageNo => this.currentPageNo;

    protected internal virtual TextWriter Output => this.output;

    protected internal virtual IList<IList<TextPosition>> CharactersByArticle =>
        this.charactersByArticle;

    public virtual bool SeparateByBeads => this.shouldSeparateByBeads;

    public virtual void SetShouldSeparateByBeads(bool aShouldSeparateByBeads) {
        this.shouldSeparateByBeads = aShouldSeparateByBeads;
    }

    public virtual PDOutlineItem EndBookmark {
        get => this.endBookmark;
        set => this.endBookmark = value;
    }

    public virtual PDOutlineItem StartBookmark {
        get => this.startBookmark;
        set => this.startBookmark = value;
    }

    public virtual bool AddMoreFormatting {
        get => this.addMoreFormatting;
        set => this.addMoreFormatting = value;
    }

    public virtual bool SortByPosition {
        get => this.sortByPosition;
        set => this.sortByPosition = value;
    }

    public virtual bool IgnoreContentStreamSpaceGlyphs {
        get => this.ignoreContentStreamSpaceGlyphs;
        set => this.ignoreContentStreamSpaceGlyphs = value;
    }

    public virtual float SpacingTolerance {
        get => this.spacingTolerance;
        set => this.spacingTolerance = value;
    }

    public virtual float AverageCharTolerance {
        get => this.averageCharTolerance;
        set => this.averageCharTolerance = value;
    }

    public virtual float IndentThreshold {
        get => this.indentThreshold;
        set => this.indentThreshold = value;
    }

    public virtual float DropThreshold {
        get => this.dropThreshold;
        set => this.dropThreshold = value;
    }

    public virtual string ParagraphStart {
        get => this.paragraphStart;
        set => this.paragraphStart = value;
    }

    public virtual string ParagraphEnd {
        get => this.paragraphEnd;
        set => this.paragraphEnd = value;
    }

    public virtual string PageStart {
        get => this.pageStart;
        set => this.pageStart = value;
    }

    public virtual string PageEnd {
        get => this.pageEnd;
        set => this.pageEnd = value;
    }

    public virtual string ArticleStart {
        get => this.articleStart;
        set => this.articleStart = value;
    }

    public virtual string ArticleEnd {
        get => this.articleEnd;
        set => this.articleEnd = value;
    }

    PositionWrapper HandleLineSeparation(
        PositionWrapper current,
        PositionWrapper lastPosition,
        PositionWrapper lastLineStartPosition,
        float maxHeightForLine
    ) {
        current.SetLineStart();
        IsParagraphSeparation(current, lastPosition, lastLineStartPosition, maxHeightForLine);
        lastLineStartPosition = current;
        if (current.IsParagraphStart) {
            if (lastPosition.IsArticleStart) {
                if (lastPosition.IsLineStart) {
                    WriteLineSeparator();
                }
                WriteParagraphStart();
            } else {
                WriteLineSeparator();
                WriteParagraphSeparator();
            }
        } else {
            WriteLineSeparator();
        }
        return lastLineStartPosition;
    }

    void IsParagraphSeparation(
        PositionWrapper position,
        PositionWrapper lastPosition,
        PositionWrapper lastLineStartPosition,
        float maxHeightForLine
    ) {
        bool result = false;
        if (lastLineStartPosition == null) {
            result = true;
        } else {
            var yGap = Math.Abs(position.TextPosition.YDirAdj - lastPosition.TextPosition.YDirAdj);
            var newYVal = MultiplyFloat(DropThreshold, maxHeightForLine);
            var xGap = position.TextPosition.XDirAdj - lastLineStartPosition.TextPosition.XDirAdj;
            var newXVal = MultiplyFloat(IndentThreshold, position.TextPosition.WidthOfSpace);
            var positionWidth = MultiplyFloat(0.25F, position.TextPosition.Width);
            if (yGap > newYVal) {
                result = true;
            } else {
                if (xGap > newXVal) {
                    if (!lastLineStartPosition.IsParagraphStart) {
                        result = true;
                    } else {
                        position.SetHangingIndent();
                    }
                } else {
                    if (xGap < -position.TextPosition.WidthOfSpace) {
                        if (!lastLineStartPosition.IsParagraphStart) {
                            result = true;
                        }
                    } else {
                        if (Math.Abs(xGap) < positionWidth) {
                            if (lastLineStartPosition.IsHangingIndent) {
                                position.SetHangingIndent();
                            } else {
                                if (lastLineStartPosition.IsParagraphStart) {
                                    var liPattern = MatchListItemPattern(lastLineStartPosition);
                                    if (liPattern != null) {
                                        var currentPattern = MatchListItemPattern(position);
                                        if (liPattern == currentPattern) {
                                            result = true;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        if (result) {
            position.SetParagraphStart();
        }
    }

    float MultiplyFloat(float value1, float value2) {
        return JavaCompat.MathRoundFloat(value1 * value2 * 1000) / 1000.0F;
    }

    protected internal virtual void WriteParagraphSeparator() {
        WriteParagraphEnd();
        WriteParagraphStart();
    }

    protected internal virtual void WriteParagraphStart() {
        if (this.inParagraph) {
            WriteParagraphEnd();
            this.inParagraph = false;
        }
        this.output.Write(ParagraphStart);
        this.inParagraph = true;
    }

    protected internal virtual void WriteParagraphEnd() {
        if (!this.inParagraph) {
            WriteParagraphStart();
        }
        this.output.Write(ParagraphEnd);
        this.inParagraph = false;
    }

    protected internal virtual void WritePageStart() {
        this.output.Write(PageStart);
    }

    protected internal virtual void WritePageEnd() {
        this.output.Write(PageEnd);
    }

    Regex MatchListItemPattern(PositionWrapper pw) {
        var tp = pw.TextPosition;
        var txt = tp.Unicode;
        return MatchPattern(txt, ListItemPatterns);
    }

    static readonly string[] LIST_ITEM_EXPRESSIONS;

    IList<Regex> listOfPatterns;

    protected internal virtual IList<Regex> ListItemPatterns {
        get {
            if (this.listOfPatterns == null) {
                this.listOfPatterns = new List<Regex>(LIST_ITEM_EXPRESSIONS.Length);
                foreach (var expression in LIST_ITEM_EXPRESSIONS) {
                    var p = JavaCompat.CompileRegex(expression);
                    this.listOfPatterns.Add(p);
                }
            }
            return this.listOfPatterns;
        }
        set => this.listOfPatterns = value;
    }

    protected internal static Regex MatchPattern(string @string, IList<Regex> patterns) {
        foreach (var p in patterns) {
            if (JavaCompat.RegexMatcher(p, @string).Matches()) {
                return p;
            }
        }
        return null;
    }

    void WriteLine(IList<WordWithTextPositions> line) {
        var numberOfStrings = line.Count;
        for (int i = 0; i < numberOfStrings; i++) {
            var word = line[i];
            WriteString(word.Text, word.TextPositions);
            if (i < numberOfStrings - 1) {
                WriteWordSeparator();
            }
        }
    }

    IList<WordWithTextPositions> Normalize(List<LineItem> line) {
        // Reused for every line. The caller is done with the result before the next one.
        IList<WordWithTextPositions> normalized = this.lineWords;
        normalized.Clear();
        var lineBuilder = this.wordBuilder.Clear();
        var wordPositions = this.wordPositions;
        wordPositions.Clear();
        foreach (var item in line) {
            lineBuilder = NormalizeAdd(normalized, lineBuilder, wordPositions, item);
        }
        if (lineBuilder.Length > 0) {
            normalized.Add(
                CreateWord(lineBuilder.ToString(), new List<TextPosition>(wordPositions))
            );
        }
        return normalized;
    }

    readonly List<WordWithTextPositions> lineWords = new List<WordWithTextPositions>();

    readonly StringBuilder wordBuilder = new StringBuilder();

    readonly List<TextPosition> wordPositions = new List<TextPosition>();

    /// <summary>
    /// Whether the word has only characters that cannot start right-to-left text,
    /// so that the bidirectional algorithm would leave it as it is. The ranges
    /// leave out the right-to-left scripts, the characters that set a direction,
    /// and surrogates.
    /// </summary>
    internal static bool IsLeftToRightOnly(string word) {
        foreach (var c in word) {
            if (c >= 0x0590
                && !((c >= 0x0900 && c <= 0x200D)
                    || (c >= 0x2010 && c <= 0x2029)
                    || (c >= 0x202F && c <= 0x205F)
                    || (c >= 0x2070 && c <= 0xD7FF)
                )
            ) {
                return false;
            }
        }
        return true;
    }

    string HandleDirection(string word) {
        if (IsLeftToRightOnly(word)) {
            return word;
        }
        var bidi = new JavaBidi(word, JavaBidi.DirectionDefaultLeftToRight);
        if (!bidi.IsMixed() && bidi.GetBaseLevel() == JavaBidi.DirectionLeftToRight) {
            return word;
        }
        var runCount = bidi.GetRunCount();
        var levels = new byte[runCount];
        var runs = new int[runCount];
        for (int i = 0; i < runCount; i++) {
            levels[i] = (byte)bidi.GetRunLevel(i);
            runs[i] = i;
        }
        JavaBidi.ReorderVisually(levels, 0, runs, 0, runCount);
        var result = new StringBuilder();
        for (int i = 0; i < runCount; i++) {
            var index = JavaCompat.UnboxObject<int>(runs[i]);
            var start = bidi.GetRunStart(index);
            var end = bidi.GetRunLimit(index);
            int level = (sbyte)levels[index];
            if ((level & 1) != 0) {
                while (--end >= start) {
                    var character = word[end];
                    if (JavaBidi.IsMirrored(JavaCompat.CodePointAt(word, end))) {
                        if (MIRRORING_CHAR_MAP.ContainsKey(character)) {
                            result.Append(
                                JavaCompat.StringValueOf(
                                    JavaCompat.MapGetNullable(MIRRORING_CHAR_MAP, character)
                                )
                            );
                        } else {
                            result.Append(character);
                        }
                    } else {
                        result.Append(character);
                    }
                }
            } else {
                result.Append(word, start, end - start);
            }
        }
        return result.ToString();
    }

    static readonly IDictionary<char, char> MIRRORING_CHAR_MAP;

    /* merged static initializer */

    static void ParseBidiFile(Stream inputStream) {
        var rd =
            new JavaLineNumberReader(new StreamReader(inputStream, JavaStandardCharsets.USASCII));
        do {
            var s = rd.ReadLine();
            if (s == null) {
                break;
            }
            var comment = JavaCompat.StringIndexOf(s, (int)'#');
            if (comment != -1) {
                s = s.Substring(0, comment);
            }
            if (s.Length < 2) {
                continue;
            }
            var st = new JavaStringTokenizer(s, ";");
            var nFields = st.countTokens();
            var fields = new char[nFields];
            for (int i = 0; i < nFields; i++) {
                fields[i] = (char)JavaCompat.ParseInt(JavaCompat.StringTrim(st.nextToken()), 16);
            }
            if (fields.Length == 2) {
                MIRRORING_CHAR_MAP[fields[0]] = fields[1];
            }
        } while (true);
    }

    WordWithTextPositions CreateWord(string word, IList<TextPosition> wordPositions) {
        return new WordWithTextPositions(NormalizeWord(word), wordPositions);
    }

    string NormalizeWord(string word) {
        StringBuilder builder = null;
        int p = 0;
        int q = 0;
        var strLength = word.Length;
        for (; q < strLength; q++) {
            var c = word[q];
            if ((64256 <= (int)c && (int)c <= 65023) || (65136 <= (int)c && (int)c <= 65279)) {
                if (builder == null) {
                    builder = new StringBuilder(strLength * 2);
                }
                builder.Append(word, p, q - p);
                if ((int)c == 65010 && q > 0 && ((int)word[q - 1] == 1575 || (int)word[q - 1] == 65165)) {
                    builder.Append("\u0644\u0644\u0647");
                } else {
                    var normalized = JavaCompat.StringTrim(
                        CompatibilityCharacters.Normalize(word.Substring(q, q + 1 - q))
                    );
                    if (64285 <= (int)c && normalized.Length > 1) {
                        normalized = JavaCompat.Reverse(new StringBuilder(normalized)).ToString();
                    }
                    builder.Append(normalized);
                }
                p = q + 1;
            }
        }
        if (builder == null) {
            return HandleDirection(word);
        } else {
            builder.Append(word, p, q - p);
            return HandleDirection(builder.ToString());
        }
    }

    StringBuilder NormalizeAdd(
        IList<WordWithTextPositions> normalized,
        StringBuilder lineBuilder,
        List<TextPosition> wordPositions,
        LineItem item
    ) {
        if (item.IsWordSeparator) {
            normalized.Add(
                CreateWord(lineBuilder.ToString(), new List<TextPosition>(wordPositions))
            );
            lineBuilder.Clear();
            wordPositions.Clear();
        } else {
            var text = item.TextPosition;
            lineBuilder.Append(text.GetVisuallyOrderedUnicode());
            wordPositions.Add(text);
        }
        return lineBuilder;
    }

    // A glyph, or a word separator if it has no position.
    internal readonly struct LineItem {
        internal readonly TextPosition textPosition;

        internal LineItem(TextPosition textPosition) {
            this.textPosition = textPosition;
        }

        public TextPosition TextPosition => this.textPosition;

        public bool IsWordSeparator => this.textPosition == null;
    }

    internal readonly struct WordWithTextPositions {
        internal readonly string text = null;

        internal readonly IList<TextPosition> textPositions = null;

        internal WordWithTextPositions(string word, IList<TextPosition> positions) {
            this.text = word;
            this.textPositions = positions;
        }

        public string Text => this.text;

        public IList<TextPosition> TextPositions => this.textPositions;
    }

    internal sealed class PositionWrapper {
        internal bool isLineStart = false;

        internal bool isParagraphStart = false;

        internal bool isPageBreak = false;

        internal bool isHangingIndent = false;

        internal bool isArticleStart = false;

        internal TextPosition position = null;

        internal void Reset(TextPosition position) {
            this.isLineStart = false;
            this.isParagraphStart = false;
            this.isPageBreak = false;
            this.isHangingIndent = false;
            this.isArticleStart = false;
            this.position = position;
        }

        internal PositionWrapper(TextPosition position) {
            this.position = position;
        }

        public TextPosition TextPosition => this.position;

        public bool IsLineStart => this.isLineStart;

        public void SetLineStart() {
            this.isLineStart = true;
        }

        public bool IsParagraphStart => this.isParagraphStart;

        public void SetParagraphStart() {
            this.isParagraphStart = true;
        }

        public bool IsArticleStart => this.isArticleStart;

        public void SetArticleStart() {
            this.isArticleStart = true;
        }

        public bool IsPageBreak => this.isPageBreak;

        public void SetPageBreak() {
            this.isPageBreak = true;
        }

        public bool IsHangingIndent => this.isHangingIndent;

        public void SetHangingIndent() {
            this.isHangingIndent = true;
        }
    }
}
