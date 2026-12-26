// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Filters;

public class TestFilters {
    internal virtual void testFilters() {
        int COUNT = 10;
        var rd = new Tests.JavaRandom(123456);
        for (int iter = 0; iter < COUNT * 2; iter++) {
            long seed;
            if (iter < COUNT) {
                seed = rd.NextLong();
            } else {
                seed = new Tests.JavaRandom().NextLong();
            }
            bool success = false;
            try {
                var random = new Tests.JavaRandom(seed);
                var numBytes = 10000 + random.NextInt(20000);
                var original = new byte[numBytes];
                int upto = 0;
                while (upto < numBytes) {
                    var left = numBytes - upto;
                    if (random.NextBoolean() || left < 2) {
                        var end = upto + Math.Min(left, 10 + random.NextInt(100));
                        while (upto < end) {
                            original[upto++] = (byte)random.NextInt();
                        }
                    } else {
                        var end = upto + Math.Min(left, 2 + random.NextInt(10));
                        var value = (byte)random.NextInt(4);
                        while (upto < end) {
                            original[upto++] = value;
                        }
                    }
                }
                foreach (var filter in FilterFactory.Instance.AllFilters) {
                    if (filter is DCTFilter
                        || filter is CCITTFaxFilter
                        || filter is JPXFilter
                        || filter is JBIG2Filter
                    ) {
                        continue;
                    }
                    CheckEncodeDecode(filter, original);
                }
                success = true;
            } finally {
                if (!success) {
                    Support.ErrorStream.WriteLine(
                        Support.TestPath("pdfbox", $"NOTE: test failed with seed={seed}")
                    );
                }
            }
        }
    }

    internal virtual void TestPDFBOX4517() {
        using (var doc = Loader.LoadPDF(
            Support.TestFile(
                Support.TestPath("pdfbox", "target/pdfs/PDFBOX-4517-cryptfilter.pdf")
            ),
            "userpassword1234"
        )) {
            JavaAssertions.Equal(1, doc.NumberOfPages, null);
        }
    }

    internal virtual void TestPDFBOX1977() {
        using (var @is = Support.ResourceStream(
            ((object)this).GetType(),
            Support.TestPath("pdfbox", "PDFBOX-1977.bin")
        )) {
            var lzwFilter = FilterFactory.Instance.GetFilter(COSName.LzwDecode);
            var byteArray = IOUtils.ToByteArray(@is);
            CheckEncodeDecode(lzwFilter, byteArray);
        }
    }

    internal virtual void TestRLE() {
        var rleFilter = FilterFactory.Instance.GetFilter(COSName.RunLengthDecode);
        var input0 = new byte[0];
        CheckEncodeDecode(rleFilter, input0);
        var input1 = new byte[] {
            (byte)1,
            (byte)2,
            (byte)3,
            (byte)4,
            (byte)5,
            (byte)0x80,
            (byte)0x8C,
            (byte)0xB4,
            (byte)0xFF,
        };
        CheckEncodeDecode(rleFilter, input1);
        var input2 = new byte[10];
        CheckEncodeDecode(rleFilter, input2);
        var input3 = new byte[128];
        CheckEncodeDecode(rleFilter, input3);
        var input4 = new byte[129];
        CheckEncodeDecode(rleFilter, input4);
        var input5 = new byte[unchecked(128 + 128)];
        CheckEncodeDecode(rleFilter, input5);
        var input6 = new byte[1];
        CheckEncodeDecode(rleFilter, input6);
        var input7 = new byte[] { (byte)1, (byte)2 };
        CheckEncodeDecode(rleFilter, input7);
        var input8 = new byte[2];
        CheckEncodeDecode(rleFilter, input8);
    }

    internal virtual void TestEmptyFilterList() {
        JavaAssertions.Throws<ArgumentException>(
            () => {
                Filter.Decode(
                    (Stream)null,
                    new List<Filter>(),
                    new COSDictionary(),
                    (DecodeOptions)null,
                    (IList<DecodeResult>)null
                );
            },
            null
        );
    }

    void CheckEncodeDecode(Filter filter, byte[] original) {
        var encoded = new JavaByteArrayOutputStream();
        filter.Encode(JavaCompat.NewMemoryStream(original), encoded, new COSDictionary());
        var decoded = new JavaByteArrayOutputStream();
        filter.Decode(
            JavaCompat.NewMemoryStream(encoded.ToArray()),
            decoded,
            new COSDictionary(),
            0
        );
        JavaAssertions.Equal(
            original,
            decoded.ToArray(),
            Support.TestPath(
                "pdfbox",
                $"Data that is encoded and then decoded through {JavaCompat.StringValueOf(((object)filter).GetType())} does not match the original data"
            )
        );
    }

    [Xunit.Fact]
    public void __Upstream_1692587633_2f3c54a8f7853bed() {
        try {
            TestEmptyFilterList();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0900337417_76ae6214d87d2aa3() {
        try {
            testFilters();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0778807347_143680755b477192() {
        try {
            TestPDFBOX1977();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0778892690_85f31f5eabfe618a() {
        try {
            TestPDFBOX4517();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725014393_e83bc42416bf19a8() {
        try {
            TestRLE();
        } finally { }
    }
}
