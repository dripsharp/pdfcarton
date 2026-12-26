// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/optionalcontent/PDOptionalContentProperties.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.OptionalContent;

public class PDOptionalContentProperties : ICOSObjectable {
    readonly COSDictionary dict = null;

    public PDOptionalContentProperties() {
        this.dict = new COSDictionary();
        this.dict.SetItem(COSName.Ocgs, new COSArray());
        var d = new COSDictionary();
        d.SetString(COSName.Name, "Top");
        this.dict.SetItem(COSName.D, d);
    }

    public PDOptionalContentProperties(COSDictionary props) {
        this.dict = props;
    }

    public virtual COSDictionary COSObject => this.dict;

    COSArray OCGs {
        get {
            var ocgs = this.dict.GetCOSArray(COSName.Ocgs);
            if (ocgs == null) {
                ocgs = new COSArray();
                this.dict.SetItem(COSName.Ocgs, ocgs);
            }
            return ocgs;
        }
    }

    COSDictionary D {
        get {
            var d = this.dict.GetCOSDictionary(COSName.D);
            if (d == null) {
                d = new COSDictionary();
                d.SetString(COSName.Name, "Top");
                this.dict.SetItem(COSName.D, d);
            }
            return d;
        }
    }

    public virtual PDOptionalContentGroup GetGroup(string name) {
        var ocgs = OCGs;
        foreach (var o in ocgs) {
            var ocg = ToDictionary(o);
            if (ocg == null) {
                continue;
            }
            var groupName = ocg.GetString(COSName.Name);
            if (groupName == name) {
                return new PDOptionalContentGroup(ocg);
            }
        }
        return null;
    }

    public virtual void AddGroup(PDOptionalContentGroup ocg) {
        var ocgs = OCGs;
        ocgs.Add(ocg.COSObject);
        var order = D.GetCOSArray(COSName.Order);
        if (order == null) {
            order = new COSArray();
            D.SetItem(COSName.Order, order);
        }
        order.Add(ocg);
    }

    public virtual ICollection<PDOptionalContentGroup> GetOptionalContentGroups() {
        ICollection<PDOptionalContentGroup> coll = new List<PDOptionalContentGroup>();
        var ocgs = OCGs;
        foreach (var @base in ocgs) {
            var dictionary = ToDictionary(@base);
            if (dictionary != null) {
                coll.Add(new PDOptionalContentGroup(dictionary));
            }
        }
        return coll;
    }

    public virtual OptionalContentBaseState BaseState {
        get {
            var d = D;
            var name = d.GetCOSName(COSName.BaseState, COSName.On);
            return OptionalContentBaseState.ValueOf(name);
        }
        set {
            var d = D;
            d.SetItem(COSName.BaseState, value.Name);
        }
    }

    public virtual string[] GetGroupNames() {
        var ocgs = this.dict.GetCOSArray(COSName.Ocgs);
        if (ocgs == null) {
            return new string[0];
        }
        var size = ocgs.Count;
        var groups = new string[size];
        for (int i = 0; i < size; i++) {
            var obj = ocgs.Get(i);
            var ocg = ToDictionary(obj);
            if (ocg == null) {
                groups[i] = "";
            } else {
                groups[i] = ocg.GetString(COSName.Name);
            }
        }
        return groups;
    }

    public virtual bool HasGroup(string groupName) {
        var layers = GetGroupNames();
        foreach (var layer in layers) {
            if (layer == groupName) {
                return true;
            }
        }
        return false;
    }

    public virtual bool IsGroupEnabled(string groupName) {
        bool result = false;
        var ocgs = OCGs;
        foreach (var o in ocgs) {
            var ocg = ToDictionary(o);
            if (ocg == null) {
                continue;
            }
            var name = ocg.GetString(COSName.Name);
            if (groupName == name && IsGroupEnabled(new PDOptionalContentGroup(ocg))) {
                result = true;
            }
        }
        return result;
    }

    public virtual bool IsGroupEnabled(PDOptionalContentGroup group) {
        var baseState = BaseState;
        var enabled = baseState != OptionalContentBaseState.Off;
        if (group == null) {
            return enabled;
        }
        var d = D;
        var on = d.GetCOSArray(COSName.On);
        if (on != null) {
            foreach (var o in on) {
                var dictionary = ToDictionary(o);
                if (dictionary == group.COSObject) {
                    return true;
                }
            }
        }
        var off = d.GetCOSArray(COSName.OFF);
        if (off != null) {
            foreach (var o in off) {
                var dictionary = ToDictionary(o);
                if (dictionary == group.COSObject) {
                    return false;
                }
            }
        }
        return enabled;
    }

    COSDictionary ToDictionary(COSBase o) {
        COSBase @base;
        if (o is COSObject) {
            @base = ((COSObject)o).GetObject();
        } else {
            @base = o;
        }
        if (@base is COSDictionary) {
            return (COSDictionary)@base;
        }
        return null;
    }

    public virtual bool SetGroupEnabled(string groupName, bool enable) {
        bool result = false;
        var ocgs = OCGs;
        foreach (var o in ocgs) {
            var ocg = ToDictionary(o);
            if (ocg == null) {
                continue;
            }
            var name = ocg.GetString(COSName.Name);
            if (groupName == name && SetGroupEnabled(new PDOptionalContentGroup(ocg), enable)) {
                result = true;
            }
        }
        return result;
    }

    public virtual bool SetGroupEnabled(PDOptionalContentGroup group, bool enable) {
        var d = D;
        var on = d.GetCOSArray(COSName.On);
        if (on == null) {
            on = new COSArray();
            d.SetItem(COSName.On, on);
        }
        var off = d.GetCOSArray(COSName.OFF);
        if (off == null) {
            off = new COSArray();
            d.SetItem(COSName.OFF, off);
        }
        bool found = false;
        if (enable) {
            foreach (var o in off) {
                var groupDictionary = ToDictionary(o);
                if (groupDictionary == group.COSObject) {
                    off.Remove(o);
                    on.Add(o);
                    found = true;
                    break;
                }
            }
        } else {
            foreach (var o in on) {
                var groupDictionary = ToDictionary(o);
                if (groupDictionary == group.COSObject) {
                    on.Remove(o);
                    off.Add(o);
                    found = true;
                    break;
                }
            }
        }
        if (!found) {
            if (enable) {
                on.Add(group.COSObject);
            } else {
                off.Add(group.COSObject);
            }
        }
        return found;
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}

public sealed class OptionalContentBaseState {
    [JavaEnumName("ON")]
    [JavaEnumOrdinal(0)]
    public static readonly OptionalContentBaseState On = new OptionalContentBaseState(COSName.On);

    [JavaEnumName("OFF")]
    [JavaEnumOrdinal(1)]
    public static readonly OptionalContentBaseState Off = new OptionalContentBaseState(COSName.OFF);

    [JavaEnumName("UNCHANGED")]
    [JavaEnumOrdinal(2)]
    public static readonly OptionalContentBaseState Unchanged =
        new OptionalContentBaseState(COSName.Unchanged);

    internal readonly COSName name = null;

    internal OptionalContentBaseState(COSName value) {
        this.name = value;
    }

    public COSName Name => this.name;

    public static OptionalContentBaseState ValueOf(COSName state) {
        if (state == null) {
            return On;
        }
        return ValueOf(state.Value.ToUpper());
    }

    public static OptionalContentBaseState[] Values() => JavaCompat.EnumValues<OptionalContentBaseState>();

    public static OptionalContentBaseState ValueOf(string name) =>
        JavaCompat.EnumValueOf<OptionalContentBaseState>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
