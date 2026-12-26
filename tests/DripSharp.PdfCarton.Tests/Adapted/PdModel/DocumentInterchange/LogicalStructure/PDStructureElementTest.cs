// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.TaggedPdf;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

public class PDStructureElementTest {
    static readonly JavaFile TARGETPDFDIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/pdfs"));

    internal virtual void TestPDFBox4197() {
        ISet<Revisions<PDAttributeObject>> attributeSet = new HashSet<Revisions<PDAttributeObject>>();
        ISet<string> classSet = new HashSet<string>();
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "PDFBOX-4197.pdf"))
        )) {
            var structureTreeRoot = doc.DocumentCatalog.StructureTreeRoot;
            CheckElement(structureTreeRoot.K, attributeSet, structureTreeRoot.ClassMap, classSet);
        }
        JavaAssertions.Equal(117, attributeSet.Count, null);
        var cnt = JavaCompat.UnboxObject<int>(
            Enumerable.Aggregate(
                JavaCompat.Map(JavaCompat.Stream(attributeSet), (value0) => value0.Count),
                0,
                JavaCompat.SumInt
            )
        );
        JavaAssertions.Equal(111, cnt, null);
        JavaAssertions.Equal(0, classSet.Count, null);
    }

    internal virtual void TestClassMap() {
        ISet<Revisions<PDAttributeObject>> attributeSet = new HashSet<Revisions<PDAttributeObject>>();
        ISet<string> classSet = new HashSet<string>();
        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(PDStructureElementTest),
                    Support.TestPath("pdfbox", "PDFBOX-2725-878725.pdf")
                )
            )
        )) {
            var structureTreeRoot = doc.DocumentCatalog.StructureTreeRoot;
            CheckElement(structureTreeRoot.K, attributeSet, structureTreeRoot.ClassMap, classSet);
        }
        foreach (var r in attributeSet) {
            if (r.Count >= 2) {
                var obj0 = (PDTableAttributeObject)r.GetObject(0);
                JavaAssertions.Equal("Table", obj0.Owner, null);
                JavaAssertions.Equal(2, obj0.ColSpan, null);
                var obj1 = (PDLayoutAttributeObject)r.GetObject(1);
                JavaAssertions.Equal("Layout", obj1.Owner, null);
                JavaAssertions.True(
                    JavaCompat.UnboxObject<float>((float?)obj1.Width) == 166.375F
                        || JavaCompat.UnboxObject<float>((float?)obj1.Width) == 246.75F,
                    null
                );
                JavaAssertions.True(
                    JavaCompat.UnboxObject<float>((float?)obj1.Height) == 14.0F
                        || JavaCompat.UnboxObject<float>((float?)obj1.Height) == 17.0F,
                    null
                );
                JavaAssertions.Equal("Start", obj1.InlineAlign, null);
                JavaAssertions.True(
                    "After" == obj1.BlockAlign || "Before" == obj1.BlockAlign,
                    null
                );
                JavaAssertions.Equal(0, r.GetRevisionNumber(0), null);
                JavaAssertions.Equal(0, r.GetRevisionNumber(1), null);
            }
        }
        JavaAssertions.Equal(72, attributeSet.Count, null);
        var cnt = JavaCompat.UnboxObject<int>(
            Enumerable.Aggregate(
                JavaCompat.Map(JavaCompat.Stream(attributeSet), (value0) => value0.Count),
                0,
                JavaCompat.SumInt
            )
        );
        JavaAssertions.Equal(45, cnt, null);
        JavaAssertions.Equal(10, classSet.Count, null);
    }

    void CheckElement(
        COSBase @base,
        ISet<Revisions<PDAttributeObject>> attributeSet,
        IDictionary<string, object> classMap,
        ISet<string> classSet
    ) {
        if (@base is COSArray) {
            foreach (var __foreachValue_base2 in (COSArray)@base) {
                var base2 = __foreachValue_base2;
                {
                    if (base2 is COSObject) {
                        base2 = ((COSObject)base2).GetObject();
                    }
                    CheckElement(base2, attributeSet, classMap, classSet);
                }
            }
        } else {
            if (@base is COSDictionary) {
                var kdict = (COSDictionary)@base;
                if (kdict.ContainsKey(COSName.Pg)) {
                    var structureElement = new PDStructureElement(kdict);
                    var attributes = structureElement.Attributes;
                    attributeSet.Add(attributes);
                    var classNames = structureElement.ClassNames;
                    if (kdict.ContainsKey(COSName.C) && !kdict.ContainsKey(COSName.A)) {
                        for (int i = 0; i < classNames.Count; ++i) {
                            var className = classNames.GetObject(i);
                            classSet.Add(className);
                            JavaAssertions.True(
                                JavaCompat.MapContainsKey(classMap, className),
                                Support.TestPath(
                                    "pdfbox",
                                    $"'{className}' not in ClassMap {JavaCompat.StringValueOf(classMap)}"
                                )
                            );
                        }
                    }
                }
                if (kdict.ContainsKey(COSName.K)) {
                    CheckElement(
                        kdict.GetDictionaryObject(COSName.K),
                        attributeSet,
                        classMap,
                        classSet
                    );
                }
            }
        }
    }

    internal virtual void TestSimple() {
        var structureElement = new PDStructureElement("S", (PDStructureNode)null);
        JavaAssertions.Equal(PDStructureElement.TypeValue, structureElement.Type, null);
        JavaAssertions.Equal("S", structureElement.StructureType, null);
        JavaAssertions.Null(structureElement.Parent, null);
        structureElement.StructureType = "T";
        JavaAssertions.Equal("T", structureElement.StructureType, null);
        structureElement.ElementIdentifier = "Ident";
        JavaAssertions.Equal("Ident", structureElement.ElementIdentifier, null);
        structureElement.RevisionNumber = 33;
        JavaAssertions.Equal(33, structureElement.RevisionNumber, null);
        structureElement.IncrementRevisionNumber();
        JavaAssertions.Equal(34, structureElement.RevisionNumber, null);
        JavaAssertions.Throws<ArgumentException>(() => structureElement.RevisionNumber = -1, null);
        structureElement.Title = "Title";
        JavaAssertions.Equal("Title", structureElement.Title, null);
        structureElement.Language = "Klingon";
        JavaAssertions.Equal("Klingon", structureElement.Language, null);
        structureElement.AlternateDescription = "Alto";
        JavaAssertions.Equal("Alto", structureElement.AlternateDescription, null);
        structureElement.ActualText = "Actual";
        JavaAssertions.Equal("Actual", structureElement.ActualText, null);
        structureElement.ExpandedForm = "ExpF";
        JavaAssertions.Equal("ExpF", structureElement.ExpandedForm, null);
        JavaAssertions.Throws<ArgumentException>(() => structureElement.AppendKid(-1), null);
        structureElement.AppendKid(0);
        var mcr1 = new PDMarkedContentReference();
        mcr1.MCID = 1;
        structureElement.AppendKid(mcr1);
        var mcr2 = new PDMarkedContentReference();
        mcr2.MCID = 2;
        var mc2 = PDMarkedContent.Create(COSName.S, mcr2.COSObject);
        structureElement.AppendKid(mc2);
        var mcrSubZero = new PDMarkedContentReference();
        JavaAssertions.Throws<ArgumentException>(() => mcrSubZero.MCID = -1, null);
        mcrSubZero.COSObject.SetInt(COSName.Mcid, -1);
        var mcSubZero = PDMarkedContent.Create(COSName.S, mcrSubZero.COSObject);
        JavaAssertions.Throws<ArgumentException>(() => structureElement.AppendKid(mcSubZero), null);
        var kids = structureElement.Kids;
        JavaAssertions.Equal(3, kids.Count, null);
        JavaAssertions.Equal(0, kids[0], null);
        mcr1 = (PDMarkedContentReference)kids[1];
        JavaAssertions.Equal(
            PDMarkedContentReference.Type,
            mcr1.COSObject.GetNameAsString(COSName.Type),
            null
        );
        JavaAssertions.Equal(1, mcr1.MCID, null);
        JavaAssertions.Equal(2, kids[2], null);
    }

    [Xunit.Fact]
    public void __Upstream_3554240374_22f98ff64d8f6664() {
        try {
            TestClassMap();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724574598_d58589e1cb65d3dd() {
        try {
            TestPDFBox4197();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3864931556_0f9f217cdc6a970f() {
        try {
            TestSimple();
        } finally { }
    }
}
