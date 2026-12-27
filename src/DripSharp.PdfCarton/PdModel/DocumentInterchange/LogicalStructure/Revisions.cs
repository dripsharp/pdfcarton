// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/logicalstructure/Revisions.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

public class Revisions<T> {
    readonly IList<T> objects = null;

    readonly IList<int> revisionNumbers = null;

    public Revisions() {
        this.objects = new List<T>();
        this.revisionNumbers = new List<int>();
    }

    public virtual T GetObject(int index) {
        return this.objects[index];
    }

    public virtual int GetRevisionNumber(int index) {
        return JavaCompat.UnboxObject<int>(this.revisionNumbers[index]);
    }

    public virtual void AddObject(T @object, int revisionNumber) {
        this.objects.Add(@object);
        this.revisionNumbers.Add(revisionNumber);
    }

    protected internal virtual void SetRevisionNumber(T @object, int revisionNumber) {
        var index = JavaCompat.ListIndexOf(this.objects, @object);
        if (index > -1) {
            this.revisionNumbers[index] = revisionNumber;
        }
    }

    public virtual int Count => this.objects.Count;

    public override string ToString() {
        var sj = new JavaStringJoiner("; ", "{", "}");
        for (int i = 0; i < this.objects.Count; i++) {
            sj.add($"object={JavaCompat.StringValueOf(this.objects[i])}, revisionNumber={GetRevisionNumber(i)}");
        }
        return sj.toString();
    }
}
