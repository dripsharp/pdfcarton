// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class BasicJobTicketSchemaTest {
    internal virtual void TestAddTwoJobs() {
        var metadata = XMPMetadata.CreateXMPMetadata();
        var serializer = new XmpSerializer();
        var builder = new DomXmpParser();
        var basic = metadata.CreateAndAddBasicJobTicketSchema();
        basic.AddJob("zeid1", "zename1", "zeurl1", "aaa");
        basic.AddJob("zeid2", "zename2", "zeurl2");
        var bos = new JavaByteArrayOutputStream();
        serializer.Serialize(metadata, bos, true);
        var rxmp = builder.Parse(bos.ToArray());
        var jt = rxmp.BasicJobTicketSchema;
        var jobs = jt.GetJobs();
        JavaAssertions.Equal(2, jobs.Count, null);
        var jt0 = jobs[0];
        JavaAssertions.Equal("zeid1", jt0.Id, null);
        JavaAssertions.Equal("zename1", jt0.Name, null);
        JavaAssertions.Equal("zeurl1", jt0.Url, null);
        var jt1 = jobs[1];
        JavaAssertions.Equal("zeid2", jt1.Id, null);
        JavaAssertions.Equal("zename2", jt1.Name, null);
        JavaAssertions.Equal("zeurl2", jt1.Url, null);
    }

    internal virtual void TestAddWithDefaultPrefix() {
        var metadata = XMPMetadata.CreateXMPMetadata();
        var serializer = new XmpSerializer();
        var builder = new DomXmpParser();
        var basic = metadata.CreateAndAddBasicJobTicketSchema();
        basic.AddJob("zeid2", "zename2", "zeurl2");
        var bos = new JavaByteArrayOutputStream();
        serializer.Serialize(metadata, bos, true);
        var rxmp = builder.Parse(bos.ToArray());
        var jt = rxmp.BasicJobTicketSchema;
        JavaAssertions.NotNull(jt, null);
        JavaAssertions.Equal(1, jt.GetJobs().Count, null);
        var job = jt.GetJobs()[0];
        JavaAssertions.Equal("zeid2", job.Id, null);
        JavaAssertions.Equal("zename2", job.Name, null);
        JavaAssertions.Equal("zeurl2", job.Url, null);
    }

    internal virtual void TestAddWithDefinedPrefix() {
        var metadata = XMPMetadata.CreateXMPMetadata();
        var serializer = new XmpSerializer();
        var builder = new DomXmpParser();
        var basic = metadata.CreateAndAddBasicJobTicketSchema();
        basic.AddJob("zeid2", "zename2", "zeurl2", "aaa");
        var bos = new JavaByteArrayOutputStream();
        serializer.Serialize(metadata, bos, true);
        var rxmp = builder.Parse(bos.ToArray());
        var jt = rxmp.BasicJobTicketSchema;
        JavaAssertions.Equal(1, jt.GetJobs().Count, null);
        var job = jt.GetJobs()[0];
        var stjob =
            JavaCompat.ClassGetAnnotation<IStructuredType>(typeof(JobType), typeof(IStructuredType));
        JavaAssertions.Equal("zeid2", job.Id, null);
        JavaAssertions.Equal("zename2", job.Name, null);
        JavaAssertions.Equal("zeurl2", job.Url, null);
        JavaAssertions.Equal(stjob.@Namespace(), job.Namespace, null);
        JavaAssertions.Equal("aaa", job.Prefix, null);
    }

    [Xunit.Fact]
    public void __Upstream_2429646611_c0027c3ae454b3d7() {
        try {
            TestAddTwoJobs();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3586648606_06dbb9106989f62c() {
        try {
            TestAddWithDefaultPrefix();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1151892454_8b84746f6b82acd7() {
        try {
            TestAddWithDefinedPrefix();
        } finally { }
    }
}
