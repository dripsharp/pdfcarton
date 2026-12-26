// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel;

public class TestPDPageTransitions {
    internal virtual void ReadTransitions() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath(
                        "pdfbox",
                        "/org/apache/pdfbox/pdmodel/interactive/pagenavigation/transitions_test.pdf"
                    )
                )
            )
        )) {
            var firstTransition = doc.Pages.Get(0).Transition;
            JavaAssertions.Equal(
                JavaCompat.EnumName(PDTransitionStyle.Glitter),
                firstTransition.Style,
                null
            );
            JavaAssertions.Equal((float)2, firstTransition.Duration, null, (float)0);
            JavaAssertions.Equal(
                PDTransitionDirection.TopLeftToBottomRight.COSBase,
                firstTransition.Direction,
                null
            );
        }
    }

    internal virtual void SaveAndReadTransitions() {
        var baos = new JavaByteArrayOutputStream();
        using (var document = new PDDocument()) {
            var page = new PDPage();
            document.AddPage(page);
            var transition = new PDTransition(PDTransitionStyle.Fly);
            transition.SetDirection(PDTransitionDirection.None);
            transition.FlyScale = 0.5F;
            page.SetTransition(transition, 2);
            document.Save(baos);
        }

        using (var doc = Loader.LoadPDF(baos.ToArray())) {
            var page = doc.Pages.Get(0);
            var loadedTransition = page.Transition;
            JavaAssertions.Equal(
                JavaCompat.EnumName(PDTransitionStyle.Fly),
                loadedTransition.Style,
                null
            );
            JavaAssertions.Equal((float)2, page.COSObject.GetFloat(COSName.Dur), null, (float)0);
            JavaAssertions.Equal(
                PDTransitionDirection.None.COSBase,
                loadedTransition.Direction,
                null
            );
        }
    }

    [Xunit.Fact]
    public void __Upstream_4074492488_a6edddd81a220e22() {
        try {
            ReadTransitions();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2202681294_bb094c1b29fe5af9() {
        try {
            SaveAndReadTransitions();
        } finally { }
    }
}
