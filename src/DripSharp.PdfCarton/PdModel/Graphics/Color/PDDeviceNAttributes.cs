// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDDeviceNAttributes.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public sealed class PDDeviceNAttributes {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDDeviceNAttributes));

    readonly COSDictionary dictionary = null;

    public PDDeviceNAttributes() {
        this.dictionary = new COSDictionary();
    }

    public PDDeviceNAttributes(COSDictionary attributes) {
        this.dictionary = attributes;
    }

    public COSDictionary COSDictionary => this.dictionary;

    public IDictionary<string, PDSeparation> GetColorants(PDResources resources) {
        IDictionary<string, PDSeparation> actuals = JavaCompat.NewJavaDictionary<string, PDSeparation>();
        var colorants = this.dictionary.GetCOSDictionary(COSName.Colorants);
        if (colorants == null) {
            colorants = new COSDictionary();
            this.dictionary.SetItem(COSName.Colorants, colorants);
        } else {
            foreach (var name in colorants.KeySet()) {
                var value = colorants.GetDictionaryObject(name);
                actuals[name.Value] = (PDSeparation)PDColorSpace.Create(value, resources);
            }
        }
        return new COSDictionaryMap<string, PDSeparation>(actuals, colorants);
    }

    public IDictionary<string, PDSeparation> Colorants => GetColorants((PDResources)null);

    public PDDeviceNProcess Process {
        get {
            var process = this.dictionary.GetCOSDictionary(COSName.Process);
            if (process == null) {
                return null;
            }
            return new PDDeviceNProcess(process);
        }
    }

    public bool IsNChannel => "NChannel" == this.dictionary.GetNameAsString(COSName.Subtype);

    public void SetColorants(IDictionary<string, PDColorSpace> colorants) {
        COSDictionary colorantDict = null;
        if (colorants != null) {
            colorantDict = COSDictionaryMap<object, object>.Convert(
                JavaCompat.CastDictionary<string, object>(colorants)
            );
        }
        this.dictionary.SetItem(COSName.Colorants, colorantDict);
    }

    public override string ToString() {
        var sb = new StringBuilder(this.dictionary.GetNameAsString(COSName.Subtype));
        sb.Append('{');
        var process = Process;
        if (process != null) {
            sb.Append(JavaCompat.StringValueOf(process));
            sb.Append(' ');
        }
        IDictionary<string, PDSeparation> colorants;
        try {
            colorants = GetColorants((PDResources)null);
            sb.Append("Colorants{");
            foreach (var col in JavaCompat.MapEntrySet(colorants)) {
                sb.Append('"');
                sb.Append(col.Key);
                sb.Append("\": ");
                sb.Append(JavaCompat.StringValueOf(col.Value));
                sb.Append(' ');
            }
            sb.Append('}');
        } catch (IOException e) {
            LOG.LogDebug(e, "Couldn't get the colorants information - returning 'ERROR' instead'");
            sb.Append("ERROR");
        }
        sb.Append('}');
        return sb.ToString();
    }
}
