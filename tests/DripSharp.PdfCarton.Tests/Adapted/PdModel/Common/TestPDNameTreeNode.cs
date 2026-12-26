// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Common;

public class TestPDNameTreeNode {
    PDNameTreeNode<COSInteger> node1 = null;

    PDNameTreeNode<COSInteger> node2 = null;

    PDNameTreeNode<COSInteger> node4 = null;

    PDNameTreeNode<COSInteger> node5 = null;

    PDNameTreeNode<COSInteger> node24 = null;

    internal virtual void SetUp() {
        this.node5 = new PDIntegerNameTreeNode();
        IDictionary<string, COSInteger> names = new JavaTreeMap<string, COSInteger>();
        names["Actinium"] = COSInteger.Get(89);
        names["Aluminum"] = COSInteger.Get(13);
        names["Americium"] = COSInteger.Get(95);
        names["Antimony"] = COSInteger.Get(51);
        names["Argon"] = COSInteger.Get(18);
        names["Arsenic"] = COSInteger.Get(33);
        names["Astatine"] = COSInteger.Get(85);
        this.node5.Names = names;
        this.node24 = new PDIntegerNameTreeNode();
        names = new JavaTreeMap<string, COSInteger>();
        names["Xenon"] = COSInteger.Get(54);
        names["Ytterbium"] = COSInteger.Get(70);
        names["Yttrium"] = COSInteger.Get(39);
        names["Zinc"] = COSInteger.Get(30);
        names["Zirconium"] = COSInteger.Get(40);
        this.node24.Names = names;
        this.node2 = new PDIntegerNameTreeNode();
        var kids = this.node2.Kids;
        if (kids == null) {
            kids = new COSArrayList<PDNameTreeNode<COSInteger>>();
        }
        kids.Add(this.node5);
        this.node2.SetKids(kids);
        this.node4 = new PDIntegerNameTreeNode();
        kids = this.node4.Kids;
        if (kids == null) {
            kids = new COSArrayList<PDNameTreeNode<COSInteger>>();
        }
        kids.Add(this.node24);
        this.node4.SetKids(kids);
        this.node1 = new PDIntegerNameTreeNode();
        kids = this.node1.Kids;
        if (kids == null) {
            kids = new COSArrayList<PDNameTreeNode<COSInteger>>();
        }
        kids.Add(this.node2);
        kids.Add(this.node4);
        this.node1.SetKids(kids);
    }

    internal virtual void TestUpperLimit() {
        JavaAssertions.Equal("Astatine", this.node5.UpperLimit, null);
        JavaAssertions.Equal("Astatine", this.node2.UpperLimit, null);
        JavaAssertions.Equal("Zirconium", this.node24.UpperLimit, null);
        JavaAssertions.Equal("Zirconium", this.node4.UpperLimit, null);
        JavaAssertions.Equal((object)null, this.node1.UpperLimit, null);
    }

    internal virtual void TestLowerLimit() {
        JavaAssertions.Equal("Actinium", this.node5.LowerLimit, null);
        JavaAssertions.Equal("Actinium", this.node2.LowerLimit, null);
        JavaAssertions.Equal("Xenon", this.node24.LowerLimit, null);
        JavaAssertions.Equal("Xenon", this.node4.LowerLimit, null);
        JavaAssertions.Equal((object)null, this.node1.LowerLimit, null);
    }

    [Xunit.Fact]
    public void __Upstream_2642606956_258420b60ecb9c3d() {
        SetUp();
        try {
            TestLowerLimit();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4046727787_1ec2cd4b630712f2() {
        SetUp();
        try {
            TestUpperLimit();
        } finally { }
    }
}
