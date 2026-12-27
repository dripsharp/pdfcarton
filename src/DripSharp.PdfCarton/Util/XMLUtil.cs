// Mechanically translated from: org/apache/pdfbox/util/XMLUtil.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using System.Text;
using System.Xml;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Util;

public sealed class XMLUtil {
    XMLUtil() { }

    public static XmlDocument Parse(Stream @is) {
        return Parse(@is, false);
    }

    public static XmlDocument Parse(Stream @is, bool nsAware) {
        try {
            var builderFactory = JavaCompat.NewXmlReaderSettings();
            JavaCompat.XmlReaderSetFeature(
                builderFactory,
                "http://apache.org/xml/features/disallow-doctype-decl",
                true
            );
            JavaCompat.XmlReaderSetFeature(
                builderFactory,
                "http://xml.org/sax/features/external-general-entities",
                false
            );
            JavaCompat.XmlReaderSetFeature(
                builderFactory,
                "http://xml.org/sax/features/external-parameter-entities",
                false
            );
            JavaCompat.XmlReaderSetFeature(
                builderFactory,
                "http://apache.org/xml/features/nonvalidating/load-external-dtd",
                false
            );
            JavaCompat.XmlReaderSetXIncludeAware(builderFactory, false);
            JavaCompat.XmlReaderSetExpandEntityReferences(builderFactory, false);
            JavaCompat.XmlReaderSetNamespaceAware(builderFactory, nsAware);
            var builder = JavaCompat.XmlReaderSettingsClone(builderFactory);
            return JavaCompat.XmlParse(builder, @is);
        } catch (XmlException e) {
            throw new IOException(e.Message, e);
        }
    }

    public static string GetNodeValue(XmlElement node) {
        var sb = new StringBuilder();
        var children = node.ChildNodes;
        var numNodes = children.Count;
        for (int i = 0; i < numNodes; i++) {
            var next = children.Item(i);
            if (next is XmlText) {
                sb.Append(next.Value);
            }
        }
        return sb.ToString();
    }
}
