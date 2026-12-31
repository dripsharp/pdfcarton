// Mechanically translated from: org/apache/xmpbox/xml/DomHelper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Xml;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Xml;

public sealed class DomHelper {
    DomHelper() { }

    public static XmlElement GetUniqueElementChild(XmlElement description) {
        XmlElement found = null;
        foreach (XmlNode node in description.ChildNodes) {
            if (node is XmlElement element) {
                if (found != null) {
                    throw new XmpParsingException(
                        XmpErrorType.Undefined,
                        $"Found two child elements in {JavaCompat.StringValueOf(description)}"
                    );
                } else {
                    found = element;
                }
            }
        }
        return found;
    }

    public static XmlElement GetFirstChildElement(XmlElement description) {
        foreach (XmlNode node in description.ChildNodes) {
            if (node is XmlElement element) {
                return element;
            }
        }
        return null;
    }

    public static IList<XmlElement> GetElementChildren(XmlElement description) {
        IList<XmlElement> ret = new List<XmlElement>();
        foreach (XmlNode node in description.ChildNodes) {
            if (node is XmlElement element) {
                ret.Add(element);
            }
        }
        return ret;
    }

    public static XmlQualifiedName GetQName(XmlElement element) {
        if (JavaCompat.XmlNodePrefix(element) == null) {
            return JavaCompat.NewXmlQualifiedName(
                JavaCompat.XmlNodeNamespaceUri(element),
                element.LocalName
            );
        }
        return JavaCompat.NewXmlQualifiedName(
            JavaCompat.XmlNodeNamespaceUri(element),
            element.LocalName,
            JavaCompat.XmlNodePrefix(element)
        );
    }

    public static bool IsRdfDescription(XmlElement element) {
        return XmpConstants.DefaultRdfPrefix == JavaCompat.XmlNodePrefix(element)
            && XmpConstants.DescriptionName == element.LocalName;
    }

    public static bool IsParseTypeResource(XmlElement element) {
        var parseType = element.GetAttributeNode(XmpConstants.ParseType, XmpConstants.RdfNamespace);
        return parseType != null && XmpConstants.ResourceName == parseType.Value;
    }
}
