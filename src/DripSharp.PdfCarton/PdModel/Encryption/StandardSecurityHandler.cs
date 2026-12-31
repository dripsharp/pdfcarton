// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/StandardSecurityHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Numerics;
using System.Security.Cryptography;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Encryption;

public sealed class StandardSecurityHandler : SecurityHandler<StandardProtectionPolicy> {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(StandardSecurityHandler));

    const int REVISION_2 = 2;

    const int REVISION_3 = 3;

    const int REVISION_4 = 4;

    const int REVISION_5 = 5;

    const int REVISION_6 = 6;

    public const string Filter = "Standard";

    public static readonly Type ProtectionPolicyClass = typeof(StandardProtectionPolicy);

    static readonly byte[] ENCRYPT_PADDING = new byte[] {
        (byte)40,
        (byte)0xBF,
        (byte)78,
        (byte)94,
        (byte)78,
        (byte)117,
        (byte)0x8A,
        (byte)65,
        (byte)100,
        (byte)0,
        (byte)78,
        (byte)86,
        (byte)0xFF,
        (byte)0xFA,
        (byte)1,
        (byte)8,
        (byte)46,
        (byte)46,
        (byte)0,
        (byte)0xB6,
        (byte)0xD0,
        (byte)104,
        (byte)62,
        (byte)0x80,
        (byte)47,
        (byte)12,
        (byte)0xA9,
        (byte)0xFE,
        (byte)100,
        (byte)83,
        (byte)105,
        (byte)122,
    };

    static readonly string[] HASHES_2B = new string[] { "SHA-256", "SHA-384", "SHA-512" };

    static readonly JavaRandom RANDOM = new JavaRandom();

    public StandardSecurityHandler() { }

    public StandardSecurityHandler(StandardProtectionPolicy standardProtectionPolicy)
        : base(standardProtectionPolicy) { }

    int ComputeRevisionNumber(int version) {
        var protectionPolicy = ProtectionPolicy;
        var permissions = protectionPolicy.Permissions;
        if (version < REVISION_2 && !permissions.HasAnyRevision3PermissionSet) {
            return REVISION_2;
        }
        if (version == REVISION_5) {
            return REVISION_6;
        }
        if (version == REVISION_4) {
            return REVISION_4;
        }
        if (version == REVISION_2 || version == REVISION_3 || permissions.HasAnyRevision3PermissionSet) {
            return REVISION_3;
        }
        return REVISION_4;
    }

    public override void PrepareForDecryption(
        PDEncryption encryption,
        COSArray documentIDArray,
        DecryptionMaterial decryptionMaterial
    ) {
        try {
            PrepareKey(encryption, documentIDArray, decryptionMaterial);
        } catch (Exception e) when (e is not IOException && ExceptionFilters.CanHandle(e)) {
            throw new IOException($"Error ({e.GetType().Name}) while preparing decryption", e);
        }
    }

    void PrepareKey(
        PDEncryption encryption,
        COSArray documentIDArray,
        DecryptionMaterial decryptionMaterial
    ) {
        if (decryptionMaterial is not StandardDecryptionMaterial) {
            throw new IOException("Decryption material is not compatible with the document");
        }
        var encryptionVersion = encryption.Version;
        if (encryptionVersion >= REVISION_4) {
            SetStreamFilterName(encryption.StreamFilterName);
            SetStringFilterName(encryption.StringFilterName);
        }
        IsDecryptMetadata = encryption.IsEncryptMetaData;
        var material = (StandardDecryptionMaterial)decryptionMaterial;
        var password = material.Password;
        if (password == null) {
            password = "";
        }
        var dicPermissions = encryption.Permissions;
        var dicRevision = encryption.Revision;
        if (dicRevision < REVISION_2 || dicRevision > REVISION_6) {
            throw new IOException($"Unknown Encryption Revision {dicRevision}");
        }
        int keyBits = encryptionVersion == 1 ? 40 : encryption.Length;
        if (encryptionVersion == REVISION_4 || encryptionVersion == REVISION_5) {
            var stdCryptFilterDictionary = encryption.StdCryptFilterDictionary;
            if (stdCryptFilterDictionary != null) {
                var cryptFilterMethod = stdCryptFilterDictionary.CryptFilterMethod;
                if (COSName.Aesv2.Equals(cryptFilterMethod)) {
                    keyBits = 128;
                    IsAES = true;
                    if (encryption.COSObject.ContainsKey(COSName.Length)) {
                        var newBits = encryption.Length;
                        if (newBits < keyBits) {
                            LOG.LogWarning(
                                "Using {NewLength} bytes key length instead of {DicLength} in AESV2 encryption?!",
                                newBits / 8,
                                keyBits / 8
                            );
                            keyBits = newBits;
                        }
                    }
                }
                if (COSName.Aesv3.Equals(cryptFilterMethod)) {
                    keyBits = 256;
                    IsAES = true;
                    if (encryption.COSObject.ContainsKey(COSName.Length)) {
                        var newBits = encryption.Length;
                        if (newBits < keyBits) {
                            LOG.LogWarning(
                                "Using {NewLength} bytes key length instead of {DicLength} in AESV3 encryption?!",
                                newBits / 8,
                                keyBits / 8
                            );
                            keyBits = newBits;
                        }
                    }
                }
            }
        }
        var usesFileKey = dicRevision == REVISION_5 || dicRevision == REVISION_6;
        // Revisions 5 and 6 have a key of 256 bits, whatever /Length says. The others take the
        // key from an MD5 digest, which has 128 bits.
        if (!usesFileKey && (keyBits < 40 || keyBits > 128 || keyBits % 8 != 0)) {
            throw new IOException($"Unsupported encryption key length of {keyBits} bits");
        }
        var dicLength = keyBits / 8;
        // Java PDFBox opens files of older revisions with short strings, so only revisions 5
        // and 6 need all bytes: a digest and two salts.
        var hashLength = usesFileKey ? 48 : 0;
        encryption.GetRequiredBytes(COSName.U, hashLength);
        encryption.GetRequiredBytes(COSName.O, hashLength);
        var documentIDBytes = GetDocumentIDBytes(documentIDArray);
        var encryptMetadata = encryption.IsEncryptMetaData;
        var userKey = encryption.UserKey;
        var ownerKey = encryption.OwnerKey;
        byte[] ue = null;
        byte[] oe = null;
        var passwordCharset = JavaStandardCharsets.ISO88591;
        if (usesFileKey) {
            passwordCharset = JavaStandardCharsets.UTF8;
            ue = encryption.UserEncryptionKey;
            oe = encryption.OwnerEncryptionKey;
        }
        if (dicRevision == REVISION_6) {
            password = SaslPrep.SaslPrepQuery(password);
        }
        AccessPermission currentAccessPermission;
        byte[] encryptedKey;
        var passwordBytes = JavaCompat.StringGetBytes(password, passwordCharset);
        bool isOwnerPassword;
        if (IsOwnerPassword(
            passwordBytes,
            userKey,
            ownerKey,
            dicPermissions,
            documentIDBytes,
            dicRevision,
            dicLength,
            encryptMetadata
        )) {
            currentAccessPermission = AccessPermission.OwnerAccessPermission;
            CurrentAccessPermission = currentAccessPermission;
            if (!usesFileKey) {
                passwordBytes = GetUserPassword234(passwordBytes, ownerKey, dicRevision, dicLength);
            }
            isOwnerPassword = true;
        } else {
            if (IsUserPassword(
                passwordBytes,
                userKey,
                ownerKey,
                dicPermissions,
                documentIDBytes,
                dicRevision,
                dicLength,
                encryptMetadata
            )) {
                currentAccessPermission = new AccessPermission(dicPermissions);
                currentAccessPermission.SetReadOnly();
                CurrentAccessPermission = currentAccessPermission;
                isOwnerPassword = false;
            } else {
                throw new InvalidPasswordException("Cannot decrypt PDF, the password is incorrect");
            }
        }
        if (usesFileKey) {
            encryption.GetRequiredBytes(isOwnerPassword ? COSName.Oe : COSName.Ue, 32);
        }
        encryptedKey = ComputeEncryptedKey(
            passwordBytes,
            ownerKey,
            userKey,
            oe,
            ue,
            dicPermissions,
            documentIDBytes,
            dicRevision,
            dicLength,
            encryptMetadata,
            isOwnerPassword
        );
        if (dicRevision == REVISION_4 && encryptedKey.Length < 16) {
            LOG.LogInformation("PDFBOX-5955: padding RC4 key to length 16");
            encryptedKey = JavaCompat.CopyOf(encryptedKey, 16);
        }
        EncryptionKey = encryptedKey;
        if (usesFileKey) {
            ValidatePerms(encryption, dicPermissions, encryptMetadata);
        }
    }

    byte[] GetDocumentIDBytes(COSArray documentIDArray) {
        byte[] documentIDBytes;
        if (documentIDArray != null && documentIDArray.Count >= 1) {
            if (documentIDArray.GetObject(0) is not COSString id) {
                throw new IOException("The first element of /ID is not a string");
            }
            documentIDBytes = id.GetBytes();
        } else {
            documentIDBytes = new byte[0];
        }
        return documentIDBytes;
    }

    void ValidatePerms(PDEncryption encryption, int dicPermissions, bool encryptMetadata) {
        try {
            var cipher = JavaCipher.GetInstance("AES/ECB/NoPadding");
            cipher.Init(JavaCipher.DECRYPT_MODE, new JavaSecretKeySpec(EncryptionKey, "AES"));
            var perms = cipher.DoFinal(encryption.GetRequiredBytes(COSName.Perms, 16));
            if (perms[9] != (int)'a' || perms[10] != (int)'d' || perms[11] != (int)'b') {
                LOG.LogWarning("Verification of permissions failed (constant)");
            }
            var permsP = ((perms[0] | (perms[1] << 8)) | (perms[2] << 16)) | (perms[3] << 24);
            if (permsP != dicPermissions) {
                LOG.LogWarning(
                    "Verification of permissions failed ({Value} != {Value2})",
                    JavaCompat.JavaStringFormat("%08X", permsP),
                    JavaCompat.JavaStringFormat("%08X", dicPermissions)
                );
            }
            if ((encryptMetadata && perms[8] != (int)'T') || (!encryptMetadata && perms[8] != (int)'F')) {
                LOG.LogWarning("Verification of permissions failed (EncryptMetadata)");
            }
        } catch (CryptographicException e) {
            LogIfStrongEncryptionMissing();
            throw new IOException(null, e);
        }
    }

    public override void PrepareDocumentForEncryption(PDDocument document) {
        var encryptionDictionary = document.Encryption;
        if (encryptionDictionary == null) {
            encryptionDictionary = new PDEncryption();
        }
        var version = ComputeVersionNumber();
        var revision = ComputeRevisionNumber(version);
        encryptionDictionary.Filter = Filter;
        encryptionDictionary.Version = version;
        if (version != REVISION_4 && version != REVISION_5) {
            encryptionDictionary.RemoveV45filters();
        }
        encryptionDictionary.Revision = revision;
        encryptionDictionary.Length = KeyLength;
        var protectionPolicy = ProtectionPolicy;
        var ownerPassword = protectionPolicy.OwnerPassword;
        var userPassword = protectionPolicy.UserPassword;
        if (ownerPassword == null) {
            ownerPassword = "";
        }
        if (userPassword == null) {
            userPassword = "";
        }
        if (ownerPassword.Length == 0) {
            ownerPassword = userPassword;
        }
        var permissionInt = protectionPolicy.Permissions.PermissionBytes;
        encryptionDictionary.Permissions = permissionInt;
        var length = KeyLength / 8;
        if (revision == REVISION_6) {
            ownerPassword = SaslPrep.SaslPrepStored(ownerPassword);
            userPassword = SaslPrep.SaslPrepStored(userPassword);
            PrepareEncryptionDictRev6(
                ownerPassword,
                userPassword,
                encryptionDictionary,
                permissionInt
            );
        } else {
            PrepareEncryptionDictRev234(
                ownerPassword,
                userPassword,
                encryptionDictionary,
                permissionInt,
                document,
                revision,
                length
            );
        }
        document.SetEncryptionDictionary(encryptionDictionary);
        document.Document.EncryptionDictionary = encryptionDictionary.COSObject;
    }

    void PrepareEncryptionDictRev6(
        string ownerPassword,
        string userPassword,
        PDEncryption encryptionDictionary,
        int permissionInt
    ) {
        try {
            var cipher = JavaCipher.GetInstance("AES/CBC/NoPadding");
            EncryptionKey = new byte[32];
            RANDOM.NextBytes(EncryptionKey);
            var userPasswordBytes =
                Truncate127(JavaCompat.StringGetBytes(userPassword, JavaStandardCharsets.UTF8));
            var userValidationSalt = new byte[8];
            var userKeySalt = new byte[8];
            RANDOM.NextBytes(userValidationSalt);
            RANDOM.NextBytes(userKeySalt);
            var hashU = ComputeHash2B(
                Concat(userPasswordBytes, userValidationSalt),
                userPasswordBytes,
                (byte[])null
            );
            var u = Concat(hashU, userValidationSalt, userKeySalt);
            var hashUE = ComputeHash2B(
                Concat(userPasswordBytes, userKeySalt),
                userPasswordBytes,
                (byte[])null
            );
            cipher.Init(
                JavaCipher.ENCRYPT_MODE,
                new JavaSecretKeySpec(hashUE, "AES"),
                new JavaIvParameterSpec(new byte[16])
            );
            var ue = cipher.DoFinal(EncryptionKey);
            var ownerPasswordBytes =
                Truncate127(JavaCompat.StringGetBytes(ownerPassword, JavaStandardCharsets.UTF8));
            var ownerValidationSalt = new byte[8];
            var ownerKeySalt = new byte[8];
            RANDOM.NextBytes(ownerValidationSalt);
            RANDOM.NextBytes(ownerKeySalt);
            var hashO = ComputeHash2B(
                Concat(ownerPasswordBytes, ownerValidationSalt, u),
                ownerPasswordBytes,
                u
            );
            var o = Concat(hashO, ownerValidationSalt, ownerKeySalt);
            var hashOE =
                ComputeHash2B(Concat(ownerPasswordBytes, ownerKeySalt, u), ownerPasswordBytes, u);
            cipher.Init(
                JavaCipher.ENCRYPT_MODE,
                new JavaSecretKeySpec(hashOE, "AES"),
                new JavaIvParameterSpec(new byte[16])
            );
            var oe = cipher.DoFinal(EncryptionKey);
            encryptionDictionary.UserKey = u;
            encryptionDictionary.UserEncryptionKey = ue;
            encryptionDictionary.OwnerKey = o;
            encryptionDictionary.OwnerEncryptionKey = oe;
            PrepareEncryptionDictAES(encryptionDictionary, COSName.Aesv3);
            var perms = new byte[16];
            perms[0] = (byte)permissionInt;
            perms[1] = (byte)(permissionInt >>> 8);
            perms[2] = (byte)(permissionInt >>> 16);
            perms[3] = (byte)(permissionInt >>> 24);
            perms[4] = (byte)0xFF;
            perms[5] = (byte)0xFF;
            perms[6] = (byte)0xFF;
            perms[7] = (byte)0xFF;
            perms[8] = unchecked((byte)'T');
            perms[9] = unchecked((byte)'a');
            perms[10] = unchecked((byte)'d');
            perms[11] = unchecked((byte)'b');
            for (int i = 12; i <= 15; i++) {
                perms[i] = (byte)RANDOM.NextInt();
            }
            cipher.Init(
                JavaCipher.ENCRYPT_MODE,
                new JavaSecretKeySpec(EncryptionKey, "AES"),
                new JavaIvParameterSpec(new byte[16])
            );
            var permsEnc = cipher.DoFinal(perms);
            encryptionDictionary.Perms = permsEnc;
        } catch (CryptographicException e) {
            LogIfStrongEncryptionMissing();
            throw new IOException(null, e);
        }
    }

    void PrepareEncryptionDictRev234(
        string ownerPassword,
        string userPassword,
        PDEncryption encryptionDictionary,
        int permissionInt,
        PDDocument document,
        int revision,
        int length
    ) {
        var idArray = document.Document.DocumentID;
        var userPasswordBytes =
            JavaCompat.StringGetBytes(userPassword, JavaStandardCharsets.ISO88591);
        var ownerPasswordBytes =
            JavaCompat.StringGetBytes(ownerPassword, JavaStandardCharsets.ISO88591);
        if (idArray == null || idArray.Count < 2) {
            var md = MessageDigests.GetMD5();
            var time = new BigInteger(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
            md.Update(JavaCompat.BigIntegerToByteArray(time));
            md.Update(ownerPasswordBytes);
            md.Update(userPasswordBytes);
            md.Update(
                JavaCompat.StringGetBytes(
                    JavaCompat.StringValueOf(document.Document),
                    JavaStandardCharsets.ISO88591
                )
            );
            var id = md.Digest(
                JavaCompat.StringGetBytes(
                    JavaCompat.StringValueOf(this),
                    JavaStandardCharsets.ISO88591
                )
            );
            var idString = new COSString(id);
            idArray = new COSArray();
            idArray.Add(idString);
            idArray.Add(idString);
            document.Document.DocumentID = idArray;
        }
        var id2 = (COSString)idArray.GetObject(0);
        var ownerBytes =
            ComputeOwnerPassword(ownerPasswordBytes, userPasswordBytes, revision, length);
        var idBytes = id2.GetBytes();
        var userBytes = ComputeUserPassword(
            userPasswordBytes,
            ownerBytes,
            permissionInt,
            idBytes,
            revision,
            length,
            true
        );
        EncryptionKey = ComputeEncryptedKeyRev234(
            userPasswordBytes,
            ownerBytes,
            permissionInt,
            idBytes,
            true,
            length,
            revision
        );
        encryptionDictionary.OwnerKey = ownerBytes;
        encryptionDictionary.UserKey = userBytes;
        if (revision == REVISION_4) {
            PrepareEncryptionDictAES(encryptionDictionary, COSName.Aesv2);
        }
    }

    void PrepareEncryptionDictAES(PDEncryption encryptionDictionary, COSName aesVName) {
        var cryptFilterDictionary = new PDCryptFilterDictionary();
        cryptFilterDictionary.CryptFilterMethod = aesVName;
        cryptFilterDictionary.Length = KeyLength;
        encryptionDictionary.StdCryptFilterDictionary = cryptFilterDictionary;
        encryptionDictionary.StreamFilterName = COSName.StdCf;
        encryptionDictionary.StringFilterName = COSName.StdCf;
        IsAES = true;
    }

    public bool IsOwnerPassword(
        byte[] ownerPassword,
        byte[] user,
        byte[] owner,
        int permissions,
        byte[] id,
        int encRevision,
        int keyLengthInBytes,
        bool encryptMetadata
    ) {
        switch (encRevision) {
            case REVISION_2:
            case REVISION_3:
            case REVISION_4:
                return IsOwnerPassword234(
                    ownerPassword,
                    user,
                    owner,
                    permissions,
                    id,
                    encRevision,
                    keyLengthInBytes,
                    encryptMetadata
                );
            case REVISION_5:
            case REVISION_6:
                return IsOwnerPassword56(ownerPassword, user, owner, encRevision);
            default:
                throw new IOException($"Unknown Encryption Revision {encRevision}");
        }
    }

    bool IsOwnerPassword234(
        byte[] ownerPassword,
        byte[] user,
        byte[] owner,
        int permissions,
        byte[] id,
        int encRevision,
        int keyLengthInBytes,
        bool encryptMetadata
    ) {
        var userPassword = GetUserPassword234(ownerPassword, owner, encRevision, keyLengthInBytes);
        return IsUserPassword234(
            userPassword,
            user,
            owner,
            permissions,
            id,
            encRevision,
            keyLengthInBytes,
            encryptMetadata
        );
    }

    bool IsOwnerPassword56(byte[] ownerPassword, byte[] user, byte[] owner, int encRevision) {
        if (owner.Length < 40) {
            throw new IOException("Owner password is too short");
        }
        var truncatedOwnerPassword = Truncate127(ownerPassword);
        var oHash = new byte[32];
        var oValidationSalt = new byte[8];
        JavaCompat.ArrayCopy(owner, 0, oHash, 0, 32);
        JavaCompat.ArrayCopy(owner, 32, oValidationSalt, 0, 8);
        if (encRevision == REVISION_5) {
            return JavaMessageDigest.IsEqual(
                ComputeSHA256(truncatedOwnerPassword, oValidationSalt, user),
                oHash
            );
        } else {
            return JavaMessageDigest.IsEqual(
                ComputeHash2A(truncatedOwnerPassword, oValidationSalt, user),
                oHash
            );
        }
    }

    public byte[] GetUserPassword(byte[] ownerPassword, byte[] owner, int encRevision, int length) {
        if (encRevision == REVISION_5 || encRevision == REVISION_6) {
            return new byte[0];
        } else {
            return GetUserPassword234(ownerPassword, owner, encRevision, length);
        }
    }

    byte[] GetUserPassword234(byte[] ownerPassword, byte[] owner, int encRevision, int length) {
        var result = new JavaByteArrayOutputStream();
        var rc4Key = ComputeRC4key(ownerPassword, encRevision, length);
        if (encRevision == REVISION_2) {
            EncryptDataRC4(rc4Key, owner, result);
        } else {
            if (encRevision == REVISION_3 || encRevision == REVISION_4) {
                var iterationKey = new byte[rc4Key.Length];
                var otemp = new byte[owner.Length];
                JavaCompat.ArrayCopy(owner, 0, otemp, 0, owner.Length);
                for (int i = 19; i >= 0; i--) {
                    JavaCompat.ArrayCopy(rc4Key, 0, iterationKey, 0, rc4Key.Length);
                    for (int j = 0; j < iterationKey.Length; j++) {
                        iterationKey[j] = (byte)(iterationKey[j] ^ i);
                    }
                    JavaCompat.ResetMemoryStream(result);
                    EncryptDataRC4(iterationKey, otemp, result);
                    otemp = result.ToArray();
                }
            }
        }
        return result.ToArray();
    }

    public byte[] ComputeEncryptedKey(
        byte[] password,
        byte[] o,
        byte[] u,
        byte[] oe,
        byte[] ue,
        int permissions,
        byte[] id,
        int encRevision,
        int keyLengthInBytes,
        bool encryptMetadata,
        bool isOwnerPassword
    ) {
        if (encRevision == REVISION_5 || encRevision == REVISION_6) {
            return ComputeEncryptedKeyRev56(password, isOwnerPassword, o, u, oe, ue, encRevision);
        } else {
            return ComputeEncryptedKeyRev234(
                password,
                o,
                permissions,
                id,
                encryptMetadata,
                keyLengthInBytes,
                encRevision
            );
        }
    }

    byte[] ComputeEncryptedKeyRev234(
        byte[] password,
        byte[] o,
        int permissions,
        byte[] id,
        bool encryptMetadata,
        int length,
        int encRevision
    ) {
        var padded = TruncateOrPad(password);
        var md = MessageDigests.GetMD5();
        md.Update(padded);
        md.Update(o);
        md.Update((byte)permissions);
        md.Update((byte)(permissions >>> 8));
        md.Update((byte)(permissions >>> 16));
        md.Update((byte)(permissions >>> 24));
        md.Update(id);
        if (encRevision == REVISION_4 && !encryptMetadata) {
            md.Update(new byte[] { (byte)0xFF, (byte)0xFF, (byte)0xFF, (byte)0xFF });
        }
        var digest = md.Digest();
        if (encRevision == REVISION_3 || encRevision == REVISION_4) {
            for (int i = 0; i < 50; i++) {
                md.Update(digest, 0, length);
                digest = md.Digest();
            }
        }
        var result = new byte[length];
        JavaCompat.ArrayCopy(digest, 0, result, 0, length);
        return result;
    }

    byte[] ComputeEncryptedKeyRev56(
        byte[] password,
        bool isOwnerPassword,
        byte[] o,
        byte[] u,
        byte[] oe,
        byte[] ue,
        int encRevision
    ) {
        byte[] hash;
        byte[] fileKeyEnc;
        if (isOwnerPassword) {
            if (oe == null) {
                throw new IOException("/Encrypt/OE entry is missing");
            }
            var oKeySalt = new byte[8];
            JavaCompat.ArrayCopy(o, 40, oKeySalt, 0, 8);
            if (encRevision == REVISION_5) {
                hash = ComputeSHA256(password, oKeySalt, u);
            } else {
                hash = ComputeHash2A(password, oKeySalt, u);
            }
            fileKeyEnc = oe;
        } else {
            if (ue == null) {
                throw new IOException("/Encrypt/UE entry is missing");
            }
            var uKeySalt = new byte[8];
            JavaCompat.ArrayCopy(u, 40, uKeySalt, 0, 8);
            if (encRevision == REVISION_5) {
                hash = ComputeSHA256(password, uKeySalt, (byte[])null);
            } else {
                hash = ComputeHash2A(password, uKeySalt, (byte[])null);
            }
            fileKeyEnc = ue;
        }
        try {
            var cipher = JavaCipher.GetInstance("AES/CBC/NoPadding");
            cipher.Init(
                JavaCipher.DECRYPT_MODE,
                new JavaSecretKeySpec(hash, "AES"),
                new JavaIvParameterSpec(new byte[16])
            );
            return cipher.DoFinal(fileKeyEnc);
        } catch (CryptographicException e) {
            LogIfStrongEncryptionMissing();
            throw new IOException(null, e);
        }
    }

    public byte[] ComputeUserPassword(
        byte[] password,
        byte[] owner,
        int permissions,
        byte[] id,
        int encRevision,
        int keyLengthInBytes,
        bool encryptMetadata
    ) {
        if (encRevision == REVISION_5 || encRevision == REVISION_6) {
            return new byte[0];
        }
        var result = new JavaByteArrayOutputStream();
        var encKey = ComputeEncryptedKeyRev234(
            password,
            owner,
            permissions,
            id,
            encryptMetadata,
            keyLengthInBytes,
            encRevision
        );
        if (encRevision == REVISION_2) {
            EncryptDataRC4(encKey, ENCRYPT_PADDING, result);
        } else {
            if (encRevision == REVISION_3 || encRevision == REVISION_4) {
                var md = MessageDigests.GetMD5();
                md.Update(ENCRYPT_PADDING);
                md.Update(id);
                JavaCompat.OutputStreamWrite(result, md.Digest());
                var iterationKey = new byte[encKey.Length];
                for (int i = 0; i < 20; i++) {
                    JavaCompat.ArrayCopy(encKey, 0, iterationKey, 0, iterationKey.Length);
                    for (int j = 0; j < iterationKey.Length; j++) {
                        iterationKey[j] = (byte)(iterationKey[j] ^ i);
                    }
                    var input = JavaCompat.NewMemoryStream(result.ToArray());
                    JavaCompat.ResetMemoryStream(result);
                    EncryptDataRC4(iterationKey, input, result);
                }
                var finalResult = new byte[32];
                JavaCompat.ArrayCopy(result.ToArray(), 0, finalResult, 0, 16);
                JavaCompat.ArrayCopy(ENCRYPT_PADDING, 0, finalResult, 16, 16);
                JavaCompat.ResetMemoryStream(result);
                result.Write(finalResult, 0, finalResult.Length);
            }
        }
        return result.ToArray();
    }

    public byte[] ComputeOwnerPassword(
        byte[] ownerPassword,
        byte[] userPassword,
        int encRevision,
        int length
    ) {
        if (REVISION_2 == encRevision && length != 5) {
            throw new IOException($"Expected length=5 actual={length}");
        }
        var rc4Key = ComputeRC4key(ownerPassword, encRevision, length);
        var paddedUser = TruncateOrPad(userPassword);
        var encrypted = new JavaByteArrayOutputStream();
        EncryptDataRC4(rc4Key, JavaCompat.NewMemoryStream(paddedUser), encrypted);
        if (encRevision == REVISION_3 || encRevision == REVISION_4) {
            var iterationKey = new byte[rc4Key.Length];
            for (int i = 1; i < 20; i++) {
                JavaCompat.ArrayCopy(rc4Key, 0, iterationKey, 0, rc4Key.Length);
                for (int j = 0; j < iterationKey.Length; j++) {
                    iterationKey[j] = (byte)(iterationKey[j] ^ i);
                }
                var input = JavaCompat.NewMemoryStream(encrypted.ToArray());
                JavaCompat.ResetMemoryStream(encrypted);
                EncryptDataRC4(iterationKey, input, encrypted);
            }
        }
        return encrypted.ToArray();
    }

    byte[] ComputeRC4key(byte[] ownerPassword, int encRevision, int length) {
        try {
            var md = MessageDigests.GetMD5();
            var digest = md.Digest(TruncateOrPad(ownerPassword));
            if (encRevision == REVISION_3 || encRevision == REVISION_4) {
                for (int i = 0; i < 50; i++) {
                    md.Update(digest, 0, length);
                    digest = md.Digest();
                }
            }
            var rc4Key = new byte[length];
            JavaCompat.ArrayCopy(digest, 0, rc4Key, 0, length);
            return rc4Key;
        } catch (ArgumentException ex) {
            throw new IOException(null, ex);
        }
    }

    byte[] TruncateOrPad(byte[] password) {
        var padded = new byte[ENCRYPT_PADDING.Length];
        var bytesBeforePad = Math.Min(password.Length, padded.Length);
        JavaCompat.ArrayCopy(password, 0, padded, 0, bytesBeforePad);
        JavaCompat.ArrayCopy(
            ENCRYPT_PADDING,
            0,
            padded,
            bytesBeforePad,
            ENCRYPT_PADDING.Length - bytesBeforePad
        );
        return padded;
    }

    public bool IsUserPassword(
        byte[] password,
        byte[] user,
        byte[] owner,
        int permissions,
        byte[] id,
        int encRevision,
        int keyLengthInBytes,
        bool encryptMetadata
    ) {
        switch (encRevision) {
            case REVISION_2:
            case REVISION_3:
            case REVISION_4:
                return IsUserPassword234(
                    password,
                    user,
                    owner,
                    permissions,
                    id,
                    encRevision,
                    keyLengthInBytes,
                    encryptMetadata
                );
            case REVISION_5:
            case REVISION_6:
                return IsUserPassword56(password, user, encRevision);
            default:
                throw new IOException($"Unknown Encryption Revision {encRevision}");
        }
    }

    bool IsUserPassword234(
        byte[] password,
        byte[] user,
        byte[] owner,
        int permissions,
        byte[] id,
        int encRevision,
        int length,
        bool encryptMetadata
    ) {
        var passwordBytes = ComputeUserPassword(
            password,
            owner,
            permissions,
            id,
            encRevision,
            length,
            encryptMetadata
        );
        if (encRevision == REVISION_2) {
            return JavaMessageDigest.IsEqual(user, passwordBytes);
        } else {
            return JavaMessageDigest.IsEqual(
                JavaCompat.CopyOf(user, 16),
                JavaCompat.CopyOf(passwordBytes, 16)
            );
        }
    }

    bool IsUserPassword56(byte[] password, byte[] user, int encRevision) {
        var truncatedPassword = Truncate127(password);
        var uHash = new byte[32];
        var uValidationSalt = new byte[8];
        JavaCompat.ArrayCopy(user, 0, uHash, 0, 32);
        JavaCompat.ArrayCopy(user, 32, uValidationSalt, 0, 8);
        byte[] hash;
        if (encRevision == REVISION_5) {
            hash = ComputeSHA256(truncatedPassword, uValidationSalt, (byte[])null);
        } else {
            hash = ComputeHash2A(truncatedPassword, uValidationSalt, (byte[])null);
        }
        return JavaMessageDigest.IsEqual(hash, uHash);
    }

    public bool IsUserPassword(
        string password,
        byte[] user,
        byte[] owner,
        int permissions,
        byte[] id,
        int encRevision,
        int keyLengthInBytes,
        bool encryptMetadata
    ) {
        if (encRevision == REVISION_5 || encRevision == REVISION_6) {
            return IsUserPassword(
                JavaCompat.StringGetBytes(password, JavaStandardCharsets.UTF8),
                user,
                owner,
                permissions,
                id,
                encRevision,
                keyLengthInBytes,
                encryptMetadata
            );
        } else {
            return IsUserPassword(
                JavaCompat.StringGetBytes(password, JavaStandardCharsets.ISO88591),
                user,
                owner,
                permissions,
                id,
                encRevision,
                keyLengthInBytes,
                encryptMetadata
            );
        }
    }

    public bool IsOwnerPassword(
        string password,
        byte[] user,
        byte[] owner,
        int permissions,
        byte[] id,
        int encRevision,
        int keyLengthInBytes,
        bool encryptMetadata
    ) {
        return IsOwnerPassword(
            JavaCompat.StringGetBytes(password, JavaStandardCharsets.ISO88591),
            user,
            owner,
            permissions,
            id,
            encRevision,
            keyLengthInBytes,
            encryptMetadata
        );
    }

    byte[] ComputeHash2A(byte[] password, byte[] salt, byte[] u) {
        var userKey = AdjustUserKey(u);
        var truncatedPassword = Truncate127(password);
        var input = Concat(truncatedPassword, salt, userKey);
        return ComputeHash2B(input, truncatedPassword, userKey);
    }

    static byte[] ComputeHash2B(byte[] input, byte[] password, byte[] userKey) {
        try {
            var md = MessageDigests.GetSHA256();
            var k = md.Digest(input);
            byte[] e = null;
            for (int round = 0; round < 64 || e[e.Length - 1] > round - 32; round++) {
                byte[] k1;
                if (userKey != null && userKey.Length >= 48) {
                    k1 = new byte[(64 * (password.Length + k.Length + 48))];
                } else {
                    k1 = new byte[(64 * (password.Length + k.Length))];
                }
                int pos = 0;
                for (int i = 0; i < 64; i++) {
                    JavaCompat.ArrayCopy(password, 0, k1, pos, password.Length);
                    pos += password.Length;
                    JavaCompat.ArrayCopy(k, 0, k1, pos, k.Length);
                    pos += k.Length;
                    if (userKey != null && userKey.Length >= 48) {
                        JavaCompat.ArrayCopy(userKey, 0, k1, pos, 48);
                        pos += 48;
                    }
                }
                var kFirst = new byte[16];
                var kSecond = new byte[16];
                JavaCompat.ArrayCopy(k, 0, kFirst, 0, 16);
                JavaCompat.ArrayCopy(k, 16, kSecond, 0, 16);
                var cipher = JavaCipher.GetInstance("AES/CBC/NoPadding");
                var keySpec = new JavaSecretKeySpec(kFirst, "AES");
                var ivSpec = new JavaIvParameterSpec(kSecond);
                cipher.Init(JavaCipher.ENCRYPT_MODE, keySpec, ivSpec);
                e = cipher.DoFinal(k1);
                var eFirst = new byte[16];
                JavaCompat.ArrayCopy(e, 0, eFirst, 0, 16);
                var bi = JavaCompat.NewBigInteger(1, eFirst);
                var remainder = JavaCompat.BigIntegerMod(bi, new BigInteger((long)3));
                var nextHash = HASHES_2B[JavaCompat.BigIntegerIntValue(remainder)];
                md = JavaMessageDigest.GetInstance(nextHash);
                k = md.Digest(e);
            }
            if (k.Length > 32) {
                var kTrunc = new byte[32];
                JavaCompat.ArrayCopy(k, 0, kTrunc, 0, 32);
                return kTrunc;
            } else {
                return k;
            }
        } catch (CryptographicException e) {
            LogIfStrongEncryptionMissing();
            throw new IOException(null, e);
        }
    }

    static byte[] ComputeSHA256(byte[] input, byte[] password, byte[] userKey) {
        var md = MessageDigests.GetSHA256();
        md.Update(input);
        md.Update(password);
        return md.Digest(AdjustUserKey(userKey));
    }

    static byte[] AdjustUserKey(byte[] u) {
        if (u == null) {
            return new byte[0];
        }
        if (u.Length < 48) {
            throw new IOException("Bad U length");
        }
        if (u.Length > 48) {
            var userKey = new byte[48];
            JavaCompat.ArrayCopy(u, 0, userKey, 0, 48);
            return userKey;
        }
        return u;
    }

    static byte[] Concat(byte[] a, byte[] b) {
        var o = new byte[(a.Length + b.Length)];
        JavaCompat.ArrayCopy(a, 0, o, 0, a.Length);
        JavaCompat.ArrayCopy(b, 0, o, a.Length, b.Length);
        return o;
    }

    static byte[] Concat(byte[] a, byte[] b, byte[] c) {
        var o = new byte[(a.Length + b.Length + c.Length)];
        JavaCompat.ArrayCopy(a, 0, o, 0, a.Length);
        JavaCompat.ArrayCopy(b, 0, o, a.Length, b.Length);
        JavaCompat.ArrayCopy(c, 0, o, a.Length + b.Length, c.Length);
        return o;
    }

    static byte[] Truncate127(byte[] @in) {
        if (@in.Length <= 127) {
            return @in;
        }
        var trunc = new byte[127];
        JavaCompat.ArrayCopy(@in, 0, trunc, 0, 127);
        return trunc;
    }

    static void LogIfStrongEncryptionMissing() {
        try {
            if (JavaCipher.GetMaxAllowedKeyLength("AES") != int.MaxValue) {
                LOG.LogWarning("JCE unlimited strength jurisdiction policy files are not installed");
            }
        } catch (JavaNoSuchAlgorithmException ex) {
            LOG.LogDebug(ex, "AES Algorithm not available");
        }
    }
}
