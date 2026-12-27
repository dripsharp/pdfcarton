// Mechanically translated from: org/apache/xmpbox/schema/DublinCoreSchema.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Xmp.Types;

namespace DripSharp.PdfCarton.Xmp.Schema;

[StructuredType("http://purl.org/dc/elements/1.1/", "dc")]
public class DublinCoreSchema : XMPSchema {
    [PropertyType(XmpType.Text, Cardinality.Bag)]
    public const string ContributorKey = "contributor";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string CoverageKey = "coverage";

    [PropertyType(XmpType.Text, Cardinality.Seq)]
    public const string CreatorKey = "creator";

    [PropertyType(XmpType.Date, Cardinality.Seq)]
    public const string DateKey = "date";

    [PropertyType(XmpType.LangAlt, Cardinality.Simple)]
    public const string DescriptionKey = "description";

    [PropertyType(XmpType.MIMEType, Cardinality.Simple)]
    public const string FormatKey = "format";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string IdentifierKey = "identifier";

    [PropertyType(XmpType.Text, Cardinality.Bag)]
    public const string LanguageKey = "language";

    [PropertyType(XmpType.Text, Cardinality.Bag)]
    public const string PublisherKey = "publisher";

    [PropertyType(XmpType.Text, Cardinality.Bag)]
    public const string RelationKey = "relation";

    [PropertyType(XmpType.LangAlt, Cardinality.Simple)]
    public const string RightsKey = "rights";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string SourceKey = "source";

    [PropertyType(XmpType.Text, Cardinality.Bag)]
    public const string SubjectKey = "subject";

    [PropertyType(XmpType.LangAlt, Cardinality.Simple)]
    public const string TitleKey = "title";

    [PropertyType(XmpType.Text, Cardinality.Bag)]
    public const string TypeKey = "type";

    public DublinCoreSchema(XMPMetadata metadata) : base(metadata) { }

    public DublinCoreSchema(XMPMetadata metadata, string ownPrefix) : base(metadata, ownPrefix) { }

    public virtual void AddContributor(string properName) {
        AddQualifiedBagValue(ContributorKey, properName);
    }

    public virtual void RemoveContributor(string properName) {
        RemoveUnqualifiedBagValue(ContributorKey, properName);
    }

    public virtual void AddCreator(string properName) {
        AddUnqualifiedSequenceValue(CreatorKey, properName);
    }

    public virtual void RemoveCreator(string name) {
        RemoveUnqualifiedSequenceValue(CreatorKey, name);
    }

    public virtual void AddDate(DateTimeOffset? date) {
        AddUnqualifiedSequenceDateValue(DateKey, date);
    }

    public virtual void RemoveDate(DateTimeOffset? date) {
        RemoveUnqualifiedSequenceDateValue(DateKey, date);
    }

    public virtual void AddDescription(string lang, string value) {
        SetUnqualifiedLanguagePropertyValue(DescriptionKey, lang, value);
    }

    public virtual void AddLanguage(string locale) {
        AddQualifiedBagValue(LanguageKey, locale);
    }

    public virtual void RemoveLanguage(string locale) {
        RemoveUnqualifiedBagValue(LanguageKey, locale);
    }

    public virtual void AddPublisher(string properName) {
        AddQualifiedBagValue(PublisherKey, properName);
    }

    public virtual void RemovePublisher(string name) {
        RemoveUnqualifiedBagValue(PublisherKey, name);
    }

    public virtual void AddRelation(string text) {
        AddQualifiedBagValue(RelationKey, text);
    }

    public virtual void RemoveRelation(string text) {
        RemoveUnqualifiedBagValue(RelationKey, text);
    }

    public virtual void AddRights(string lang, string value) {
        SetUnqualifiedLanguagePropertyValue(RightsKey, lang, value);
    }

    public virtual void SetFormatProperty(MIMEType text) {
        AddProperty(text);
    }

    public virtual void AddSubject(string text) {
        AddQualifiedBagValue(SubjectKey, text);
    }

    public virtual void RemoveSubject(string text) {
        RemoveUnqualifiedBagValue(SubjectKey, text);
    }

    public virtual void SetTitle(string lang, string value) {
        SetUnqualifiedLanguagePropertyValue(TitleKey, lang, value);
    }

    public virtual void AddTitle(string lang, string value) {
        SetTitle(lang, value);
    }

    public virtual void AddType(string type) {
        AddQualifiedBagValue(TypeKey, type);
    }

    public virtual ArrayProperty ContributorsProperty =>
        GetPropertyAs<ArrayProperty>(ContributorKey, typeof(ArrayProperty));

    public virtual IList<string> Contributors => GetUnqualifiedBagValueList(ContributorKey);

    public virtual TextType CoverageProperty {
        get => GetPropertyAs<TextType>(CoverageKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string Coverage {
        get {
            var tt = GetPropertyAs<TextType>(CoverageKey, typeof(TextType));
            return tt == null ? (string)null : tt.StringValue;
        }
        set => AddProperty(CreateTextType(CoverageKey, value));
    }

    public virtual ArrayProperty CreatorsProperty =>
        GetPropertyAs<ArrayProperty>(CreatorKey, typeof(ArrayProperty));

    public virtual IList<string> Creators => GetUnqualifiedSequenceValueList(CreatorKey);

    public virtual ArrayProperty DatesProperty =>
        GetPropertyAs<ArrayProperty>(DateKey, typeof(ArrayProperty));

    public virtual IList<DateTimeOffset?> Dates => GetUnqualifiedSequenceDateValueList(DateKey);

    public virtual ArrayProperty DescriptionProperty =>
        GetPropertyAs<ArrayProperty>(DescriptionKey, typeof(ArrayProperty));

    public virtual IList<string> DescriptionLanguages =>
        GetUnqualifiedLanguagePropertyLanguagesValue(DescriptionKey);

    public virtual string GetDescription(string lang) {
        return GetUnqualifiedLanguagePropertyValue(DescriptionKey, lang);
    }

    public virtual string Description {
        get => GetDescription((string)null);
        set => AddDescription((string)null, value);
    }

    public virtual TextType FormatProperty => GetPropertyAs<TextType>(FormatKey, typeof(TextType));

    public virtual string Format {
        get {
            var tt = GetPropertyAs<TextType>(FormatKey, typeof(TextType));
            return tt == null ? (string)null : tt.StringValue;
        }
        set => AddProperty(CreateTextType(FormatKey, value));
    }

    public virtual TextType IdentifierProperty {
        get => GetPropertyAs<TextType>(IdentifierKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string Identifier {
        get {
            var tt = GetPropertyAs<TextType>(IdentifierKey, typeof(TextType));
            return tt == null ? (string)null : tt.StringValue;
        }
        set => AddProperty(CreateTextType(IdentifierKey, value));
    }

    public virtual ArrayProperty LanguagesProperty =>
        GetPropertyAs<ArrayProperty>(LanguageKey, typeof(ArrayProperty));

    public virtual IList<string> Languages => GetUnqualifiedBagValueList(LanguageKey);

    public virtual ArrayProperty PublishersProperty =>
        GetPropertyAs<ArrayProperty>(PublisherKey, typeof(ArrayProperty));

    public virtual IList<string> Publishers => GetUnqualifiedBagValueList(PublisherKey);

    public virtual ArrayProperty RelationsProperty =>
        GetPropertyAs<ArrayProperty>(RelationKey, typeof(ArrayProperty));

    public virtual IList<string> Relations => GetUnqualifiedBagValueList(RelationKey);

    public virtual ArrayProperty RightsProperty =>
        GetPropertyAs<ArrayProperty>(RightsKey, typeof(ArrayProperty));

    public virtual IList<string> RightsLanguages =>
        GetUnqualifiedLanguagePropertyLanguagesValue(RightsKey);

    public virtual string GetRights(string lang) {
        return GetUnqualifiedLanguagePropertyValue(RightsKey, lang);
    }

    public virtual string Rights => GetRights((string)null);

    public virtual TextType SourceProperty {
        get => GetPropertyAs<TextType>(SourceKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string Source {
        get {
            var tt = GetPropertyAs<TextType>(SourceKey, typeof(TextType));
            return tt == null ? (string)null : tt.StringValue;
        }
        set => AddProperty(CreateTextType(SourceKey, value));
    }

    public virtual ArrayProperty SubjectsProperty =>
        GetPropertyAs<ArrayProperty>(SubjectKey, typeof(ArrayProperty));

    public virtual IList<string> Subjects => GetUnqualifiedBagValueList(SubjectKey);

    public virtual ArrayProperty TitleProperty =>
        GetPropertyAs<ArrayProperty>(TitleKey, typeof(ArrayProperty));

    public virtual IList<string> TitleLanguages => GetUnqualifiedLanguagePropertyLanguagesValue(TitleKey);

    public virtual string GetTitle(string lang) {
        return GetUnqualifiedLanguagePropertyValue(TitleKey, lang);
    }

    public virtual string Title {
        get => GetTitle((string)null);
        set => SetTitle((string)null, value);
    }

    public virtual ArrayProperty TypesProperty =>
        GetPropertyAs<ArrayProperty>(TypeKey, typeof(ArrayProperty));

    public virtual IList<string> Types => GetUnqualifiedBagValueList(TypeKey);

    public virtual void RemoveType(string type) {
        RemoveUnqualifiedBagValue(TypeKey, type);
    }
}
