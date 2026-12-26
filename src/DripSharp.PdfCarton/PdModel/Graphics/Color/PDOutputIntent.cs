// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDOutputIntent.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public sealed class PDOutputIntent : ICOSObjectable {
    readonly COSDictionary dictionary = null;

    public PDOutputIntent(PDDocument doc, Stream colorProfile) {
        this.dictionary = new COSDictionary();
        this.dictionary.SetItem(COSName.Type, COSName.OutputIntent);
        this.dictionary.SetItem(COSName.S, COSName.GtsPdfa1);
        var destOutputIntent = ConfigureOutputProfile(doc, colorProfile);
        this.dictionary.SetItem(COSName.DestOutputProfile, destOutputIntent);
    }

    public PDOutputIntent(COSDictionary dictionary) {
        this.dictionary = dictionary;
    }

    public COSDictionary COSObject => this.dictionary;

    public COSStream DestOutputIntent => this.dictionary.GetCOSStream(COSName.DestOutputProfile);

    public string Info {
        get => this.dictionary.GetString(COSName.Info);
        set => this.dictionary.SetString(COSName.Info, value);
    }

    public string OutputCondition {
        get => this.dictionary.GetString(COSName.OutputCondition);
        set => this.dictionary.SetString(COSName.OutputCondition, value);
    }

    public string OutputConditionIdentifier {
        get => this.dictionary.GetString(COSName.OutputConditionIdentifier);
        set => this.dictionary.SetString(COSName.OutputConditionIdentifier, value);
    }

    public string RegistryName {
        get => this.dictionary.GetString(COSName.RegistryName);
        set => this.dictionary.SetString(COSName.RegistryName, value);
    }

    PDStream ConfigureOutputProfile(PDDocument doc, Stream colorProfile) {
        var icc = DrawingHelpers.GetIccProfile(colorProfile);
        var stream =
            new PDStream(doc, JavaCompat.NewMemoryStream(icc.GetData()), COSName.FlateDecode);
        stream.COSObject.SetInt(COSName.N, icc.NumberOfComponents);
        return stream;
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
