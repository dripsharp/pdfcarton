// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/optionalcontent/PDOptionalContentGroup.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.PdfCarton.Rendering;

namespace DripSharp.PdfCarton.PdModel.Graphics.OptionalContent;

public class PDOptionalContentGroup : PDPropertyList {
    public PDOptionalContentGroup(string name) {
        this.Dict.SetItem(COSName.Type, COSName.Ocg);
        Name = name;
    }

    public PDOptionalContentGroup(COSDictionary dict) : base(dict) {
        if (!object.Equals(dict.GetDictionaryObject(COSName.Type), COSName.Ocg)) {
            throw new ArgumentException($"Provided dictionary is not of type '{COSName.Ocg}'");
        }
    }

    public enum RenderState {
        On,
        Off,
    }

    public virtual string Name {
        get => base.Dict.GetString(COSName.Name);
        set => base.Dict.SetString(COSName.Name, value);
    }

    /// <summary>The state for this kind of output; null if the group does not say.</summary>
    public virtual RenderState? GetRenderState(RenderDestination destination) {
        COSName state = null;
        var usage = base.Dict.GetCOSDictionary(COSName.Usage);
        if (usage != null) {
            if (RenderDestination.Print == destination) {
                var print = usage.GetCOSDictionary(COSName.Print);
                state = print == null ? (COSName)null : print.GetCOSName(COSName.PrintState);
            } else {
                if (RenderDestination.View == destination) {
                    var view = usage.GetCOSDictionary(COSName.View);
                    state = view == null ? (COSName)null : view.GetCOSName(COSName.ViewState);
                }
            }
            if (state == null) {
                var export = usage.GetCOSDictionary(COSName.Export);
                state = export == null ? (COSName)null : export.GetCOSName(COSName.ExportState);
            }
        }
        return state?.Value.ToUpperInvariant() switch {
            null => null,
            "ON" => RenderState.On,
            "OFF" => RenderState.Off,
            _ => throw new ArgumentException($"There is no render state named '{state.Value}'."),
        };
    }

    public override string ToString() {
        return $"{base.ToString()} ({Name})";
    }
}
