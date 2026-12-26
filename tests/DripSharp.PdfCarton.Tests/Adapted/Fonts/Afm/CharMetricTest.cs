// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Afm;

public class CharMetricTest {
    internal virtual void TestCharMetricSimpleValues() {
        var charMetric = new CharMetric();
        charMetric.CharacterCode = 0;
        charMetric.Name = "name";
        charMetric.Wx = 10.0F;
        charMetric.W0x = 20.0F;
        charMetric.W1x = 30.0F;
        charMetric.Wy = 40.0F;
        charMetric.W0y = 50.0F;
        charMetric.W1y = 60.0F;
        JavaAssertions.Equal(0, charMetric.CharacterCode, null);
        JavaAssertions.Equal("name", charMetric.Name, null);
        JavaAssertions.Equal(10.0F, charMetric.Wx, null, 0.0F);
        JavaAssertions.Equal(20.0F, charMetric.W0x, null, 0.0F);
        JavaAssertions.Equal(30.0F, charMetric.W1x, null, 0.0F);
        JavaAssertions.Equal(40.0F, charMetric.Wy, null, 0.0F);
        JavaAssertions.Equal(50.0F, charMetric.W0y, null, 0.0F);
        JavaAssertions.Equal(60.0F, charMetric.W1y, null, 0.0F);
    }

    internal virtual void TestCharMetricArrayValues() {
        var charMetric = new CharMetric();
        charMetric.W = new float[] { 10.0F, 20.0F };
        charMetric.W0 = new float[] { 30.0F, 40.0F };
        charMetric.W1 = new float[] { 50.0F, 60.0F };
        charMetric.Vv = new float[] { 70.0F, 80.0F };
        JavaAssertions.Equal(10.0F, charMetric.W[0], null, 0.0F);
        JavaAssertions.Equal(20.0F, charMetric.W[1], null, 0.0F);
        JavaAssertions.Equal(30.0F, charMetric.W0[0], null, 0.0F);
        JavaAssertions.Equal(40.0F, charMetric.W0[1], null, 0.0F);
        JavaAssertions.Equal(50.0F, charMetric.W1[0], null, 0.0F);
        JavaAssertions.Equal(60.0F, charMetric.W1[1], null, 0.0F);
        JavaAssertions.Equal(70.0F, charMetric.Vv[0], null, 0.0F);
        JavaAssertions.Equal(80.0F, charMetric.Vv[1], null, 0.0F);
    }

    internal virtual void TestCharMetricComplexValues() {
        var charMetric = new CharMetric();
        charMetric.BoundingBox = new BoundingBox(10, 20, 30, 40);
        JavaAssertions.Equal((float)10, charMetric.BoundingBox.LowerLeftX, null, (float)0);
        JavaAssertions.Equal((float)20, charMetric.BoundingBox.LowerLeftY, null, (float)0);
        JavaAssertions.Equal((float)30, charMetric.BoundingBox.UpperRightX, null, (float)0);
        JavaAssertions.Equal((float)40, charMetric.BoundingBox.UpperRightY, null, (float)0);
        JavaAssertions.Equal(0, charMetric.Ligatures.Count, null);
        var ligature = new Ligature("successor", "ligature");
        charMetric.AddLigature(ligature);
        var ligatures = charMetric.Ligatures;
        JavaAssertions.Equal(1, ligatures.Count, null);
        JavaAssertions.Equal("successor", ligatures[0].Successor, null);
        JavaAssertions.Throws<NotSupportedException>(
            () => JavaCompat.Add(ligatures, ligature),
            null
        );
    }

    [Xunit.Fact]
    public void __Upstream_3852490467_bf305022eacf506c() {
        try {
            TestCharMetricArrayValues();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1433635322_15a5afa63702ce07() {
        try {
            TestCharMetricComplexValues();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3340446828_43ad86195fa4915a() {
        try {
            TestCharMetricSimpleValues();
        } finally { }
    }
}
