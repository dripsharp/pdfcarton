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
        XmpType _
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
        XmpType type
    ) {
        InternalTestSettingValue(structured, clz, Support.TestPath("xmpbox", fieldName), type);
    }

    [Theory]
    [MemberData(nameof(TestRandomSettingValueData))]
    public void TestRandomSettingValue(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        XmpType type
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
        XmpType type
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
        XmpType type
    ) {
        InternalTestPropertyType(structured, Support.TestPath("xmpbox", fieldName), type);
    }

    [Theory]
    [MemberData(nameof(TestRandomPropertyTypeData))]
    public void TestRandomPropertyType(
        AbstractStructuredType structured,
        Type _,
        string fieldName,
        XmpType type
    ) {
        InitializeSeed(new Tests.JavaRandom());
        for (int i = 0; i < AbstractTypeTester.RandLoopCount; i++) {
            InternalTestPropertyType(structured, Support.TestPath("xmpbox", fieldName), type);
        }
    }

    void InternalTestPropertyType(
        AbstractStructuredType structured,
        string fieldName,
        XmpType type
    ) {
        var value = GetJavaValue(type);
        structured.AddSimpleProperty(Support.TestPath("xmpbox", fieldName), value);
        JavaAssertions.NotNull(structured.GetProperty(Support.TestPath("xmpbox", fieldName)), null);
        var asp =
            (AbstractSimpleProperty)structured.GetProperty(Support.TestPath("xmpbox", fieldName));
        JavaAssertions.Equal(type.GetImplementingClass(), ((object)asp).GetType(), null);
    }

    [Theory]
    [MemberData(nameof(TestSetterData))]
    public void TestSetter(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        XmpType type
    ) {
        InternalTestSetter(structured, clz, Support.TestPath("xmpbox", fieldName), type);
    }

    [Theory]
    [MemberData(nameof(TestRandomSetterData))]
    public void TestRandomSetter(
        AbstractStructuredType structured,
        Type clz,
        string fieldName,
        XmpType type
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
        XmpType type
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
            new object[] { new JobType(xmp, "job"), typeof(JobType), "id", XmpType.Text },
            new object[] { new JobType(xmp, "job"), typeof(JobType), "name", XmpType.Text },
            new object[] { new JobType(xmp, "job"), typeof(JobType), "url", XmpType.URL },
            new object[] { new LayerType(xmp), typeof(LayerType), "LayerName", XmpType.Text },
            new object[] { new LayerType(xmp), typeof(LayerType), "LayerText", XmpType.Text },
            new object[] {
                new ResourceEventType(xmp),
                typeof(ResourceEventType),
                "action",
                XmpType.Choice,
            },
            new object[] {
                new ResourceEventType(xmp),
                typeof(ResourceEventType),
                "changed",
                XmpType.Text,
            },
            new object[] {
                new ResourceEventType(xmp),
                typeof(ResourceEventType),
                "instanceID",
                XmpType.GUID,
            },
            new object[] {
                new ResourceEventType(xmp),
                typeof(ResourceEventType),
                "parameters",
                XmpType.Text,
            },
            new object[] {
                new ResourceEventType(xmp),
                typeof(ResourceEventType),
                "softwareAgent",
                XmpType.AgentName,
            },
            new object[] {
                new ResourceEventType(xmp),
                typeof(ResourceEventType),
                "when",
                XmpType.Date,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "documentID",
                XmpType.URI,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "filePath",
                XmpType.URI,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "fromPart",
                XmpType.Part,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "instanceID",
                XmpType.URI,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "lastModifyDate",
                XmpType.Date,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "manager",
                XmpType.AgentName,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "managerVariant",
                XmpType.Text,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "manageTo",
                XmpType.URI,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "manageUI",
                XmpType.URI,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "maskMarkers",
                XmpType.Choice,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "partMapping",
                XmpType.Text,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "renditionClass",
                XmpType.RenditionClass,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "renditionParams",
                XmpType.Text,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "toPart",
                XmpType.Part,
            },
            new object[] {
                new ResourceRefType(xmp),
                typeof(ResourceRefType),
                "versionID",
                XmpType.Text,
            },
            new object[] {
                new ThumbnailType(xmp),
                typeof(ThumbnailType),
                "format",
                XmpType.Choice,
            },
            new object[] {
                new ThumbnailType(xmp),
                typeof(ThumbnailType),
                "height",
                XmpType.Integer,
            },
            new object[] {
                new ThumbnailType(xmp),
                typeof(ThumbnailType),
                "width",
                XmpType.Integer,
            },
            new object[] { new ThumbnailType(xmp), typeof(ThumbnailType), "image", XmpType.Text },
            new object[] {
                new VersionType(xmp),
                typeof(VersionType),
                "modifier",
                XmpType.ProperName,
            }
        );
    }

    public static IEnumerable<object[]> TestInitializedToNullData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<AbstractStructuredType>(row[0]),
                Support.TheoryArgument<Type>(row[1]),
                Support.TheoryArgument<string>(row[2]),
                Support.TheoryArgument<XmpType>(row[3]),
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
                Support.TheoryArgument<XmpType>(row[3]),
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
                Support.TheoryArgument<XmpType>(row[3]),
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
                Support.TheoryArgument<XmpType>(row[3]),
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
                Support.TheoryArgument<XmpType>(row[3]),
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
                Support.TheoryArgument<XmpType>(row[3]),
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
                Support.TheoryArgument<XmpType>(row[3]),
            };
        }
    }
}
