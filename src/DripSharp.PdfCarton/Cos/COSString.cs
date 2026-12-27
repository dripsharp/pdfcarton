// Mechanically translated from: org/apache/pdfbox/cos/COSString.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Cos;

public sealed class COSString : COSBase {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(COSString));

    byte[] bytes = null;

    bool forceHexForm = default;

    public static readonly bool ForceParsing = JavaCompat.GetBoolean("org.apache.pdfbox.forceParsing");

    public COSString(byte[] bytes) : this(bytes, false) { }

    public COSString(byte[] bytes, bool forceHex) {
        this.forceHexForm = forceHex;
        this.bytes = JavaCompat.CopyOf(bytes, bytes.Length);
    }

    /// <summary>A string that keeps the array itself. Nothing else may change it.</summary>
    internal static COSString Owning(byte[] bytes) {
        return new COSString(bytes, default(OwnsBytes));
    }

    readonly struct OwnsBytes { }

    COSString(byte[] bytes, OwnsBytes _) {
        this.bytes = bytes;
    }

    /// <summary>The bytes without a copy, only for reading.</summary>
    internal byte[] SharedBytes => this.bytes;

    public COSString(string text) : this(text, false) { }

    public COSString(string text, bool forceHex) {
        this.forceHexForm = forceHex;
        bool isOnlyPDFDocEncoding = true;
        foreach (var c in text.ToCharArray()) {
            if (!PDFDocEncoding.ContainsChar(c)) {
                isOnlyPDFDocEncoding = false;
                break;
            }
        }
        if (isOnlyPDFDocEncoding) {
            this.bytes = PDFDocEncoding.GetBytes(text);
        } else {
            var data = JavaCompat.StringGetBytes(text, JavaStandardCharsets.UTF16BE);
            this.bytes = new byte[(data.Length + 2)];
            this.bytes[0] = (byte)0xFE;
            this.bytes[1] = (byte)0xFF;
            JavaCompat.ArrayCopy(data, 0, this.bytes, 2, data.Length);
        }
    }

    public static COSString ParseHex(string hex) {
        var end = hex.Length;
        while (end > 0 && JavaCompat.IsWhitespace(hex[end - 1])) {
            end--;
        }
        int start = 0;
        while (start < end && JavaCompat.IsWhitespace(hex[start])) {
            start++;
        }
        var length = end - start;
        var bytes = new JavaByteArrayOutputStream((length + 1) / 2);
        var isLengthUneven = (length % 2) != 0;
        if (isLengthUneven) {
            length--;
        }
        for (int i = 0; i < length; i += 2) {
            var value2 = 16 * Hex.GetHexValue(hex[i]) + Hex.GetHexValue(hex[i + 1]);
            if (value2 >= 0) {
                bytes.WriteByte((byte)value2);
            } else {
                if (ForceParsing) {
                    LOG.LogWarning("Encountered a malformed hex string");
                    bytes.WriteByte((byte)(int)'?');
                } else {
                    throw new IOException($"Invalid hex string: {hex}");
                }
            }
        }
        if (isLengthUneven) {
            var value2 = 16 * Hex.GetHexValue(hex[length]);
            if (value2 >= 0) {
                bytes.WriteByte((byte)value2);
            } else {
                if (ForceParsing) {
                    LOG.LogWarning("Encountered a malformed hex string");
                    bytes.WriteByte((byte)(int)'?');
                } else {
                    throw new IOException($"Invalid hex string: {hex}");
                }
            }
        }
        return Owning(bytes.ToArray());
    }

    public void SetValue(byte[] value) {
        this.bytes = JavaCompat.CopyOf(value, value.Length);
    }

    public bool ForceHexForm {
        get => this.forceHexForm;
        set => this.forceHexForm = value;
    }

    public string String {
        get {
            if (this.bytes.Length >= 2) {
                if (this.bytes[0] == 254 && this.bytes[1] == 255) {
                    return JavaCompat.NewString(
                        this.bytes,
                        2,
                        this.bytes.Length - 2,
                        JavaStandardCharsets.UTF16BE
                    );
                } else {
                    if (this.bytes[0] == 255 && this.bytes[1] == 254) {
                        return JavaCompat.NewString(
                            this.bytes,
                            2,
                            this.bytes.Length - 2,
                            JavaStandardCharsets.UTF16LE
                        );
                    }
                }
            }
            return PDFDocEncoding.ToString(this.bytes);
        }
    }

    public string ASCII => JavaCompat.NewString(this.bytes, JavaStandardCharsets.USASCII);

    public byte[] GetBytes() {
        return JavaCompat.CopyOf(this.bytes, this.bytes.Length);
    }

    public string ToHexString() {
        return Hex.GetString(this.bytes);
    }

    public override void Accept(ICOSVisitor visitor) {
        visitor.VisitFromString(this);
    }

    public override bool Equals(object obj) {
        if (obj is COSString) {
            var strObj = (COSString)obj;
            return String == strObj.String && this.forceHexForm == strObj.forceHexForm;
        }
        return false;
    }

    public override int GetHashCode() {
        var result = JavaCompat.ArrayHash(this.bytes);
        return result + (this.forceHexForm ? 17 : 0);
    }

    public override string ToString() {
        return $"COSString{{{String}}}";
    }
}
