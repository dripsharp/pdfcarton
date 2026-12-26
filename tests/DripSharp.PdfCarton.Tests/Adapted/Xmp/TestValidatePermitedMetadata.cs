// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Reflection;
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp;

public class TestValidatePermitedMetadata {
    internal static ICollection<object[]> InitializeParameters() {
        IList<object[]> @params = new List<object[]>();
        var @is = Support.ResourceStream(
            typeof(TestValidatePermitedMetadata),
            Support.TestPath("xmpbox", "/permited_metadata.txt")
        );
        var reader = Support.NewInputStreamReader(@is, JavaStandardCharsets.ISO88591);
        var line = reader.ReadLine();
        while (line != null) {
            if (line.StartsWith(Support.TestPath("xmpbox", "http://"), StringComparison.Ordinal)) {
                var pos = JavaCompat.StringLastIndexOf(line, (int)':');
                var spos = JavaCompat.StringLastIndexOf(line, (int)'/', pos);
                var @namespace = line.Substring(0, spos + 1);
                var preferred = JavaCompat.StringSubstring(line, spos + 1, pos);
                var fieldname = line.Substring(pos + 1);
                @params.Add(new string[] { @namespace, preferred, fieldname });
            }
            line = reader.ReadLine();
        }
        return @params;
    }

    internal virtual void CheckExistence(string @namespace, string preferred, string fieldname) {
        var xmpmd = new XMPMetadata();
        var mapping = new TypeMapping(xmpmd);
        var factory = mapping.GetSchemaFactory(Support.TestPath("xmpbox", @namespace));
        JavaAssertions.NotNull(
            factory,
            Support.TestPath("xmpbox", $"Schema not existing: {@namespace}")
        );
        var schema = factory.CreateXMPSchema(xmpmd, "aa");
        JavaAssertions.Equal(preferred, schema.PreferedPrefix, null);
        bool found = false;
        var clz = ((object)schema).GetType();
        foreach (var dfield in clz.GetFields(
            BindingFlags.Instance
                | BindingFlags.Static
                | BindingFlags.Public
                | BindingFlags.NonPublic
                | BindingFlags.DeclaredOnly
        )) {
            var ptype = JavaCompat.FieldGetAnnotation<IPropertyType>(dfield, typeof(IPropertyType));
            if (ptype != null) {
                if (JavaCompat.Equals(typeof(string), dfield.FieldType)) {
                    var value = (string)dfield.GetValue(clz);
                    if (fieldname == value) {
                        found = true;
                        break;
                    }
                } else {
                    throw new ArgumentException(
                        Support.TestPath("xmpbox", $"Should be a string : {dfield.Name}")
                    );
                }
            }
        }
        var msg = JavaCompat.JavaStringFormat(
            "Did not find field definition for '%s' in %s (%s)",
            fieldname,
            clz.Name,
            @namespace
        );
        JavaAssertions.True(found, Support.TestPath("xmpbox", msg));
    }

    public static IEnumerable<object[]> __Data_071c0541a8bc3d8a() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<string>(row[1]),
                Support.TheoryArgument<string>(row[2]),
            };
        }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_071c0541a8bc3d8a))]
    public void __Upstream_2608205338_b66d1360c0f4a5ea(
        string @namespace,
        string preferred,
        string fieldname
    ) {
        try {
            CheckExistence(@namespace, preferred, fieldname);
        } finally { }
    }
}
