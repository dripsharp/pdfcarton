// Mechanically translated from: org/apache/pdfbox/cos/COSIncrement.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cos;

public class COSIncrement : IEnumerable<COSBase> {
    readonly ISet<COSBase> objects = new HashSet<COSBase>();

    readonly ISet<COSBase> excluded = new HashSet<COSBase>();

    readonly ISet<COSObject> processedObjects = new HashSet<COSObject>();

    readonly ICOSUpdateInfo incrementOrigin = null;

    bool initialized = false;

    public COSIncrement(ICOSUpdateInfo incrementOrigin) {
        this.incrementOrigin = incrementOrigin;
    }

    bool Collect(COSBase @base) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (Contains(@base)) {
            return false;
        }
        if (@base is COSDictionary) {
            return Collect((COSDictionary)@base);
        } else {
            if (@base is COSObject) {
                Collect((COSObject)@base);
                return false;
            } else {
                if (@base is COSArray) {
                    return Collect((COSArray)@base);
                }
            }
        }
        return false;
    }

    bool Collect(COSDictionary dictionary) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var updateState = dictionary.UpdateState;
        if (!IsExcluded(dictionary) && !Contains(dictionary) && updateState.IsUpdated) {
            Add(dictionary);
        }
        bool childDemandsParentUpdate = false;
        foreach (var item in dictionary.Items) {
            var entry = item.Value;
            if (entry is not ICOSUpdateInfo || Contains(entry)) {
                continue;
            }
            var updatableEntry = (ICOSUpdateInfo)entry;
            var entryUpdateState = updatableEntry.UpdateState;
            UpdateDifferentOrigin(entryUpdateState);
            if (updatableEntry.IsNeedToBeUpdated
                && ((entry is not COSObject && entry.IsDirect) || entry is COSArray)
            ) {
                Exclude(entry);
                childDemandsParentUpdate = true;
            }
            childDemandsParentUpdate = Collect(entry) || childDemandsParentUpdate;
        }
        if (IsExcluded(dictionary)) {
            return childDemandsParentUpdate;
        } else {
            if (childDemandsParentUpdate && !Contains(dictionary)) {
                Add(dictionary);
            }
            return false;
        }
    }

    bool Collect(COSArray array) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var updateState = array.UpdateState;
        var childDemandsParentUpdate = updateState.IsUpdated;
        foreach (var entry in array) {
            if (entry is not ICOSUpdateInfo || Contains(entry)) {
                continue;
            }
            var entryUpdateState = ((ICOSUpdateInfo)entry).UpdateState;
            UpdateDifferentOrigin(entryUpdateState);
            childDemandsParentUpdate = Collect(entry) || childDemandsParentUpdate;
        }
        return childDemandsParentUpdate;
    }

    void Collect(COSObject @object) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (Contains(@object)) {
            return;
        }
        AddProcessedObject(@object);
        var updateState = @object.UpdateState;
        UpdateDifferentOrigin(updateState);
        ICOSUpdateInfo actual = null;
        if (updateState.IsUpdated || @object.IsDereferenced) {
            var @base = @object.GetObject();
            if (@base is ICOSUpdateInfo) {
                actual = (ICOSUpdateInfo)@base;
            }
        }
        if (actual == null || Contains(actual.COSObject)) {
            return;
        }
        bool childDemandsParentUpdate = false;
        var actualUpdateState = actual.UpdateState;
        if (actualUpdateState.IsUpdated) {
            childDemandsParentUpdate = true;
        }
        Exclude(actual.COSObject);
        childDemandsParentUpdate = Collect(actual.COSObject) || childDemandsParentUpdate;
        if (updateState.IsUpdated || childDemandsParentUpdate) {
            Add(actual.COSObject);
        }
    }

    public virtual bool Contains(COSBase @base) {
        return this.objects.Contains(@base)
            || (@base is COSObject && this.processedObjects.Contains((COSObject)@base));
    }

    void UpdateDifferentOrigin(COSUpdateState updateState) {
        if (this.incrementOrigin != null
            && updateState != null
            && this.incrementOrigin.UpdateState.OriginDocumentState
                != updateState.OriginDocumentState
        ) {
            updateState.Update();
        }
    }

    void Add(COSBase @object) {
        if (@object != null) {
            this.objects.Add(@object);
        }
    }

    void AddProcessedObject(COSObject @base) {
        if (@base != null) {
            this.processedObjects.Add(@base);
        }
    }

    public virtual COSIncrement Exclude(params COSBase[] @base) {
        if (@base != null) {
            JavaCompat.AddAll(this.excluded, JavaCompat.AsList(@base));
        }
        return this;
    }

    bool IsExcluded(COSBase @base) {
        return this.excluded.Contains(@base);
    }

    public virtual ISet<COSBase> Objects {
        get {
            if (!this.initialized && this.incrementOrigin != null) {
                Collect(this.incrementOrigin.COSObject);
                this.initialized = true;
            }
            return this.objects;
        }
    }

    internal virtual IJavaIterator<COSBase> Iterator() {
        return JavaCompat.Iterator(Objects);
    }

    IEnumerator<COSBase> IEnumerable<COSBase>.GetEnumerator() {
        return JavaCompat.AsEnumerator(Iterator());
    }

    IEnumerator IEnumerable.GetEnumerator() {
        return ((IEnumerable<COSBase>)this).GetEnumerator();
    }
}
