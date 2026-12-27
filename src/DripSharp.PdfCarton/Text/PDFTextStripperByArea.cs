// Mechanically translated from: org/apache/pdfbox/text/PDFTextStripperByArea.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.Text;

public class PDFTextStripperByArea : PDFTextStripper {
    readonly IList<string> regions;

    readonly IDictionary<string, SKRect> regionArea;

    readonly IDictionary<string, List<IList<TextPosition>>> regionCharacterList;

    readonly IDictionary<string, StringWriter> regionText;

    public PDFTextStripperByArea() {
        this.regions = new List<string>();
        this.regionArea = JavaCompat.NewJavaDictionary<string, SKRect>();
        this.regionCharacterList = JavaCompat.NewJavaDictionary<string, List<IList<TextPosition>>>();
        this.regionText = JavaCompat.NewJavaDictionary<string, StringWriter>();

        base.SetShouldSeparateByBeads(false);
    }

    public override void SetShouldSeparateByBeads(bool aShouldSeparateByBeads) { }

    public virtual void AddRegion(string regionName, SKRect rect) {
        this.regions.Add(regionName);
        this.regionArea[regionName] = rect;
    }

    public virtual void RemoveRegion(string regionName) {
        JavaCompat.CollectionRemove(this.regions, regionName);
        JavaCompat.MapRemove(this.regionArea, regionName);
    }

    public virtual IList<string> Regions => this.regions;

    public virtual string GetTextForRegion(string regionName) {
        var text = JavaCompat.MapGet(this.regionText, regionName);
        return text.ToString();
    }

    public virtual void ExtractRegions(PDPage page) {
        foreach (var regionName in this.regions) {
            StartPage = CurrentPageNo;
            EndPage = CurrentPageNo;
            var regionCharactersByArticle = new List<IList<TextPosition>>(1);
            regionCharactersByArticle.Add(new List<TextPosition>());
            this.regionCharacterList[regionName] = regionCharactersByArticle;
            this.regionText[regionName] = new StringWriter();
        }
        if (page.HasContents) {
            ProcessPage(page);
        }
    }

    protected internal override void ProcessTextPosition(TextPosition text) {
        JavaCompat.ForEach(
            this.regionArea,
            (key, rect) => {
                if (DrawingHelpers.RectangleContains(rect, text.X, text.Y)) {
                    base.charactersByArticle = JavaCompat.MapGet(this.regionCharacterList, key);
                    base.ProcessTextPosition(text);
                }
            }
        );
    }

    protected internal override void WritePage() {
        foreach (var region in JavaCompat.MapKeySet(this.regionArea)) {
            base.charactersByArticle = JavaCompat.MapGet(this.regionCharacterList, region);
            base.output = JavaCompat.MapGet(this.regionText, region);
            base.WritePage();
        }
    }
}
