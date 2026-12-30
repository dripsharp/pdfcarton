// Mechanically translated from: org/apache/pdfbox/cos/COSUpdateState.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;

namespace DripSharp.PdfCarton.Cos;

public class COSUpdateState {
    readonly ICOSUpdateInfo updateInfo = null;

    COSDocumentState originDocumentState = null;

    bool updated = false;

    public COSUpdateState(ICOSUpdateInfo updateInfo) {
        this.updateInfo = updateInfo;
    }

    // Java calls itself for every child, so a long chain of objects would overflow the stack.
    void SetOriginDocumentState(COSDocumentState originDocumentState, bool dereferencing) {
        if (this.originDocumentState != null || originDocumentState == null) {
            return;
        }
        // Holds the states that have been set, but whose children have not. Most have none to add.
        Stack<COSUpdateState> pending = null;

        void Set(COSUpdateState state) {
            state.originDocumentState = originDocumentState;
            if (!dereferencing) {
                state.Update();
            }
        }

        void Add(COSBase child) {
            if (child is ICOSUpdateInfo info && info.UpdateState.originDocumentState == null) {
                Set(info.UpdateState);
                (pending ??= new Stack<COSUpdateState>()).Push(info.UpdateState);
            }
        }

        Set(this);
        var current = this;
        while (current != null) {
            if (current.updateInfo is COSDictionary dictionary) {
                foreach (var entry in dictionary.Items) {
                    Add(entry.Value);
                }
            } else if (current.updateInfo is COSArray array) {
                for (int i = 0; i < array.Count; i++) {
                    Add(array.Get(i));
                }
            } else if (current.updateInfo is COSObject { IsDereferenced: true } @object) {
                Add(@object.GetObject());
            }
            current = pending?.Count > 0 ? pending.Pop() : null;
        }
    }

    public virtual COSDocumentState OriginDocumentState {
        get => this.originDocumentState;
        set => SetOriginDocumentState(value, false);
    }

    internal virtual bool IsAcceptingUpdates =>
        this.originDocumentState != null && this.originDocumentState.IsAcceptingUpdates;

    public virtual bool IsUpdated => this.updated;

    internal virtual void Update() {
        Update(true);
    }

    internal virtual void Update(bool updated) {
        if (IsAcceptingUpdates) {
            this.updated = updated;
        }
    }

    internal virtual void Update(COSBase child) {
        Update();
        if (child is ICOSUpdateInfo) {
            ((ICOSUpdateInfo)child).UpdateState.OriginDocumentState = this.originDocumentState;
        }
    }

    internal virtual void Update(COSArray children) {
        Update((IEnumerable<COSBase>)children);
    }

    internal virtual void Update(IEnumerable<COSBase> children) {
        Update();
        if (children == null) {
            return;
        }
        foreach (var child in children) {
            if (child is ICOSUpdateInfo) {
                ((ICOSUpdateInfo)child).UpdateState.OriginDocumentState = this.originDocumentState;
            }
        }
    }

    internal virtual void DereferenceChild(COSBase child) {
        if (child is ICOSUpdateInfo) {
            ((ICOSUpdateInfo)child).UpdateState.SetOriginDocumentState(
                this.originDocumentState,
                true
            );
        }
    }

    internal virtual COSIncrement ToIncrement() {
        return new COSIncrement(this.updateInfo);
    }
}
