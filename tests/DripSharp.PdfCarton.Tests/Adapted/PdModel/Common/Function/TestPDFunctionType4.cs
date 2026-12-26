// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Common.Function;

public class TestPDFunctionType4 {
    PDFunctionType4 CreateFunction(string function, float[] domain, float[] range) {
        var stream = new COSStream();
        stream.SetInt("FunctionType", 4);
        var domainArray = new COSArray();
        domainArray.SetFloatArray(domain);
        stream.SetItem("Domain", domainArray);
        var rangeArray = new COSArray();
        rangeArray.SetFloatArray(range);
        stream.SetItem("Range", rangeArray);
        using (var @out = stream.CreateOutputStream()) {
            var data = JavaCompat.StringGetBytes(function, JavaStandardCharsets.USASCII);
            @out.Write(data, 0, data.Length);
        }
        return new PDFunctionType4(stream);
    }

    internal virtual void TestFunctionSimple() {
        string functionText = "{ add }";
        var function = CreateFunction(
            Support.TestPath("pdfbox", functionText),
            new float[] { -1.0F, 1.0F, -1.0F, 1.0F },
            new float[] { -1.0F, 1.0F }
        );
        var input = new float[] { 0.8F, 0.1F };
        var output = function.Eval(input);
        JavaAssertions.Equal(1, output.Length, null);
        JavaAssertions.Equal(0.9F, output[0], null, 1.0E-4F);
        input = new float[] { 0.8F, 0.3F };
        output = function.Eval(input);
        JavaAssertions.Equal(1, output.Length, null);
        JavaAssertions.Equal(1.0F, output[0], null);
        input = new float[] { 0.8F, 1.2F };
        output = function.Eval(input);
        JavaAssertions.Equal(1, output.Length, null);
        JavaAssertions.Equal(1.0F, output[0], null);
    }

    internal virtual void TestFunctionArgumentOrder() {
        string functionText = "{ pop }";
        var function = CreateFunction(
            Support.TestPath("pdfbox", functionText),
            new float[] { -1.0F, 1.0F, -1.0F, 1.0F },
            new float[] { -1.0F, 1.0F }
        );
        var input = new float[] { -0.7F, 0.0F };
        var output = function.Eval(input);
        JavaAssertions.Equal(1, output.Length, null);
        JavaAssertions.Equal(-0.7F, output[0], null, 1.0E-4F);
    }

    [Xunit.Fact]
    public void __Upstream_0258251815_60aee73481269a1b() {
        try {
            TestFunctionArgumentOrder();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4075092188_62e1fbd794cb75fd() {
        try {
            TestFunctionSimple();
        } finally { }
    }
}
