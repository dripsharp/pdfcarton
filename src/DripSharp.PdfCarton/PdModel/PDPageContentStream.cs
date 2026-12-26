// Mechanically translated from: org/apache/pdfbox/pdmodel/PDPageContentStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel;

public sealed class PDPageContentStream : PDAbstractContentStream, IDisposable {
    public sealed class AppendMode {
        [JavaEnumName("OVERWRITE")]
        [JavaEnumOrdinal(0)]
        public static readonly AppendMode Overwrite = new AppendMode();

        [JavaEnumName("APPEND")]
        [JavaEnumOrdinal(1)]
        public static readonly AppendMode Append = new AppendMode();

        [JavaEnumName("PREPEND")]
        [JavaEnumOrdinal(2)]
        public static readonly AppendMode Prepend = new AppendMode();

        public bool IsOverwrite => this == Overwrite;

        public bool IsPrepend => this == Prepend;

        AppendMode() { }

        public static AppendMode[] Values() => JavaCompat.EnumValues<AppendMode>();

        public static AppendMode ValueOf(string name) => JavaCompat.EnumValueOf<AppendMode>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }

    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDPageContentStream));

    bool sourcePageHadContents;

    public PDPageContentStream(PDDocument document, PDPage sourcePage)
        : this(document, sourcePage, AppendMode.Overwrite, true, false) {
        if (this.sourcePageHadContents) {
            LOG.LogWarning("You are overwriting an existing content, you should use the append mode");
        }
    }

    public PDPageContentStream(
        PDDocument document,
        PDPage sourcePage,
        AppendMode appendContent,
        bool compress
    )
        : this(document, sourcePage, appendContent, compress, false) { }

    public PDPageContentStream(
        PDDocument document,
        PDPage sourcePage,
        AppendMode appendContent,
        bool compress,
        bool resetContext
    )
        : this(
            document,
            sourcePage,
            appendContent,
            compress,
            resetContext,
            new PDStream(document),
            sourcePage.Resources != null ? sourcePage.Resources : new PDResources()) { }

    PDPageContentStream(
        PDDocument document,
        PDPage sourcePage,
        AppendMode appendContent,
        bool compress,
        bool resetContext,
        PDStream stream,
        PDResources resources
    )
        : base(
            document,
            stream.CreateOutputStream(compress ? COSName.FlateDecode : (COSName)null),
            resources) {
        this.sourcePageHadContents = false;

        if (sourcePage.Resources == null) {
            sourcePage.Resources = resources;
        }
        if (!appendContent.IsOverwrite && sourcePage.HasContents) {
            var contents = sourcePage.COSObject.GetDictionaryObject(COSName.Contents);
            COSArray array;
            if (contents is COSArray) {
                array = (COSArray)contents;
            } else {
                array = new COSArray();
                array.Add(contents);
            }
            if (appendContent.IsPrepend) {
                array.Add(0, stream.COSObject);
            } else {
                array.Add(stream);
            }
            if (resetContext) {
                var prefixStream = new PDStream(document);
                using (var prefixOut = prefixStream.CreateOutputStream()) {
                    JavaCompat.OutputStreamWrite(
                        prefixOut,
                        JavaCompat.StringGetBytes("q", JavaStandardCharsets.USASCII)
                    );
                    prefixOut.WriteByte((byte)(int)'\n');
                }
                array.Add(0, prefixStream.COSObject);
            }
            sourcePage.COSObject.SetItem(COSName.Contents, array);
            if (resetContext) {
                RestoreGraphicsState();
            }
        } else {
            this.sourcePageHadContents = sourcePage.HasContents;
            sourcePage.SetContents(stream);
        }
        SetMaximumFractionDigits(5);
    }

    public PDPageContentStream(PDDocument doc, PDAppearanceStream appearance)
        : this(doc, appearance, appearance.Stream.CreateOutputStream()) { }

    public PDPageContentStream(PDDocument doc, PDAppearanceStream appearance, Stream outputStream)
        : base(doc, outputStream, appearance.Resources) {
        this.sourcePageHadContents = false;
    }

    public void AppendRawCommands(string commands) {
        Write(commands);
    }

    public void AppendRawCommands(byte[] commands) {
        WriteBytes(commands);
    }

    public void AppendRawCommands(int data) {
        WriteOperand(data);
    }

    public void AppendRawCommands(double data) {
        WriteOperand((float)data);
    }

    public void AppendRawCommands(float data) {
        WriteOperand(data);
    }
}
