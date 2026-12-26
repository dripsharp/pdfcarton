// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/logicalstructure/PDUserProperty.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

public class PDUserProperty : PDDictionaryWrapper {
    readonly PDUserAttributeObject userAttributeObject = null;

    public PDUserProperty(PDUserAttributeObject userAttributeObject) {
        this.userAttributeObject = userAttributeObject;
    }

    public PDUserProperty(COSDictionary dictionary, PDUserAttributeObject userAttributeObject)
        : base(dictionary) {
        this.userAttributeObject = userAttributeObject;
    }

    public virtual string Name {
        get => COSObject.GetNameAsString(COSName.N);
        set {
            PotentiallyNotifyChanged(Name, value);
            COSObject.SetName(COSName.N, value);
        }
    }

    public virtual COSBase Value {
        get => COSObject.GetDictionaryObject(COSName.V);
        set {
            PotentiallyNotifyChanged(Value, value);
            COSObject.SetItem(COSName.V, value);
        }
    }

    public virtual string FormattedValue {
        get => COSObject.GetString(COSName.F);
        set {
            PotentiallyNotifyChanged(FormattedValue, value);
            COSObject.SetString(COSName.F, value);
        }
    }

    public virtual bool IsHidden {
        get => COSObject.GetBoolean(COSName.H, false);
        set {
            PotentiallyNotifyChanged(IsHidden, value);
            COSObject.SetBoolean(COSName.H, value);
        }
    }

    public override string ToString() {
        return $"Name={Name}, Value={Value}, FormattedValue={FormattedValue}, Hidden={JavaCompat.StringValueOf(IsHidden)}";
    }

    void PotentiallyNotifyChanged(object oldEntry, object newEntry) {
        if (IsEntryChanged(oldEntry, newEntry)) {
            this.userAttributeObject.UserPropertyChanged(this);
        }
    }

    bool IsEntryChanged(object oldEntry, object newEntry) {
        if (oldEntry == null) {
            return newEntry != null;
        }
        return !JavaCompat.Equals(oldEntry, newEntry);
    }

    public override int GetHashCode() {
        int prime = 31;
        var result = base.GetHashCode();
        result = prime * result
            + (this.userAttributeObject == null ? 0 : this.userAttributeObject.GetHashCode());
        return result;
    }

    public override bool Equals(object obj) {
        if (this == obj) {
            return true;
        }
        if (!base.Equals(obj)) {
            return false;
        }
        if (((object)this).GetType() != obj.GetType()) {
            return false;
        }
        var other = (PDUserProperty)obj;
        if (this.userAttributeObject == null) {
            if (other.userAttributeObject != null) {
                return false;
            }
        } else {
            if (!this.userAttributeObject.Equals(other.userAttributeObject)) {
                return false;
            }
        }
        return true;
    }
}
