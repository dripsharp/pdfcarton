// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class TestExifXmp {
    internal virtual void TestNonStrict() {
        using (var @is = Support.ResourceStream(
            ((object)this).GetType(),
            Support.TestPath("xmpbox", "/validxmp/exif.xmp")
        )) {
            var builder = new DomXmpParser();
            builder.IsStrictParsing = false;
            var rxmp = builder.Parse(@is);
            var schema = (ExifSchema)rxmp.GetSchema(typeof(ExifSchema));
            var ss = (TextType)
                schema.GetProperty(Support.TestPath("xmpbox", ExifSchema.SpectralSensitivityKey));
            JavaAssertions.NotNull(ss, null);
            JavaAssertions.Equal("spectral sens value", ss.Value, null);
        }
    }

    internal virtual void TestGenerate() {
        var metadata = XMPMetadata.CreateXMPMetadata();
        var tmapping = metadata.TypeMapping;
        var exif = new ExifSchema(metadata);
        metadata.AddSchema(exif);
        var oecf = new OECFType(metadata);
        oecf.AddProperty(
            tmapping.CreateInteger(
                Support.TestPath("xmpbox", oecf.Namespace),
                Support.TestPath("xmpbox", oecf.Prefix),
                Support.TestPath("xmpbox", OECFType.ColumnsKey),
                14
            )
        );
        oecf.PropertyName = Support.TestPath("xmpbox", ExifSchema.OecfKey);
        exif.AddProperty(oecf);
        var serializer = new XmpSerializer();
        serializer.Serialize(metadata, new JavaByteArrayOutputStream(), false);
    }

    [Xunit.Fact]
    public void __Upstream_0377228327_b911c7410e1853e7() {
        try {
            TestGenerate();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3072116612_a34f3c8ef4a4fcac() {
        try {
            TestNonStrict();
        } finally { }
    }
}
