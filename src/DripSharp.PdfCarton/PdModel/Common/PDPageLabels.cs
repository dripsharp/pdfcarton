// Mechanically translated from: org/apache/pdfbox/pdmodel/common/PDPageLabels.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDPageLabels : COSObjectable {
    readonly IDictionary<int, PDPageLabelRange> labels = null;

    readonly PDDocument doc = null;

    public PDPageLabels(PDDocument document) {
        this.labels = new JavaTreeMap<int, PDPageLabelRange>();
        this.doc = document;
        var defaultRange = new PDPageLabelRange();
        defaultRange.Style = PDPageLabelRange.StyleDecimal;
        this.labels[0] = defaultRange;
    }

    public PDPageLabels(PDDocument document, COSDictionary dict) : this(document) {
        if (dict == null) {
            return;
        }
        var root = new PDNumberTreeNode(dict, typeof(PDPageLabelRange));
        FindLabels(root, new HashSet<COSBase>());
    }

    void FindLabels(PDNumberTreeNode node, ISet<COSBase> visited) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (!visited.Add(node.COSObject)) {
            return;
        }
        var kids = node.Kids;
        if (kids != null) {
            foreach (var kid in kids) {
                FindLabels(kid, visited);
            }
        } else {
            var numbers = node.Numbers;
            if (numbers != null) {
                JavaCompat.ForEach(
                    numbers,
                    (key, pageLabelRange) => {
                        if (key >= 0) {
                            this.labels[key] = (PDPageLabelRange)pageLabelRange;
                        }
                    }
                );
            }
        }
    }

    public virtual int PageRangeCount => this.labels.Count;

    public virtual PDPageLabelRange GetPageLabelRange(int startPage) {
        return JavaCompat.MapGet(this.labels, startPage);
    }

    public virtual void SetLabelItem(int startPage, PDPageLabelRange item) {
        if (startPage < 0) {
            throw new ArgumentException("startPage parameter of setLabelItem may not be < 0");
        }
        this.labels[startPage] = item;
    }

    public virtual COSBase COSObject {
        get {
            var arr = new COSArray();
            JavaCompat.ForEach(
                this.labels,
                (key, value) => {
                    arr.Add(COSInteger.Get(key));
                    arr.Add(value);
                }
            );
            var dict = new COSDictionary();
            dict.SetItem(COSName.Nums, arr);
            return dict;
        }
    }

    public virtual IDictionary<string, int> GetPageIndicesByLabels() {
        var numberOfPages = this.doc.NumberOfPages;
        IDictionary<string, int> labelMap = JavaCompat.NewJavaDictionary<string, int>();
        ComputeLabels(
            (pageIndex, label) => JavaCompat.MapPut(labelMap, label, pageIndex),
            numberOfPages
        );
        return labelMap;
    }

    public virtual string[] GetLabelsByPageIndices() {
        var numberOfPages = this.doc.NumberOfPages;
        var map = new string[numberOfPages];
        ComputeLabels(
            (pageIndex, label) => {
                if (pageIndex < numberOfPages) {
                    map[pageIndex] = label;
                }
            },
            numberOfPages
        );
        return map;
    }

    public virtual SortedSet<int> PageIndices =>
        new SortedSet<int>(JavaCompat.MapKeySet(this.labels));

    internal delegate void LabelHandler(int pageIndex, string label);

    void ComputeLabels(LabelHandler handler, int numberOfPages) {
        var iterator = JavaCompat.Iterator(JavaCompat.MapEntrySet(this.labels));
        if (!iterator.HasNext) {
            return;
        }
        int pageIndex = 0;
        var lastEntry = iterator.Next();
        while (iterator.HasNext) {
            var entry = iterator.Next();
            var numPages = entry.Key - lastEntry.Key;
            var gen = new LabelGenerator(lastEntry.Value, numPages);
            while (pageIndex < numberOfPages && gen.HasNext) {
                handler(pageIndex, gen.Next());
                pageIndex++;
            }
            lastEntry = entry;
        }
        var gen2 = new LabelGenerator(lastEntry.Value, numberOfPages - lastEntry.Key);
        while (pageIndex < numberOfPages && gen2.HasNext) {
            handler(pageIndex, gen2.Next());
            pageIndex++;
        }
    }

    internal class LabelGenerator : JavaIterator<string> {
        internal readonly PDPageLabelRange labelInfo = null;

        internal readonly int numPages = default;

        internal int currentPage = default;

        internal LabelGenerator(PDPageLabelRange label, int pages) {
            this.labelInfo = label;
            this.numPages = pages;
            this.currentPage = 0;
        }

        public virtual bool HasNext => this.currentPage < this.numPages;

        public virtual string Next() {
            if (!HasNext) {
                throw new InvalidOperationException();
            }
            var buf = new StringBuilder();
            var label = this.labelInfo.Prefix;
            if (label != null) {
                var index = JavaCompat.StringIndexOf(label, 0);
                if (index > -1) {
                    label = label.Substring(0, index);
                }
                buf.Append(label);
            }
            var style = this.labelInfo.Style;
            if (style != null) {
                buf.Append(GetNumber(this.labelInfo.Start + this.currentPage, style));
            }
            this.currentPage++;
            return buf.ToString();
        }

        // Letters and thousands are repeated, so a label could have any length.
        const int maxRepeatedNumber = 1000000;

        internal string GetNumber(int pageIndex, string style) {
            if (style != null && pageIndex <= maxRepeatedNumber) {
                switch (style) {
                    case var __case_349_26_0
                        when object.Equals(__case_349_26_0, PDPageLabelRange.StyleDecimal):
                        return JavaCompat.StringValueOf(pageIndex);
                    case var __case_351_26_0
                        when object.Equals(__case_351_26_0, PDPageLabelRange.StyleLettersLower):
                        return MakeLetterLabel(pageIndex);
                    case var __case_353_26_0
                        when object.Equals(__case_353_26_0, PDPageLabelRange.StyleLettersUpper):
                        return MakeLetterLabel(pageIndex).ToUpper();
                    case var __case_355_26_0
                        when object.Equals(__case_355_26_0, PDPageLabelRange.StyleRomanLower):
                        return MakeRomanLabel(pageIndex);
                    case var __case_357_26_0
                        when object.Equals(__case_357_26_0, PDPageLabelRange.StyleRomanUpper):
                        return MakeRomanLabel(pageIndex).ToUpper();
                    default:
                        break;
                }
            }
            return JavaCompat.StringValueOf(pageIndex);
        }

        internal static readonly string[][] ROMANS = new string[][] {
            new string[] { "", "i", "ii", "iii", "iv", "v", "vi", "vii", "viii", "ix" },
            new string[] { "", "x", "xx", "xxx", "xl", "l", "lx", "lxx", "lxxx", "xc" },
            new string[] { "", "c", "cc", "ccc", "cd", "d", "dc", "dcc", "dccc", "cm" },
        };

        internal static string MakeRomanLabel(int pageIndex) {
            var buf = new StringBuilder();
            int power = 0;
            while (power < 3 && pageIndex > 0) {
                buf.Insert(0, ROMANS[power][pageIndex % 10]);
                JavaCompat.CompoundAssign(
                    ref pageIndex,
                    __dripsharpValue_383_17_0 => __dripsharpValue_383_17_0 / 10
                );
                power++;
            }
            for (int i = 0; i < pageIndex; i++) {
                buf.Insert(0, 'm');
            }
            return buf.ToString();
        }

        internal static string MakeLetterLabel(int num) {
            var buf = new StringBuilder();
            var numLetters = num / 26 + Math.Sign(num % 26);
            var letter = (num % 26) + 26 * (1 - Math.Sign(num % 26)) + 'a' - 1;
            for (int i = 0; i < numLetters; i++) {
                JavaCompat.AppendCodePoint(buf, letter);
            }
            return buf.ToString();
        }

        public virtual void Remove() {
            throw new NotSupportedException();
        }
    }
}
