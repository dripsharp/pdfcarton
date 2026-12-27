// Mechanically translated from: org/apache/fontbox/cmap/CodespaceRange.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Fonts.Cmap;

public class CodespaceRange {
    readonly int[] start = null;

    readonly int[] end = null;

    readonly int codeLength = default;

    public CodespaceRange(byte[] startBytes, byte[] endBytes) {
        var correctedStartBytes = startBytes;
        if (startBytes.Length != endBytes.Length && startBytes.Length == 1 && startBytes[0] == 0) {
            correctedStartBytes = new byte[endBytes.Length];
        } else {
            if (startBytes.Length != endBytes.Length) {
                throw new ArgumentException(
                    "The start and the end values must not have different lengths."
                );
            }
        }
        this.start = new int[correctedStartBytes.Length];
        this.end = new int[endBytes.Length];
        for (int i = 0; i < correctedStartBytes.Length; i++) {
            this.start[i] = correctedStartBytes[i];
            this.end[i] = endBytes[i];
        }
        this.codeLength = endBytes.Length;
    }

    public virtual int CodeLength => this.codeLength;

    public virtual bool Matches(byte[] code) {
        return IsFullMatch(code, code.Length);
    }

    public virtual bool IsFullMatch(byte[] code, int codeLen) {
        if (this.codeLength != codeLen) {
            return false;
        }
        for (int i = 0; i < this.codeLength; i++) {
            var codeAsInt = (int)code[i];
            if (codeAsInt < this.start[i] || codeAsInt > this.end[i]) {
                return false;
            }
        }
        return true;
    }
}
