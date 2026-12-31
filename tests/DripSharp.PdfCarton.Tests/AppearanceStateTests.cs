// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.ExceptionServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Rendering;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>Annotations with many appearance states, of which only one is drawn.</summary>
public sealed class AppearanceStateTests {
    // Linear work takes about a second. Comparing each name with all before it takes longer than this.
    const int Seconds = 60;
    const int NameBits = 18;

    [Fact]
    public void StatesWithTheSameJavaHashAreDrawnInLinearTime() {
        var names = NamesWithOneHash();
        var pdf = Page(1, $"/AS/{names[^1]}", names.Select(name => $"/{name} 5 0 R"), RedForm);

        Within(() => {
            using var document = Loader.LoadPDF(pdf);
            Assert.Equal(SKColors.Red, Draw(document));
        });
    }

    // Check boxes and radio buttons look for the name of their state in all of them.
    [Fact]
    public void StatesWithTheSameJavaHashAreListedInLinearTime() {
        var names = NamesWithOneHash();
        var pdf = Page(1, $"/AS/{names[^1]}", names.Select(name => $"/{name} 5 0 R"), RedForm);

        Within(() => {
            using var document = Loader.LoadPDF(pdf);
            var annotation = Assert.Single(document.GetPage(0).Annotations);
            var states = annotation.Appearance.NormalAppearance.GetSubDictionary();
            Assert.Equal(names, states.Keys.Select(name => name.Value));
            Assert.All(names, name => Assert.True(states.ContainsKey(COSName.GetPDFName(name))));
            Assert.False(states.ContainsKey(COSName.Off));
        });
    }

    // Each annotation read all of the states that they share.
    [Fact]
    public void OnlyTheStateThatIsDrawnIsRead() {
        const int count = 100;
        var pdf = Page(
            20,
            "/AS/S7",
            Enumerable.Range(0, count).Select(i => $"/S{i} {5 + i} 0 R"),
            [.. Enumerable.Repeat(RedForm, count)]
        );
        using var document = Loader.LoadPDF(pdf);

        Assert.Equal(SKColors.Red, Draw(document));

        var states = document.GetPage(0).Annotations[0].Appearance.NormalAppearance.COSObject;
        var read = states
            .KeySet()
            .Where(name => Assert.IsType<COSObject>(states.GetItem(name)).IsDereferenced)
            .Select(name => name.Value);
        Assert.Equal(["S7"], read);
    }

    [Theory]
    [InlineData("/AS/On", true)]
    [InlineData("/AS/Off", false)]
    [InlineData("/AS/Missing", false)]
    [InlineData("/AS(On)", false)]
    [InlineData("", false)]
    public void AStateIsDrawnOnlyIfItIsAStream(string state, bool isDrawn) {
        using var document =
            Loader.LoadPDF(Page(1, state, ["/On 5 0 R", "/Off<</On 5 0 R>>"], RedForm));
        var annotation = Assert.Single(document.GetPage(0).Annotations);

        Assert.Equal(isDrawn, annotation.GetNormalAppearanceStream() != null);
        Assert.Equal(isDrawn ? SKColors.Red : SKColors.White, Draw(document));
    }

    static byte[] RedForm =>
        Stream("/Type/XObject/Subtype/Form/BBox[0 0 9 9]", Bytes("1 0 0 rg 0 0 9 9 re f"));

    // Any names of these pairs have the same Java hash.
    static string[] NamesWithOneHash() {
        string[] names = [
            .. Enumerable
                .Range(0, 1 << NameBits)
                .Select(number => string.Concat(
                    Enumerable
                        .Range(0, NameBits)
                        .Select(bit => (number >> bit & 1) == 0 ? "Aa" : "BB")
                )),
        ];
        Assert.Equal(
            COSName.GetPDFName(names[0]).GetHashCode(),
            COSName.GetPDFName(names[^1]).GetHashCode()
        );
        return names;
    }

    /// <summary>The annotations share their states, object 4. The forms are numbered from 5.</summary>
    static byte[] Page(
        int annotations,
        string state,
        IEnumerable<string> states,
        params byte[][] forms
    ) {
        var annotation = $"<</Type/Annot/Subtype/Stamp/Rect[0 0 9 9]{state}/AP<</N 4 0 R>>>>";
        var all = string.Concat(Enumerable.Repeat(annotation, annotations));
        return Pdf(
            $"/MediaBox[0 0 9 9]/Annots[{all}]",
            "[]",
            [Bytes($"<<{string.Concat(states)}>>"), .. forms]
        );
    }

    static SKColor Draw(PDDocument document) {
        var image = new PDFRenderer(document).RenderImage(0);
        return image.GetPixel(4, 4);
    }

    /// <summary>Fails if the action takes longer. It may never end, so its thread is left behind.</summary>
    static void Within(Action action) {
        ExceptionDispatchInfo? error = null;
        var thread = new Thread(() => {
            try {
                action();
            } catch (Exception exception) {
                error = ExceptionDispatchInfo.Capture(exception);
            }
        }) {
            IsBackground = true,
        };
        thread.Start();
        Assert.True(
            thread.Join(TimeSpan.FromSeconds(Seconds)),
            $"Still running after {Seconds} seconds."
        );
        error?.Throw();
    }
}
