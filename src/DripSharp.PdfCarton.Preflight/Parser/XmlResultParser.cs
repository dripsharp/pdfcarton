// Mechanically translated from: org/apache/pdfbox/preflight/parser/XmlResultParser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Parser;

public class XmlResultParser {
    public virtual XmlElement Validate(FileInfo file) {
        return Validate(file, file.Name);
    }

    public virtual XmlElement Validate(XmlDocument rdocument, FileInfo file) {
        return Validate(rdocument, file, file.Name);
    }

    XmlElement Validate(JavaFile file, string name) {
        try {
            var rdocument = new XmlDocument();
            return Validate(rdocument, file, name);
        } catch (XmlException e) {
            throw new IOException("Failed to init document builder", e);
        }
    }

    XmlElement Validate(XmlDocument rdocument, JavaFile file, string name) {
        var pdfType = Format.PdfA1b.GetName();
        ValidationResult result;
        var before = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        try {
            result = PreflightParser.Validate(file);
        } catch (Exception e) when (e is not TypeInitializationException) {
            var after = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            return GenerateFailureResponse(rdocument, name, after - before, pdfType, e);
        }
        var after2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        if (result.IsValid) {
            var preflight = GenerateResponseSkeleton(rdocument, name, after2 - before);
            var valid = rdocument.CreateElement("isValid");
            valid.SetAttribute("type", pdfType);
            valid.InnerText = "true";
            preflight.AppendChild(valid);
            return preflight;
        } else {
            var preflight = GenerateResponseSkeleton(rdocument, name, after2 - before);
            CreateResponseWithError(rdocument, pdfType, result, preflight);
            return preflight;
        }
    }

    protected internal virtual void CreateResponseWithError(
        XmlDocument rdocument,
        string pdfType,
        ValidationResult result,
        XmlElement preflight
    ) {
        var valid = rdocument.CreateElement("isValid");
        valid.SetAttribute("type", pdfType);
        valid.InnerText = "false";
        preflight.AppendChild(valid);
        var errors = rdocument.CreateElement("errors");
        var cleaned = CleanErrorList(result.ErrorsList);
        preflight.AppendChild(errors);
        int totalCount = 0;
        foreach (var entry in JavaCompat.MapEntrySet(cleaned)) {
            var error = rdocument.CreateElement("error");
            var count = JavaCompat.UnboxObject<int>(entry.Value);
            error.SetAttribute("count", JavaCompat.JavaStringFormat("%d", count));
            totalCount += count;
            var code = rdocument.CreateElement("code");
            var ve = entry.Key;
            code.InnerText = ToXmlText(ve.ErrorCode);
            error.AppendChild(code);
            var detail = rdocument.CreateElement("details");
            detail.InnerText = ToXmlText(ve.Details);
            error.AppendChild(detail);
            if (ve.PageNumber != null) {
                var page = rdocument.CreateElement("page");
                page.InnerText = JavaCompat.StringValueOf(ve.PageNumber);
                error.AppendChild(page);
            }
            errors.AppendChild(error);
        }
        errors.SetAttribute("count", JavaCompat.JavaStringFormat("%d", totalCount));
    }

    /// <summary>
    /// Writes the characters that XML cannot have, not even escaped, as "\\u0001". They can come from
    /// the file, for example in a name, and an XmlWriter refuses them.
    /// </summary>
    static string ToXmlText(string text) {
        StringBuilder result = null;
        for (int i = 0; text != null && i < text.Length; i++) {
            var isPair = i + 1 < text.Length && XmlConvert.IsXmlSurrogatePair(text[i + 1], text[i]);
            if (isPair || XmlConvert.IsXmlChar(text[i])) {
                result?.Append(text, i, isPair ? 2 : 1);
                i += isPair ? 1 : 0;
                continue;
            }
            result ??= new StringBuilder(text, 0, i, text.Length + 16);
            result
                .Append("\\u")
                .Append(((int)text[i]).ToString("X4", CultureInfo.InvariantCulture));
        }
        return result?.ToString() ?? text;
    }

    IDictionary<ValidationResult.ValidationError, int> CleanErrorList(
        IList<ValidationResult.ValidationError> errors
    ) {
        IDictionary<ValidationResult.ValidationError, int> cleaned =
            JavaCompat.NewJavaDictionary<ValidationResult.ValidationError, int>(errors.Count);
        foreach (var ve in errors) {
            JavaCompat.MapMerge(cleaned, ve, 1, JavaCompat.SumInt);
        }
        return cleaned;
    }

    XmlElement GenerateFailureResponse(
        XmlDocument rdocument,
        string name,
        long duration,
        string pdfType,
        Exception e
    ) {
        var preflight = GenerateResponseSkeleton(rdocument, name, duration);
        var valid = rdocument.CreateElement("isValid");
        valid.SetAttribute("type", pdfType);
        valid.InnerText = "false";
        preflight.AppendChild(valid);
        var exception = rdocument.CreateElement("exceptionThrown");
        var message = rdocument.CreateElement("message");
        message.InnerText = ToXmlText(e.Message);
        var sw = new StringWriter();
        TextWriter pw = sw;
        JavaCompat.PrintStackTrace(e, pw);
        pw.Dispose();
        var stack = rdocument.CreateElement("stackTrace");
        stack.InnerText = ToXmlText(sw.ToString());
        exception.AppendChild(message);
        exception.AppendChild(stack);
        preflight.AppendChild(exception);
        return preflight;
    }

    protected internal virtual XmlElement GenerateResponseSkeleton(
        XmlDocument rdocument,
        string name,
        long duration
    ) {
        var preflight = rdocument.CreateElement("preflight");
        preflight.SetAttribute("name", ToXmlText(name));
        var eduration = rdocument.CreateElement("executionTimeMS");
        eduration.InnerText = JavaCompat.JavaStringFormat("%d", duration);
        preflight.AppendChild(eduration);
        return preflight;
    }
}
