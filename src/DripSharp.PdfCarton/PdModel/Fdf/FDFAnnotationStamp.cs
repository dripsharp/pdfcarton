// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotationStamp.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.XPath;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFAnnotationStamp : FDFAnnotation {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(FDFAnnotationStamp));

    public const string Subtype = "Stamp";

    public FDFAnnotationStamp() {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }

    public FDFAnnotationStamp(COSDictionary a) : base(a) { }

    public FDFAnnotationStamp(XmlElement element) : base(element) {
        base.Annot.SetName(COSName.Subtype, Subtype);
        var xpath = JavaXPathFactory.Instance.NewXPath();
        LOG.LogDebug("Get the DOM Document for the stamp appearance");
        string base64EncodedAppearance;
        try {
            base64EncodedAppearance = xpath.Evaluate("appearance", element);
        } catch (XPathException e) {
            LOG.LogError("Error while evaluating XPath expression for appearance: {E}", e);
            return;
        }
        byte[] decodedAppearanceXML;
        try {
            decodedAppearanceXML = Hex.DecodeBase64(base64EncodedAppearance);
        } catch (ArgumentException ex) {
            LOG.LogError(ex, "Bad base64 encoded appearance ignored");
            return;
        }
        if (base64EncodedAppearance != null && base64EncodedAppearance.Length != 0) {
            LOG.LogDebug(
                "Decoded XML: {DecodedAppearanceXML}",
                JavaCompat.NewString(decodedAppearanceXML, JavaStandardCharsets.UTF8)
            );
            var stampAppearance = XMLUtil.Parse(JavaCompat.NewMemoryStream(decodedAppearanceXML));
            var appearanceEl = stampAppearance.DocumentElement;
            if (!JavaCompat.EqualsIgnoreCase("dict", appearanceEl.Name)) {
                throw new IOException(
                    $"Error while reading stamp document, root should be 'dict' and not '{appearanceEl.Name}'"
                );
            }
            LOG.LogDebug("Generate and set the appearance dictionary to the stamp annotation");
            base.Annot.SetItem(COSName.Ap, ParseStampAnnotationAppearanceXML(appearanceEl));
        }
    }

    COSDictionary ParseStampAnnotationAppearanceXML(XmlElement appearanceXML) {
        var dictionary = new COSDictionary();
        dictionary.SetItem(COSName.N, new COSStream());
        LOG.LogDebug("Build dictionary for Appearance based on the appearanceXML");
        var nodeList = appearanceXML.ChildNodes;
        var parentAttrKey = appearanceXML.GetAttribute("KEY");
        LOG.LogDebug(
            "Appearance Root - tag: {AppearanceXMLName}, name: {AppearanceXMLName2}, key: {ParentAttrKey}, children: {NodeListCount}",
            appearanceXML.Name,
            appearanceXML.Name,
            parentAttrKey,
            nodeList.Count
        );
        if ("AP" != appearanceXML.GetAttribute("KEY")) {
            LOG.LogWarning(
                "{ParentAttrKey} => Not handling element: {AppearanceXMLName} with key: {Attribute}",
                parentAttrKey,
                appearanceXML.Name,
                appearanceXML.GetAttribute("KEY")
            );
            return dictionary;
        }
        for (int i = 0; i < nodeList.Count; i++) {
            var node = nodeList.Item(i);
            if (node is XmlElement) {
                var child = (XmlElement)node;
                var childTagName = child.Name;
                if (JavaCompat.EqualsIgnoreCase("STREAM", childTagName)) {
                    LOG.LogDebug(
                        "{ParentAttrKey} => Process {Attribute} item in the dictionary after processing the {ChildTagName}",
                        parentAttrKey,
                        child.GetAttribute("KEY"),
                        childTagName
                    );
                    dictionary.SetItem(child.GetAttribute("KEY"), ParseStreamElement(child));
                    LOG.LogDebug(
                        "{ParentAttrKey} => Set {Attribute}",
                        parentAttrKey,
                        child.GetAttribute("KEY")
                    );
                } else {
                    LOG.LogWarning(
                        "{ParentAttrKey} => Not handling element: {ChildTagName}",
                        parentAttrKey,
                        childTagName
                    );
                }
            }
        }
        return dictionary;
    }

    COSStream ParseStreamElement(XmlElement streamEl) {
        LOG.LogDebug("Parse {Attribute} Stream", streamEl.GetAttribute("KEY"));
        var stream = new COSStream();
        var nodeList = streamEl.ChildNodes;
        var parentAttrKey = streamEl.GetAttribute("KEY");
        for (int i = 0; i < nodeList.Count; i++) {
            var node = nodeList.Item(i);
            if (node is XmlElement) {
                var child = (XmlElement)node;
                var childAttrKey = child.GetAttribute("KEY");
                var childAttrVal = child.GetAttribute("VAL");
                var childTagName = child.Name;
                LOG.LogDebug(
                    "{ParentAttrKey} => reading child: {ChildName} with key: {ChildAttrKey}",
                    parentAttrKey,
                    child.Name,
                    childAttrKey
                );
                if (childTagName == null) {
                    LOG.LogWarning(
                        "{ParentAttrKey} => Not handling child element: null",
                        parentAttrKey
                    );
                    continue;
                }
                switch (childTagName.ToUpper()) {
                    case var __case_213_26_0 when object.Equals(__case_213_26_0, "INT"):
                        if ("Length" != childAttrKey) {
                            stream.SetInt(
                                COSName.GetPDFName(childAttrKey),
                                JavaCompat.ParseInt(childAttrVal, 10)
                            );
                            LOG.LogDebug(
                                "{ParentAttrKey} => Set {ChildAttrKey}: {ChildAttrVal}",
                                parentAttrKey,
                                childAttrKey,
                                childAttrVal
                            );
                        }
                        break;
                    case var __case_220_26_0 when object.Equals(__case_220_26_0, "FIXED"):
                        stream.SetFloat(
                            COSName.GetPDFName(childAttrKey),
                            JavaCompat.ParseFloat(childAttrVal)
                        );
                        LOG.LogDebug(
                            "{ParentAttrKey} => Set {ChildAttrKey}: {ChildAttrVal}",
                            parentAttrKey,
                            childAttrKey,
                            childAttrVal
                        );
                        break;
                    case var __case_224_26_0 when object.Equals(__case_224_26_0, "NAME"):
                        stream.SetName(COSName.GetPDFName(childAttrKey), childAttrVal);
                        LOG.LogDebug(
                            "{ParentAttrKey} => Set {ChildAttrKey}: {ChildAttrVal}",
                            parentAttrKey,
                            childAttrKey,
                            childAttrVal
                        );
                        break;
                    case var __case_228_26_0 when object.Equals(__case_228_26_0, "BOOL"):
                        stream.SetBoolean(
                            COSName.GetPDFName(childAttrKey),
                            JavaCompat.ParseBoolean(childAttrVal)
                        );
                        LOG.LogDebug(
                            "{ParentAttrKey} => Set {ChildAttrVal}",
                            parentAttrKey,
                            childAttrVal
                        );
                        break;
                    case var __case_232_26_0 when object.Equals(__case_232_26_0, "ARRAY"):
                        stream.SetItem(COSName.GetPDFName(childAttrKey), ParseArrayElement(child));
                        LOG.LogDebug(
                            "{ParentAttrKey} => Set {ChildAttrKey}",
                            parentAttrKey,
                            childAttrKey
                        );
                        break;
                    case var __case_236_26_0 when object.Equals(__case_236_26_0, "DICT"):
                        stream.SetItem(COSName.GetPDFName(childAttrKey), ParseDictElement(child));
                        LOG.LogDebug(
                            "{ParentAttrKey} => Set {ChildAttrKey}",
                            parentAttrKey,
                            childAttrKey
                        );
                        break;
                    case var __case_240_26_0 when object.Equals(__case_240_26_0, "STREAM"):
                        stream.SetItem(COSName.GetPDFName(childAttrKey), ParseStreamElement(child));
                        LOG.LogDebug(
                            "{ParentAttrKey} => Set {ChildAttrKey}",
                            parentAttrKey,
                            childAttrKey
                        );
                        break;
                    case var __case_244_26_0 when object.Equals(__case_244_26_0, "DATA"):
                        var childEncodingAttr = child.GetAttribute("ENCODING");
                        LOG.LogDebug(
                            "{ParentAttrKey} => Handling DATA with encoding: {ChildEncodingAttr}",
                            parentAttrKey,
                            childEncodingAttr
                        );
                        if ("HEX" == childEncodingAttr) {
                            using (var os = stream.CreateRawOutputStream()) {
                                JavaCompat.OutputStreamWrite(os, Hex.DecodeHex(child.InnerText));
                                LOG.LogDebug("{ParentAttrKey} => Data was streamed", parentAttrKey);
                            }
                        } else {
                            if ("ASCII" == childEncodingAttr) {
                                using (var os = stream.CreateOutputStream()) {
                                    var encoding = JavaCompat.XmlEncoding(child.OwnerDocument);
                                    if (encoding == null) {
                                        encoding = JavaCompat.XmlInputEncoding(child.OwnerDocument);
                                    }
                                    if (encoding == null) {
                                        encoding = "UTF-8";
                                    }
                                    JavaCompat.OutputStreamWrite(
                                        os,
                                        JavaCompat.StringGetBytes(child.InnerText, encoding)
                                    );
                                    LOG.LogDebug(
                                        "{ParentAttrKey} => Data was streamed",
                                        parentAttrKey
                                    );
                                }
                            } else {
                                LOG.LogWarning(
                                    "{ParentAttrKey} => Not handling element DATA encoding: {ChildEncodingAttr}",
                                    parentAttrKey,
                                    childEncodingAttr
                                );
                            }
                        }
                        break;
                    default:
                        LOG.LogWarning(
                            "{ParentAttrKey} => Not handling child element: {ChildTagName}",
                            parentAttrKey,
                            childTagName
                        );
                        break;
                }
            }
        }
        return stream;
    }

    COSArray ParseArrayElement(XmlElement arrayEl) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        LOG.LogDebug("Parse {Attribute} Array", arrayEl.GetAttribute("KEY"));
        var array = new COSArray();
        var nodeList = arrayEl.ChildNodes;
        var parentAttrKey = arrayEl.GetAttribute("KEY");
        if ("BBox" == parentAttrKey && nodeList.Count < 4) {
            throw new IOException($"BBox does not have enough coordinates, only has: {nodeList.Count}");
        } else {
            if ("Matrix" == parentAttrKey && nodeList.Count < 6) {
                throw new IOException(
                    $"Matrix does not have enough coordinates, only has: {nodeList.Count}"
                );
            }
        }
        for (int i = 0; i < nodeList.Count; i++) {
            var node = nodeList.Item(i);
            if (node is XmlElement) {
                var child = (XmlElement)node;
                var childAttrKey = child.GetAttribute("KEY");
                var childAttrVal = child.GetAttribute("VAL");
                var childTagName = child.Name;
                LOG.LogDebug(
                    "{ParentAttrKey} => reading child: {ChildTagName} with key: {ChildAttrKey}",
                    parentAttrKey,
                    childTagName,
                    childAttrKey
                );
                if (childTagName == null) {
                    LOG.LogWarning(
                        "{ParentAttrKey} => Not handling child element: null",
                        parentAttrKey
                    );
                    continue;
                }
                switch (childTagName.ToUpper()) {
                    case var __case_325_26_0 when object.Equals(__case_325_26_0, "INT"):
                    case var __case_326_26_0 when object.Equals(__case_326_26_0, "FIXED"):
                        LOG.LogDebug(
                            "{ParentAttrKey} value({I}): {ChildAttrVal}",
                            parentAttrKey,
                            i,
                            childAttrVal
                        );
                        array.Add(COSNumber.Get(childAttrVal));
                        break;
                    case var __case_330_26_0 when object.Equals(__case_330_26_0, "NAME"):
                        LOG.LogDebug(
                            "{ParentAttrKey} value({I}): {ChildAttrVal}",
                            parentAttrKey,
                            i,
                            childAttrVal
                        );
                        array.Add(COSName.GetPDFName(childAttrVal));
                        break;
                    case var __case_334_26_0 when object.Equals(__case_334_26_0, "BOOL"):
                        LOG.LogDebug(
                            "{ParentAttrKey} value({I}): {ChildAttrVal}",
                            parentAttrKey,
                            i,
                            childAttrVal
                        );
                        array.Add(COSBoolean.GetBoolean(JavaCompat.ParseBoolean(childAttrVal)));
                        break;
                    case var __case_338_26_0 when object.Equals(__case_338_26_0, "DICT"):
                        LOG.LogDebug(
                            "{ParentAttrKey} value({I}): {ChildAttrVal}",
                            parentAttrKey,
                            i,
                            childAttrVal
                        );
                        array.Add(ParseDictElement(child));
                        break;
                    case var __case_342_26_0 when object.Equals(__case_342_26_0, "STREAM"):
                        LOG.LogDebug(
                            "{ParentAttrKey} value({I}): {ChildAttrVal}",
                            parentAttrKey,
                            i,
                            childAttrVal
                        );
                        array.Add(ParseStreamElement(child));
                        break;
                    case var __case_346_26_0 when object.Equals(__case_346_26_0, "ARRAY"):
                        LOG.LogDebug(
                            "{ParentAttrKey} value({I}): {ChildAttrVal}",
                            parentAttrKey,
                            i,
                            childAttrVal
                        );
                        array.Add(ParseArrayElement(child));
                        break;
                    default:
                        LOG.LogWarning(
                            "{ParentAttrKey} => Not handling child element: {ChildTagName}",
                            parentAttrKey,
                            childTagName
                        );
                        break;
                }
            }
        }
        return array;
    }

    COSDictionary ParseDictElement(XmlElement dictEl) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        LOG.LogDebug("Parse {Attribute} Dictionary", dictEl.GetAttribute("KEY"));
        var dict = new COSDictionary();
        var nodeList = dictEl.ChildNodes;
        var parentAttrKey = dictEl.GetAttribute("KEY");
        for (int i = 0; i < nodeList.Count; i++) {
            var node = nodeList.Item(i);
            if (node is XmlElement) {
                var child = (XmlElement)node;
                var childAttrKey = child.GetAttribute("KEY");
                var childAttrVal = child.GetAttribute("VAL");
                var childTagName = child.Name;
                if (childTagName == null) {
                    LOG.LogWarning(
                        "{ParentAttrKey} => NOT handling child element: null",
                        parentAttrKey
                    );
                    continue;
                }
                switch (childTagName) {
                    case var __case_385_26_0 when object.Equals(__case_385_26_0, "DICT"):
                        LOG.LogDebug(
                            "{ParentAttrKey} => Handling DICT element with key: {ChildAttrKey}",
                            parentAttrKey,
                            childAttrKey
                        );
                        dict.SetItem(COSName.GetPDFName(childAttrKey), ParseDictElement(child));
                        LOG.LogDebug(
                            "{ParentAttrKey} => Set {ChildAttrKey}",
                            parentAttrKey,
                            childAttrKey
                        );
                        break;
                    case var __case_390_26_0 when object.Equals(__case_390_26_0, "STREAM"):
                        LOG.LogDebug(
                            "{ParentAttrKey} => Handling STREAM element with key: {ChildAttrKey}",
                            parentAttrKey,
                            childAttrKey
                        );
                        dict.SetItem(COSName.GetPDFName(childAttrKey), ParseStreamElement(child));
                        break;
                    case var __case_394_26_0 when object.Equals(__case_394_26_0, "NAME"):
                        LOG.LogDebug(
                            "{ParentAttrKey} => Handling NAME element with key: {ChildAttrKey}",
                            parentAttrKey,
                            childAttrKey
                        );
                        dict.SetName(COSName.GetPDFName(childAttrKey), childAttrVal);
                        LOG.LogDebug(
                            "{ParentAttrKey} => Set {ChildAttrKey}: {ChildAttrVal}",
                            parentAttrKey,
                            childAttrKey,
                            childAttrVal
                        );
                        break;
                    case var __case_399_26_0 when object.Equals(__case_399_26_0, "INT"):
                        dict.SetInt(
                            COSName.GetPDFName(childAttrKey),
                            JavaCompat.ParseInt(childAttrVal, 10)
                        );
                        LOG.LogDebug(
                            "{ParentAttrKey} => Set {ChildAttrKey}: {ChildAttrVal}",
                            parentAttrKey,
                            childAttrKey,
                            childAttrVal
                        );
                        break;
                    case var __case_403_26_0 when object.Equals(__case_403_26_0, "FIXED"):
                        dict.SetFloat(
                            COSName.GetPDFName(childAttrKey),
                            JavaCompat.ParseFloat(childAttrVal)
                        );
                        LOG.LogDebug(
                            "{ParentAttrKey} => Set {ChildAttrKey}: {ChildAttrVal}",
                            parentAttrKey,
                            childAttrKey,
                            childAttrVal
                        );
                        break;
                    case var __case_407_26_0 when object.Equals(__case_407_26_0, "BOOL"):
                        dict.SetBoolean(
                            COSName.GetPDFName(childAttrKey),
                            JavaCompat.ParseBoolean(childAttrVal)
                        );
                        LOG.LogDebug(
                            "{ParentAttrKey} => Set {ChildAttrVal}",
                            parentAttrKey,
                            childAttrVal
                        );
                        break;
                    case var __case_411_26_0 when object.Equals(__case_411_26_0, "ARRAY"):
                        dict.SetItem(COSName.GetPDFName(childAttrKey), ParseArrayElement(child));
                        LOG.LogDebug(
                            "{ParentAttrKey} => Set {ChildAttrKey}",
                            parentAttrKey,
                            childAttrKey
                        );
                        break;
                    default:
                        LOG.LogWarning(
                            "{ParentAttrKey} => NOT handling child element: {ChildTagName}",
                            parentAttrKey,
                            childTagName
                        );
                        break;
                }
            }
        }
        return dict;
    }
}
