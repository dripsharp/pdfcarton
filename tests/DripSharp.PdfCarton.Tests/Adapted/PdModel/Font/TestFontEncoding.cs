// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.PdfCarton.Text;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Font;

public class TestFontEncoding {
    internal virtual void TestAdd() {
        var codeForSpace = JavaCompat.UnboxObject<int>(
            JavaCompat.MapGetNullable(WinAnsiEncoding.Instance.NameToCodeMap, "space")
        );
        JavaAssertions.Equal(32, codeForSpace, null);
        codeForSpace = JavaCompat.UnboxObject<int>(
            JavaCompat.MapGetNullable(MacRomanEncoding.Instance.NameToCodeMap, "space")
        );
        JavaAssertions.Equal(32, codeForSpace, null);
    }

    internal virtual void TestOverwrite() {
        var dictEncodingDict = new COSDictionary();
        dictEncodingDict.SetItem(COSName.Type, COSName.Encoding);
        dictEncodingDict.SetItem(COSName.BaseEncoding, COSName.WinAnsiEncoding);
        var differences = new COSArray();
        differences.Add(COSInteger.Get(32));
        differences.Add(COSName.GetPDFName("a"));
        dictEncodingDict.SetItem(COSName.Differences, differences);
        var dictEncoding = new DictionaryEncoding(dictEncodingDict, false, (Encoding)null);
        JavaAssertions.Null(JavaCompat.MapGetNullable(dictEncoding.NameToCodeMap, "space"), null);
        JavaAssertions.Equal(
            32,
            JavaCompat.MapGetNullable(dictEncoding.NameToCodeMap, "a").Value,
            null
        );
    }

    internal virtual void TestPDFBox3884() {
        var doc = new PDDocument();
        var page = new PDPage();
        doc.AddPage(page);
        var cs = new PDPageContentStream(doc, page);
        cs.SetFont(new PDType1Font(Standard14Fonts.FontName.Helvetica), 20);
        cs.BeginText();
        cs.NewLineAtOffset(100, 700);
        cs.ShowText("~\u02DC");
        cs.EndText();
        cs.Dispose();
        var baos = new JavaByteArrayOutputStream();
        doc.Save(baos);
        doc.Dispose();
        doc = Loader.LoadPDF(baos.ToArray());
        var stripper = new PDFTextStripper();
        var text = stripper.GetText(doc);
        JavaAssertions.Equal("~\u02DC", JavaCompat.StringTrim(text), null);
        doc.Dispose();
    }

    [Xunit.Fact]
    public void __Upstream_0724998831_11c3cde8df2b8e54() {
        try {
            TestAdd();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2072108825_abae7362d8a260ae() {
        try {
            TestOverwrite();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724551500_50a82be69205bea4() {
        try {
            TestPDFBox3884();
        } finally { }
    }
}
