// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDType3CharProc.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.ContentStream;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font;

public sealed class PDType3CharProc : IPDContentStream, ICOSObjectable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDType3CharProc));

    readonly PDType3Font font = null;

    readonly COSStream charStream = null;

    public PDType3CharProc(PDType3Font font, COSStream charStream) {
        this.font = font;
        this.charStream = charStream;
    }

    public COSStream COSObject => this.charStream;

    public PDType3Font Font => this.font;

    public PDStream ContentStream => new PDStream(this.charStream);

    public Stream GetContents() {
        return new RandomAccessInputStream(GetContentsForRandomAccess());
    }

    public IRandomAccessRead GetContentsForRandomAccess() {
        return this.charStream.CreateView();
    }

    public PDResources Resources {
        get {
            if (this.charStream.ContainsKey(COSName.Resources)) {
                LOG.LogWarning("Using resources dictionary found in charproc entry");
                LOG.LogWarning("This should have been in the font or in the page dictionary");
                return new PDResources(this.charStream.GetCOSDictionary(COSName.Resources));
            }
            return this.font.Resources;
        }
    }

    public PDRectangle BBox => this.font.FontBBox;

    public PDRectangle GetGlyphBBox() {
        IList<COSBase> arguments = new List<COSBase>();
        var parser = new PDFStreamParser(this);
        var token = parser.ParseNextToken();
        while (token != null) {
            if (token is Operator) {
                if (((Operator)token).Name == "d1" && arguments.Count == 6) {
                    for (int i = 0; i < 6; ++i) {
                        if (arguments[i] is not COSNumber) {
                            return null;
                        }
                    }
                    var x = ((COSNumber)arguments[2]).FloatValue;
                    var y = ((COSNumber)arguments[3]).FloatValue;
                    return new PDRectangle(
                        x,
                        y,
                        ((COSNumber)arguments[4]).FloatValue - x,
                        ((COSNumber)arguments[5]).FloatValue - y
                    );
                } else {
                    return null;
                }
            } else {
                arguments.Add((COSBase)token);
            }
            token = parser.ParseNextToken();
        }
        return null;
    }

    public Matrix Matrix => this.font.FontMatrix;

    public float GetWidth() {
        IList<COSBase> arguments = new List<COSBase>();
        var parser = new PDFStreamParser(this);
        var token = parser.ParseNextToken();
        while (token != null) {
            if (token is Operator) {
                return ParseWidth((Operator)token, arguments);
            } else {
                arguments.Add((COSBase)token);
            }
            token = parser.ParseNextToken();
        }
        throw new IOException("Unexpected end of stream");
    }

    float ParseWidth(Operator @operator, IList<COSBase> arguments) {
        if (@operator.Name == "d0" || @operator.Name == "d1") {
            var obj = arguments[0];
            if (obj is COSNumber) {
                return ((COSNumber)obj).FloatValue;
            }
            throw new IOException(
                $"Unexpected argument type: {JavaCompat.ClassName(((object)obj).GetType(),
        "DripSharp.PdfCarton", "org.apache.pdfbox")}"
            );
        } else {
            throw new IOException("First operator must be d0 or d1");
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;

    public IRandomAccessRead GetContentsForStreamParsing() {
        return GetContentsForRandomAccess();
    }
}
