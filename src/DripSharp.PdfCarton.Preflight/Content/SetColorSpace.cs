// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System.Collections.Generic;
using DripSharp.PdfCarton.ContentStream;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.Preflight.Content;

/// <summary>
/// The operators CS and cs. Unlike those of the document classes, they do not read a color space
/// again that is written in the resources themselves.
/// </summary>
sealed class SetColorSpace(PDFStreamEngine engine, PreflightContext context, bool stroking)
    : OperatorProcessor(engine) {
    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count == 0
            || arguments[0] is not COSName name
            || !Context.IsShouldProcessColorOperators
        ) {
            return;
        }
        var colorSpace = context.Memory.GetColorSpace(Context.Resources, name);
        var state = Context.GraphicsState;
        if (stroking) {
            state.StrokingColorSpace = colorSpace;
            state.StrokingColor = colorSpace.InitialColor;
        } else {
            state.NonStrokingColorSpace = colorSpace;
            state.NonStrokingColor = colorSpace.InitialColor;
        }
    }

    public override string Name =>
        stroking ? OperatorName.StrokingColorspace : OperatorName.NonStrokingColorspace;
}
