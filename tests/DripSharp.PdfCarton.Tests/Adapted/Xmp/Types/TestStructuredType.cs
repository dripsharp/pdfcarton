// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

public class TestStructuredType : global::DripSharp.PdfCarton.Xmp.Types.AbstractTypeTester {
  internal virtual void TestInitializedToNull(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    global::DripSharp.Testing.JavaAssertions.Null(structured.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      fieldName)), null);
    global::System.Reflection.MethodInfo get = global::DripSharp.PdfCarton.Tests.Support.ReflectMethod(clz,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      this.CalculateSimpleGetter(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      fieldName))));
    object result = get.Invoke(structured, new object?[] {  });
    global::DripSharp.Testing.JavaAssertions.Null(result, null);
  }

  internal virtual void TestSettingValue(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    this.InternalTestSettingValue(structured, clz,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", fieldName), type);
  }

  internal virtual void TestRandomSettingValue(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    this.InitializeSeed(new global::DripSharp.PdfCarton.Tests.JavaRandom());
    for (int i = 0; (i < global::DripSharp.PdfCarton.Xmp.Types.AbstractTypeTester.RandLoopCount);
      i++) {
      this.InternalTestSettingValue(structured, clz,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", fieldName), type);
    }
  }

  private void InternalTestSettingValue(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    object value = this.GetJavaValue(type);
    structured.AddSimpleProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      fieldName), value);
    global::DripSharp.Testing.JavaAssertions.NotNull(structured.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      fieldName)), null);
    global::System.Collections.Generic.IList<global::System.Reflection.FieldInfo> fields
      = this.GetXmpFields(clz);
    foreach (global::System.Reflection.FieldInfo field in fields) {
      string name
        = global::DripSharp.Runtime.JavaCompat.StringValueOf(field.GetValue((object)default!));
      if (!global::DripSharp.Runtime.JavaCompat.Equals(name, fieldName)) {
        global::DripSharp.Testing.JavaAssertions.Null(structured.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
          name)), null);
      }
    }
  }

  internal virtual void TestPropertyType(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    this.InternalTestPropertyType(structured,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", fieldName), type);
  }

  internal virtual void TestRandomPropertyType(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    this.InitializeSeed(new global::DripSharp.PdfCarton.Tests.JavaRandom());
    for (int i = 0; (i < global::DripSharp.PdfCarton.Xmp.Types.AbstractTypeTester.RandLoopCount);
      i++) {
      this.InternalTestPropertyType(structured,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", fieldName), type);
    }
  }

  private void InternalTestPropertyType(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    object value = this.GetJavaValue(type);
    structured.AddSimpleProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      fieldName), value);
    global::DripSharp.Testing.JavaAssertions.NotNull(structured.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      fieldName)), null);
    global::DripSharp.PdfCarton.Xmp.Types.AbstractSimpleProperty asp
      = (global::DripSharp.PdfCarton.Xmp.Types.AbstractSimpleProperty)(structured.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      fieldName))!);
    global::DripSharp.Testing.JavaAssertions.Equal(type.ImplementingClass,
      ((object)(asp)).GetType(), null);
  }

  internal virtual void TestSetter(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    this.InternalTestSetter(structured, clz,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", fieldName), type);
  }

  internal virtual void TestRandomSetter(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    this.InitializeSeed(new global::DripSharp.PdfCarton.Tests.JavaRandom());
    for (int i = 0; (i < global::DripSharp.PdfCarton.Xmp.Types.AbstractTypeTester.RandLoopCount);
      i++) {
      this.InternalTestSetter(structured, clz,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", fieldName), type);
    }
  }

  private void InternalTestSetter(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    string setter
      = this.CalculateSimpleSetter(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      fieldName));
    object value = this.GetJavaValue(type);
    global::System.Reflection.MethodInfo set = global::DripSharp.PdfCarton.Tests.Support.ReflectMethod(clz,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", setter), this.GetJavaType(type));
    set.Invoke(structured, new object?[] { value });
    global::DripSharp.Testing.JavaAssertions.Equal(value,
      ((global::DripSharp.PdfCarton.Xmp.Types.AbstractSimpleProperty)(structured.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      fieldName))!)).Value, null);
    global::System.Reflection.MethodInfo get = global::DripSharp.PdfCarton.Tests.Support.ReflectMethod(clz,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      this.CalculateSimpleGetter(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      fieldName))));
    object result = get.Invoke(structured, new object?[] {  });
    global::DripSharp.Testing.JavaAssertions.True(this.GetJavaType(type).IsAssignableFrom(((object)(result)).GetType()),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(value, result, null);
  }

  private static global::System.Collections.Generic.IEnumerable<object[]> InitializeParameters() {
    global::DripSharp.PdfCarton.Xmp.XMPMetadata xmp
      = global::DripSharp.PdfCarton.Xmp.XMPMetadata.CreateXMPMetadata();
    return global::DripSharp.Runtime.JavaCompat.StreamOf(new object[] { new global::DripSharp.PdfCarton.Xmp.Types.JobType(xmp,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", "job")),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.JobType), "id",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Text },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.JobType(xmp,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", "job")),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.JobType), "name",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Text },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.JobType(xmp,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", "job")),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.JobType), "url",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Url },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.LayerType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.LayerType), "LayerName",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Text },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.LayerType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.LayerType), "LayerText",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Text },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceEventType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceEventType), "action",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Choice },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceEventType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceEventType), "changed",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Text },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceEventType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceEventType), "instanceID",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Guid },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceEventType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceEventType), "parameters",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Text },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceEventType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceEventType), "softwareAgent",
        global::DripSharp.PdfCarton.Xmp.Types.Types.AgentName },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceEventType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceEventType), "when",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Date },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "documentID",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Uri },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "filePath",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Uri },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "fromPart",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Part },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "instanceID",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Uri },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "lastModifyDate",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Date },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "manager",
        global::DripSharp.PdfCarton.Xmp.Types.Types.AgentName },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "managerVariant",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Text },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "manageTo",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Uri },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "manageUI",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Uri },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "maskMarkers",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Choice },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "partMapping",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Text },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "renditionClass",
        global::DripSharp.PdfCarton.Xmp.Types.Types.RenditionClass },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "renditionParams",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Text },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "toPart",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Part },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ResourceRefType), "versionID",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Text },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ThumbnailType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ThumbnailType), "format",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Choice },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ThumbnailType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ThumbnailType), "height",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Integer },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ThumbnailType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ThumbnailType), "width",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Integer },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.ThumbnailType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.ThumbnailType), "image",
        global::DripSharp.PdfCarton.Xmp.Types.Types.Text },
      new object[] { new global::DripSharp.PdfCarton.Xmp.Types.VersionType(xmp),
        typeof(global::DripSharp.PdfCarton.Xmp.Types.VersionType), "modifier",
        global::DripSharp.PdfCarton.Xmp.Types.Types.ProperName });
  }

  public static global::System.Collections.Generic.IEnumerable<object[]> __Data_1d2320ae7fcd3d71() {
    foreach (var value in InitializeParameters()) {
      object[] row = ((object?)value is object[] values)
        ? values : new object[] { value! };
      yield return new object[] { global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType>(row[0]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::System.Type>(row[1]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<string>(row[2]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.Types>(row[3]) };
    }
  }

  public static global::System.Collections.Generic.IEnumerable<object[]> __Data_71dfff13b59f5e62() {
    foreach (var value in InitializeParameters()) {
      object[] row = ((object?)value is object[] values)
        ? values : new object[] { value! };
      yield return new object[] { global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType>(row[0]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::System.Type>(row[1]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<string>(row[2]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.Types>(row[3]) };
    }
  }

  public static global::System.Collections.Generic.IEnumerable<object[]> __Data_22e55d0e2cf77c21() {
    foreach (var value in InitializeParameters()) {
      object[] row = ((object?)value is object[] values)
        ? values : new object[] { value! };
      yield return new object[] { global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType>(row[0]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::System.Type>(row[1]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<string>(row[2]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.Types>(row[3]) };
    }
  }

  public static global::System.Collections.Generic.IEnumerable<object[]> __Data_4f3ba6f314009ff6() {
    foreach (var value in InitializeParameters()) {
      object[] row = ((object?)value is object[] values)
        ? values : new object[] { value! };
      yield return new object[] { global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType>(row[0]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::System.Type>(row[1]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<string>(row[2]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.Types>(row[3]) };
    }
  }

  public static global::System.Collections.Generic.IEnumerable<object[]> __Data_44d7df9c053689e1() {
    foreach (var value in InitializeParameters()) {
      object[] row = ((object?)value is object[] values)
        ? values : new object[] { value! };
      yield return new object[] { global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType>(row[0]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::System.Type>(row[1]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<string>(row[2]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.Types>(row[3]) };
    }
  }

  public static global::System.Collections.Generic.IEnumerable<object[]> __Data_2acbceaa4cadee2c() {
    foreach (var value in InitializeParameters()) {
      object[] row = ((object?)value is object[] values)
        ? values : new object[] { value! };
      yield return new object[] { global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType>(row[0]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::System.Type>(row[1]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<string>(row[2]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.Types>(row[3]) };
    }
  }

  public static global::System.Collections.Generic.IEnumerable<object[]> __Data_573fbae239eb371b() {
    foreach (var value in InitializeParameters()) {
      object[] row = ((object?)value is object[] values)
        ? values : new object[] { value! };
      yield return new object[] { global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType>(row[0]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::System.Type>(row[1]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<string>(row[2]),
        global::DripSharp.PdfCarton.Tests.Support.TheoryArgument<global::DripSharp.PdfCarton.Xmp.Types.Types>(row[3]) };
    }
  }

  [Xunit.Theory]
  [Xunit.MemberData(nameof(__Data_1d2320ae7fcd3d71))]
  public void __Upstream_3540789284_14955959c3eb494b(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    try {
      this.TestInitializedToNull(structured, clz, fieldName, type);
    } finally {
    }
  }

  [Xunit.Theory]
  [Xunit.MemberData(nameof(__Data_71dfff13b59f5e62))]
  public void __Upstream_2314091617_239795c7690ff50c(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    try {
      this.TestPropertyType(structured, clz, fieldName, type);
    } finally {
    }
  }

  [Xunit.Theory]
  [Xunit.MemberData(nameof(__Data_22e55d0e2cf77c21))]
  public void __Upstream_2357975876_db4c82ff530764af(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    try {
      this.TestRandomPropertyType(structured, clz, fieldName, type);
    } finally {
    }
  }

  [Xunit.Theory]
  [Xunit.MemberData(nameof(__Data_4f3ba6f314009ff6))]
  public void __Upstream_2610188500_dbb8c6ca69991d40(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    try {
      this.TestRandomSetter(structured, clz, fieldName, type);
    } finally {
    }
  }

  [Xunit.Theory]
  [Xunit.MemberData(nameof(__Data_44d7df9c053689e1))]
  public void __Upstream_3730436502_5a7aee327895a655(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    try {
      this.TestRandomSettingValue(structured, clz, fieldName, type);
    } finally {
    }
  }

  [Xunit.Theory]
  [Xunit.MemberData(nameof(__Data_2acbceaa4cadee2c))]
  public void __Upstream_3861449649_3af26391d5dc9794(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    try {
      this.TestSetter(structured, clz, fieldName, type);
    } finally {
    }
  }

  [Xunit.Theory]
  [Xunit.MemberData(nameof(__Data_573fbae239eb371b))]
  public void __Upstream_3686552243_be800700ce8db1fa(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType structured,
    global::System.Type clz, string fieldName, global::DripSharp.PdfCarton.Xmp.Types.Types type) {
    try {
      this.TestSettingValue(structured, clz, fieldName, type);
    } finally {
    }
  }

  static TestStructuredType() {
    global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DripSharp.PdfCarton.Xmp.Types.AbstractTypeTester).TypeHandle);
  }
}
