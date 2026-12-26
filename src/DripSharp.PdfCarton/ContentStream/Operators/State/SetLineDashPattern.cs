// Mechanically translated from: org/apache/pdfbox/contentstream/operator/state/SetLineDashPattern.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.ContentStream.Operators.State;

public class SetLineDashPattern : OperatorProcessor {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(SetLineDashPattern));

    public SetLineDashPattern(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count < 2) {
            throw new MissingOperandException(@operator, arguments);
        }
        var base0 = arguments[0];
        if (base0 is not COSArray) {
            return;
        }
        var base1 = arguments[1];
        if (base1 is not COSNumber) {
            return;
        }
        var dashArray = (COSArray)base0;
        var dashPhase = ((COSNumber)base1).IntValue;
        foreach (var @base in dashArray) {
            if (@base is COSNumber) {
                var num = (COSNumber)@base;
                if (JavaCompat.CompareFloat(num.FloatValue, 0) != 0) {
                    break;
                }
            } else {
                LOG.LogWarning("dash array has non number element {Base}, ignored", @base);
                dashArray = new COSArray();
                break;
            }
        }
        Context.SetLineDashPattern(dashArray, dashPhase);
    }

    public override string Name => OperatorName.SetLineDashpattern;
}
