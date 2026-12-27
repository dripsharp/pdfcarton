// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/measurement/PDRectlinearMeasureDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.Measurement;

public class PDRectlinearMeasureDictionary : PDMeasureDictionary {
    public const string SubtypeValue = "RL";

    public PDRectlinearMeasureDictionary() {
        Subtype = SubtypeValue;
    }

    public PDRectlinearMeasureDictionary(COSDictionary dictionary) : base(dictionary) { }

    public virtual string ScaleRatio {
        get => COSObject.GetString(COSName.R);
        set => COSObject.SetString(COSName.R, value);
    }

    public virtual PDNumberFormatDictionary[] ChangeXs {
        get {
            var x = COSObject.GetCOSArray(COSName.X);
            if (x != null) {
                var retval = new PDNumberFormatDictionary[x.Count];
                for (int i = 0; i < x.Count; i++) {
                    var dic = (COSDictionary)x.Get(i);
                    retval[i] = new PDNumberFormatDictionary(dic);
                }
                return retval;
            }
            return null;
        }
        set {
            var array = new COSArray();
            foreach (var changeX in value) {
                array.Add(changeX);
            }
            COSObject.SetItem(COSName.X, array);
        }
    }

    public virtual PDNumberFormatDictionary[] ChangeYs {
        get {
            var y = COSObject.GetCOSArray(COSName.Y);
            if (y != null) {
                var retval = new PDNumberFormatDictionary[y.Count];
                for (int i = 0; i < y.Count; i++) {
                    var dic = (COSDictionary)y.Get(i);
                    retval[i] = new PDNumberFormatDictionary(dic);
                }
                return retval;
            }
            return null;
        }
        set {
            var array = new COSArray();
            foreach (var changeY in value) {
                array.Add(changeY);
            }
            COSObject.SetItem(COSName.Y, array);
        }
    }

    public virtual PDNumberFormatDictionary[] Distances {
        get {
            var d = COSObject.GetCOSArray(COSName.D);
            if (d != null) {
                var retval = new PDNumberFormatDictionary[d.Count];
                for (int i = 0; i < d.Count; i++) {
                    var dic = (COSDictionary)d.Get(i);
                    retval[i] = new PDNumberFormatDictionary(dic);
                }
                return retval;
            }
            return null;
        }
        set {
            var array = new COSArray();
            foreach (var distance in value) {
                array.Add(distance);
            }
            COSObject.SetItem(COSName.D, array);
        }
    }

    public virtual PDNumberFormatDictionary[] Areas {
        get {
            var a = COSObject.GetCOSArray(COSName.A);
            if (a != null) {
                var retval = new PDNumberFormatDictionary[a.Count];
                for (int i = 0; i < a.Count; i++) {
                    var dic = (COSDictionary)a.Get(i);
                    retval[i] = new PDNumberFormatDictionary(dic);
                }
                return retval;
            }
            return null;
        }
        set {
            var array = new COSArray();
            foreach (var area in value) {
                array.Add(area);
            }
            COSObject.SetItem(COSName.A, array);
        }
    }

    public virtual PDNumberFormatDictionary[] Angles {
        get {
            var t = COSObject.GetCOSArray(COSName.T);
            if (t != null) {
                var retval = new PDNumberFormatDictionary[t.Count];
                for (int i = 0; i < t.Count; i++) {
                    var dic = (COSDictionary)t.Get(i);
                    retval[i] = new PDNumberFormatDictionary(dic);
                }
                return retval;
            }
            return null;
        }
        set {
            var array = new COSArray();
            foreach (var angle in value) {
                array.Add(angle);
            }
            COSObject.SetItem(COSName.T, array);
        }
    }

    public virtual PDNumberFormatDictionary[] LineSlopes {
        get {
            var s = COSObject.GetCOSArray(COSName.S);
            if (s != null) {
                var retval = new PDNumberFormatDictionary[s.Count];
                for (int i = 0; i < s.Count; i++) {
                    var dic = (COSDictionary)s.Get(i);
                    retval[i] = new PDNumberFormatDictionary(dic);
                }
                return retval;
            }
            return null;
        }
        set {
            var array = new COSArray();
            foreach (var lineSloap in value) {
                array.Add(lineSloap);
            }
            COSObject.SetItem(COSName.S, array);
        }
    }

    public virtual float[] CoordSystemOrigin {
        get {
            var o = COSObject.GetCOSArray(COSName.O);
            return o != null ? o.ToFloatArray() : (float[])null;
        }
        set {
            var array = new COSArray();
            array.SetFloatArray(value);
            COSObject.SetItem(COSName.O, array);
        }
    }

    public virtual float CYX {
        get => COSObject.GetFloat(COSName.Cyx);
        set => COSObject.SetFloat(COSName.Cyx, value);
    }
}
