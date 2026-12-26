// Mechanically translated from: org/apache/pdfbox/contentstream/operator/Operator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Concurrent;
using System.Text;
using System.Threading;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.ContentStream.Operators;

public sealed class Operator {
    readonly string theOperator = null;

    byte[] imageData = null;

    COSDictionary imageParameters = null;

    static readonly ConcurrentDictionary<string, Operator> operators =
        new ConcurrentDictionary<string, Operator>();

    Operator(string aOperator) {
        this.theOperator = aOperator;
        if (aOperator.StartsWith("/", StringComparison.Ordinal)) {
            throw new ArgumentException($"Operators are not allowed to start with / '{aOperator}'");
        }
    }

    public static Operator GetOperator(string @operator) {
        Operator operation;
        if (@operator == OperatorName.BeginInlineImageData || OperatorName.BeginInlineImage == @operator) {
            operation = new Operator(@operator);
        } else {
            operation = JavaCompat.MapGet(operators, @operator);
            if (operation == null) {
                operation =
                    JavaCompat.MapPutIfAbsent(operators, @operator, new Operator(@operator));
                if (operation == null) {
                    operation = JavaCompat.MapGet(operators, @operator);
                }
            }
        }
        return operation;
    }

    /// <summary>
    /// The operator in the text, if a content stream has used it before and it has
    /// at most three characters, as all but one of them do. Allocates nothing.
    /// </summary>
    internal static Operator FindKnown(StringBuilder text) {
        if (text.Length == 0 || text.Length > 3) {
            return null;
        }
        uint key = 0;
        for (int i = 0; i < text.Length; i++) {
            key = (key << 8) | text[i];
        }
        // This factor gives each operator of the PDF specification a slot of its own.
        var slot = (int)(key * 2654436153U >> 22);
        var known = Volatile.Read(ref Known[slot]);
        if (known != null && known.theOperator.Length == text.Length) {
            int i = 0;
            while (i < text.Length && known.theOperator[i] == text[i]) {
                i++;
            }
            if (i == text.Length) {
                return known;
            }
        }
        if (operators.TryGetValue(text.ToString(), out known)) {
            Volatile.Write(ref Known[slot], known);
        }
        return known;
    }

    static readonly Operator[] Known = new Operator[1024];

    public string Name => this.theOperator;

    public override string ToString() {
        return $"PDFOperator{{{this.theOperator}}}";
    }

    public byte[] ImageData {
        get => this.imageData;
        set => this.imageData = value;
    }

    public COSDictionary ImageParameters {
        get => this.imageParameters;
        set => this.imageParameters = value;
    }
}
