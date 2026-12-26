// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Fonts.Afm;

public class CharMetricTest {
  internal virtual void TestCharMetricSimpleValues() {
    global::DripSharp.PdfCarton.Fonts.Afm.CharMetric charMetric
      = new global::DripSharp.PdfCarton.Fonts.Afm.CharMetric();
    charMetric.CharacterCode = 0;
    charMetric.Name = global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox", "name");
    charMetric.Wx = 10.0F;
    charMetric.W0x = 20.0F;
    charMetric.W1x = 30.0F;
    charMetric.Wy = 40.0F;
    charMetric.W0y = 50.0F;
    charMetric.W1y = 60.0F;
    global::DripSharp.Testing.JavaAssertions.Equal(0, charMetric.CharacterCode, null);
    global::DripSharp.Testing.JavaAssertions.Equal("name", charMetric.Name, null);
    global::DripSharp.Testing.JavaAssertions.Equal(10.0F, charMetric.Wx, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(20.0F, charMetric.W0x, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(30.0F, charMetric.W1x, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(40.0F, charMetric.Wy, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(50.0F, charMetric.W0y, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(60.0F, charMetric.W1y, null, 0.0F);
  }

  internal virtual void TestCharMetricArrayValues() {
    global::DripSharp.PdfCarton.Fonts.Afm.CharMetric charMetric
      = new global::DripSharp.PdfCarton.Fonts.Afm.CharMetric();
    charMetric.W = new float[] { 10.0F, 20.0F };
    charMetric.W0 = new float[] { 30.0F, 40.0F };
    charMetric.W1 = new float[] { 50.0F, 60.0F };
    charMetric.Vv = new float[] { 70.0F, 80.0F };
    global::DripSharp.Testing.JavaAssertions.Equal(10.0F, charMetric.W[0], null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(20.0F, charMetric.W[1], null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(30.0F, charMetric.W0[0], null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(40.0F, charMetric.W0[1], null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(50.0F, charMetric.W1[0], null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(60.0F, charMetric.W1[1], null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(70.0F, charMetric.Vv[0], null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(80.0F, charMetric.Vv[1], null, 0.0F);
  }

  internal virtual void TestCharMetricComplexValues() {
    global::DripSharp.PdfCarton.Fonts.Afm.CharMetric charMetric
      = new global::DripSharp.PdfCarton.Fonts.Afm.CharMetric();
    charMetric.BoundingBox = new global::DripSharp.PdfCarton.Fonts.Util.BoundingBox((float)(10),
      (float)(20), (float)(30), (float)(40));
    global::DripSharp.Testing.JavaAssertions.Equal((float)(10),
      charMetric.BoundingBox.LowerLeftX, null, (float)(0));
    global::DripSharp.Testing.JavaAssertions.Equal((float)(20),
      charMetric.BoundingBox.LowerLeftY, null, (float)(0));
    global::DripSharp.Testing.JavaAssertions.Equal((float)(30),
      charMetric.BoundingBox.UpperRightX, null, (float)(0));
    global::DripSharp.Testing.JavaAssertions.Equal((float)(40),
      charMetric.BoundingBox.UpperRightY, null, (float)(0));
    global::DripSharp.Testing.JavaAssertions.Equal(0,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(charMetric.Ligatures), null);
    global::DripSharp.PdfCarton.Fonts.Afm.Ligature ligature
      = new global::DripSharp.PdfCarton.Fonts.Afm.Ligature(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "successor"), global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox", "ligature"));
    charMetric.AddLigature(ligature);
    global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.Fonts.Afm.Ligature> ligatures
      = charMetric.Ligatures;
    global::DripSharp.Testing.JavaAssertions.Equal(1,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(ligatures), null);
    global::DripSharp.Testing.JavaAssertions.Equal("successor",
      global::DripSharp.Runtime.JavaCompat.ListGet(ligatures, 0).Successor, null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => global::DripSharp.Runtime.JavaCompat.Add(ligatures, ligature), null);
  }

  [Xunit.Fact]
  public void __Upstream_3852490467_bf305022eacf506c() {
    try {
      this.TestCharMetricArrayValues();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1433635322_15a5afa63702ce07() {
    try {
      this.TestCharMetricComplexValues();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3340446828_43ad86195fa4915a() {
    try {
      this.TestCharMetricSimpleValues();
    } finally {
    }
  }
}
