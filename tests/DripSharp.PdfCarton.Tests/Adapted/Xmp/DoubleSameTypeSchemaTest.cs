// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Schema;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp;

public class DoubleSameTypeSchemaTest {
    readonly XMPMetadata metadata = XMPMetadata.CreateXMPMetadata();

    internal virtual void TestDoubleDublinCore() {
        var dc1 = this.metadata.CreateAndAddDublinCoreSchema();
        string ownPrefix = "test";
        var dc2 = new DublinCoreSchema(this.metadata, Support.TestPath("xmpbox", ownPrefix));
        this.metadata.AddSchema(dc2);
        IList<string> creators = new List<string>();
        creators.Add("creator1");
        creators.Add("creator2");
        string format = "application/pdf";
        dc1.Format = Support.TestPath("xmpbox", format);
        dc1.AddCreator(Support.TestPath("xmpbox", creators[0]));
        dc1.AddCreator(Support.TestPath("xmpbox", creators[1]));
        string coverage = "Coverage";
        dc2.Coverage = Support.TestPath("xmpbox", coverage);
        dc2.AddCreator(Support.TestPath("xmpbox", creators[0]));
        dc2.AddCreator(Support.TestPath("xmpbox", creators[1]));
        var stDub = JavaCompat.ClassGetAnnotation<IStructuredType>(
            typeof(DublinCoreSchema),
            typeof(IStructuredType)
        );
        JavaAssertions.Equal(
            format,
            ((DublinCoreSchema)
                this.metadata.GetSchema(
                    Support.TestPath("xmpbox", stDub.PreferredPrefix),
                    Support.TestPath("xmpbox", stDub.@Namespace())
                )).Format,
            null
        );
        JavaAssertions.Equal(
            coverage,
            ((DublinCoreSchema)
                this.metadata.GetSchema(
                    Support.TestPath("xmpbox", ownPrefix),
                    Support.TestPath("xmpbox", stDub.@Namespace())
                )).Coverage,
            null
        );
        var schems = this.metadata.AllSchemas;
        DublinCoreSchema dc;
        foreach (var xmpSchema in schems) {
            dc = (DublinCoreSchema)xmpSchema;
            JavaAssertions.True(
                JavaCompat.ContainsAll(dc.Creators, JavaCompat.CastObjects(creators)),
                null
            );
        }
    }

    [Xunit.Fact]
    public void __Upstream_1343937058_41b497e61185a983() {
        try {
            TestDoubleDublinCore();
        } finally { }
    }
}
