// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class TestExifXmp {
    [Fact]
    public void TestNonStrict() {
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

    [Fact]
    public void TestGenerate() {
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
}
