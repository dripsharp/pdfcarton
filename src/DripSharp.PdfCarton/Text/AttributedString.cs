// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Text;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

class AttributedCharacterAttribute {
    public AttributedCharacterAttribute(string name) {
        ArgumentException.ThrowIfNullOrEmpty(name);
        Name = name;
    }

    public string Name { get; }

    public override string ToString() => $"{GetType().FullName}({Name})";
}

sealed class AttributedString {
    readonly string text;
    readonly Dictionary<AttributedCharacterAttribute, object> attributes = new();

    public AttributedString(string text) {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public void AddAttribute(AttributedCharacterAttribute attribute, object value) {
        ArgumentNullException.ThrowIfNull(attribute);
        ArgumentNullException.ThrowIfNull(value);
        attributes[attribute] = value;
    }

    public AttributedCharacterIterator Iterator => new(text, attributes);
}

sealed class AttributedCharacterIterator {
    readonly Dictionary<AttributedCharacterAttribute, object> attributes;

    internal AttributedCharacterIterator(
        string text,
        IReadOnlyDictionary<AttributedCharacterAttribute, object> attributes
    ) {
        Text = text;
        this.attributes = new Dictionary<AttributedCharacterAttribute, object>();
        foreach (var entry in attributes) {
            this.attributes.Add(entry.Key, entry.Value);
        }
    }

    public string Text { get; }

    public object? GetAttribute(AttributedCharacterAttribute attribute) {
        ArgumentNullException.ThrowIfNull(attribute);
        return attributes.TryGetValue(attribute, out var value) ? value : null;
    }
}
