// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdfParser;

public class TestPDFParser {
    static readonly JavaFile TARGETPDFDIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/pdfs"));

    [Fact]
    public void TestPDFParserMissingCatalog() {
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

    [Fact]
    public void TestPDFBox3208() {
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

    [Fact]
    public void TestPDFBox3940() {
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

    [Fact]
    public void TestPDFBox3783() {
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

    [Fact]
    public void TestPDFBox3785() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3785-202097.pdf")
            )
        )) {
            JavaAssertions.Equal(11, doc.NumberOfPages, null);
        }
    }

    [Fact]
    public void TestPDFBox3947() {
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

    [Fact]
    public void TestPDFBox3948() {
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

    [Fact]
    public void TestPDFBox3949() {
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

    [Fact]
    public void TestPDFBox3950() {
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

    [Fact]
    public void TestPDFBox3951() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3951-FIHUZWDDL2VGPOE34N6YHWSIGSH5LVGZ.pdf")
            )
        )) {
            JavaAssertions.Equal(143, doc.NumberOfPages, null);
        }
    }

    [Fact]
    public void TestPDFBox3964() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3964-c687766d68ac766be3f02aaec5e0d713_2.pdf")
            )
        )) {
            JavaAssertions.Equal(10, doc.NumberOfPages, null);
        }
    }

    [Fact]
    public void TestPDFBox3977() {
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

    [Fact]
    public void TestParseGenko() {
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

    [Fact]
    public void TestPDFBox4338() {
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

    [Fact]
    public void TestPDFBox4339() {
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

    [Fact]
    public void TestPDFBox4153() {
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

    [Fact]
    public void TestPDFBox4490() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "PDFBOX-4490.pdf"))
        )) {
            JavaAssertions.Equal(3, doc.NumberOfPages, null);
        }
    }

    [Fact]
    public void TestPDFBox5025() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "PDFBOX-5025.pdf"))
        )) {
            JavaAssertions.Equal(1, doc.NumberOfPages, null);
            var font = doc.GetPage(0).Resources.GetFont(COSName.GetPDFName("F1"));
            var length1 = font.FontDescriptor.FontFile2.COSObject.GetInt(COSName.Length1);
            JavaAssertions.Equal(74191, length1, null);
        }
    }
}
