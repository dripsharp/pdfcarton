// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class XMPSchemaTest {
    readonly XMPMetadata parent = XMPMetadata.CreateXMPMetadata();

    readonly XMPSchema schem;

    internal virtual void TestBagManagement() {
        string bagName = "BAGTEST";
        string value1 = "valueOne";
        string value2 = "valueTwo";
        this.schem.AddBagValue(
            Support.TestPath("xmpbox", bagName),
            this.schem.Metadata.TypeMapping.CreateText(
                (string)null,
                "rdf",
                "li",
                Support.TestPath("xmpbox", value1)
            )
        );
        this.schem.AddQualifiedBagValue(
            Support.TestPath("xmpbox", bagName),
            Support.TestPath("xmpbox", value2)
        );
        var values = this.schem.GetUnqualifiedBagValueList(Support.TestPath("xmpbox", bagName));
        JavaAssertions.Equal(value1, values[0], null);
        JavaAssertions.Equal(value2, values[1], null);
        this.schem.RemoveUnqualifiedBagValue(
            Support.TestPath("xmpbox", bagName),
            Support.TestPath("xmpbox", value1)
        );
        var values2 = this.schem.GetUnqualifiedBagValueList(Support.TestPath("xmpbox", bagName));
        JavaAssertions.Equal(1, values2.Count, null);
        JavaAssertions.Equal(value2, values2[0], null);
    }

    internal virtual void TestArrayList() {
        var meta = XMPMetadata.CreateXMPMetadata();
        var newSeq = meta.TypeMapping.CreateArrayProperty(
            (string)null,
            "nsSchem",
            "seqType",
            Cardinality.Seq
        );
        var tm = meta.TypeMapping;
        var li1 = tm.CreateText((string)null, "rdf", "li", "valeur1");
        var li2 = tm.CreateText((string)null, "rdf", "li", "valeur2");
        newSeq.Container.AddProperty(li1);
        newSeq.Container.AddProperty(li2);
        this.schem.AddProperty(newSeq);
        var list = this.schem.GetUnqualifiedArrayList("seqType");
        JavaAssertions.True(JavaCompat.CollectionContains(list, li1), null);
        JavaAssertions.True(JavaCompat.CollectionContains(list, li2), null);
    }

    internal virtual void TestSeqManagement() {
        DateTimeOffset? date = DateTimeOffset.Now;
        var @bool = this.parent.TypeMapping.CreateBoolean((string)null, "rdf", "li", true);
        string textVal = "seqValue";
        string seqName = "SEQNAME";
        this.schem.AddUnqualifiedSequenceDateValue(Support.TestPath("xmpbox", seqName), date);
        this.schem.AddUnqualifiedSequenceValue(Support.TestPath("xmpbox", seqName), @bool);
        this.schem.AddUnqualifiedSequenceValue(
            Support.TestPath("xmpbox", seqName),
            Support.TestPath("xmpbox", textVal)
        );
        var dates =
            this.schem.GetUnqualifiedSequenceDateValueList(Support.TestPath("xmpbox", seqName));
        JavaAssertions.Equal(1, dates.Count, null);
        JavaAssertions.Equal(date, dates[0], null);
        var values =
            this.schem.GetUnqualifiedSequenceValueList(Support.TestPath("xmpbox", seqName));
        JavaAssertions.Equal(3, values.Count, null);
        JavaAssertions.Equal(DateConverter.ToISO8601(date), values[0], null);
        JavaAssertions.Equal(@bool.StringValue, values[1], null);
        JavaAssertions.Equal(textVal, values[2], null);
        this.schem.RemoveUnqualifiedSequenceDateValue(Support.TestPath("xmpbox", seqName), date);
        JavaAssertions.Equal(
            0,
            this.schem
                .GetUnqualifiedSequenceDateValueList(Support.TestPath("xmpbox", seqName))
                .Count,
            null
        );
        this.schem.RemoveUnqualifiedSequenceValue(Support.TestPath("xmpbox", seqName), @bool);
        this.schem.RemoveUnqualifiedSequenceValue(
            Support.TestPath("xmpbox", seqName),
            Support.TestPath("xmpbox", textVal)
        );
        JavaAssertions.Equal(
            0,
            this.schem.GetUnqualifiedSequenceValueList(Support.TestPath("xmpbox", seqName)).Count,
            null
        );
    }

    internal virtual void RdfAboutTest() {
        JavaAssertions.Equal("", this.schem.AboutValue, null);
        string about = "about";
        this.schem.SetAboutAsSimple(Support.TestPath("xmpbox", about));
        JavaAssertions.Equal(about, this.schem.AboutValue, null);
        this.schem.SetAboutAsSimple("");
        JavaAssertions.Equal("", this.schem.AboutValue, null);
        this.schem.SetAboutAsSimple((string)null);
        JavaAssertions.Equal("", this.schem.AboutValue, null);
    }

    internal virtual void TestBadRdfAbout() {
        JavaAssertions.Throws<BadFieldValueException>(
            () => {
                this.schem.SetAbout(new Types.Attribute((string)null, "about", ""));
            },
            null
        );
    }

    internal virtual void TestSetSpecifiedSimpleTypeProperty() {
        string prop = "testprop";
        string val = "value";
        string val2 = "value2";
        this.schem.SetTextPropertyValueAsSimple(
            Support.TestPath("xmpbox", prop),
            Support.TestPath("xmpbox", val)
        );
        JavaAssertions.Equal(
            val,
            this.schem.GetUnqualifiedTextPropertyValue(Support.TestPath("xmpbox", prop)),
            null
        );
        this.schem.SetTextPropertyValueAsSimple(
            Support.TestPath("xmpbox", prop),
            Support.TestPath("xmpbox", val2)
        );
        JavaAssertions.Equal(
            val2,
            this.schem.GetUnqualifiedTextPropertyValue(Support.TestPath("xmpbox", prop)),
            null
        );
        this.schem.SetTextPropertyValueAsSimple(Support.TestPath("xmpbox", prop), (string)null);
        JavaAssertions.Null(
            this.schem.GetUnqualifiedTextProperty(Support.TestPath("xmpbox", prop)),
            null
        );
    }

    internal virtual void TestSpecifiedSimplePropertyFormer() {
        string prop = "testprop";
        string val = "value";
        string val2 = "value2";
        this.schem.SetTextPropertyValueAsSimple(
            Support.TestPath("xmpbox", prop),
            Support.TestPath("xmpbox", val)
        );
        var text = this.schem.Metadata.TypeMapping.CreateText(
            (string)null,
            Support.TestPath("xmpbox", this.schem.Prefix),
            Support.TestPath("xmpbox", prop),
            "value2"
        );
        this.schem.SetTextProperty(text);
        JavaAssertions.Equal(
            val2,
            this.schem.GetUnqualifiedTextPropertyValue(Support.TestPath("xmpbox", prop)),
            null
        );
        JavaAssertions.Equal(
            text,
            this.schem.GetUnqualifiedTextProperty(Support.TestPath("xmpbox", prop)),
            null
        );
    }

    internal virtual void TestAsSimpleMethods() {
        string @bool = "bool";
        bool boolVal = true;
        string date = "date";
        DateTimeOffset? dateVal = DateTimeOffset.Now;
        string integ = "integer";
        int i = 1;
        string langprop = "langprop";
        string lang = "x-default";
        string langVal = "langVal";
        string bagprop = "bagProp";
        string bagVal = "bagVal";
        string seqprop = "SeqProp";
        string seqPropVal = "seqval";
        string seqdate = "SeqDate";
        string prefSchem = "";
        this.schem.SetBooleanPropertyValueAsSimple(
            Support.TestPath("xmpbox", @bool),
            (bool?)boolVal
        );
        this.schem.SetDatePropertyValueAsSimple(Support.TestPath("xmpbox", date), dateVal);
        this.schem.SetIntegerPropertyValueAsSimple(Support.TestPath("xmpbox", integ), (int?)i);
        this.schem.SetUnqualifiedLanguagePropertyValue(
            Support.TestPath("xmpbox", langprop),
            Support.TestPath("xmpbox", lang),
            Support.TestPath("xmpbox", langVal)
        );
        this.schem.AddBagValueAsSimple(
            Support.TestPath("xmpbox", bagprop),
            Support.TestPath("xmpbox", bagVal)
        );
        this.schem.AddUnqualifiedSequenceValue(
            Support.TestPath("xmpbox", seqprop),
            Support.TestPath("xmpbox", seqPropVal)
        );
        this.schem.AddSequenceDateValueAsSimple(Support.TestPath("xmpbox", seqdate), dateVal);
        JavaAssertions.Equal(
            boolVal,
            this.schem.GetBooleanProperty(Support.TestPath("xmpbox", $"{prefSchem}{@bool}")).Value,
            null
        );
        JavaAssertions.Equal(
            dateVal,
            this.schem.GetDateProperty(Support.TestPath("xmpbox", $"{prefSchem}{date}")).Value,
            null
        );
        JavaAssertions.Equal(
            $"{i}",
            this.schem
                .GetIntegerProperty(Support.TestPath("xmpbox", $"{prefSchem}{integ}"))
                .StringValue,
            null
        );
        JavaAssertions.Equal(
            langVal,
            this.schem.GetUnqualifiedLanguagePropertyValue(
                Support.TestPath("xmpbox", langprop),
                Support.TestPath("xmpbox", lang)
            ),
            null
        );
        JavaAssertions.True(
            this.schem
                .GetUnqualifiedBagValueList(Support.TestPath("xmpbox", bagprop))
                .Contains(bagVal),
            null
        );
        JavaAssertions.True(
            this.schem
                .GetUnqualifiedSequenceValueList(Support.TestPath("xmpbox", seqprop))
                .Contains(seqPropVal),
            null
        );
        JavaAssertions.True(
            this.schem
                .GetUnqualifiedSequenceDateValueList(Support.TestPath("xmpbox", seqdate))
                .Contains(dateVal),
            null
        );
        JavaAssertions.True(
            this.schem
                .GetUnqualifiedLanguagePropertyLanguagesValue(Support.TestPath("xmpbox", langprop))
                .Contains(lang),
            null
        );
        JavaAssertions.Equal(
            boolVal,
            this.schem.GetBooleanPropertyValueAsSimple(Support.TestPath("xmpbox", @bool)),
            null
        );
        JavaAssertions.Equal(
            dateVal,
            this.schem.GetDatePropertyValueAsSimple(Support.TestPath("xmpbox", date)),
            null
        );
        JavaAssertions.Equal(
            i,
            this.schem.GetIntegerPropertyValueAsSimple(Support.TestPath("xmpbox", integ)),
            null
        );
        JavaAssertions.Equal(
            langVal,
            this.schem.GetUnqualifiedLanguagePropertyValue(
                Support.TestPath("xmpbox", langprop),
                Support.TestPath("xmpbox", lang)
            ),
            null
        );
        JavaAssertions.True(
            this.schem
                .GetUnqualifiedBagValueList(Support.TestPath("xmpbox", bagprop))
                .Contains(bagVal),
            null
        );
        JavaAssertions.True(
            this.schem
                .GetUnqualifiedSequenceValueList(Support.TestPath("xmpbox", seqprop))
                .Contains(seqPropVal),
            null
        );
        JavaAssertions.True(
            this.schem
                .GetUnqualifiedSequenceDateValueList(Support.TestPath("xmpbox", seqdate))
                .Contains(dateVal),
            null
        );
        JavaAssertions.True(
            this.schem
                .GetUnqualifiedLanguagePropertyLanguagesValue(Support.TestPath("xmpbox", langprop))
                .Contains(lang),
            null
        );
    }

    internal virtual void TestProperties() {
        JavaAssertions.Equal("nsURI", this.schem.Namespace, null);
        this.schem.AddNamespace(
            Support.TestPath("xmpbox", "http://www.w3.org/1999/02/22-rdf-syntax-ns#"),
            "rdf"
        );
        string aboutVal = "aboutTest";
        this.schem.SetAboutAsSimple(Support.TestPath("xmpbox", aboutVal));
        JavaAssertions.Equal(aboutVal, this.schem.AboutValue, null);
        var about = new Types.Attribute(
            Support.TestPath("xmpbox", XmpConstants.RdfNamespace),
            "about",
            "YEP"
        );
        this.schem.SetAbout(about);
        JavaAssertions.Equal(about, this.schem.AboutAttribute, null);
        string textProp = "textProp";
        string textPropVal = "TextPropTest";
        this.schem.SetTextPropertyValue(
            Support.TestPath("xmpbox", textProp),
            Support.TestPath("xmpbox", textPropVal)
        );
        JavaAssertions.Equal(
            textPropVal,
            this.schem.GetUnqualifiedTextPropertyValue(Support.TestPath("xmpbox", textProp)),
            null
        );
        var text =
            this.parent.TypeMapping.CreateText((string)null, "nsSchem", "textType", "GRINGO");
        this.schem.SetTextProperty(text);
        JavaAssertions.Equal(text, this.schem.GetUnqualifiedTextProperty("textType"), null);
        DateTimeOffset? dateVal = DateTimeOffset.Now;
        string date = "nsSchem:dateProp";
        this.schem.SetDatePropertyValue(Support.TestPath("xmpbox", date), dateVal);
        JavaAssertions.Equal(
            dateVal,
            this.schem.GetDatePropertyValue(Support.TestPath("xmpbox", date)),
            null
        );
        var dateType = this.parent.TypeMapping.CreateDate(
            (string)null,
            "nsSchem",
            "dateType",
            DateTimeOffset.Now
        );
        this.schem.SetDateProperty(dateType);
        JavaAssertions.Equal(dateType, this.schem.GetDateProperty("dateType"), null);
        string @bool = "nsSchem:booleanTestProp";
        bool boolVal = false;
        this.schem.SetBooleanPropertyValue(Support.TestPath("xmpbox", @bool), (bool?)boolVal);
        JavaAssertions.Equal(
            boolVal,
            this.schem.GetBooleanPropertyValue(Support.TestPath("xmpbox", @bool)),
            null
        );
        var boolType =
            this.parent.TypeMapping.CreateBoolean((string)null, "nsSchem", "boolType", false);
        this.schem.SetBooleanProperty(boolType);
        JavaAssertions.Equal(boolType, this.schem.GetBooleanProperty("boolType"), null);
        string intProp = "nsSchem:IntegerTestProp";
        int intPropVal = 5;
        this.schem.SetIntegerPropertyValue(Support.TestPath("xmpbox", intProp), (int?)intPropVal);
        JavaAssertions.Equal(
            intPropVal,
            this.schem.GetIntegerPropertyValue(Support.TestPath("xmpbox", intProp)),
            null
        );
        var intType = this.parent.TypeMapping.CreateInteger((string)null, "nsSchem", "intType", 5);
        this.schem.SetIntegerProperty(intType);
        JavaAssertions.Equal(intType, this.schem.GetIntegerProperty("intType"), null);
        JavaAssertions.Throws<BadFieldValueException>(
            () => this.schem.GetIntegerProperty("boolType"),
            null
        );
        JavaAssertions.Throws<BadFieldValueException>(
            () => this.schem.GetDateProperty("textType"),
            null
        );
        JavaAssertions.Throws<BadFieldValueException>(
            () => this.schem.GetBooleanProperty("dateType"),
            null
        );
    }

    internal virtual void TestAltProperties() {
        string altProp = "AltProp";
        string defaultLang = "x-default";
        string defaultVal = "Default Language";
        string usLang = "en-us";
        string usVal = "American Language";
        string frLang = "fr-fr";
        string frVal = "Lang fran\u00E7aise";
        this.schem.SetUnqualifiedLanguagePropertyValue(
            Support.TestPath("xmpbox", altProp),
            Support.TestPath("xmpbox", usLang),
            Support.TestPath("xmpbox", usVal)
        );
        this.schem.SetUnqualifiedLanguagePropertyValue(
            Support.TestPath("xmpbox", altProp),
            Support.TestPath("xmpbox", defaultLang),
            Support.TestPath("xmpbox", defaultVal)
        );
        this.schem.SetUnqualifiedLanguagePropertyValue(
            Support.TestPath("xmpbox", altProp),
            Support.TestPath("xmpbox", frLang),
            Support.TestPath("xmpbox", frVal)
        );
        JavaAssertions.Equal(
            defaultVal,
            this.schem.GetUnqualifiedLanguagePropertyValue(
                Support.TestPath("xmpbox", altProp),
                Support.TestPath("xmpbox", defaultLang)
            ),
            null
        );
        JavaAssertions.Equal(
            frVal,
            this.schem.GetUnqualifiedLanguagePropertyValue(
                Support.TestPath("xmpbox", altProp),
                Support.TestPath("xmpbox", frLang)
            ),
            null
        );
        JavaAssertions.Equal(
            usVal,
            this.schem.GetUnqualifiedLanguagePropertyValue(
                Support.TestPath("xmpbox", altProp),
                Support.TestPath("xmpbox", usLang)
            ),
            null
        );
        var languages = this.schem.GetUnqualifiedLanguagePropertyLanguagesValue(
            Support.TestPath("xmpbox", altProp)
        );
        JavaAssertions.Equal(defaultLang, languages[0], null);
        JavaAssertions.True(languages.Contains(usLang), null);
        JavaAssertions.True(languages.Contains(frLang), null);
        frVal = "Langue fran\u00E7aise";
        this.schem.SetUnqualifiedLanguagePropertyValue(
            Support.TestPath("xmpbox", altProp),
            Support.TestPath("xmpbox", frLang),
            Support.TestPath("xmpbox", frVal)
        );
        JavaAssertions.Equal(
            frVal,
            this.schem.GetUnqualifiedLanguagePropertyValue(
                Support.TestPath("xmpbox", altProp),
                Support.TestPath("xmpbox", frLang)
            ),
            null
        );
        this.schem.SetUnqualifiedLanguagePropertyValue(
            Support.TestPath("xmpbox", altProp),
            Support.TestPath("xmpbox", frLang),
            (string)null
        );
        languages = this.schem.GetUnqualifiedLanguagePropertyLanguagesValue(
            Support.TestPath("xmpbox", altProp)
        );
        JavaAssertions.False(languages.Contains(frLang), null);
        this.schem.SetUnqualifiedLanguagePropertyValue(
            Support.TestPath("xmpbox", altProp),
            Support.TestPath("xmpbox", frLang),
            Support.TestPath("xmpbox", frVal)
        );
    }

    internal virtual void TestMergeSchema() {
        string bagName = "bagName";
        string seqName = "seqName";
        string altName = "AltProp";
        string valBagSchem1 = "BagvalSchem1";
        string valBagSchem2 = "BagvalSchem2";
        string valSeqSchem1 = "seqvalSchem1";
        string valSeqSchem2 = "seqvalSchem2";
        string valAltSchem1 = "altvalSchem1";
        string langAltSchem1 = "x-default";
        string valAltSchem2 = "altvalSchem2";
        string langAltSchem2 = "fr-fr";
        var schem1 = new XMPSchema(
            this.parent,
            Support.TestPath("xmpbox", "http://www.test.org/schem/"),
            "test"
        );
        schem1.AddQualifiedBagValue(
            Support.TestPath("xmpbox", bagName),
            Support.TestPath("xmpbox", valBagSchem1)
        );
        schem1.AddUnqualifiedSequenceValue(
            Support.TestPath("xmpbox", seqName),
            Support.TestPath("xmpbox", valSeqSchem1)
        );
        schem1.SetUnqualifiedLanguagePropertyValue(
            Support.TestPath("xmpbox", altName),
            Support.TestPath("xmpbox", langAltSchem1),
            Support.TestPath("xmpbox", valAltSchem1)
        );
        var schem2 = new XMPSchema(
            this.parent,
            Support.TestPath("xmpbox", "http://www.test.org/schem/"),
            "test"
        );
        schem2.AddQualifiedBagValue(
            Support.TestPath("xmpbox", bagName),
            Support.TestPath("xmpbox", valBagSchem2)
        );
        schem2.AddUnqualifiedSequenceValue(
            Support.TestPath("xmpbox", seqName),
            Support.TestPath("xmpbox", valSeqSchem2)
        );
        schem2.SetUnqualifiedLanguagePropertyValue(
            Support.TestPath("xmpbox", altName),
            Support.TestPath("xmpbox", langAltSchem2),
            Support.TestPath("xmpbox", valAltSchem2)
        );
        schem1.Merge(schem2);
        JavaAssertions.Equal(
            valAltSchem2,
            schem1.GetUnqualifiedLanguagePropertyValue(
                Support.TestPath("xmpbox", altName),
                Support.TestPath("xmpbox", langAltSchem2)
            ),
            null
        );
        JavaAssertions.Equal(
            valAltSchem1,
            schem1.GetUnqualifiedLanguagePropertyValue(
                Support.TestPath("xmpbox", altName),
                Support.TestPath("xmpbox", langAltSchem1)
            ),
            null
        );
        var bag = schem1.GetUnqualifiedBagValueList(Support.TestPath("xmpbox", bagName));
        JavaAssertions.True(bag.Contains(valBagSchem1), null);
        JavaAssertions.True(bag.Contains(valBagSchem2), null);
        var seq = schem1.GetUnqualifiedSequenceValueList(Support.TestPath("xmpbox", seqName));
        JavaAssertions.True(seq.Contains(valSeqSchem1), null);
        JavaAssertions.True(seq.Contains(valSeqSchem1), null);
    }

    internal virtual void TestListAndContainerAccessor() {
        string boolname = "bool";
        bool boolVal = true;
        var @bool = this.parent.TypeMapping.CreateBoolean(
            (string)null,
            Support.TestPath("xmpbox", this.schem.Prefix),
            Support.TestPath("xmpbox", boolname),
            boolVal
        );
        var att = new Types.Attribute(
            Support.TestPath("xmpbox", XmpConstants.RdfNamespace),
            "test",
            "vgh"
        );
        this.schem.SetAttribute(att);
        this.schem.SetBooleanProperty(@bool);
        JavaAssertions.Equal(this.schem.AllProperties, this.schem.AllProperties, null);
        JavaAssertions.True(JavaCompat.CollectionContains(this.schem.AllProperties, @bool), null);
        JavaAssertions.True(this.schem.AllAttributes.Contains(att), null);
        JavaAssertions.Equal(
            @bool,
            this.schem.GetProperty(Support.TestPath("xmpbox", boolname)),
            null
        );
    }

    [Xunit.Fact]
    public void __Upstream_2471294891_ad60b5cfa1ceb696() {
        try {
            RdfAboutTest();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1191971914_314a2e90f6f68b6c() {
        try {
            TestAltProperties();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1392026149_3238cafd9d4765df() {
        try {
            TestArrayList();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3745335196_908ba203e6e6d32d() {
        try {
            TestAsSimpleMethods();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1957487276_13f860da5bd09afb() {
        try {
            TestBadRdfAbout();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0490262265_032115c2212925fa() {
        try {
            TestBagManagement();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2639275329_1b15b05e50f727ee() {
        try {
            TestListAndContainerAccessor();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1664675847_23b860318b3852ba() {
        try {
            TestMergeSchema();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0507420517_60737c6a39f81265() {
        try {
            TestProperties();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3819032208_99ec984908ee8f1f() {
        try {
            TestSeqManagement();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2888627009_64bb6df98eb6d332() {
        try {
            TestSetSpecifiedSimpleTypeProperty();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1626780502_16fa542ef01fdd33() {
        try {
            TestSpecifiedSimplePropertyFormer();
        } finally { }
    }

    public XMPSchemaTest() {
        this.schem = new XMPSchema(this.parent, "nsURI", "nsSchem");
    }
}
