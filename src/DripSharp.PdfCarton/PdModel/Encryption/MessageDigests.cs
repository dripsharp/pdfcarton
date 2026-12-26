// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/MessageDigests.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Encryption;

sealed class MessageDigests {
    MessageDigests() { }

    internal static JavaMessageDigest GetMD5() {
        try {
            return JavaMessageDigest.GetInstance("MD5");
        } catch (JavaNoSuchAlgorithmException e) {
            throw new Exception(null, e);
        }
    }

    internal static JavaMessageDigest GetSHA1() {
        try {
            return JavaMessageDigest.GetInstance("SHA-1");
        } catch (JavaNoSuchAlgorithmException e) {
            throw new Exception(null, e);
        }
    }

    internal static JavaMessageDigest GetSHA256() {
        try {
            return JavaMessageDigest.GetInstance("SHA-256");
        } catch (JavaNoSuchAlgorithmException e) {
            throw new Exception(null, e);
        }
    }
}
