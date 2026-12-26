// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp.Schema;

class SchemaTester : AbstractTypeTester {
    readonly XMPMetadata metadata = null;

    readonly Type schemaClass = null;

    readonly string fieldName = null;

    readonly Types.Types type = null;

    readonly Cardinality cardinality = null;

    readonly TypeMapping typeMapping = null;

    internal virtual XMPSchema GetSchema() {
        switch (this.schemaClass.Name) {
            case var __case_55_18_0 when object.Equals(__case_55_18_0, "DublinCoreSchema"):
                return this.metadata.CreateAndAddDublinCoreSchema();
            case var __case_57_18_0 when object.Equals(__case_57_18_0, "PhotoshopSchema"):
                return this.metadata.CreateAndAddPhotoshopSchema();
            default:
                return this.metadata.CreateAndAddXMPBasicSchema();
        }
    }

    internal SchemaTester(
        XMPMetadata metadata,
        Type schemaClass,
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        this.metadata = metadata;
        this.schemaClass = schemaClass;
        this.typeMapping = metadata.TypeMapping;
        this.fieldName = fieldName;
        this.type = type;
        this.cardinality = card;
    }

    public virtual void TestInitializedToNull() {
        var schema = GetSchema();
        JavaAssertions.Null(schema.GetProperty(Support.TestPath("xmpbox", this.fieldName)), null);
        if (this.cardinality == Cardinality.Simple) {
            var getter = CalculateSimpleGetter(Support.TestPath("xmpbox", this.fieldName));
            var get2 = Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getter));
            var result = get2.Invoke(schema, new object?[] { });
            JavaAssertions.Null(result, null);
        } else {
            var getter = CalculateArrayGetter(Support.TestPath("xmpbox", this.fieldName));
            var get2 = Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getter));
            var result = get2.Invoke(schema, new object?[] { });
            JavaAssertions.Null(result, null);
        }
    }

    public virtual void TestSettingValue() {
        InternalTestSettingValue();
    }

    public virtual void TestRandomSettingValue() {
        InitializeSeed(new Tests.JavaRandom());
        for (int i = 0; i < AbstractTypeTester.RandLoopCount; i++) {
            InternalTestSettingValue();
        }
    }

    void InternalTestSettingValue() {
        if (this.cardinality != Cardinality.Simple) {
            return;
        }
        var schema = GetSchema();
        var value = GetJavaValue(this.type);
        var property = schema.InstanciateSimple(Support.TestPath("xmpbox", this.fieldName), value);
        schema.AddProperty(property);
        var qn = GetPropertyQualifiedName(Support.TestPath("xmpbox", this.fieldName));
        JavaAssertions.NotNull(
            schema.GetProperty(Support.TestPath("xmpbox", this.fieldName)),
            null
        );
        var fields = GetXmpFields(this.schemaClass);
        foreach (var field in fields) {
            var fqn = GetPropertyQualifiedName(
                Support.TestPath("xmpbox", JavaCompat.StringValueOf(field.GetValue((object)null)))
            );
            if (fqn != qn) {
                JavaAssertions.Null(schema.GetProperty(Support.TestPath("xmpbox", fqn)), null);
            }
        }
    }

    public virtual void TestSettingValueInArray() {
        InternalTestSettingValueInArray();
    }

    public virtual void TestRandomSettingValueInArray() {
        InitializeSeed(new Tests.JavaRandom());
        for (int i = 0; i < AbstractTypeTester.RandLoopCount; i++) {
            InternalTestSettingValueInArray();
        }
    }

    void InternalTestSettingValueInArray() {
        if (this.cardinality == Cardinality.Simple) {
            return;
        }
        var schema = GetSchema();
        var value = GetJavaValue(this.type);
        var property = schema.InstanciateSimple(Support.TestPath("xmpbox", this.fieldName), value);
        switch (JavaCompat.EnumOrdinal(this.cardinality)) {
            case 2:
                schema.AddUnqualifiedSequenceValue(
                    Support.TestPath("xmpbox", property.PropertyName),
                    property
                );
                break;
            case 1:
                schema.AddBagValue(Support.TestPath("xmpbox", property.PropertyName), property);
                break;
            default:
                throw new Exception(
                    Support.TestPath(
                        "xmpbox",
                        $"Unexpected case in test : {JavaCompat.EnumName(this.cardinality)}"
                    )
                );
        }
        var qn = GetPropertyQualifiedName(Support.TestPath("xmpbox", this.fieldName));
        JavaAssertions.NotNull(
            schema.GetProperty(Support.TestPath("xmpbox", this.fieldName)),
            null
        );
        var fields = GetXmpFields(this.schemaClass);
        foreach (var field in fields) {
            var fqn = GetPropertyQualifiedName(
                Support.TestPath("xmpbox", JavaCompat.StringValueOf(field.GetValue((object)null)))
            );
            if (fqn != qn) {
                JavaAssertions.Null(schema.GetProperty(Support.TestPath("xmpbox", fqn)), null);
            }
        }
    }

    public virtual void TestPropertySetterSimple() {
        InternalTestPropertySetterSimple();
    }

    public virtual void TestRandomPropertySetterSimple() {
        InitializeSeed(new Tests.JavaRandom());
        for (int i = 0; i < AbstractTypeTester.RandLoopCount; i++) {
            InternalTestPropertySetterSimple();
        }
    }

    public virtual void TestRandomSetterSimple() {
        InitializeSeed(new Tests.JavaRandom());
        for (int i = 0; i < AbstractTypeTester.RandLoopCount; i++) {
            InternalTestSetterSimple();
        }
    }

    void InternalTestPropertySetterSimple() {
        if (this.cardinality != Cardinality.Simple) {
            return;
        }
        var schema = GetSchema();
        var setter = $"{CalculateSimpleSetter(Support.TestPath("xmpbox",
      this.fieldName))}Property";
        var value = GetJavaValue(this.type);
        var asp = this.typeMapping.InstanciateSimpleProperty(
            Support.TestPath("xmpbox", schema.Namespace),
            Support.TestPath("xmpbox", schema.Prefix),
            Support.TestPath("xmpbox", this.fieldName),
            value,
            this.type
        );
        var set = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setter),
            this.type.ImplementingClass
        );
        set.Invoke(schema, new object?[] { asp });
        var stored =
            (AbstractSimpleProperty)schema.GetProperty(Support.TestPath("xmpbox", this.fieldName));
        JavaAssertions.Equal(value, stored.Value, null);
        var getter = $"{CalculateSimpleGetter(Support.TestPath("xmpbox",
      this.fieldName))}Property";
        var get = Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getter));
        var result = get.Invoke(schema, new object?[] { });
        JavaAssertions.True(this.type.ImplementingClass.IsAssignableFrom(result.GetType()), null);
        JavaAssertions.Equal(asp, result, null);
    }

    public virtual void TestPropertySetterInArray() {
        InternalTestPropertySetterInArray();
    }

    public virtual void TestRandomPropertySetterInArray() {
        InitializeSeed(new Tests.JavaRandom());
        for (int i = 0; i < AbstractTypeTester.RandLoopCount; i++) {
            InternalTestPropertySetterInArray();
        }
    }

    void InternalTestPropertySetterInArray() {
        if (this.cardinality == Cardinality.Simple) {
            return;
        }
        var schema = GetSchema();
        var setter = $"add{CalculateFieldNameForMethod(Support.TestPath("xmpbox",
      this.fieldName))}";
        var value1 = GetJavaValue(this.type);
        var set = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setter),
            GetJavaType(this.type)
        );
        set.Invoke(schema, new object?[] { value1 });
        var getter = $"{CalculateArrayGetter(Support.TestPath("xmpbox",
      this.fieldName))}Property";
        var getcp = Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getter));
        var ocp = getcp.Invoke(schema, new object?[] { });
        JavaAssertions.True(ocp is ArrayProperty, null);
        var cp = (ArrayProperty)ocp;
        JavaAssertions.Equal(1, cp.Container.AllProperties.Count, null);
        var value2 = GetJavaValue(this.type);
        set.Invoke(schema, new object?[] { value2 });
        JavaAssertions.Equal(2, cp.Container.AllProperties.Count, null);
        var remover =
            $"remove{CalculateFieldNameForMethod(Support.TestPath("xmpbox",
      this.fieldName))}";
        var remove = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", remover),
            GetJavaType(this.type)
        );
        remove.Invoke(schema, new object?[] { value1 });
        JavaAssertions.Equal(1, cp.Container.AllProperties.Count, null);
    }

    protected internal virtual string GetPropertyQualifiedName(string name) {
        var schema = GetSchema();
        var sb = new StringBuilder();
        sb.Append(Support.TestPath("xmpbox", schema.Prefix))
            .Append(Support.TestPath("xmpbox", ":"))
            .Append(Support.TestPath("xmpbox", name));
        return sb.ToString();
    }

    void InternalTestSetterSimple() {
        if (this.cardinality != Cardinality.Simple) {
            return;
        }
        if (this.schemaClass == typeof(PhotoshopSchema)
            && ("Urgency" == this.fieldName
                || "ColorMode" == this.fieldName
                || "DateCreated" == this.fieldName
            )
        ) {
            return;
        }
        var schema = GetSchema();
        var setter = CalculateSimpleSetter(Support.TestPath("xmpbox", this.fieldName));
        var value = GetJavaValue(this.type);
        var set = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setter),
            typeof(string)
        );
        set.Invoke(schema, new object?[] { value });
        var stored =
            (AbstractSimpleProperty)schema.GetProperty(Support.TestPath("xmpbox", this.fieldName));
        JavaAssertions.Equal(value, stored.Value, null);
        var getter = CalculateSimpleGetter(Support.TestPath("xmpbox", this.fieldName));
        var get = Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getter));
        var result = get.Invoke(schema, new object?[] { });
        JavaAssertions.Equal(value, result, null);
    }
}
