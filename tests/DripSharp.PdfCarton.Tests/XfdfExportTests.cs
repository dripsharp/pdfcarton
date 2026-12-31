using System.Text;
using System.Xml;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;
using DripSharp.PdfCarton.PdModel.Fdf;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

// Java PDFBox writes field names and file names into XFDF without escaping them.
public sealed class XfdfExportTests {
    const string HostileName = "x\"><value>INJECTED</value></field><field name=\"admin";

    [Fact]
    public void AFieldNameFromAPdfCannotAddFields() {
        using var document = new PDDocument();
        document.AddPage(new PDPage());
        var form = new PDAcroForm(document);
        document.DocumentCatalog.AcroForm = form;
        var dictionary = new COSDictionary();
        dictionary.SetItem(COSName.Ft, COSName.GetPDFName("Tx"));
        dictionary.SetString(COSName.T, HostileName);
        dictionary.SetString(COSName.V, "real value");
        var fields = new COSArray();
        fields.Add(dictionary);
        form.COSObject.SetItem(COSName.Fields, fields);

        using var saved = new MemoryStream();
        document.Save(saved);
        using var loaded = Loader.LoadPDF(saved.ToArray());
        using var fdf = loaded.DocumentCatalog.AcroForm.ExportFDF();
        using var read = Read(Export(fdf));

        var field = Assert.Single(read.Catalog.FDF.Fields);
        Assert.Equal(HostileName, field.PartialFieldName);
        Assert.Equal("real value", field.Value);
    }

    [Theory]
    [InlineData(HostileName)]
    [InlineData("a & b &amp; 'c' <d>")]
    [InlineData("tab\tline\nreturn\rend")]
    [InlineData("\u00e6\u00f8\u00e5 \u65e5\u672c \U0001F600")]
    [InlineData("")]
    public void NamesAreReadBackAsTheyWere(string name) {
        using var fdf = new FDFDocument();
        var child = new FDFField { PartialFieldName = name, Value = "value " + name };
        var parent = new FDFField { PartialFieldName = name, Kids = new List<FDFField> { child } };
        fdf.Catalog.FDF.Fields = new List<FDFField> { parent };
        fdf.Catalog.FDF.File = new PDSimpleFileSpecification { File = name };
        var xfdf = Export(fdf);

        using var read = Read(xfdf);
        Assert.Equal(name, read.Catalog.FDF.File.File);
        var readParent = Assert.Single(read.Catalog.FDF.Fields);
        Assert.Equal(name, readParent.PartialFieldName);
        var readChild = Assert.Single(readParent.Kids);
        Assert.Equal(name, readChild.PartialFieldName);
        Assert.Equal("value " + name, readChild.Value);

        // Unlike LoadXFDF, this follows all rules of XML.
        var strict = new XmlDocument();
        using (var reader = XmlReader.Create(new StringReader(xfdf))) {
            strict.Load(reader);
        }
        Assert.Equal(name, Assert.Single(Elements(strict, "f")).GetAttribute("href"));
        Assert.Equal(
            new[] { name, name },
            Elements(strict, "field").Select(field => field.GetAttribute("name"))
        );
    }

    [Fact]
    public void AFieldOrFileWithoutANameIsWritten() {
        using var fdf = new FDFDocument();
        fdf.Catalog.FDF.Fields = new List<FDFField> { new() };
        fdf.Catalog.FDF.File = new PDComplexFileSpecification(new COSDictionary());
        var xfdf = Export(fdf);
        Assert.Contains("<f href=\"\" />", xfdf);
        Assert.Contains("<field name=\"\">", xfdf);
    }

    static IEnumerable<XmlElement> Elements(XmlDocument document, string name) =>
        document.GetElementsByTagName(name).Cast<XmlElement>();

    static string Export(FDFDocument fdf) {
        var writer = new StringWriter();
        fdf.SaveXFDF(writer);
        return writer.ToString();
    }

    static FDFDocument Read(string xfdf) =>
        Loader.LoadXFDF(new MemoryStream(Encoding.UTF8.GetBytes(xfdf)));
}
