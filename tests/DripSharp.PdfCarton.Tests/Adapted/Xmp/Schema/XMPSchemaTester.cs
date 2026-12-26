// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp.Schema;

class XMPSchemaTester {
    readonly XMPMetadata metadata = null;

    readonly XMPSchema schema = null;

    readonly Type schemaClass = null;

    readonly string property = null;

    readonly IPropertyType type = null;

    readonly object value = null;

    internal XMPSchemaTester(
        XMPMetadata metadata,
        XMPSchema schema,
        Type schemaClass,
        string property,
        IPropertyType type,
        object value
    ) {
        this.metadata = metadata;
        this.schema = schema;
        this.schemaClass = schemaClass;
        this.property = property;
        this.type = type;
        this.value = value;
    }

    public static IPropertyType CreatePropertyType(Types.Types type) {
        return TypeMapping.CreatePropertyType(type, Cardinality.Simple);
    }

    public static IPropertyType CreatePropertyType(Types.Types type, Cardinality card) {
        return TypeMapping.CreatePropertyType(type, card);
    }

    public virtual void TestGetSetValue() {
        if (this.type.Type == Types.Types.Text && this.type.Card() == Cardinality.Simple) {
            TestGetSetTextValue();
        } else {
            if (this.type.Type == Types.Types.Boolean && this.type.Card() == Cardinality.Simple) {
                TestGetSetBooleanValue();
            } else {
                if (this.type.Type == Types.Types.Integer && this.type.Card() == Cardinality.Simple) {
                    TestGetSetIntegerValue();
                } else {
                    if (this.type.Type == Types.Types.Date && this.type.Card() == Cardinality.Simple) {
                        TestGetSetDateValue();
                    } else {
                        if (this.type.Type == Types.Types.Uri && this.type.Card() == Cardinality.Simple) {
                            TestGetSetTextValue();
                        } else {
                            if (this.type.Type == Types.Types.Url
                                && this.type.Card() == Cardinality.Simple
                            ) {
                                TestGetSetTextValue();
                            } else {
                                if (this.type.Type == Types.Types.AgentName
                                    && this.type.Card() == Cardinality.Simple
                                ) {
                                    TestGetSetTextValue();
                                } else {
                                    if (this.type.Type == Types.Types.LangAlt
                                        && this.type.Card() == Cardinality.Simple
                                    ) { } else {
                                        if (this.type.Type == Types.Types.ResourceRef
                                            && this.type.Card() == Cardinality.Simple
                                        ) { } else {
                                            if (this.type.Card() != Cardinality.Simple) { } else {
                                                throw new ArgumentException(
                                                    Support.TestPath(
                                                        "xmpbox",
                                                        $"Unknown type : {JavaCompat.StringValueOf(this.type)}"
                                                    )
                                                );
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    public virtual void TestGetSetProperty() {
        if (this.type.Type == Types.Types.Text && this.type.Card() == Cardinality.Simple) {
            TestGetSetTextProperty();
        } else {
            if (this.type.Type == Types.Types.Uri && this.type.Card() == Cardinality.Simple) {
                TestGetSetURIProperty();
            } else {
                if (this.type.Type == Types.Types.Url && this.type.Card() == Cardinality.Simple) {
                    TestGetSetURLProperty();
                } else {
                    if (this.type.Type == Types.Types.AgentName
                        && this.type.Card() == Cardinality.Simple
                    ) {
                        TestGetSetAgentNameProperty();
                    } else {
                        if (this.type.Type == Types.Types.Boolean
                            && this.type.Card() == Cardinality.Simple
                        ) {
                            TestGetSetBooleanProperty();
                        } else {
                            if (this.type.Type == Types.Types.Integer
                                && this.type.Card() == Cardinality.Simple
                            ) {
                                TestGetSetIntegerProperty();
                            } else {
                                if (this.type.Type == Types.Types.Date
                                    && this.type.Card() == Cardinality.Simple
                                ) {
                                    TestGetSetDateProperty();
                                } else {
                                    if (this.type.Type == Types.Types.Text
                                        && this.type.Card() == Cardinality.Seq
                                    ) {
                                        TestGetSetTextListValue("seq");
                                    } else {
                                        if (this.type.Type == Types.Types.Version
                                            && this.type.Card() == Cardinality.Seq
                                        ) {
                                            TestGetSetTextListValue("seq");
                                        } else {
                                            if (this.type.Type == Types.Types.Text
                                                && this.type.Card() == Cardinality.Bag
                                            ) {
                                                TestGetSetTextListValue("bag");
                                            } else {
                                                if (this.type.Type == Types.Types.ProperName
                                                    && this.type.Card() == Cardinality.Bag
                                                ) {
                                                    TestGetSetTextListValue("bag");
                                                } else {
                                                    if (this.type.Type == Types.Types.XPath
                                                        && this.type.Card() == Cardinality.Bag
                                                    ) {
                                                        TestGetSetTextListValue("bag");
                                                    } else {
                                                        if (this.type.Type == Types.Types.Date
                                                            && this.type.Card() == Cardinality.Seq
                                                        ) {
                                                            TestGetSetDateListValue("seq");
                                                        } else {
                                                            if (this.type.Type
                                                                    == Types.Types.LangAlt
                                                                && this.type.Card()
                                                                    == Cardinality.Simple
                                                            ) {
                                                                TestGetSetLangAltValue();
                                                            } else {
                                                                if (this.type.Type
                                                                        == Types.Types.Thumbnail
                                                                    && this.type.Card()
                                                                        == Cardinality.Alt
                                                                ) {
                                                                    TestGetSetThumbnail();
                                                                } else {
                                                                    throw new ArgumentException(
                                                                        Support.TestPath(
                                                                            "xmpbox",
                                                                            $"Unknown type : {JavaCompat.StringValueOf(this.type)}"
                                                                        )
                                                                    );
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        var fields = this.schemaClass.GetFields();
        foreach (var field in fields) {
            if (JavaCompat.MemberIsAnnotationPresent(field, typeof(IPropertyType))
                && !JavaCompat.Equals(field.GetValue(this.schema), this.property)
            ) {
                var pt = JavaCompat.FieldGetAnnotation<IPropertyType>(field, typeof(IPropertyType));
                if (pt.Type == Types.Types.LangAlt) { } else {
                    if (pt.Type == Types.Types.Thumbnail && pt.Card() == Cardinality.Alt) { } else {
                        if (pt.Type == Types.Types.ResourceRef) { } else {
                            if (pt.Type == Types.Types.Version && pt.Card() == Cardinality.Seq) { } else {
                                var spt = RetrievePropertyType(
                                    Support.TestPath(
                                        "xmpbox",
                                        JavaCompat.StringValueOf(field.GetValue(this.schema))
                                    )
                                );
                                var getNameProperty =
                                    $"get{PrepareName(Support.TestPath("xmpbox",
                  JavaCompat.StringValueOf(field.GetValue(this.schema))),
                  spt)}Property";
                                var getMethod = Support.ReflectMethod(
                                    this.schemaClass,
                                    Support.TestPath("xmpbox", getNameProperty)
                                );
                                JavaAssertions.Null(
                                    getMethod.Invoke(this.schema, new object?[] { }),
                                    Support.TestPath(
                                        "xmpbox",
                                        $"{getNameProperty} should return null when testing {this.property}"
                                    )
                                );
                                var getNameValue =
                                    $"get{PrepareName(Support.TestPath("xmpbox",
                  JavaCompat.StringValueOf(field.GetValue(this.schema))),
                  spt)}";
                                getMethod = Support.ReflectMethod(
                                    this.schemaClass,
                                    Support.TestPath("xmpbox", getNameValue)
                                );
                                JavaAssertions.NotNull(
                                    getMethod,
                                    Support.TestPath(
                                        "xmpbox",
                                        $"{getNameValue} method should exist"
                                    )
                                );
                                JavaAssertions.Null(
                                    getMethod.Invoke(this.schema, new object?[] { }),
                                    Support.TestPath(
                                        "xmpbox",
                                        $"{getNameValue} should return null when testing {this.property}"
                                    )
                                );
                            }
                        }
                    }
                }
            }
        }
    }

    protected internal virtual IPropertyType RetrievePropertyType(string prop) {
        var fields = this.schemaClass.GetFields();
        foreach (var field in fields) {
            if (JavaCompat.MemberIsAnnotationPresent(field, typeof(IPropertyType))) {
                var pt = JavaCompat.FieldGetAnnotation<IPropertyType>(field, typeof(IPropertyType));
                if (JavaCompat.Equals(field.GetValue(this.schema), prop)) {
                    return pt;
                }
            }
        }
        return this.type;
    }

    protected internal virtual string FirstUpper(string name) {
        var sb = new StringBuilder(name.Length);
        sb.Append(Support.TestPath("xmpbox", name.Substring(0, 1).ToUpper()));
        sb.Append(Support.TestPath("xmpbox", name.Substring(1)));
        return sb.ToString();
    }

    protected internal virtual string PrepareName(string prop, IPropertyType type) {
        var fu = FirstUpper(Support.TestPath("xmpbox", prop));
        var sb = new StringBuilder(fu.Length + 1);
        sb.Append(Support.TestPath("xmpbox", fu));
        if (fu.EndsWith("s", StringComparison.Ordinal)) { } else {
            if (fu.EndsWith("y", StringComparison.Ordinal)) { } else {
                if (type.Card() != Cardinality.Simple) {
                    sb.Append("s");
                }
            }
        }
        return sb.ToString();
    }

    protected internal virtual string SetMethod(string prop) {
        var sb = new StringBuilder(3 + prop.Length);
        sb.Append("set")
            .Append(
                Support.TestPath("xmpbox", PrepareName(Support.TestPath("xmpbox", prop), this.type))
            )
            .Append("Property");
        return sb.ToString();
    }

    protected internal virtual string AddMethod(string prop) {
        var fu = FirstUpper(Support.TestPath("xmpbox", prop));
        var sb = new StringBuilder(3 + prop.Length);
        sb.Append("add").Append(Support.TestPath("xmpbox", fu));
        return sb.ToString();
    }

    protected internal virtual string GetMethod(string prop) {
        var fu = FirstUpper(Support.TestPath("xmpbox", prop));
        var sb = new StringBuilder(3 + prop.Length);
        sb.Append("get").Append(Support.TestPath("xmpbox", fu)).Append("Property");
        return sb.ToString();
    }

    protected internal virtual string SetValueMethod(string prop) {
        var fu = FirstUpper(Support.TestPath("xmpbox", prop));
        var sb = new StringBuilder(8 + prop.Length);
        sb.Append("set").Append(Support.TestPath("xmpbox", fu));
        return sb.ToString();
    }

    protected internal virtual string GetValueMethod(string prop) {
        var sb = new StringBuilder(8 + prop.Length);
        sb.Append("get")
            .Append(
                Support.TestPath("xmpbox", PrepareName(Support.TestPath("xmpbox", prop), this.type))
            );
        return sb.ToString();
    }

    protected internal virtual string AddToValueMethod(string prop) {
        var fu = FirstUpper(Support.TestPath("xmpbox", prop));
        var sb = new StringBuilder(10 + prop.Length);
        sb.Append("add").Append(Support.TestPath("xmpbox", fu));
        return sb.ToString();
    }

    protected internal virtual void TestGetSetBooleanProperty() {
        var setName = SetMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetMethod(Support.TestPath("xmpbox", this.property));
        var bt = new BooleanType(
            this.metadata,
            (string)null,
            Support.TestPath("xmpbox", this.schema.Prefix),
            Support.TestPath("xmpbox", this.property),
            this.value
        );
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(BooleanType)
        );
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        setMethod.Invoke(this.schema, new object?[] { bt });
        var found = ((BooleanType)getMethod.Invoke(this.schema, new object?[] { })).Value;
        JavaAssertions.Equal(this.value, found, null);
    }

    protected internal virtual void TestGetSetDateProperty() {
        var setName = SetMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetMethod(Support.TestPath("xmpbox", this.property));
        var dt = new DateType(
            this.metadata,
            (string)null,
            Support.TestPath("xmpbox", this.schema.Prefix),
            Support.TestPath("xmpbox", this.property),
            this.value
        );
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(DateType)
        );
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        setMethod.Invoke(this.schema, new object?[] { dt });
        var found = ((DateType)getMethod.Invoke(this.schema, new object?[] { })).Value;
        JavaAssertions.Equal(this.value, found, null);
    }

    protected internal virtual void TestGetSetIntegerProperty() {
        var setName = SetMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetMethod(Support.TestPath("xmpbox", this.property));
        var it = new IntegerType(
            this.metadata,
            (string)null,
            Support.TestPath("xmpbox", this.schema.Prefix),
            Support.TestPath("xmpbox", this.property),
            this.value
        );
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(IntegerType)
        );
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        setMethod.Invoke(this.schema, new object?[] { it });
        var found = ((IntegerType)getMethod.Invoke(this.schema, new object?[] { })).Value;
        JavaAssertions.Equal(this.value, found, null);
    }

    protected internal virtual void TestGetSetTextProperty() {
        var setName = SetMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetMethod(Support.TestPath("xmpbox", this.property));
        var tt = this.metadata.TypeMapping.CreateText(
            (string)null,
            Support.TestPath("xmpbox", this.schema.Prefix),
            Support.TestPath("xmpbox", this.property),
            (string)this.value
        );
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(TextType)
        );
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        setMethod.Invoke(this.schema, new object?[] { tt });
        var found = ((TextType)getMethod.Invoke(this.schema, new object?[] { })).StringValue;
        JavaAssertions.Equal(this.value, found, null);
    }

    protected internal virtual void TestGetSetURIProperty() {
        var setName = SetMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetMethod(Support.TestPath("xmpbox", this.property));
        var tt = this.metadata.TypeMapping.CreateURI(
            (string)null,
            Support.TestPath("xmpbox", this.schema.Prefix),
            Support.TestPath("xmpbox", this.property),
            (string)this.value
        );
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(URIType)
        );
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        setMethod.Invoke(this.schema, new object?[] { tt });
        var found = ((TextType)getMethod.Invoke(this.schema, new object?[] { })).StringValue;
        JavaAssertions.Equal(this.value, found, null);
    }

    protected internal virtual void TestGetSetURLProperty() {
        var setName = SetMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetMethod(Support.TestPath("xmpbox", this.property));
        var tt = this.metadata.TypeMapping.CreateURL(
            (string)null,
            Support.TestPath("xmpbox", this.schema.Prefix),
            Support.TestPath("xmpbox", this.property),
            (string)this.value
        );
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(URLType)
        );
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        setMethod.Invoke(this.schema, new object?[] { tt });
        var found = ((TextType)getMethod.Invoke(this.schema, new object?[] { })).StringValue;
        JavaAssertions.Equal(this.value, found, null);
    }

    protected internal virtual void TestGetSetAgentNameProperty() {
        var setName = SetMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetMethod(Support.TestPath("xmpbox", this.property));
        var tt = this.metadata.TypeMapping.CreateAgentName(
            (string)null,
            Support.TestPath("xmpbox", this.schema.Prefix),
            Support.TestPath("xmpbox", this.property),
            (string)this.value
        );
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(AgentNameType)
        );
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        setMethod.Invoke(this.schema, new object?[] { tt });
        var found = ((AgentNameType)getMethod.Invoke(this.schema, new object?[] { })).StringValue;
        JavaAssertions.Equal(this.value, found, null);
    }

    protected internal virtual void TestGetSetTextListValue(string tp) {
        var setName = AddToValueMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetValueMethod(Support.TestPath("xmpbox", this.property));
        var svalue = (string[])this.value;
        Array.Sort(svalue);
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(string)
        );
        foreach (var @string in svalue) {
            setMethod.Invoke(this.schema, new object?[] { @string });
        }
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        var fields = JavaCompat.CastList<string>(getMethod.Invoke(this.schema, new object?[] { }));
        foreach (var field in fields) {
            JavaAssertions.True(
                Array.BinarySearch(svalue, field) >= 0,
                Support.TestPath("xmpbox", $"{field} should be found in list")
            );
        }
    }

    protected internal virtual void TestGetSetDateListValue(string tp) {
        var setName = AddToValueMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetValueMethod(Support.TestPath("xmpbox", this.property));
        var svalue = (DateTimeOffset?[])this.value;
        Array.Sort(svalue);
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(DateTimeOffset?)
        );
        foreach (var inst in svalue) {
            setMethod.Invoke(this.schema, new object?[] { inst });
        }
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        var fields =
            JavaCompat.CastList<DateTimeOffset?>(getMethod.Invoke(this.schema, new object?[] { }));
        foreach (var field in fields) {
            JavaAssertions.True(
                Array.BinarySearch(svalue, field) >= 0,
                Support.TestPath(
                    "xmpbox",
                    $"{JavaCompat.StringValueOf(field)} should be found in list"
                )
            );
        }
    }

    protected internal virtual void TestGetSetThumbnail() {
        var addName = AddMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetMethod(Support.TestPath("xmpbox", this.property));
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", addName),
            typeof(int),
            typeof(int),
            typeof(string),
            typeof(string)
        );
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        int height = 162;
        int width = 400;
        string format = "JPEG";
        string img = "/9j/4AAQSkZJRgABAgEASABIAAD";
        setMethod.Invoke(this.schema, new object?[] { height, width, format, img });
        var found =
            JavaCompat.CastList<ThumbnailType>(getMethod.Invoke(this.schema, new object?[] { }));
        JavaAssertions.Equal(1, found.Count, null);
        var t1 = found[0];
        JavaAssertions.Equal(height, t1.Height, null);
        JavaAssertions.Equal(width, t1.Width, null);
        JavaAssertions.Equal(format, t1.Format, null);
        JavaAssertions.Equal(img, t1.Image, null);
    }

    protected internal virtual void TestGetSetLangAltValue() {
        var setName = AddToValueMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetValueMethod(Support.TestPath("xmpbox", this.property));
        var svalue = JavaCompat.CastDictionary<string, string>(this.value);
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(string),
            typeof(string)
        );
        foreach (var inst in JavaCompat.MapEntrySet(svalue)) {
            setMethod.Invoke(this.schema, new object?[] { inst.Key, inst.Value });
        }
        var getLanguagesName = $"get{FirstUpper(Support.TestPath("xmpbox", this.property))}Languages";
        var getLanguages =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getLanguagesName));
        var lgs = JavaCompat.CastList<string>(getLanguages.Invoke(this.schema, new object?[] { }));
        foreach (var @string in lgs) {
            var getMethod = Support.ReflectMethod(
                this.schemaClass,
                Support.TestPath("xmpbox", getName),
                typeof(string)
            );
            var res = (string)getMethod.Invoke(this.schema, new object?[] { @string });
            JavaAssertions.Equal(res, JavaCompat.MapGet(svalue, @string), null);
        }
    }

    protected internal virtual void TestGetSetURLValue() {
        var setName = AddToValueMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetValueMethod(Support.TestPath("xmpbox", this.property));
        var svalue = (string)this.value;
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(string),
            typeof(string)
        );
        setMethod.Invoke(this.schema, new object?[] { this.property, svalue });
        var getLanguagesName = $"get{FirstUpper(Support.TestPath("xmpbox", this.property))}Languages";
        var getLanguages =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getLanguagesName));
        var lgs = JavaCompat.CastList<string>(getLanguages.Invoke(this.schema, new object?[] { }));
        foreach (var @string in lgs) {
            var getMethod = Support.ReflectMethod(
                this.schemaClass,
                Support.TestPath("xmpbox", getName),
                typeof(string)
            );
            var res = (string)getMethod.Invoke(this.schema, new object?[] { @string });
            JavaAssertions.Equal(res, svalue, null);
        }
    }

    protected internal virtual void TestGetSetTextValue() {
        var setName = SetValueMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetValueMethod(Support.TestPath("xmpbox", this.property));
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(string)
        );
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        setMethod.Invoke(this.schema, new object?[] { this.value });
        var found = (string)getMethod.Invoke(this.schema, new object?[] { });
        JavaAssertions.Equal(this.value, found, null);
    }

    protected internal virtual void TestGetSetBooleanValue() {
        var setName = SetValueMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetValueMethod(Support.TestPath("xmpbox", this.property));
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(bool)
        );
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        setMethod.Invoke(this.schema, new object?[] { this.value });
        var found = ((bool?)getMethod.Invoke(this.schema, new object?[] { })).Value;
        JavaAssertions.Equal(this.value, found, null);
    }

    protected internal virtual void TestGetSetDateValue() {
        var setName = SetValueMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetValueMethod(Support.TestPath("xmpbox", this.property));
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(DateTimeOffset?)
        );
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        setMethod.Invoke(this.schema, new object?[] { this.value });
        var found = (DateTimeOffset?)getMethod.Invoke(this.schema, new object?[] { });
        JavaAssertions.Equal(this.value, found, null);
    }

    protected internal virtual void TestGetSetIntegerValue() {
        var setName = SetValueMethod(Support.TestPath("xmpbox", this.property));
        var getName = GetValueMethod(Support.TestPath("xmpbox", this.property));
        var setMethod = Support.ReflectMethod(
            this.schemaClass,
            Support.TestPath("xmpbox", setName),
            typeof(int)
        );
        var getMethod =
            Support.ReflectMethod(this.schemaClass, Support.TestPath("xmpbox", getName));
        setMethod.Invoke(this.schema, new object?[] { this.value });
        var found = ((int?)getMethod.Invoke(this.schema, new object?[] { })).Value;
        JavaAssertions.Equal(this.value, found, null);
    }
}
