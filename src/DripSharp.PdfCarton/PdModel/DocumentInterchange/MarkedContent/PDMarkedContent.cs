// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/markedcontent/PDMarkedContent.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.TaggedPdf;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.PdfCarton.Text;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;

public class PDMarkedContent {
    public static PDMarkedContent Create(COSName tag, COSDictionary properties) {
        if (COSName.Artifact.Equals(tag)) {
            return new PDArtifactMarkedContent(properties);
        }
        return new PDMarkedContent(tag, properties);
    }

    readonly string tag = null;

    readonly COSDictionary properties = null;

    readonly IList<object> contents = null;

    public PDMarkedContent(COSName tag, COSDictionary properties) {
        this.tag = tag == null ? (string)null : tag.Value;
        this.properties = properties;
        this.contents = new List<object>();
    }

    public virtual string Tag => this.tag;

    public virtual COSDictionary Properties => this.properties;

    public virtual int MCID => Properties == null ? -1 : Properties.GetInt(COSName.Mcid);

    public virtual string Language =>
        Properties == null ? (string)null : Properties.GetNameAsString(COSName.Lang);

    public virtual string ActualText =>
        Properties == null ? (string)null : Properties.GetString(COSName.ActualText);

    public virtual string AlternateDescription =>
        Properties == null ? (string)null : Properties.GetString(COSName.Alt);

    public virtual string ExpandedForm =>
        Properties == null ? (string)null : Properties.GetString(COSName.E);

    public virtual IList<object> Contents => this.contents;

    public virtual void AddText(TextPosition text) {
        Contents.Add(text);
    }

    public virtual void AddMarkedContent(PDMarkedContent markedContent) {
        Contents.Add(markedContent);
    }

    public virtual void AddXObject(PDXObject xobject) {
        Contents.Add(xobject);
    }

    public override string ToString() {
        return $"tag={this.tag}, properties={this.properties}, contents={JavaCompat.StringValueOf(this.contents)}";
    }
}
