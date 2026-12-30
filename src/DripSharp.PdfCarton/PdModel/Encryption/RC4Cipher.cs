// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/RC4Cipher.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Encryption;

class RC4Cipher {
    readonly int[] salt = null;

    int b = default;

    int c = default;

    internal RC4Cipher() {
        this.salt = new int[256];
    }

    public virtual void SetKey(byte[] key) {
        this.b = 0;
        this.c = 0;
        if (key.Length < 1 || key.Length > 32) {
            throw new ArgumentException("number of bytes must be between 1 and 32");
        }
        for (int i = 0; i < this.salt.Length; i++) {
            this.salt[i] = i;
        }
        int keyIndex = 0;
        int saltIndex = 0;
        for (int i = 0; i < this.salt.Length; i++) {
            saltIndex = (FixByte(key[keyIndex]) + this.salt[i] + saltIndex) % 256;
            Swap(this.salt, i, saltIndex);
            keyIndex = JavaCompat.IntegralRemainder(keyIndex + 1, key.Length);
        }
    }

    static int FixByte(byte aByte) {
        return (sbyte)aByte < 0 ? 256 + (sbyte)aByte : (sbyte)aByte;
    }

    static void Swap(int[] data, int firstIndex, int secondIndex) {
        var tmp = data[firstIndex];
        data[firstIndex] = data[secondIndex];
        data[secondIndex] = tmp;
    }

    int Encrypt(byte aByte) {
        this.b = (this.b + 1) % 256;
        this.c = (this.salt[this.b] + this.c) % 256;
        Swap(this.salt, this.b, this.c);
        var saltIndex = (this.salt[this.b] + this.salt[this.c]) % 256;
        return (sbyte)aByte ^ (sbyte)(byte)this.salt[saltIndex];
    }

    /// <summary>Encrypts or decrypts the first bytes of data in place.</summary>
    internal void Apply(byte[] data, int length) {
        for (int i = 0; i < length; i++) {
            data[i] = (byte)Encrypt(data[i]);
        }
    }

    public virtual void Write(byte aByte, Stream output) {
        output.WriteByte((byte)Encrypt(aByte));
    }

    public virtual void Write(byte[] data, Stream output) {
        Write(data, 0, data.Length, output, new byte[data.Length]);
    }

    public virtual void Write(Stream data, Stream output) {
        var buffer = new byte[1024];
        int amountRead;
        while ((amountRead = JavaCompat.InputStreamRead(data, buffer)) != -1) {
            Write(buffer, 0, amountRead, output, buffer);
        }
    }

    public virtual void Write(byte[] data, int offset, int len, Stream output) {
        Write(data, offset, len, output, new byte[len]);
    }

    void Write(byte[] data, int offset, int len, Stream output, byte[] buffer) {
        for (int i = 0, j = offset; i < len; ++i, ++j) {
            buffer[i] = (byte)Encrypt(data[j]);
        }
        output.Write(buffer, 0, len);
    }
}
