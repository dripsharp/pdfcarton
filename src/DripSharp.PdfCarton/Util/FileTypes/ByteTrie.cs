// Mechanically translated from: org/apache/pdfbox/util/filetypedetector/ByteTrie.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Util.FileTypes;

class ByteTrie<T> {
    internal class ByteTrieNode<NestedT> {
        internal readonly IDictionary<byte, ByteTrie<object>.ByteTrieNode<NestedT>> children =
            JavaCompat.NewJavaDictionary<byte, ByteTrie<object>.ByteTrieNode<NestedT>>();

        internal NestedT value = default;

        public virtual NestedT Value {
            get => this.value;
            set {
                if (this.value is not null) {
                    throw new InvalidOperationException("Value already set for this trie node");
                }
                this.value = value;
            }
        }
    }

    readonly ByteTrie<object>.ByteTrieNode<T> root = new ByteTrie<object>.ByteTrieNode<T>();

    int maxDepth = default;

    public virtual T Find(byte[] bytes) {
        var node = this.root;
        var val = node.Value;
        foreach (var b in bytes) {
            var child = JavaCompat.MapGet(node.children, b);
            if (child == null) {
                break;
            }
            node = child;
            if (node.Value is not null) {
                val = node.Value;
            }
        }
        return val;
    }

    public virtual void AddPath(T value, params byte[][] parts) {
        int depth = 0;
        var node = this.root;
        foreach (var part in parts) {
            foreach (var b in part) {
                var child = JavaCompat.MapGet(node.children, b);
                if (child == null) {
                    child = new ByteTrie<object>.ByteTrieNode<T>();
                    node.children[b] = child;
                }
                node = child;
                depth++;
            }
        }
        node.Value = value;
        this.maxDepth = Math.Max(this.maxDepth, depth);
    }

    public virtual void SetDefaultValue(T defaultValue) {
        this.root.Value = defaultValue;
    }

    public virtual int MaxDepth => this.maxDepth;
}
