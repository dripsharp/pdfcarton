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

    void SetOriginDocumentState(COSDocumentState originDocumentState, bool dereferencing) {
        if (this.originDocumentState != null || originDocumentState == null) {
            return;
        }
        this.originDocumentState = originDocumentState;
        if (!dereferencing) {
            Update();
        }
        if (this.updateInfo is COSDictionary) {
            var dictionary = (COSDictionary)this.updateInfo;
            foreach (var entry in dictionary.Values) {
                if (entry is ICOSUpdateInfo) {
                    ((ICOSUpdateInfo)entry).UpdateState.SetOriginDocumentState(
                        originDocumentState,
                        dereferencing
                    );
                }
            }
        } else {
            if (this.updateInfo is COSArray) {
                var array = (COSArray)this.updateInfo;
                foreach (var entry in array) {
                    if (entry is ICOSUpdateInfo) {
                        ((ICOSUpdateInfo)entry).UpdateState.SetOriginDocumentState(
                            originDocumentState,
                            dereferencing
                        );
                    }
                }
            } else {
                if (this.updateInfo is COSObject) {
                    var @object = (COSObject)this.updateInfo;
                    if (@object.IsDereferenced) {
                        var reference = @object.GetObject();
                        if (reference is ICOSUpdateInfo) {
                            ((ICOSUpdateInfo)reference).UpdateState.SetOriginDocumentState(
                                originDocumentState,
                                dereferencing
                            );
                        }
                    }
                }
            }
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
