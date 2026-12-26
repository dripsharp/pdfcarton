// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Xmp.Types;

public class TestStructuredType : AbstractTypeTester {
    [Theory]
    [MemberData(nameof(TestInitializedToNullData))]
    public void TestInitializedToNull(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types _
    ) {
        JavaAssertions.Null(structured.GetProperty(Support.TestPath("xmpbox", fieldName)), null);
        var get = Support.ReflectMethod(
            clz,
            Support.TestPath("xmpbox", CalculateSimpleGetter(Support.TestPath("xmpbox", fieldName)))
        );
        var result = get.Invoke(structured, new object?[] { });
        JavaAssertions.Null(result, null);
    }

    [Theory]
    [MemberData(nameof(TestSettingValueData))]
    public void TestSettingValue(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        InternalTestSettingValue(structured, clz, Support.TestPath("xmpbox", fieldName), type);
    }

    [Theory]
    [MemberData(nameof(TestRandomSettingValueData))]
    public void TestRandomSettingValue(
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

    [Theory]
    [MemberData(nameof(TestPropertyTypeData))]
    public void TestPropertyType(
        AbstractStructuredType structured,
        Type _,
        string fieldName,
        Types type
    ) {
        InternalTestPropertyType(structured, Support.TestPath("xmpbox", fieldName), type);
    }

    [Theory]
    [MemberData(nameof(TestRandomPropertyTypeData))]
    public void TestRandomPropertyType(
        AbstractStructuredType structured,
        Type _,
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

    [Theory]
    [MemberData(nameof(TestSetterData))]
    public void TestSetter(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        Types type
    ) {
        InternalTestSetter(structured, clz, Support.TestPath("xmpbox", fieldName), type);
    }

    [Theory]
    [MemberData(nameof(TestRandomSetterData))]
    public void TestRandomSetter(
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

    public static IEnumerable<object[]> TestInitializedToNullData() {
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

    public static IEnumerable<object[]> TestPropertyTypeData() {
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

    public static IEnumerable<object[]> TestRandomPropertyTypeData() {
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

    public static IEnumerable<object[]> TestRandomSetterData() {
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

    public static IEnumerable<object[]> TestRandomSettingValueData() {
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

    public static IEnumerable<object[]> TestSetterData() {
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

    public static IEnumerable<object[]> TestSettingValueData() {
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
}
