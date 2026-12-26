// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdfParser;

public class TestPDFParser {
    static readonly JavaFile TARGETPDFDIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/pdfs"));

    internal virtual void TestPDFParserMissingCatalog() {
        JavaAssertions.DoesNotThrow(
            () => Loader
                .LoadPDF(
                    JavaCompat.NewJavaFile(
                        Support.ResourceUri(
                            typeof(TestPDFParser),
                            Support.TestPath("pdfbox", "MissingCatalog.pdf")
                        )
                    )
                )
                .Dispose(),
            null
        );
    }

    internal virtual void TestPDFBox3208() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3208-L33MUTT2SVCWGCS6UIYL5TH3PNPXHIS6.pdf")
            )
        )) {
            var di = doc.DocumentInformation;
            JavaAssertions.Equal("Liquent Enterprise Services", di.Author, null);
            JavaAssertions.Equal("Liquent services server", di.Creator, null);
            JavaAssertions.Equal("Amyuni PDF Converter version 4.0.0.9", di.Producer, null);
            JavaAssertions.Equal("", di.Keywords, null);
            JavaAssertions.Equal("", di.Subject, null);
            JavaAssertions.Equal(
                "892B77DE781B4E71A1BEFB81A51A5ABC_20140326022424.docx",
                di.Title,
                null
            );
            JavaAssertions.Equal(
                DateConverter.ToCalendar(Support.TestPath("pdfbox", "D:20140326142505-02'00'")),
                di.CreationDate,
                null
            );
            JavaAssertions.Equal(
                DateConverter.ToCalendar("20140326172513Z"),
                di.ModificationDate,
                null
            );
        }
    }

    internal virtual void TestPDFBox3940() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3940-079977.pdf")
            )
        )) {
            var di = doc.DocumentInformation;
            JavaAssertions.Equal("Unknown", di.Author, null);
            JavaAssertions.Equal("C:REGULA~1IREGSFR_EQ_EM.WP", di.Creator, null);
            JavaAssertions.Equal("Acrobat PDFWriter 3.02 for Windows", di.Producer, null);
            JavaAssertions.Equal("", di.Keywords, null);
            JavaAssertions.Equal("", di.Subject, null);
            JavaAssertions.Equal("C:REGULA~1IREGSFR_EQ_EM.PDF", di.Title, null);
            JavaAssertions.Equal(
                DateConverter.ToCalendar(
                    Support.TestPath("pdfbox", "Tuesday, July 28, 1998 4:00:09 PM")
                ),
                di.CreationDate,
                null
            );
        }
    }

    internal virtual void TestPDFBox3783() {
        JavaAssertions.DoesNotThrow(
            () => {
                Loader
                    .LoadPDF(
                        JavaCompat.NewJavaFile(
                            TARGETPDFDIR,
                            Support.TestPath(
                                "pdfbox",
                                "PDFBOX-3783-72GLBIGUC6LB46ELZFBARRJTLN4RBSQM.pdf"
                            )
                        )
                    )
                    .Dispose();
            },
            null
        );
    }

    internal virtual void TestPDFBox3785() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3785-202097.pdf")
            )
        )) {
            JavaAssertions.Equal(11, doc.NumberOfPages, null);
        }
    }

    internal virtual void TestPDFBox3947() {
        JavaAssertions.DoesNotThrow(
            () => {
                Loader
                    .LoadPDF(
                        JavaCompat.NewJavaFile(
                            TARGETPDFDIR,
                            Support.TestPath("pdfbox", "PDFBOX-3947-670064.pdf")
                        )
                    )
                    .Dispose();
            },
            null
        );
    }

    internal virtual void TestPDFBox3948() {
        JavaAssertions.DoesNotThrow(
            () => {
                Loader
                    .LoadPDF(
                        JavaCompat.NewJavaFile(
                            TARGETPDFDIR,
                            Support.TestPath(
                                "pdfbox",
                                "PDFBOX-3948-EUWO6SQS5TM4VGOMRD3FLXZHU35V2CP2.pdf"
                            )
                        )
                    )
                    .Dispose();
            },
            null
        );
    }

    internal virtual void TestPDFBox3949() {
        JavaAssertions.DoesNotThrow(
            () => {
                Loader
                    .LoadPDF(
                        JavaCompat.NewJavaFile(
                            TARGETPDFDIR,
                            Support.TestPath(
                                "pdfbox",
                                "PDFBOX-3949-MKFYUGZWS3OPXLLVU2Z4LWCTVA5WNOGF.pdf"
                            )
                        )
                    )
                    .Dispose();
            },
            null
        );
    }

    internal virtual void TestPDFBox3950() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3950-23EGDHXSBBYQLKYOKGZUOVYVNE675PRD.pdf")
            )
        )) {
            JavaAssertions.Equal(4, doc.NumberOfPages, null);
            var renderer = new PDFRenderer(doc);
            for (int i = 0; i < doc.NumberOfPages; ++i) {
                try {
                    renderer.RenderImage(i);
                } catch (IOException ex) {
                    if (i == 3 && ex.Message == "Missing descendant font array") {
                        continue;
                    }
                    throw;
                }
            }
        }
    }

    internal virtual void TestPDFBox3951() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3951-FIHUZWDDL2VGPOE34N6YHWSIGSH5LVGZ.pdf")
            )
        )) {
            JavaAssertions.Equal(143, doc.NumberOfPages, null);
        }
    }

    internal virtual void TestPDFBox3964() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3964-c687766d68ac766be3f02aaec5e0d713_2.pdf")
            )
        )) {
            JavaAssertions.Equal(10, doc.NumberOfPages, null);
        }
    }

    internal virtual void TestPDFBox3977() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3977-63NGFQRI44HQNPIPEJH5W2TBM6DJZWMI.pdf")
            )
        )) {
            var di = doc.DocumentInformation;
            JavaAssertions.Equal("QuarkXPress(tm) 6.52", di.Creator, null);
            JavaAssertions.Equal("Acrobat Distiller 7.0 pour Macintosh", di.Producer, null);
            JavaAssertions.Equal("Fich sal Fabr corr1 (Page 6)", di.Title, null);
            JavaAssertions.Equal(
                DateConverter.ToCalendar(Support.TestPath("pdfbox", "D:20070608151915+02'00'")),
                di.CreationDate,
                null
            );
            JavaAssertions.Equal(
                DateConverter.ToCalendar(Support.TestPath("pdfbox", "D:20080604152122+02'00'")),
                di.ModificationDate,
                null
            );
        }
    }

    internal virtual void TestParseGenko() {
        JavaAssertions.DoesNotThrow(
            () => {
                Loader
                    .LoadPDF(
                        JavaCompat.NewJavaFile(
                            TARGETPDFDIR,
                            Support.TestPath("pdfbox", "genko_oc_shiryo1.pdf")
                        )
                    )
                    .Dispose();
            },
            null
        );
    }

    internal virtual void TestPDFBox4338() {
        JavaAssertions.DoesNotThrow(
            () => {
                Loader
                    .LoadPDF(
                        JavaCompat.NewJavaFile(
                            TARGETPDFDIR,
                            Support.TestPath("pdfbox", "PDFBOX-4338.pdf")
                        )
                    )
                    .Dispose();
            },
            null
        );
    }

    internal virtual void TestPDFBox4339() {
        JavaAssertions.DoesNotThrow(
            () => {
                Loader
                    .LoadPDF(
                        JavaCompat.NewJavaFile(
                            TARGETPDFDIR,
                            Support.TestPath("pdfbox", "PDFBOX-4339.pdf")
                        )
                    )
                    .Dispose();
            },
            null
        );
    }

    internal virtual void TestPDFBox4153() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-4153-WXMDXCYRWFDCMOSFQJ5OAJIAFXYRZ5OA.pdf")
            )
        )) {
            var documentOutline = doc.DocumentCatalog.DocumentOutline;
            var firstChild = documentOutline.FirstChild;
            JavaAssertions.Equal("Main Menu", firstChild.Title, null);
        }
    }

    internal virtual void TestPDFBox4490() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "PDFBOX-4490.pdf"))
        )) {
            JavaAssertions.Equal(3, doc.NumberOfPages, null);
        }
    }

    internal virtual void TestPDFBox5025() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "PDFBOX-5025.pdf"))
        )) {
            JavaAssertions.Equal(1, doc.NumberOfPages, null);
            var font = doc.GetPage(0).Resources.GetFont(COSName.GetPDFName("F1"));
            var length1 = font.FontDescriptor.FontFile2.COSObject.GetInt(COSName.Length1);
            JavaAssertions.Equal(74191, length1, null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_1724545490_e7a8224e1ef92887() {
        try {
            TestPDFBox3208();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724550538_abc3d235e54442e8() {
        try {
            TestPDFBox3783();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724550540_6ed3936fc46a2fad() {
        try {
            TestPDFBox3785();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724552333_5782a9b77a740831() {
        try {
            TestPDFBox3940();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724552340_42a48091e28c3eed() {
        try {
            TestPDFBox3947();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724552341_ed63ece21d51c94a() {
        try {
            TestPDFBox3948();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724552342_cc7799c1f838a52f() {
        try {
            TestPDFBox3949();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724552364_cbc743cdda9cae87() {
        try {
            TestPDFBox3950();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724552365_893614b3bc1bbb45() {
        try {
            TestPDFBox3951();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724552399_d30ade97b01375c5() {
        try {
            TestPDFBox3964();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724552433_1e6dffdc6477d1d0() {
        try {
            TestPDFBox3977();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724574470_ce758dec5ba6bf5b() {
        try {
            TestPDFBox4153();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724576335_d5a09a7673608475() {
        try {
            TestPDFBox4338();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724576336_39bedf5db25e8994() {
        try {
            TestPDFBox4339();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724577474_fb370fef5e49a9ab() {
        try {
            TestPDFBox4490();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724603209_3a1f1e81c28e9146() {
        try {
            TestPDFBox5025();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2362941682_14c4eb6760824ea4() {
        try {
            TestPDFParserMissingCatalog();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0430229491_e3f03815fd055c44() {
        try {
            TestParseGenko();
        } finally { }
    }
}
