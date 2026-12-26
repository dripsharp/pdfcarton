// Mechanically translated from: org/apache/pdfbox/preflight/PreflightPath.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight;

public class PreflightPath {
    readonly JavaStack<object> objectPath = new JavaStack<object>();

    readonly JavaStack<Type> classObjPath = new JavaStack<Type>();

    public virtual bool PushObject(object pathElement) {
        bool pushed = false;
        if (pathElement != null) {
            this.objectPath.Push(pathElement);
            this.classObjPath.Push(pathElement.GetType());
            pushed = true;
        }
        return pushed;
    }

    public virtual T GetPathElement<T>(int position, Type expectedType) {
        if (position < 0 || position >= this.objectPath.Count) {
            return default;
        }
        return JavaCompat.CastReference<T>(this.objectPath.Get(position));
    }

    public virtual int GetClosestTypePosition(Type type) {
        for (int i = this.objectPath.Count; i-- > 0; ) {
            if (JavaCompat.Equals(this.classObjPath.Get(i), type)) {
                return i;
            }
        }
        return -1;
    }

    public virtual T GetClosestPathElement<T>(Type type) {
        return GetPathElement<T>(GetClosestTypePosition(type), type);
    }

    public virtual object Peek() {
        return this.objectPath.Peek();
    }

    public virtual object Pop() {
        this.classObjPath.Pop();
        return this.objectPath.Pop();
    }

    public virtual void Clear() {
        this.classObjPath.Clear();
        this.objectPath.Clear();
    }

    public virtual int Count => this.objectPath.Count;

    public virtual bool IsEmpty => this.objectPath.IsEmpty;

    public virtual bool IsExpectedType(Type type) {
        var knownType = this.classObjPath.Peek();
        return knownType != null
            && (JavaCompat.Equals(type, knownType) || type.IsAssignableFrom(knownType));
    }
}
