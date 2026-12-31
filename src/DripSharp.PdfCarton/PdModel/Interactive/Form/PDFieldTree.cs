// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDFieldTree.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDFieldTree : IEnumerable<PDField> {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDFieldTree));

    readonly PDAcroForm acroForm = null;

    public PDFieldTree(PDAcroForm acroForm) {
        if (acroForm == null) {
            throw new ArgumentException("root cannot be null");
        }
        this.acroForm = acroForm;
    }

    internal virtual IJavaIterator<PDField> Iterator() {
        return new FieldIterator(this.acroForm);
    }

    internal sealed class FieldIterator : IJavaIterator<PDField> {
        internal readonly JavaDeque<PDField> queue = new JavaDeque<PDField>();

        internal readonly ISet<COSDictionary> set =
            JavaCompat.NewSetFromMap(new JavaIdentityHashMap<COSDictionary, bool>());

        // All fields are read in the constructor, before the caller can change any.
        readonly NamedKids namedKids = new NamedKids();

        internal FieldIterator(PDAcroForm form) {
            var fields = form.ReadFields(this.namedKids);
            foreach (var field in fields) {
                EnqueueKids(field);
            }
        }

        public bool HasNext => this.queue.Count > 0;

        public PDField Next() {
            if (!HasNext) {
                throw new InvalidOperationException();
            }
            return this.queue.Poll();
        }

        public void Remove() {
            throw new NotSupportedException();
        }

        internal void EnqueueKids(PDField node) {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            this.queue.Add(node);
            this.set.Add(node.COSObject);
            if (node is PDNonTerminalField) {
                var kids = ((PDNonTerminalField)node).ReadChildren(this.namedKids);
                foreach (var kid in kids) {
                    if (this.set.Contains(kid.COSObject)) {
                        LOG.LogError(
                            "Child of field '{FullyQualifiedName}' already exists elsewhere, ignored to avoid recursion",
                            node.FullyQualifiedName
                        );
                    } else {
                        EnqueueKids(kid);
                    }
                }
            }
        }
    }

    IEnumerator<PDField> IEnumerable<PDField>.GetEnumerator() {
        return JavaCompat.AsEnumerator(Iterator());
    }

    IEnumerator IEnumerable.GetEnumerator() {
        return ((IEnumerable<PDField>)this).GetEnumerator();
    }
}
