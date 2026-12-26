// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Common;

public class TestPDNumberTreeNode {
    PDNumberTreeNode node1 = null;

    PDNumberTreeNode node2 = null;

    PDNumberTreeNode node4 = null;

    PDNumberTreeNode node5 = null;

    PDNumberTreeNode node24 = null;

    public class PDTest : ICOSObjectable {
        internal readonly int value = default;

        public PDTest(int value) {
            this.value = value;
        }

        public PDTest(COSInteger cosInt) {
            this.value = cosInt.IntValue;
        }

        public virtual COSInteger COSObject => COSInteger.Get(this.value);

        public override int GetHashCode() {
            int prime = 31;
            int result = 1;
            result = prime * result + this.value;
            return result;
        }

        public override bool Equals(object obj) {
            if (this == obj) {
                return true;
            }
            if (obj == null) {
                return false;
            }
            if (((object)this).GetType() != obj.GetType()) {
                return false;
            }
            var other = (PDTest)obj;
            return this.value == other.value;
        }

        COSBase ICOSObjectable.COSObject => COSObject;
    }

    internal virtual void SetUp() {
        this.node5 = new PDNumberTreeNode(typeof(PDTest));
        IDictionary<int, PDTest> Numbers = new JavaTreeMap<int, PDTest>();
        Numbers[1] = new PDTest(89);
        Numbers[2] = new PDTest(13);
        Numbers[3] = new PDTest(95);
        Numbers[4] = new PDTest(51);
        Numbers[5] = new PDTest(18);
        Numbers[6] = new PDTest(33);
        Numbers[7] = new PDTest(85);
        this.node5.Numbers = JavaCompat.CastDictionary<int, ICOSObjectable>(Numbers);
        this.node24 = new PDNumberTreeNode(typeof(PDTest));
        Numbers = new JavaTreeMap<int, PDTest>();
        Numbers[8] = new PDTest(54);
        Numbers[9] = new PDTest(70);
        Numbers[10] = new PDTest(39);
        Numbers[11] = new PDTest(30);
        Numbers[12] = new PDTest(40);
        this.node24.Numbers = JavaCompat.CastDictionary<int, ICOSObjectable>(Numbers);
        this.node2 = new PDNumberTreeNode(typeof(PDTest));
        var kids = this.node2.Kids;
        if (kids == null) {
            kids = new COSArrayList<PDNumberTreeNode>();
        }
        kids.Add(this.node5);
        this.node2.SetKids(kids);
        this.node4 = new PDNumberTreeNode(typeof(PDTest));
        kids = this.node4.Kids;
        if (kids == null) {
            kids = new COSArrayList<PDNumberTreeNode>();
        }
        kids.Add(this.node24);
        this.node4.SetKids(kids);
        this.node1 = new PDNumberTreeNode(typeof(PDTest));
        kids = this.node1.Kids;
        if (kids == null) {
            kids = new COSArrayList<PDNumberTreeNode>();
        }
        kids.Add(this.node2);
        kids.Add(this.node4);
        this.node1.SetKids(kids);
    }

    internal virtual void TestGetValue() {
        JavaAssertions.Equal(new PDTest(51), this.node5.GetValue((int?)4), null);
        JavaAssertions.Equal(new PDTest(70), this.node1.GetValue((int?)9), null);
        this.node1.SetKids((IList<PDNumberTreeNode>)null);
        this.node1.Numbers = JavaCompat.CastDictionary<int, ICOSObjectable>(null);
        JavaAssertions.Null(this.node1.GetValue((int?)0), null);
    }

    internal virtual void TestUpperLimit() {
        JavaAssertions.Equal(7, (int)this.node5.UpperLimit, null);
        JavaAssertions.Equal(7, (int)this.node2.UpperLimit, null);
        JavaAssertions.Equal(12, (int)this.node24.UpperLimit, null);
        JavaAssertions.Equal(12, (int)this.node4.UpperLimit, null);
        JavaAssertions.Equal(12, (int)this.node1.UpperLimit, null);
        this.node24.Numbers = JavaCompat.CastDictionary<int, ICOSObjectable>(
            JavaCompat.NewJavaDictionary<int, ICOSObjectable>()
        );
        JavaAssertions.Null(this.node24.UpperLimit, null);
        this.node5.Numbers = JavaCompat.CastDictionary<int, ICOSObjectable>(null);
        JavaAssertions.Null(this.node5.UpperLimit, null);
        this.node1.SetKids((IList<PDNumberTreeNode>)null);
        JavaAssertions.Null(this.node1.UpperLimit, null);
    }

    internal virtual void TestLowerLimit() {
        JavaAssertions.Equal(1, (int)this.node5.LowerLimit, null);
        JavaAssertions.Equal(1, (int)this.node2.LowerLimit, null);
        JavaAssertions.Equal(8, (int)this.node24.LowerLimit, null);
        JavaAssertions.Equal(8, (int)this.node4.LowerLimit, null);
        JavaAssertions.Equal(1, (int)this.node1.LowerLimit, null);
        this.node24.Numbers = JavaCompat.CastDictionary<int, ICOSObjectable>(
            JavaCompat.NewJavaDictionary<int, ICOSObjectable>()
        );
        JavaAssertions.Null(this.node24.LowerLimit, null);
        this.node5.Numbers = JavaCompat.CastDictionary<int, ICOSObjectable>(null);
        JavaAssertions.Null(this.node5.LowerLimit, null);
        this.node1.SetKids((IList<PDNumberTreeNode>)null);
        JavaAssertions.Null(this.node1.LowerLimit, null);
    }

    [Xunit.Fact]
    public void __Upstream_0534654573_cd50d5c4dc5d4bf7() {
        SetUp();
        try {
            TestGetValue();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2642606956_a58d9e5bdc4272cf() {
        SetUp();
        try {
            TestLowerLimit();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4046727787_727a88e050544ed2() {
        SetUp();
        try {
            TestUpperLimit();
        } finally { }
    }
}
