// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

// Ordinary generated-product support for Java contracts with no direct .NET API.
// Each JDK-area source is copied unchanged into disposable projects; these files
// are not a second AST and contain no destination-product behavior.
#nullable enable

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace DripSharp.Runtime;

// JDK compatibility area: Java.Net

// URI carriers cross the same assembly boundaries as JavaFile. Keep their
// Java spelling and syntax markers with the shared owner, not each JavaCompat
// copy. Independent generated modules compile their own internal store.
static class JavaUriMetadata {
    internal sealed class Text(string value) {
        internal string Value { get; } = value;
    }

    internal static readonly System.Runtime.CompilerServices.ConditionalWeakTable<
        Uri,
        object
    > SingleSlashFileUris = new();
    internal static readonly System.Runtime.CompilerServices.ConditionalWeakTable<
        Uri,
        Text
    > OriginalUriTexts = new();
}

sealed class JavaUriSyntaxException : UriFormatException {
    internal string InputText { get; }
    internal string Reason { get; }
    internal int Index { get; }

    internal JavaUriSyntaxException(string input, string reason, int index = -1)
        : base(index < 0 ? $"{reason}: {input}" : $"{reason} at index {index}: {input}") {
        InputText = input;
        Reason = reason;
        Index = index;
    }
}

static partial class JavaCompat {
    static readonly System.Net.Http.HttpClient UrlClient = new();

    static void ValidateJavaUriText(string value) {
        for (var index = 0; index < value.Length; index++) {
            var current = value[index];
            if (current <= 0x20 || current == 0x7f || current == '^') {
                throw new JavaUriSyntaxException(value, "Illegal character in path", index);
            }
            if (current != '%') {
                continue;
            }
            if (index + 2 >= value.Length
                || !Uri.IsHexDigit(value[index + 1])
                || !Uri.IsHexDigit(value[index + 2])
            ) {
                throw new JavaUriSyntaxException(value, "Malformed escape pair", index);
            }
            index += 2;
        }
    }

    internal static Uri CreateUri(string value) {
        ValidateJavaUriText(value);
        if (Regex.IsMatch(value, @"(?i)^file:[^/]")) {
            // System.Uri rejects Java's opaque `file:path` form before the
            // translated file reader can apply its purpose-built diagnostic.
            // Keep a valid CLR carrier while retaining the Java URI spelling
            // and opaque semantics through the compatibility accessors.
            var opaqueFile = new Uri("file:///" + value["file:".Length..], UriKind.Absolute);
            _ = JavaUriMetadata.OriginalUriTexts.GetValue(
                opaqueFile,
                _ => new JavaUriMetadata.Text(value)
            );
            return opaqueFile;
        }
        if (Regex.IsMatch(value, @"(?i)^file:/[^/]")) {
            var singleSlash = new Uri("file:///" + value["file:/".Length..], UriKind.Absolute);
            _ = JavaUriMetadata.SingleSlashFileUris.GetValue(singleSlash, _ => new object());
            _ = JavaUriMetadata.OriginalUriTexts.GetValue(
                singleSlash,
                _ => new JavaUriMetadata.Text(value)
            );
            return singleSlash;
        }
        if (Regex.IsMatch(value, @"(?i)^file:///[a-z]:$")) {
            var driveOnly = new Uri(value + "/", UriKind.Absolute);
            _ = JavaUriMetadata.OriginalUriTexts.GetValue(
                driveOnly,
                _ => new JavaUriMetadata.Text(value)
            );
            return driveOnly;
        }
        if (!value.StartsWith("file:", StringComparison.OrdinalIgnoreCase)
            && Regex.IsMatch(value, @"^[A-Za-z][A-Za-z0-9+.-]*:///")
        ) {
            // java.net.URI accepts an absolute hierarchical URI with an empty
            // authority (for example, `http:///path`). System.Uri rejects the
            // same spelling because HTTP requires a host. Preserve the Java
            // text and its empty authority on an otherwise valid CLR carrier;
            // the URI accessors below read the preserved spelling.
            var authority = value.IndexOf(":///", StringComparison.Ordinal);
            var carrier = new Uri(
                value[..(authority + 3)] + "dripsharp.invalid/" + value[(authority + 4)..],
                UriKind.Absolute
            );
            _ = JavaUriMetadata.OriginalUriTexts.GetValue(
                carrier,
                _ => new JavaUriMetadata.Text(value)
            );
            return carrier;
        }
        if (Regex.IsMatch(value, @"(?i)(?:^|/)%2e(?:%2e)?(?:/|$)")) {
            var carrier = new Uri(
                value.Replace("%", "%25", StringComparison.Ordinal),
                UriKind.RelativeOrAbsolute
            );
            _ = JavaUriMetadata.OriginalUriTexts.GetValue(
                carrier,
                _ => new JavaUriMetadata.Text(value)
            );
            return carrier;
        }
        return new Uri(value, UriKind.RelativeOrAbsolute);
    }

    internal static string NewString(int[] codePoints, int offset, int count) {
        ArgumentNullException.ThrowIfNull(codePoints);
        RequireByteRange(codePoints.Length, offset, count);
        var builder = new StringBuilder(count);
        for (var index = offset; index < offset + count; index++) {
            var codePoint = codePoints[index];
            if (codePoint is >= char.MinValue and <= char.MaxValue) {
                builder.Append((char)codePoint);
            } else {
                builder.Append(CodePointToString(codePoint));
            }
        }
        return builder.ToString();
    }

    internal static string NewString(byte[] value, Encoding encoding) =>
        DecodeJavaBytes(value ?? throw new ArgumentNullException(nameof(value)), encoding);

    internal static string NewString(byte[] value, int offset, int count, Encoding encoding) =>
        DecodeJavaBytes(CopyBytes(value, offset, count), encoding);

    static string DecodeJavaBytes(byte[] value, Encoding encoding) {
        if (!ReferenceEquals(encoding, JavaStandardCharsets.UTF16)) {
            return encoding.GetString(value);
        }
        if (value.Length >= 2 && value[0] == 0xfe && value[1] == 0xff) {
            return Encoding.BigEndianUnicode.GetString(value, 2, value.Length - 2);
        }
        if (value.Length >= 2 && value[0] == 0xff && value[1] == 0xfe) {
            return Encoding.Unicode.GetString(value, 2, value.Length - 2);
        }
        return Encoding.BigEndianUnicode.GetString(value);
    }

    internal static Uri NewUri(string value) => CreateUri(value);

    internal static string UriToString(Uri value) => JavaUriMetadata.OriginalUriTexts.TryGetValue(
            value,
            out var original
        )
        ? original.Value
        : JavaUriMetadata.SingleSlashFileUris.TryGetValue(value, out _)
            && value.IsAbsoluteUri
            && value.IsFile
                ? "file:" + value.AbsolutePath + value.Query + value.Fragment
                : value.IsAbsoluteUri
                    && value.IsFile
                    && !value.OriginalString.StartsWith("file:", StringComparison.OrdinalIgnoreCase)
                        // Idiomatic .NET callers commonly construct a file URI directly
                        // from an absolute path. System.Uri keeps that bare path as its
                        // OriginalString even though the URI's scheme is `file`; Java's
                        // URI.toString() carrier must expose the scheme for allowlist and
                        // other URI-pattern behavior. Explicit Java URI spellings were
                        // handled by the preserved-text branches above.
                        ? value.AbsoluteUri
                        : value.OriginalString;

    static bool IsUriUnreserved(char value) =>
        value
            is >= 'a'
                and <= 'z'
                or >= 'A'
                and <= 'Z'
                or >= '0'
                and <= '9'
                or '-'
                or '.'
                or '_'
                or '~';

    static string QuoteUriComponent(string value, string allowedPunctuation) {
        StringBuilder? result = null;
        for (var index = 0; index < value.Length; index++) {
            var current = value[index];
            if (IsUriUnreserved(current)
                || allowedPunctuation.Contains(current)
                || (current > 0x7f && !char.IsControl(current) && !char.IsWhiteSpace(current))
            ) {
                result?.Append(current);
                continue;
            }

            result ??= new StringBuilder(value.Length + 8).Append(value, 0, index);
            foreach (var octet in Encoding.UTF8.GetBytes(new[] { current })) {
                result.Append('%').Append(octet.ToString("X2", CultureInfo.InvariantCulture));
            }
        }
        return result?.ToString() ?? value;
    }

    static string UriTextBeforeFragment(Uri uri) {
        var text = JavaUriMetadata.OriginalUriTexts.TryGetValue(uri, out var original)
            ? original.Value
            : uri.OriginalString;
        var fragment = text.IndexOf('#');
        return fragment < 0 ? text : text[..fragment];
    }

    internal static string? UriScheme(Uri uri) => uri.IsAbsoluteUri ? uri.Scheme : null;

    static string? DecodeUriComponent(string? value) =>
        value is null ? null : Uri.UnescapeDataString(value);

    internal static string? UriRawSchemeSpecificPart(Uri uri) {
        var text = UriTextBeforeFragment(uri);
        var colon = text.IndexOf(':');
        return colon < 0 ? text : text[(colon + 1)..];
    }

    internal static string? UriRawFragment(Uri uri) {
        var text = uri.OriginalString;
        var marker = text.IndexOf('#');
        return marker < 0 ? null : text[(marker + 1)..];
    }

    internal static string? UriRawQuery(Uri uri) {
        if (UriIsOpaque(uri)) {
            return null;
        }
        var schemeSpecificPart = UriRawSchemeSpecificPart(uri) ?? string.Empty;
        var marker = schemeSpecificPart.IndexOf('?');
        return marker < 0 ? null : schemeSpecificPart[(marker + 1)..];
    }

    internal static string? UriRawAuthority(Uri uri) {
        if (UriIsOpaque(uri)) {
            return null;
        }
        var schemeSpecificPart = UriRawSchemeSpecificPart(uri) ?? string.Empty;
        if (!schemeSpecificPart.StartsWith("//", StringComparison.Ordinal)) {
            return null;
        }
        var end = schemeSpecificPart.Length;
        var slash = schemeSpecificPart.IndexOf('/', 2);
        var query = schemeSpecificPart.IndexOf('?', 2);
        if (slash >= 0) {
            end = Math.Min(end, slash);
        }
        if (query >= 0) {
            end = Math.Min(end, query);
        }
        return end == 2 ? null : schemeSpecificPart[2..end];
    }

    internal static string? UriHost(Uri uri) {
        if (JavaUriMetadata.OriginalUriTexts.TryGetValue(uri, out _) && UriRawAuthority(uri) is null) {
            return null;
        }
        return uri.IsAbsoluteUri && !string.IsNullOrEmpty(uri.Host) ? uri.Host : null;
    }

    internal static string? UriRawUserInfo(Uri uri) {
        var authority = UriRawAuthority(uri);
        if (authority is null) {
            return null;
        }
        var marker = authority.LastIndexOf('@');
        return marker < 0 ? null : authority[..marker];
    }

    internal static int UriPort(Uri uri) {
        if (!uri.IsAbsoluteUri) {
            return -1;
        }
        var authority = UriRawAuthority(uri);
        if (authority is null) {
            return -1;
        }
        var userInfo = authority.LastIndexOf('@');
        if (userInfo >= 0) {
            authority = authority[(userInfo + 1)..];
        }
        var closeBracket = authority.LastIndexOf(']');
        var colon = authority.LastIndexOf(':');
        return colon > closeBracket && int.TryParse(authority[(colon + 1)..], out var port)
            ? port
            : -1;
    }

    internal static string? UriRawPath(Uri uri) {
        if (UriIsOpaque(uri)) {
            return null;
        }
        var schemeSpecificPart = UriRawSchemeSpecificPart(uri) ?? string.Empty;
        var query = schemeSpecificPart.IndexOf('?');
        var pathEnd = query < 0 ? schemeSpecificPart.Length : query;
        if (schemeSpecificPart.StartsWith("//", StringComparison.Ordinal)) {
            var pathStart = schemeSpecificPart.IndexOf('/', 2);
            return pathStart < 0 || pathStart >= pathEnd
                ? string.Empty
                : schemeSpecificPart[pathStart..pathEnd];
        }
        return schemeSpecificPart[..pathEnd];
    }

    internal static string? UriPath(Uri uri) => DecodeUriComponent(UriRawPath(uri));

    internal static bool UriIsOpaque(Uri uri) {
        if (!uri.IsAbsoluteUri) {
            return false;
        }
        var original = JavaUriMetadata.OriginalUriTexts.TryGetValue(uri, out var preserved)
            ? preserved.Value
            : uri.OriginalString;
        var colon = original.IndexOf(':');
        return colon >= 0 && (colon + 1 == original.Length || original[colon + 1] != '/');
    }

    internal static Stream OpenInputStream(string path, params object?[] _) => OpenFileRead(path);

    internal static Stream OpenUrlStream(Uri uri) {
        ArgumentNullException.ThrowIfNull(uri);
        return uri.IsFile
            ? OpenFileRead(uri.LocalPath)
            : UrlClient.GetStreamAsync(uri).GetAwaiter().GetResult();
    }

    internal static bool GetBoolean(string name) =>
        bool.TryParse(GetProperty(name), out var value) && value;
}
