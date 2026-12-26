// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp.Types;

public class TestStructuredType : AbstractTypeTester {
    internal virtual void TestInitializedToNull(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        JavaAssertions.Null(structured.GetProperty(Support.TestPath("xmpbox", fieldName)), null);
        var get = Support.ReflectMethod(
            clz,
            Support.TestPath("xmpbox", CalculateSimpleGetter(Support.TestPath("xmpbox", fieldName)))
        );
        var result = get.Invoke(structured, new object?[] { });
        JavaAssertions.Null(result, null);
    }

    internal virtual void TestSettingValue(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        InternalTestSettingValue(structured, clz, Support.TestPath("xmpbox", fieldName), type);
    }

    internal virtual void TestRandomSettingValue(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        InitializeSeed(new Tests.JavaRandom());
        for (int i = 0; i < AbstractTypeTester.RandLoopCount; i++) {
            InternalTestSettingValue(structured, clz, Support.TestPath("xmpbox", fieldName), type);
        }
    }

    void InternalTestSettingValue(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        var value = GetJavaValue(type);
        structured.AddSimpleProperty(Support.TestPath("xmpbox", fieldName), value);
        JavaAssertions.NotNull(structured.GetProperty(Support.TestPath("xmpbox", fieldName)), null);
        var fields = GetXmpFields(clz);
        foreach (var field in fields) {
            var name = JavaCompat.StringValueOf(field.GetValue((object)null));
            if (name != fieldName) {
                JavaAssertions.Null(structured.GetProperty(Support.TestPath("xmpbox", name)), null);
            }
        }
    }

    internal virtual void TestPropertyType(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        InternalTestPropertyType(structured, Support.TestPath("xmpbox", fieldName), type);
    }

    internal virtual void TestRandomPropertyType(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        InitializeSeed(new Tests.JavaRandom());
        for (int i = 0; i < AbstractTypeTester.RandLoopCount; i++) {
            InternalTestPropertyType(structured, Support.TestPath("xmpbox", fieldName), type);
        }
    }

    void InternalTestPropertyType(AbstractStructuredType structured, string fieldName, Types type) {
        var value = GetJavaValue(type);
        structured.AddSimpleProperty(Support.TestPath("xmpbox", fieldName), value);
        JavaAssertions.NotNull(structured.GetProperty(Support.TestPath("xmpbox", fieldName)), null);
        var asp =
            (AbstractSimpleProperty)structured.GetProperty(Support.TestPath("xmpbox", fieldName));
        JavaAssertions.Equal(type.ImplementingClass, ((object)asp).GetType(), null);
    }

    internal virtual void TestSetter(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        InternalTestSetter(structured, clz, Support.TestPath("xmpbox", fieldName), type);
    }

    internal virtual void TestRandomSetter(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        InitializeSeed(new Tests.JavaRandom());
        for (int i = 0; i < AbstractTypeTester.RandLoopCount; i++) {
            InternalTestSetter(structured, clz, Support.TestPath("xmpbox", fieldName), type);
        }
    }

    void InternalTestSetter(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        var setter = CalculateSimpleSetter(Support.TestPath("xmpbox", fieldName));
        var value = GetJavaValue(type);
        var set = Support.ReflectMethod(clz, Support.TestPath("xmpbox", setter), GetJavaType(type));
        set.Invoke(structured, new object?[] { value });
        JavaAssertions.Equal(
            value,
            ((AbstractSimpleProperty)
                structured.GetProperty(Support.TestPath("xmpbox", fieldName))).Value,
            null
        );
        var get = Support.ReflectMethod(
            clz,
            Support.TestPath("xmpbox", CalculateSimpleGetter(Support.TestPath("xmpbox", fieldName)))
        );
        var result = get.Invoke(structured, new object?[] { });
        JavaAssertions.True(GetJavaType(type).IsAssignableFrom(result.GetType()), null);
        JavaAssertions.Equal(value, result, null);
    }

    static IEnumerable<object[]> InitializeParameters() {
        var xmp = XMPMetadata.CreateXMPMetadata();
        return JavaCompat.StreamOf(
            new object[] { new JobType(xmp, "job"), typeof(JobType), "id", Types.Text },
            new object[] { new JobType(xmp, "job"), typeof(JobType), "name", Types.Text },
            new object[] { new JobType(xmp, "job"), typeof(JobType), "url", Types.Url },
            new object[] { new LayerType(xmp), typeof(LayerType), "LayerName", Types.Text },
            new object[] { new LayerType(xmp), typeof(LayerType), "LayerText", Types.Text },
            new object[] {
                new ResourceEventType(xmp),
                typeof(ResourceEventType),
                "action",
                Types.Choice,
            },
            new object[] {
                new ResourceEventType(xmp),
                typeof(ResourceEventType),
                "changed",
                Types.Text,
            },
            new object[] {
                new ResourceEventType(xmp),
                typeof(ResourceEventType),
                "instanceID",
                Types.Guid,
            },
            new object[] {
                new ResourceEventType(xmp),
                typeof(ResourceEventType),
                "parameters",
                Types.Text,
            },
            new object[] {
                new ResourceEventType(xmp),
                typeof(ResourceEventType),
                "softwareAgent",
                Types.AgentName,
            },
            new object[] {
                new ResourceEventType(xmp),
                typeof(ResourceEventType),
                "when",
                Types.Date,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "documentID",
                Types.Uri,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "filePath",
                Types.Uri,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "fromPart",
                Types.Part,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "instanceID",
                Types.Uri,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "lastModifyDate",
                Types.Date,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "manager",
                Types.AgentName,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "managerVariant",
                Types.Text,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "manageTo",
                Types.Uri,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "manageUI",
                Types.Uri,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "maskMarkers",
                Types.Choice,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "partMapping",
                Types.Text,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "renditionClass",
                Types.RenditionClass,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "renditionParams",
                Types.Text,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "toPart",
                Types.Part,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "versionID",
                Types.Text,
            },
            new object[] { new ThumbnailType(xmp), typeof(ThumbnailType), "format", Types.Choice },
            new object[] { new ThumbnailType(xmp), typeof(ThumbnailType), "height", Types.Integer },
            new object[] { new ThumbnailType(xmp), typeof(ThumbnailType), "width", Types.Integer },
            new object[] { new ThumbnailType(xmp), typeof(ThumbnailType), "image", Types.Text },
            new object[] { new VersionType(xmp), typeof(VersionType), "modifier", Types.ProperName }
        );
    }

    public static IEnumerable<object[]> __Data_1d2320ae7fcd3d71() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<AbstractStructuredType>(row[0]),
                Support.TheoryArgument<Type>(row[1]),
                Support.TheoryArgument<string>(row[2]),
                Support.TheoryArgument<Types>(row[3]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_71dfff13b59f5e62() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<AbstractStructuredType>(row[0]),
                Support.TheoryArgument<Type>(row[1]),
                Support.TheoryArgument<string>(row[2]),
                Support.TheoryArgument<Types>(row[3]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_22e55d0e2cf77c21() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<AbstractStructuredType>(row[0]),
                Support.TheoryArgument<Type>(row[1]),
                Support.TheoryArgument<string>(row[2]),
                Support.TheoryArgument<Types>(row[3]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_4f3ba6f314009ff6() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<AbstractStructuredType>(row[0]),
                Support.TheoryArgument<Type>(row[1]),
                Support.TheoryArgument<string>(row[2]),
                Support.TheoryArgument<Types>(row[3]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_44d7df9c053689e1() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<AbstractStructuredType>(row[0]),
                Support.TheoryArgument<Type>(row[1]),
                Support.TheoryArgument<string>(row[2]),
                Support.TheoryArgument<Types>(row[3]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_2acbceaa4cadee2c() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<AbstractStructuredType>(row[0]),
                Support.TheoryArgument<Type>(row[1]),
                Support.TheoryArgument<string>(row[2]),
                Support.TheoryArgument<Types>(row[3]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_573fbae239eb371b() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<AbstractStructuredType>(row[0]),
                Support.TheoryArgument<Type>(row[1]),
                Support.TheoryArgument<string>(row[2]),
                Support.TheoryArgument<Types>(row[3]),
            };
        }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_1d2320ae7fcd3d71))]
    public void __Upstream_3540789284_14955959c3eb494b(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        try {
            TestInitializedToNull(structured, clz, fieldName, type);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_71dfff13b59f5e62))]
    public void __Upstream_2314091617_239795c7690ff50c(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        try {
            TestPropertyType(structured, clz, fieldName, type);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_22e55d0e2cf77c21))]
    public void __Upstream_2357975876_db4c82ff530764af(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        try {
            TestRandomPropertyType(structured, clz, fieldName, type);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_4f3ba6f314009ff6))]
    public void __Upstream_2610188500_dbb8c6ca69991d40(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        try {
            TestRandomSetter(structured, clz, fieldName, type);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_44d7df9c053689e1))]
    public void __Upstream_3730436502_5a7aee327895a655(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        try {
            TestRandomSettingValue(structured, clz, fieldName, type);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_2acbceaa4cadee2c))]
    public void __Upstream_3861449649_3af26391d5dc9794(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        try {
            TestSetter(structured, clz, fieldName, type);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_573fbae239eb371b))]
    public void __Upstream_3686552243_be800700ce8db1fa(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        try {
            TestSettingValue(structured, clz, fieldName, type);
        } finally { }
    }
}
