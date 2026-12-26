// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDDeviceNProcess.java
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
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDDeviceNProcess {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDDeviceNProcess));

    readonly COSDictionary dictionary = null;

    public PDDeviceNProcess() {
        this.dictionary = new COSDictionary();
    }

    public PDDeviceNProcess(COSDictionary attributes) {
        this.dictionary = attributes;
    }

    public virtual COSDictionary COSDictionary => this.dictionary;

    public virtual PDColorSpace ColorSpace {
        get {
            var cosColorSpace = this.dictionary.GetDictionaryObject(COSName.Colorspace);
            if (cosColorSpace == null) {
                return null;
            }
            return PDColorSpace.Create(cosColorSpace);
        }
    }

    public virtual IList<string> GetComponents() {
        var cosComponents = this.dictionary.GetCOSArray(COSName.Components);
        if (cosComponents == null) {
            return new List<string>(0);
        }
        IList<string> components = new List<string>(cosComponents.Count);
        foreach (var name in cosComponents) {
            components.Add(((COSName)name).Value);
        }
        return components;
    }

    public override string ToString() {
        var sb = new StringBuilder("Process{");
        try {
            sb.Append(JavaCompat.StringValueOf(ColorSpace));
            foreach (var component in GetComponents()) {
                sb.Append(" \"");
                sb.Append(component);
                sb.Append('"');
            }
        } catch (IOException e) {
            LOG.LogDebug(e, "Couldn't get the colorants information - returning 'ERROR' instead'");
            sb.Append("ERROR");
        }
        sb.Append('}');
        return sb.ToString();
    }
}
