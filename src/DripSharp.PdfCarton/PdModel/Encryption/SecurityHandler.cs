// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/SecurityHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Encryption;

public abstract class SecurityHandler<TPOLICY> : ISecurityHandler
    where TPOLICY : ProtectionPolicy {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(SecurityHandler<>));

    // What a file has that does not give a length. New files get the length of their policy.
    const short DEFAULT_KEY_LENGTH = (short)40;

    static readonly byte[] AES_SALT = new byte[] { (byte)115, (byte)65, (byte)108, (byte)84 };

    short? keyLength = null;

    byte[] encryptionKey = null;

    readonly RC4Cipher rc4 = new RC4Cipher();

    bool decryptMetadata = default;

    static readonly RandomNumberGenerator DefaultRandom = RandomNumberGenerator.Create();

    RandomNumberGenerator customSecureRandom = null;

    readonly ISet<COSBase> objects = JavaCompat.NewSetFromMap(new JavaIdentityHashMap<COSBase, bool>());

    bool useAES = default;

    TPOLICY protectionPolicy = null;

    AccessPermission currentAccessPermission = null;

    COSName streamFilterName = null;

    COSName stringFilterName = null;

    protected internal SecurityHandler() { }

    protected internal SecurityHandler(TPOLICY protectionPolicy) {
        this.protectionPolicy = protectionPolicy;
        this.keyLength = (short)protectionPolicy.EncryptionKeyLength;
    }

    public virtual bool IsDecryptMetadata {
        get => this.decryptMetadata;
        protected internal set => this.decryptMetadata = value;
    }

    protected internal virtual void SetStringFilterName(COSName stringFilterName) {
        this.stringFilterName = stringFilterName;
    }

    protected internal virtual void SetStreamFilterName(COSName streamFilterName) {
        this.streamFilterName = streamFilterName;
    }

    public virtual void SetCustomSecureRandom(RandomNumberGenerator customSecureRandom) {
        this.customSecureRandom = customSecureRandom;
    }

    public abstract void PrepareDocumentForEncryption(PDDocument doc);

    // Java PDFBox writes into the /Encrypt dictionary of a loaded file. What the new protection
    // does not set would stay there, and an /EncryptMetadata false does not fit the new keys.
    // The document keeps its handler: one of the host can have called this one.
    private protected PDEncryption NewEncryption(PDDocument document) {
        var current = document.Encryption;
        return new PDEncryption {
            SecurityHandler =
                current != null && current.HasSecurityHandler ? current.SecurityHandler : this,
        };
    }

    public abstract void PrepareForDecryption(
        PDEncryption encryption,
        COSArray documentIDArray,
        DecryptionMaterial decryptionMaterial
    );

    void EncryptData(long objectNumber, long genNumber, Stream data, Stream output, bool decrypt) {
        if (this.useAES && ExistingKey.Length == 32) {
            EncryptDataAES256(data, output, decrypt);
        } else {
            var finalKey = CalcFinalKey(objectNumber, genNumber);
            if (this.useAES) {
                EncryptDataAESother(finalKey, data, output, decrypt);
            } else {
                EncryptDataRC4(finalKey, data, output);
            }
        }
        output.Flush();
    }

    // Looking for the key in /Encrypt and /ID can read objects that are encrypted themselves. An
    // IOException would be caught where such an object is read, and the file could open without
    // it or with an encrypted string. COSParser makes this one an IOException for the caller.
    byte[] ExistingKey => this.encryptionKey
        ?? throw new InvalidOperationException("An encrypted object was read before there was a key");

    byte[] CalcFinalKey(long objectNumber, long genNumber) {
        var key = ExistingKey;
        var newKey = new byte[(key.Length + 5)];
        JavaCompat.ArrayCopy(key, 0, newKey, 0, key.Length);
        newKey[newKey.Length - 5] = (byte)(objectNumber & 255);
        newKey[newKey.Length - 4] = (byte)((objectNumber >> 8) & 255);
        newKey[newKey.Length - 3] = (byte)((objectNumber >> 16) & 255);
        newKey[newKey.Length - 2] = (byte)(genNumber & 255);
        newKey[newKey.Length - 1] = (byte)((genNumber >> 8) & 255);
        var md = MessageDigests.GetMD5();
        md.Update(newKey);
        if (this.useAES) {
            md.Update(SecurityHandler<ProtectionPolicy>.AES_SALT);
        }
        var digestedKey = md.Digest();
        var length = Math.Min(newKey.Length, 16);
        var finalKey = new byte[length];
        JavaCompat.ArrayCopy(digestedKey, 0, finalKey, 0, length);
        return finalKey;
    }

    protected internal virtual void EncryptDataRC4(byte[] finalKey, Stream input, Stream output) {
        this.rc4.SetKey(finalKey);
        this.rc4.Write(input, output);
    }

    protected internal virtual void EncryptDataRC4(byte[] finalKey, byte[] input, Stream output) {
        this.rc4.SetKey(finalKey);
        this.rc4.Write(input, output);
    }

    void EncryptDataAESother(byte[] finalKey, Stream data, Stream output, bool decrypt) {
        var iv = new byte[16];
        if (!PrepareAESInitializationVector(decrypt, iv, data, output)) {
            return;
        }
        try {
            var decryptCipher = CreateCipher(finalKey, iv, decrypt);
            var buffer = new byte[256];
            int n;
            while ((n = JavaCompat.InputStreamRead(data, buffer)) != -1) {
                var dst = decryptCipher.Update(buffer, 0, n);
                if (dst != null) {
                    output.Write(dst, 0, dst.Length);
                }
            }
            JavaCompat.OutputStreamWrite(output, decryptCipher.DoFinal());
        } catch (CryptographicException e) {
            throw new IOException(null, e);
        }
    }

    void EncryptDataAES256(Stream data, Stream output, bool decrypt) {
        var iv = new byte[16];
        if (!PrepareAESInitializationVector(decrypt, iv, data, output)) {
            return;
        }
        JavaCipher cipher;
        try {
            cipher = CreateCipher(this.encryptionKey, iv, decrypt);
        } catch (CryptographicException e) {
            throw new IOException(null, e);
        }
        try {
            using (var cis = new JavaCipherInputStream(data, cipher)) {
                IOUtils.Copy(cis, output);
            }
        } catch (IOException exception) {
            if (JavaCompat.GetCause(exception) is not CryptographicException) {
                throw;
            }
            SecurityHandler<ProtectionPolicy>.LOG.LogDebug(
                exception,
                "A GeneralSecurityException occurred when decrypting some stream data"
            );
        }
    }

    JavaCipher CreateCipher(byte[] key, byte[] iv, bool decrypt) {
        var cipher = JavaCipher.GetInstance("AES/CBC/PKCS5Padding");
        object keySpec = new JavaSecretKeySpec(key, "AES");
        var ips = new JavaIvParameterSpec(iv);
        cipher.Init(decrypt ? JavaCipher.DECRYPT_MODE : JavaCipher.ENCRYPT_MODE, keySpec, ips);
        return cipher;
    }

    bool PrepareAESInitializationVector(bool decrypt, byte[] iv, Stream data, Stream output) {
        if (decrypt) {
            var ivSize = (int)IOUtils.PopulateBuffer(data, iv);
            if (ivSize == 0) {
                return false;
            }
            if (ivSize != iv.Length) {
                throw new IOException(
                    $"AES initialization vector not fully read: only {ivSize} bytes read instead of {iv.Length}"
                );
            }
        } else {
            var rnd = SecureRandom;
            rnd.GetBytes(iv);
            output.Write(iv, 0, iv.Length);
        }
        return true;
    }

    RandomNumberGenerator SecureRandom => this.customSecureRandom ?? DefaultRandom;

    COSBase DecryptStringIfAbsent(COSString @string, long objNum, long genNum) {
        if (JavaCompat.CollectionContains(this.objects, @string)) {
            return @string;
        }
        var decryptedString = DecryptString(@string, objNum, genNum);
        this.objects.Add(decryptedString);
        return decryptedString;
    }

    public virtual COSBase Decrypt(COSBase obj, long objNum, long genNum) {
        if (obj is COSString) {
            return DecryptStringIfAbsent((COSString)obj, objNum, genNum);
        } else {
            if (obj is COSStream) {
                return DecryptStreamIfAbsent((COSStream)obj, objNum, genNum);
            } else {
                if (obj is COSDictionary) {
                    return DecryptDictionary((COSDictionary)obj, objNum, genNum);
                } else {
                    if (obj is COSArray) {
                        return DecryptArray((COSArray)obj, objNum, genNum);
                    }
                }
            }
        }
        return obj;
    }

    COSBase DecryptStreamIfAbsent(COSStream stream, long objNum, long genNum) {
        if (!JavaCompat.CollectionContains(this.objects, stream)) {
            this.objects.Add(stream);
            DecryptStream(stream, objNum, genNum);
        }
        return stream;
    }

    public virtual void DecryptStream(COSStream stream, long objNum, long genNum) {
        if (COSName.Identity.Equals(this.streamFilterName)) {
            return;
        }
        COSBase type = stream.GetCOSName(COSName.Type);
        if (!this.decryptMetadata && COSName.Metadata.Equals(type)) {
            return;
        }
        if (COSName.Xref.Equals(type)) {
            return;
        }
        if (COSName.Metadata.Equals(type)) {
            byte[] buf;
            using (var @is = stream.CreateRawInputStream()) {
                buf = new byte[10];
                var isResult = IOUtils.PopulateBuffer(@is, buf);
                if (JavaCompat.CompareLong(isResult, buf.Length) != 0) {
                    SecurityHandler<ProtectionPolicy>.LOG.LogDebug(
                        "Tried reading {BufLength} bytes but only {IsResult} bytes read",
                        buf.Length,
                        isResult
                    );
                }
            }
            if (JavaCompat.ArrayEquals(
                buf,
                JavaCompat.StringGetBytes("<?xpacket ", JavaStandardCharsets.ISO88591)
            )) {
                SecurityHandler<ProtectionPolicy>.LOG.LogWarning(
                    "Metadata is not encrypted, but was expected to be"
                );
                SecurityHandler<ProtectionPolicy>.LOG.LogWarning(
                    "Read PDF specification about EncryptMetadata (default value: true)"
                );
                return;
            }
        }
        DecryptDictionary(stream, objNum, genNum);
        try {
            if (stream.DecryptWhenRead(encrypted => DecryptionFor(encrypted, objNum, genNum))) {
                return;
            }
            using (var encryptedStream = stream.CreateRawInputStream())
            using (var output = stream.CreateRawOutputStream()) {
                EncryptData(objNum, genNum, encryptedStream, output, true);
            }
        } catch (IOException ex) {
            SecurityHandler<ProtectionPolicy>.LOG.LogError(
                "{Name} thrown when decrypting object {ObjNum} {GenNum} obj",
                ((object)ex).GetType().Name,
                objNum,
                genNum
            );
            throw;
        }
    }

    // Takes the key now: saving can give this handler another one.
    StreamDecryption DecryptionFor(IRandomAccessRead encrypted, long objNum, long genNum) {
        var aes256 = this.useAES && ExistingKey.Length == 32;
        return new StreamDecryption(
            aes256 ? this.encryptionKey : CalcFinalKey(objNum, genNum),
            this.useAES,
            ignoreBadEnd: aes256,
            encrypted
        );
    }

    public virtual void EncryptStream(COSStream stream, long objNum, int genNum) {
        if (!stream.HasData) {
            return;
        }
        byte[] rawData;
        using (var @is = stream.CreateRawInputStream()) {
            rawData = IOUtils.ToByteArray(@is);
        }
        var encryptedStream = JavaCompat.NewMemoryStream(rawData);
        using (var output = stream.CreateRawOutputStream()) {
            EncryptData(objNum, genNum, encryptedStream, output, false);
        }
    }

    COSBase DecryptDictionary(COSDictionary dictionary, long objNum, long genNum) {
        if (dictionary.GetItem(COSName.Cf) != null) {
            return dictionary;
        }
        var type = dictionary.GetCOSName(COSName.Type);
        var isSignature = COSName.Sig.Equals(type)
            || COSName.DocTimeStamp.Equals(type)
            || (dictionary.GetDictionaryObject(COSName.Contents) is COSString
                && dictionary.GetDictionaryObject(COSName.Byterange) is COSArray
            );
        foreach (var entry in dictionary.Items) {
            if (isSignature && COSName.Contents.Equals(entry.Key)) {
                continue;
            }
            var value = entry.Value;
            if (value is COSString) {
                dictionary.Items.Set(
                    entry.Key,
                    DecryptStringIfAbsent((COSString)value, objNum, genNum)
                );
            } else {
                if (value is COSArray) {
                    dictionary.Items.Set(entry.Key, DecryptArray((COSArray)value, objNum, genNum));
                } else {
                    if (value is COSStream) {
                        dictionary.Items.Set(
                            entry.Key,
                            DecryptStreamIfAbsent((COSStream)value, objNum, genNum)
                        );
                    } else {
                        if (value is COSDictionary) {
                            dictionary.Items.Set(
                                entry.Key,
                                DecryptDictionary((COSDictionary)value, objNum, genNum)
                            );
                        }
                    }
                }
            }
        }
        return dictionary;
    }

    COSBase DecryptString(COSString @string, long objNum, long genNum) {
        if (COSName.Identity.Equals(this.stringFilterName)) {
            return @string;
        }
        var data = JavaCompat.NewMemoryStream(@string.GetBytes());
        var outputStream = new JavaByteArrayOutputStream();
        try {
            EncryptData(objNum, genNum, data, outputStream, true);
            @string.SetValue(outputStream.ToArray());
            return @string;
        } catch (IOException ex) {
            SecurityHandler<ProtectionPolicy>.LOG.LogError(
                ex,
                "Failed to decrypt COSString of length {Length} in object {ObjNum}: {Message}",
                @string.GetBytes().Length,
                objNum,
                ex.Message
            );
            return @string;
        }
    }

    public virtual void EncryptString(COSString @string, long objNum, int genNum) {
        var data = JavaCompat.NewMemoryStream(@string.GetBytes());
        var buffer = new JavaByteArrayOutputStream();
        EncryptData(objNum, genNum, data, buffer, false);
        @string.SetValue(buffer.ToArray());
    }

    COSBase DecryptArray(COSArray array, long objNum, long genNum) {
        for (int i = 0; i < array.Count; i++) {
            array.Set(i, Decrypt(array.Get(i), objNum, genNum));
        }
        return array;
    }

    public virtual int KeyLength {
        get => this.keyLength
            ?? this.protectionPolicy?.EncryptionKeyLength
            ?? SecurityHandler<ProtectionPolicy>.DEFAULT_KEY_LENGTH;
        set => this.keyLength = (short)value;
    }

    public virtual AccessPermission CurrentAccessPermission {
        get => this.currentAccessPermission;
        set => this.currentAccessPermission = value;
    }

    public virtual bool IsAES {
        get => this.useAES;
        set => this.useAES = value;
    }

    public virtual bool HasProtectionPolicy => this.protectionPolicy is not null;

    protected internal virtual TPOLICY ProtectionPolicy {
        get => this.protectionPolicy;
        set => this.protectionPolicy = value;
    }

    public virtual byte[] EncryptionKey {
        get => this.encryptionKey;
        set => this.encryptionKey = value;
    }

    protected internal virtual int ComputeVersionNumber() {
        var keyLength = KeyLength;
        if (keyLength == 40) {
            return 1;
        } else {
            if (keyLength == 128 && this.protectionPolicy.IsPreferAES) {
                return 4;
            } else {
                if (keyLength == 256) {
                    return 5;
                }
            }
        }
        return 2;
    }

    void ISecurityHandler.SetDecryptMetadata(bool decryptMetadata) =>
        IsDecryptMetadata = decryptMetadata;

    void ISecurityHandler.SetStringFilterName(COSName stringFilterName) =>
        SetStringFilterName(stringFilterName);

    void ISecurityHandler.SetStreamFilterName(COSName streamFilterName) =>
        SetStreamFilterName(streamFilterName);

    void ISecurityHandler.EncryptDataRC4(byte[] finalKey, Stream input, Stream output) =>
        EncryptDataRC4(finalKey, input, output);

    void ISecurityHandler.EncryptDataRC4(byte[] finalKey, byte[] input, Stream output) =>
        EncryptDataRC4(finalKey, input, output);

    ProtectionPolicy ISecurityHandler.ProtectionPolicy => ProtectionPolicy;

    void ISecurityHandler.SetProtectionPolicy(ProtectionPolicy protectionPolicy) =>
        ProtectionPolicy = (TPOLICY)(object)protectionPolicy;

    int ISecurityHandler.ComputeVersionNumber() => ComputeVersionNumber();
}

public interface ISecurityHandler {
    void SetDecryptMetadata(bool decryptMetadata);
    bool IsDecryptMetadata { get; }
    void SetStringFilterName(COSName stringFilterName);
    void SetStreamFilterName(COSName streamFilterName);
    void SetCustomSecureRandom(RandomNumberGenerator customSecureRandom);
    void PrepareDocumentForEncryption(PDDocument doc);
    void PrepareForDecryption(
        PDEncryption encryption,
        COSArray documentIDArray,
        DecryptionMaterial decryptionMaterial
    );
    void EncryptDataRC4(byte[] finalKey, Stream input, Stream output);
    void EncryptDataRC4(byte[] finalKey, byte[] input, Stream output);
    COSBase Decrypt(COSBase obj, long objNum, long genNum);
    void DecryptStream(COSStream stream, long objNum, long genNum);
    void EncryptStream(COSStream stream, long objNum, int genNum);
    void EncryptString(COSString @string, long objNum, int genNum);
    int KeyLength { get; set; }
    AccessPermission CurrentAccessPermission { get; set; }
    bool IsAES { get; set; }
    bool HasProtectionPolicy { get; }
    ProtectionPolicy ProtectionPolicy { get; }
    void SetProtectionPolicy(ProtectionPolicy protectionPolicy);
    byte[] EncryptionKey { get; set; }
    int ComputeVersionNumber();
}
