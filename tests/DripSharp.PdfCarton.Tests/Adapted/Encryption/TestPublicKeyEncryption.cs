// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Security.Cryptography.X509Certificates;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Text;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Encryption;

public class TestPublicKeyEncryption {
    static readonly JavaFile TESTRESULTSDIR;

    AccessPermission permission1 = null;

    AccessPermission permission2 = null;

    PublicKeyRecipient recipient1 = null;

    PublicKeyRecipient recipient2 = null;

    string keyStore1 = null;

    string keyStore2 = null;

    string password1 = null;

    string password2 = null;

    PDDocument document = null;

    string text = null;

    string producer = null;

    public int KeyLength = default;

    public static ICollection<int> KeyLengths() {
        return JavaCompat.AsList(40, 128, 256);
    }

    internal static void Init() {
        JavaAssertions.Equal(
            int.MaxValue,
            JavaCipher.GetMaxAllowedKeyLength("AES"),
            "JCE unlimited strength jurisdiction policy files are not installed"
        );
        Support.Mkdirs(TESTRESULTSDIR);
    }

    internal virtual void SetUp() {
        this.permission1 = new AccessPermission();
        this.permission1.CanAssembleDocument = false;
        this.permission1.CanExtractContent = false;
        this.permission1.CanExtractForAccessibility = true;
        this.permission1.CanFillInForm = false;
        this.permission1.CanModify = false;
        this.permission1.CanModifyAnnotations = false;
        this.permission1.CanPrint = false;
        this.permission1.CanPrintFaithful = false;
        this.permission2 = new AccessPermission();
        this.permission2.CanAssembleDocument = false;
        this.permission2.CanExtractContent = false;
        this.permission2.CanExtractForAccessibility = true;
        this.permission2.CanFillInForm = false;
        this.permission2.CanModify = false;
        this.permission2.CanModifyAnnotations = false;
        this.permission2.CanPrint = true;
        this.permission2.CanPrintFaithful = false;
        this.recipient1 = GetRecipient(Support.TestPath("pdfbox", "test1.der"), this.permission1);
        this.recipient2 = GetRecipient(Support.TestPath("pdfbox", "test2.der"), this.permission2);
        this.password1 = "test1";
        this.password2 = "test2";
        this.keyStore1 = "test1.pfx";
        this.keyStore2 = "test2.pfx";
        this.document = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("pdfbox", "test.pdf")
                )
            )
        );
        this.text = new PDFTextStripper().GetText(this.document);
        this.producer = this.document.DocumentInformation.Producer;
        this.document.Version = 1.7F;
    }

    internal virtual void TearDown() {
        this.document.Dispose();
    }

    internal virtual void TestProtectionError(int keyLength) {
        var policy = new PublicKeyProtectionPolicy();
        policy.AddRecipient(this.recipient1);
        policy.EncryptionKeyLength = keyLength;
        this.document.Protect(policy);
        var file = Save("testProtectionError");
        var ex = JavaAssertions.Throws<IOException>(
            () => Reload(
                file,
                Support.TestPath("pdfbox", this.password2),
                GetKeyStore(Support.TestPath("pdfbox", this.keyStore2))
            ),
            "No exception when using an incorrect decryption key"
        );
        var msg = ex.Message;
        JavaAssertions.True(
            msg.Contains("serial-#: rid 2 vs. cert 3"),
            Support.TestPath("pdfbox", $"not the expected exception: {msg}")
        );
    }

    internal virtual void TestProtection(int keyLength) {
        var policy = new PublicKeyProtectionPolicy();
        policy.AddRecipient(this.recipient1);
        policy.EncryptionKeyLength = keyLength;
        this.document.Protect(policy);
        var file = Save("testProtection");
        using (var encryptedDoc = Reload(
            file,
            Support.TestPath("pdfbox", this.password1),
            GetKeyStore(Support.TestPath("pdfbox", this.keyStore1))
        )) {
            JavaAssertions.True(encryptedDoc.IsEncrypted, null);
            var permission = encryptedDoc.CurrentAccessPermission;
            JavaAssertions.False(permission.CanAssembleDocument, null);
            JavaAssertions.False(permission.CanExtractContent, null);
            JavaAssertions.True(permission.CanExtractForAccessibility, null);
            JavaAssertions.False(permission.CanFillInForm, null);
            JavaAssertions.False(permission.CanModify, null);
            JavaAssertions.False(permission.CanModifyAnnotations, null);
            JavaAssertions.False(permission.CanPrint, null);
            JavaAssertions.False(permission.CanPrintFaithful, null);
        }
    }

    internal virtual void TestMultipleRecipients(int keyLength) {
        var policy = new PublicKeyProtectionPolicy();
        policy.AddRecipient(this.recipient1);
        policy.AddRecipient(this.recipient2);
        policy.EncryptionKeyLength = keyLength;
        this.document.Protect(policy);
        var file = Save("testMultipleRecipients");
        using (var encryptedDoc1 = Reload(
            file,
            Support.TestPath("pdfbox", this.password1),
            GetKeyStore(Support.TestPath("pdfbox", this.keyStore1))
        )) {
            var permission = encryptedDoc1.CurrentAccessPermission;
            JavaAssertions.False(permission.CanAssembleDocument, null);
            JavaAssertions.False(permission.CanExtractContent, null);
            JavaAssertions.True(permission.CanExtractForAccessibility, null);
            JavaAssertions.False(permission.CanFillInForm, null);
            JavaAssertions.False(permission.CanModify, null);
            JavaAssertions.False(permission.CanModifyAnnotations, null);
            JavaAssertions.False(permission.CanPrint, null);
            JavaAssertions.False(permission.CanPrintFaithful, null);
        }

        using (var encryptedDoc2 = Reload(
            file,
            Support.TestPath("pdfbox", this.password2),
            GetKeyStore(Support.TestPath("pdfbox", this.keyStore2))
        )) {
            var permission = encryptedDoc2.CurrentAccessPermission;
            JavaAssertions.False(permission.CanAssembleDocument, null);
            JavaAssertions.False(permission.CanExtractContent, null);
            JavaAssertions.True(permission.CanExtractForAccessibility, null);
            JavaAssertions.False(permission.CanFillInForm, null);
            JavaAssertions.False(permission.CanModify, null);
            JavaAssertions.False(permission.CanModifyAnnotations, null);
            JavaAssertions.True(permission.CanPrint, null);
            JavaAssertions.False(permission.CanPrintFaithful, null);
        }
    }

    PDDocument Reload(JavaFile file, string decryptionPassword, Stream keyStore) {
        var doc2 = Loader.LoadPDF(
            file,
            Support.TestPath("pdfbox", decryptionPassword),
            keyStore,
            (string)null,
            IOUtils.CreateMemoryOnlyStreamCache()
        );
        JavaAssertions.Equal(
            this.text,
            new PDFTextStripper().GetText(doc2),
            "Extracted text is different"
        );
        JavaAssertions.Equal(
            this.producer,
            doc2.DocumentInformation.Producer,
            "Producer is different"
        );
        return doc2;
    }

    static PublicKeyRecipient GetRecipient(string certificate, AccessPermission permission) {
        using (var input = Support.ResourceStream(
            typeof(TestPublicKeyEncryption),
            Support.TestPath("pdfbox", certificate)
        )) {
            var factory = JavaCertificateFactory.GetInstance(Support.TestPath("pdfbox", "X.509"));
            var recipient = new PublicKeyRecipient();
            recipient.Permission = permission;
            recipient.X509 = factory.GenerateCertificate(input);
            return recipient;
        }
    }

    Stream GetKeyStore(string name) {
        return Support.ResourceStream(
            typeof(TestPublicKeyEncryption),
            Support.TestPath("pdfbox", name)
        );
    }

    JavaFile Save(string name) {
        var file = JavaCompat.NewJavaFile(
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", $"{name}-{this.KeyLength}bit.pdf")
        );
        this.document.Save(file);
        return file;
    }

    internal virtual void TestReadPubkeyEncryptedAES128() {
        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPublicKeyEncryption),
                    Support.TestPath("pdfbox", "AESkeylength128.pdf")
                )
            ),
            "w!z%C*F-JaNdRgUk",
            Support.ResourceStream(
                typeof(TestPublicKeyEncryption),
                Support.TestPath("pdfbox", "PDFBOX-4421-keystore.pfx")
            ),
            "testnutzer"
        )) {
            JavaAssertions.Equal(
                "PublicKeySecurityHandler",
                ((object)doc.Encryption.SecurityHandler).GetType().Name,
                null
            );
            JavaAssertions.Equal(128, doc.Encryption.SecurityHandler.KeyLength, null);
            var stripper = new PDFTextStripper();
            JavaAssertions.Equal(
                "Key length: 128",
                JavaCompat.StringTrim(stripper.GetText(doc)),
                null
            );
        }
    }

    internal virtual void TestReadPubkeyEncryptedAES256() {
        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPublicKeyEncryption),
                    Support.TestPath("pdfbox", "AESkeylength256.pdf")
                )
            ),
            "w!z%C*F-JaNdRgUk",
            Support.ResourceStream(
                typeof(TestPublicKeyEncryption),
                Support.TestPath("pdfbox", "PDFBOX-4421-keystore.pfx")
            ),
            "testnutzer"
        )) {
            JavaAssertions.Equal(
                "PublicKeySecurityHandler",
                ((object)doc.Encryption.SecurityHandler).GetType().Name,
                null
            );
            JavaAssertions.Equal(256, doc.Encryption.SecurityHandler.KeyLength, null);
            var stripper = new PDFTextStripper();
            JavaAssertions.Equal(
                "Key length: 256",
                JavaCompat.StringTrim(stripper.GetText(doc)),
                null
            );
        }
    }

    internal virtual void TestReadPubkeyEncryptedAES128withMetadataExposed() {
        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPublicKeyEncryption),
                    Support.TestPath("pdfbox", "AES128ExposedMeta.pdf")
                )
            ),
            "",
            Support.ResourceStream(
                typeof(TestPublicKeyEncryption),
                Support.TestPath("pdfbox", "PDFBOX-5249.p12")
            ),
            "test",
            IOUtils.CreateMemoryOnlyStreamCache()
        )) {
            JavaAssertions.Equal(
                "PublicKeySecurityHandler",
                ((object)doc.Encryption.SecurityHandler).GetType().Name,
                null
            );
            JavaAssertions.Equal(128, doc.Encryption.SecurityHandler.KeyLength, null);
            var stripper = new PDFTextStripper();
            stripper.LineSeparator = "\n";
            JavaAssertions.Equal(
                "AES key length: 128\nwith exposed Metadata",
                JavaCompat.StringTrim(stripper.GetText(doc)),
                null
            );
        }
    }

    internal virtual void TestReadPubkeyEncryptedAES256withMetadataExposed() {
        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPublicKeyEncryption),
                    Support.TestPath("pdfbox", "AES256ExposedMeta.pdf")
                )
            ),
            "",
            Support.ResourceStream(
                typeof(TestPublicKeyEncryption),
                Support.TestPath("pdfbox", "PDFBOX-5249.p12")
            ),
            "test",
            IOUtils.CreateMemoryOnlyStreamCache()
        )) {
            JavaAssertions.Equal(
                "PublicKeySecurityHandler",
                ((object)doc.Encryption.SecurityHandler).GetType().Name,
                null
            );
            JavaAssertions.Equal(256, doc.Encryption.SecurityHandler.KeyLength, null);
            var stripper = new PDFTextStripper();
            stripper.LineSeparator = "\n";
            JavaAssertions.Equal(
                "AES key length: 256 \nwith exposed Metadata",
                JavaCompat.StringTrim(stripper.GetText(doc)),
                null
            );
        }
    }

    public static IEnumerable<object[]> __Data_2c082531643b0510() {
        foreach (var value in KeyLengths()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] { Support.TheoryArgument<int>(row[0]) };
        }
    }

    public static IEnumerable<object[]> __Data_b1cfaad308091038() {
        foreach (var value in KeyLengths()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] { Support.TheoryArgument<int>(row[0]) };
        }
    }

    public static IEnumerable<object[]> __Data_6257d1474cd639dc() {
        foreach (var value in KeyLengths()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] { Support.TheoryArgument<int>(row[0]) };
        }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_2c082531643b0510))]
    public void __Upstream_3873947612_1d92c973610ae4f0(int keyLength) {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        SetUp();
        try {
            TestMultipleRecipients(keyLength);
        } finally {
            TearDown();
        }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_b1cfaad308091038))]
    public void __Upstream_4043582731_c225ac39cbf30c9b(int keyLength) {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        SetUp();
        try {
            TestProtection(keyLength);
        } finally {
            TearDown();
        }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_6257d1474cd639dc))]
    public void __Upstream_4065797053_b63e19420a290445(int keyLength) {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        SetUp();
        try {
            TestProtectionError(keyLength);
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3601995490_f0f6d7d426d86ab3() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        SetUp();
        try {
            TestReadPubkeyEncryptedAES128();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3262868265_fe3b991382e55840() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        SetUp();
        try {
            TestReadPubkeyEncryptedAES128withMetadataExposed();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3601996542_87034bfeb367923c() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        SetUp();
        try {
            TestReadPubkeyEncryptedAES256();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2676513165_01223b56d2f2e7dd() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        SetUp();
        try {
            TestReadPubkeyEncryptedAES256withMetadataExposed();
        } finally {
            TearDown();
        }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        Init();
        return true;
    }

    static TestPublicKeyEncryption() {
        TESTRESULTSDIR = Support.TestFile(Support.TestPath("pdfbox", "target/test-output/crypto"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
