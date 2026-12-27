// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotationInk.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFAnnotationInk : FDFAnnotation {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(FDFAnnotationInk));

    public const string Subtype = "Ink";

    public FDFAnnotationInk() : base() {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }

    public FDFAnnotationInk(COSDictionary a) : base(a) { }

    public FDFAnnotationInk(XmlElement element) : base(element) {
        base.Annot.SetName(COSName.Subtype, Subtype);
        var xpath = JavaXPathFactory.Instance.NewXPath();
        try {
            var gestures =
                (XmlNodeList)xpath.Evaluate("inklist/gesture", element, JavaXPathConstants.NODESET);
            if (gestures.Count == 0) {
                throw new IOException("Error: missing element 'gesture'");
            }
            IList<float[]> inklist = new List<float[]>();
            for (int i = 0; i < gestures.Count; i++) {
                var node = gestures.Item(i);
                if (node is XmlElement) {
                    var gesture = node.FirstChild.Value;
                    var gestureValues = JavaCompat.StringSplit(gesture, "[,;]", 0);
                    var values = ParseFloats(gestureValues);
                    inklist.Add(values);
                }
            }
            InkList = inklist;
        } catch (XPathException e) {
            LOG.LogDebug(e, "Error while evaluating XPath expression for inklist gestures");
        }
    }

    public virtual IList<float[]> InkList {
        get {
            var array = base.Annot.GetCOSArray(COSName.Inklist);
            if (array != null) {
                IList<float[]> retval = new List<float[]>(array.Count);
                foreach (var entry in array) {
                    retval.Add(((COSArray)entry).ToFloatArray());
                }
                return retval;
            } else {
                return null;
            }
        }
        set {
            var newInklist = new COSArray();
            foreach (var array in value) {
                var newArray = new COSArray();
                newArray.SetFloatArray(array);
                newInklist.Add(newArray);
            }
            base.Annot.SetItem(COSName.Inklist, newInklist);
        }
    }
}
