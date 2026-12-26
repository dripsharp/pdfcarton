// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Reflection;
using System.Text;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public abstract class AbstractTypeTester {
    const long COUNTER_SEED = 0;

    static readonly long MAX_COUNTER = long.MaxValue;

    public const int RandLoopCount = 50;

    Tests.JavaRandom counterRandom = new Tests.JavaRandom(COUNTER_SEED);

    protected internal virtual void InitializeSeed(Tests.JavaRandom rand) {
        this.counterRandom = rand;
    }

    public virtual string CalculateSimpleGetter(string name) {
        var sb = new StringBuilder(3 + name.Length);
        sb.Append("get")
            .Append(
                Support.TestPath(
                    "xmpbox",
                    CalculateFieldNameForMethod(Support.TestPath("xmpbox", name))
                )
            );
        return sb.ToString();
    }

    public virtual string CalculateArrayGetter(string name) {
        var sb = new StringBuilder(4 + name.Length);
        var fn = CalculateFieldNameForMethod(Support.TestPath("xmpbox", name));
        sb.Append("get").Append(Support.TestPath("xmpbox", fn));
        if (!fn.EndsWith("s", StringComparison.Ordinal)) {
            sb.Append("s");
        }
        return sb.ToString();
    }

    public virtual string CalculateSimpleSetter(string name) {
        var sb = new StringBuilder(3 + name.Length);
        sb.Append("set")
            .Append(
                Support.TestPath(
                    "xmpbox",
                    CalculateFieldNameForMethod(Support.TestPath("xmpbox", name))
                )
            );
        return sb.ToString();
    }

    public virtual string CalculateFieldNameForMethod(string name) {
        var sb = new StringBuilder(name.Length);
        sb.Append(Support.TestPath("xmpbox", name.Substring(0, 1).ToUpper()))
            .Append(Support.TestPath("xmpbox", name.Substring(1)));
        return sb.ToString();
    }

    public virtual Type GetJavaType(XmpType type) {
        if (type.GetImplementingClass() == typeof(TextType)) {
            return typeof(string);
        } else {
            if (type.GetImplementingClass() == typeof(DateType)) {
                return typeof(DateTimeOffset?);
            } else {
                if (type.GetImplementingClass() == typeof(IntegerType)) {
                    return typeof(int);
                } else {
                    if (typeof(TextType).IsAssignableFrom(type.GetImplementingClass())) {
                        return typeof(string);
                    } else {
                        throw new ArgumentException(
                            Support.TestPath(
                                "xmpbox",
                                $"Type not expected in test : {JavaCompat.StringValueOf(type.GetImplementingClass())}"
                            )
                        );
                    }
                }
            }
        }
    }

    public virtual object GetJavaValue(XmpType type) {
        if (typeof(TextType).IsAssignableFrom(type.GetImplementingClass())) {
            return $"Text_String_{JavaCompat.IntegralRemainder(this.counterRandom.NextLong(),
        MAX_COUNTER)}";
        } else {
            if (type.GetImplementingClass() == typeof(DateType)) {
                DateTimeOffset? calendar = DateTimeOffset.Now;
                calendar = Support.CalendarFromUnixTimeMilliseconds(
                    JavaCompat.IntegralRemainder(this.counterRandom.NextLong(), MAX_COUNTER)
                );
                return calendar;
            } else {
                if (type.GetImplementingClass() == typeof(IntegerType)) {
                    return this.counterRandom.NextInt();
                } else {
                    throw new ArgumentException(
                        Support.TestPath(
                            "xmpbox",
                            $"Type not expected in test : {JavaCompat.StringValueOf(type.GetImplementingClass())}"
                        )
                    );
                }
            }
        }
    }

    public virtual IList<FieldInfo> GetXmpFields(Type clz) {
        var fields = clz.GetFields();
        IList<FieldInfo> result = new List<FieldInfo>(fields.Length);
        foreach (var field in fields) {
            if (JavaCompat.FieldGetAnnotation<IPropertyType>(field, typeof(IPropertyType)) != null) {
                result.Add(field);
            }
        }
        return result;
    }

    public AbstractTypeTester() { }
}
