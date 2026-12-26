// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/taggedpdf/StandardStructureTypes.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.TaggedPdf;

public class StandardStructureTypes {
    static readonly ILogger LOG;

    public const string Document = "Document";

    public const string Part = "Part";

    public const string Art = "Art";

    public const string Sect = "Sect";

    public const string Div = "Div";

    public const string BlockQuote = "BlockQuote";

    public const string Caption = "Caption";

    public const string Toc = "TOC";

    public const string Toci = "TOCI";

    public const string Index = "Index";

    public const string NonStruct = "NonStruct";

    public const string Private = "Private";

    public const string P = "P";

    public const string H = "H";

    public const string H1 = "H1";

    public const string H2 = "H2";

    public const string H3 = "H3";

    public const string H4 = "H4";

    public const string H5 = "H5";

    public const string H6 = "H6";

    public const string L = "L";

    public const string Li = "LI";

    public const string Lbl = "Lbl";

    public const string LBody = "LBody";

    public const string Table = "Table";

    public const string Tr = "TR";

    public const string Th = "TH";

    public const string Td = "TD";

    public const string THead = "THead";

    public const string TBody = "TBody";

    public const string TFoot = "TFoot";

    public const string Span = "Span";

    public const string Quote = "Quote";

    public const string Note = "Note";

    public const string Reference = "Reference";

    public const string BibEntry = "BibEntry";

    public const string Code = "Code";

    public const string Link = "Link";

    public const string Annot = "Annot";

    public const string Ruby = "Ruby";

    public const string Rb = "RB";

    public const string Rt = "RT";

    public const string Rp = "RP";

    public const string Warichu = "Warichu";

    public const string Wt = "WT";

    public const string Wp = "WP";

    public const string Figure = "Figure";

    public const string Formula = "Formula";

    public const string Form = "Form";

    public static readonly IList<string> Types;

    static StandardStructureTypes() {
        LOG = PdfCartonLogger.For(typeof(StandardStructureTypes));
        Types = new List<string>();
        {
            var fields = typeof(StandardStructureTypes).GetFields();
            foreach (var field in fields) {
                if (JavaCompat.ReflectionModifierIsFinal(JavaCompat.ReflectionFieldModifiers(field))) {
                    try {
                        Types.Add(JavaCompat.StringValueOf(field.GetValue((object)null)));
                    } catch (Exception e) when (e is ArgumentException or MemberAccessException) {
                        LOG.LogError(e, "{E}", e);
                    }
                }
            }
            JavaCompat.SortList(Types);
        }
    }

    StandardStructureTypes() { }
}
