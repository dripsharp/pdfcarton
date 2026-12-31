// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Fixup;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// A comb field with a border has a divider between any two characters of its /MaxLen, so that a file
/// of 600 bytes asks for as many as it likes.
/// </summary>
public sealed class CombFieldLimitTests : IDisposable {
    readonly SettingsTests.Messages messages = new();

    public CombFieldLimitTests() => PdfCartonSettings.LoggerFactory = messages;

    public void Dispose() {
        PdfCartonSettings.LoggerFactory = null;
        PdfCartonSettings.MaxDecodedStreamBytes = PdfCartonSettings.DefaultMaxDecodedStreamBytes;
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;
    }

    // It counts what is allocated, because the time depends on the machine. Without the limit, the
    // smaller number takes 1.3 GB, and the larger one 500 MB until the limit of bytes ends it.
    [Theory]
    [InlineData(1_600_000, "open")]
    [InlineData(1_600_000, "refresh")]
    [InlineData(1_600_000, "set")]
    [InlineData(2_000_000_000, "open")]
    [InlineData(2_000_000_000, "refresh")]
    [InlineData(2_000_000_000, "set")]
    public void AHugeNumberOfDividersIsNotDrawn(int maxLen, string during) {
        PdfCartonSettings.MaxPageTime = null;
        using (var warmUp = Loader.LoadPDF(Comb(5))) {
            Assert.False(warmUp.DocumentCatalog.AcroForm.NeedAppearances);
        }
        var pdf = Comb(maxLen, Old);
        Assert.InRange(pdf.Length, 1, 1_000);
        using var document = Loader.LoadPDF(pdf);
        var catalog = document.DocumentCatalog;

        var before = GC.GetAllocatedBytesForCurrentThread();
        PDAcroForm form;
        if (during == "open") {
            form = catalog.AcroForm;
            var warning = Assert.Single(messages.All, text => text.Contains("PdModel.Fixup"));
            Assert.Contains("MaxDecodedStreamBytes", warning);
        } else {
            form = catalog.GetAcroForm((IPDDocumentFixup)null!);
            var error = Assert.Throws<LimitExceededException>(() => {
                if (during == "refresh") {
                    form.RefreshAppearances();
                } else {
                    Field(form).SetValue("xyz");
                }
            });
            Assert.Contains($"The {maxLen - 1} dividers", error.Message);
            Assert.Contains("MaxDecodedStreamBytes", error.Message);
        }
        Assert.InRange(GC.GetAllocatedBytesForCurrentThread() - before, 0, 20_000_000);

        Assert.True(form.NeedAppearances);
        Assert.Equal("(old)", Appearance(form));
        if (during == "open") {
            Assert.Throws<LimitExceededException>(form.Flatten);
            Assert.Equal("(old)", Appearance(form));
        }
    }

    [Fact]
    public void TheSettingAllowsMoreDividers() {
        PdfCartonSettings.MaxDecodedStreamBytes = 35_000;
        using var document = Loader.LoadPDF(Comb(102));
        var form = document.DocumentCatalog.AcroForm;
        Assert.True(form.NeedAppearances);
        Assert.Null(Appearance(form));

        Field(form).MaxLen = 101;
        form.RefreshAppearances();
        Assert.Equal(100, Dividers(form));

        PdfCartonSettings.MaxDecodedStreamBytes = PdfCartonSettings.DefaultMaxDecodedStreamBytes;
        Field(form).MaxLen = 10_001;
        form.RefreshAppearances();
        Assert.Equal(10_000, Dividers(form));
    }

    // One less than the lowest number is the highest one.
    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-2)]
    [InlineData(0)]
    [InlineData(1)]
    public void AFieldWithoutTwoCharactersHasNoDividers(int maxLen) {
        using var document = Loader.LoadPDF(Comb(maxLen));
        var form = document.DocumentCatalog.AcroForm;
        Assert.False(form.NeedAppearances);
        Assert.Equal(0, Dividers(form));
        Assert.DoesNotContain(messages.All, text => text.Contains("PdModel.Fixup"));
    }

    [Fact]
    public void AnOrdinaryFieldLooksAsBefore() {
        using var document = Loader.LoadPDF(Comb(5));
        var form = document.DocumentCatalog.AcroForm;
        Assert.False(form.NeedAppearances);
        const string expected = "/DeviceGray CS\n0 SC\n0.5 0.5 99 19 re\ns\n"
            + "20 19 m\n20 0.5 l\n40 19 m\n40 0.5 l\n60 19 m\n60 0.5 l\n80 19 m\n80 0.5 l\ns\n"
            + "/Tx BMC\n\nq\n1 1 98 18 re\nW\nn\nBT\n/Helv 9 Tf\n7.498 6.769 Td\n(a) Tj\n"
            + "20 0 Td\n(b) Tj\n20.126 0 Td\n(c) Tj\nET\nQ\nEMC\n\n";
        Assert.Equal(expected, Appearance(form));
    }

    const string Old = "/AP<</N 5 0 R>>";

    static PDTextField Field(PDAcroForm form) =>
        Assert.IsType<PDTextField>(Assert.Single(form.Fields));

    static int Dividers(PDAcroForm form) =>
        Appearance(form)!.Split('\n').Count(line => line.EndsWith(" l"));

    static string? Appearance(PDAcroForm form) {
        var stream = Assert.Single(Field(form).Widgets).GetNormalAppearanceStream();
        if (stream == null) {
            return null;
        }
        using var reader = new StreamReader(stream.COSObject.CreateInputStream(), Encoding.Latin1);
        return reader.ReadToEnd();
    }

    static byte[] Comb(int maxLen, string entries = "") => HostileFileTests.Numbered([
        .. new[] {
            "<</Type/Catalog/Pages 2 0 R/AcroForm<</NeedAppearances true/Fields[4 0 R]/DA(/Helv 9 Tf)"
                + "/DR<</Font<</Helv<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>>>>>>>>>",
            "<</Type/Pages/Kids[3 0 R]/Count 1>>",
            "<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]/Annots[4 0 R]>>",
            $"<</Type/Annot/Subtype/Widget/P 3 0 R/T(f)/FT/Tx/V(abc)/Ff {1 << 24}/MaxLen {maxLen}"
                + $"/MK<</BC[0]>>/Rect[0 0 100 20]{entries}>>",
            "<</Type/XObject/Subtype/Form/BBox[0 0 100 20]/Length 5>>stream\n(old)\nendstream",
        }.Select(Encoding.Latin1.GetBytes),
    ]);
}
