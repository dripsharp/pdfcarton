// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Text;
using DripSharp.Runtime;
using DripSharp.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace DripSharp.PdfCarton.Encryption;

public class TestSymmetricKeyEncryption {
    static readonly ILogger LOG;

    static readonly JavaFile TESTRESULTSDIR;

    static AccessPermission permission = null;

    internal const string USERPASSWORD = "1234567890abcdefghijk1234567890abcdefghijk";

    internal const string OWNERPASSWORD = "abcdefghijk1234567890abcdefghijk1234567890";

    internal static void SetUp() {
        Support.Mkdirs(TESTRESULTSDIR);
        JavaAssertions.Equal(
            int.MaxValue,
            JavaCipher.GetMaxAllowedKeyLength("AES"),
            "JCE unlimited strength jurisdiction policy files are not installed"
        );
        permission = new AccessPermission();
        permission.CanAssembleDocument = false;
        permission.CanExtractContent = false;
        permission.CanExtractForAccessibility = true;
        permission.CanFillInForm = false;
        permission.CanModify = false;
        permission.CanModifyAnnotations = false;
        permission.CanPrint = true;
        permission.CanPrintFaithful = false;
        permission.SetReadOnly();
    }

    internal virtual void TestPermissions() {
        var fullAP = new AccessPermission();
        var restrAP = new AccessPermission();
        restrAP.CanPrint = false;
        restrAP.CanExtractContent = false;
        restrAP.CanModify = false;
        CheckSeveralPerms(
            GetFileResourceAsByteArray(Support.TestPath("pdfbox", "PasswordSample-40bit.pdf")),
            fullAP,
            restrAP
        );
        restrAP.CanAssembleDocument = false;
        restrAP.CanExtractForAccessibility = false;
        restrAP.CanPrintFaithful = false;
        CheckSeveralPerms(
            GetFileResourceAsByteArray(Support.TestPath("pdfbox", "PasswordSample-128bit.pdf")),
            fullAP,
            restrAP
        );
        CheckSeveralPerms(
            GetFileResourceAsByteArray(Support.TestPath("pdfbox", "PasswordSample-256bit.pdf")),
            fullAP,
            restrAP
        );
    }

    void CheckSeveralPerms(
        byte[] inputFileAsByteArray1,
        AccessPermission fullAP,
        AccessPermission restrAP
    ) {
        InvalidPasswordException ex;
        CheckPerms(inputFileAsByteArray1, "owner", fullAP);
        CheckPerms(inputFileAsByteArray1, "user", restrAP);
        ex = JavaAssertions.Throws<InvalidPasswordException>(
            () => CheckPerms(inputFileAsByteArray1, "", (AccessPermission)null),
            "wrong password not detected"
        );
        JavaAssertions.Equal("Cannot decrypt PDF, the password is incorrect", ex.Message, null);
    }

    void CheckPerms(
        byte[] inputFileAsByteArray,
        string password,
        AccessPermission expectedPermissions
    ) {
        using (var doc = Loader.LoadPDF(inputFileAsByteArray, Support.TestPath("pdfbox", password))) {
            var currentAccessPermission = doc.CurrentAccessPermission;
            JavaAssertions.Equal(
                expectedPermissions.IsOwnerPermission,
                currentAccessPermission.IsOwnerPermission,
                null
            );
            if (!expectedPermissions.IsOwnerPermission) {
                JavaAssertions.Equal(true, currentAccessPermission.IsReadOnly, null);
            }
            JavaAssertions.Equal(
                expectedPermissions.CanAssembleDocument,
                currentAccessPermission.CanAssembleDocument,
                null
            );
            JavaAssertions.Equal(
                expectedPermissions.CanExtractContent,
                currentAccessPermission.CanExtractContent,
                null
            );
            JavaAssertions.Equal(
                expectedPermissions.CanExtractForAccessibility,
                currentAccessPermission.CanExtractForAccessibility,
                null
            );
            JavaAssertions.Equal(
                expectedPermissions.CanFillInForm,
                currentAccessPermission.CanFillInForm,
                null
            );
            JavaAssertions.Equal(
                expectedPermissions.CanModify,
                currentAccessPermission.CanModify,
                null
            );
            JavaAssertions.Equal(
                expectedPermissions.CanModifyAnnotations,
                currentAccessPermission.CanModifyAnnotations,
                null
            );
            JavaAssertions.Equal(
                expectedPermissions.CanPrint,
                currentAccessPermission.CanPrint,
                null
            );
            JavaAssertions.Equal(
                expectedPermissions.CanPrintFaithful,
                currentAccessPermission.CanPrintFaithful,
                null
            );
            new PDFRenderer(doc).RenderImage(0);
        }
    }

    internal virtual void TestProtection() {
        string filename = "Acroform-PDFBOX-2333.pdf";
        var inputFileAsByteArray = GetFileResourceAsByteArray(Support.TestPath("pdfbox", filename));
        var sizePriorToEncryption = inputFileAsByteArray.Length;
        TestSymmEncrForKeySize(
            Support.TestPath("pdfbox", filename),
            40,
            false,
            sizePriorToEncryption,
            inputFileAsByteArray,
            Support.TestPath("pdfbox", USERPASSWORD),
            Support.TestPath("pdfbox", OWNERPASSWORD),
            permission
        );
        TestSymmEncrForKeySize(
            Support.TestPath("pdfbox", filename),
            128,
            false,
            sizePriorToEncryption,
            inputFileAsByteArray,
            Support.TestPath("pdfbox", USERPASSWORD),
            Support.TestPath("pdfbox", OWNERPASSWORD),
            permission
        );
        TestSymmEncrForKeySize(
            Support.TestPath("pdfbox", filename),
            128,
            true,
            sizePriorToEncryption,
            inputFileAsByteArray,
            Support.TestPath("pdfbox", USERPASSWORD),
            Support.TestPath("pdfbox", OWNERPASSWORD),
            permission
        );
        TestSymmEncrForKeySize(
            Support.TestPath("pdfbox", filename),
            256,
            true,
            sizePriorToEncryption,
            inputFileAsByteArray,
            Support.TestPath("pdfbox", USERPASSWORD),
            Support.TestPath("pdfbox", OWNERPASSWORD),
            permission
        );
    }

    internal virtual void TestPDFBox4308() {
        string filename = "PDFBOX-4308.pdf";
        var inputFileAsByteArray = JavaCompat.ReadAllBytes(
            Support.TestPath(
                "pdfbox",
                JavaCompat.PathOf(Support.TestPath("pdfbox", $"target/pdfs/{filename}"))
            )
        );
        var sizePriorToEncryption = inputFileAsByteArray.Length;
        TestSymmEncrForKeySize(
            Support.TestPath("pdfbox", filename),
            40,
            false,
            sizePriorToEncryption,
            inputFileAsByteArray,
            Support.TestPath("pdfbox", USERPASSWORD),
            Support.TestPath("pdfbox", OWNERPASSWORD),
            permission
        );
    }

    internal virtual void TestPDFBox5955() {
        var file40bit = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", "target/pdfs"),
            Support.TestPath("pdfbox", "PDFBOX-5955-40bit.pdf")
        );
        var file48bit = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", "target/pdfs"),
            Support.TestPath("pdfbox", "PDFBOX-5955-48bit.pdf")
        );
        using (var doc = Loader.LoadPDF(file40bit)) {
            var stripper = new PDFTextStripper();
            var text = stripper.GetText(doc);
            JavaAssertions.True(text.Contains("0x0446615747"), null);
        }

        using (var doc = Loader.LoadPDF(file40bit, "ownerpass")) {
            var stripper = new PDFTextStripper();
            var text = stripper.GetText(doc);
            JavaAssertions.True(text.Contains("0x0446615747"), null);
        }

        using (var doc = Loader.LoadPDF(file48bit)) {
            var stripper = new PDFTextStripper();
            var text = stripper.GetText(doc);
            JavaAssertions.True(text.Contains("0x02988E82AFF8"), null);
        }

        using (var doc = Loader.LoadPDF(file48bit, "ownerpass")) {
            var stripper = new PDFTextStripper();
            var text = stripper.GetText(doc);
            JavaAssertions.True(text.Contains("0x02988E82AFF8"), null);
        }
    }

    internal virtual void TestProtectionInnerAttachment() {
        string testFileName = "preEnc_20141025_105451.pdf";
        var inputFileWithEmbeddedFileAsByteArray =
            GetFileResourceAsByteArray(Support.TestPath("pdfbox", testFileName));
        var sizeOfFileWithEmbeddedFile = inputFileWithEmbeddedFileAsByteArray.Length;
        var extractedEmbeddedFile = ExtractEmbeddedFile(
            new RandomAccessReadBuffer(inputFileWithEmbeddedFileAsByteArray),
            Support.TestPath("pdfbox", "innerFile.pdf")
        );
        TestSymmEncrForKeySizeInner(
            40,
            false,
            sizeOfFileWithEmbeddedFile,
            inputFileWithEmbeddedFileAsByteArray,
            extractedEmbeddedFile,
            Support.TestPath("pdfbox", USERPASSWORD),
            Support.TestPath("pdfbox", OWNERPASSWORD)
        );
        TestSymmEncrForKeySizeInner(
            128,
            false,
            sizeOfFileWithEmbeddedFile,
            inputFileWithEmbeddedFileAsByteArray,
            extractedEmbeddedFile,
            Support.TestPath("pdfbox", USERPASSWORD),
            Support.TestPath("pdfbox", OWNERPASSWORD)
        );
        TestSymmEncrForKeySizeInner(
            128,
            true,
            sizeOfFileWithEmbeddedFile,
            inputFileWithEmbeddedFileAsByteArray,
            extractedEmbeddedFile,
            Support.TestPath("pdfbox", USERPASSWORD),
            Support.TestPath("pdfbox", OWNERPASSWORD)
        );
        TestSymmEncrForKeySizeInner(
            256,
            true,
            sizeOfFileWithEmbeddedFile,
            inputFileWithEmbeddedFileAsByteArray,
            extractedEmbeddedFile,
            Support.TestPath("pdfbox", USERPASSWORD),
            Support.TestPath("pdfbox", OWNERPASSWORD)
        );
    }

    internal virtual void TestPDFBox4453() {
        int TESTCOUNT = 1000;
        var file =
            JavaCompat.NewJavaFile(TESTRESULTSDIR, Support.TestPath("pdfbox", "PDFBOX-4453.pdf"));
        using (var doc = new PDDocument()) {
            doc.AddPage(new PDPage());
            for (int i = 0; i < TESTCOUNT; ++i) {
                var dict = new COSDictionary();
                doc.GetPage(0)
                    .COSObject.SetItem(
                        COSName.GetPDFName(Support.TestPath("pdfbox", $"_Test-{i}")),
                        dict
                    );
                dict.SetString("key1", "3");
                dict.SetString("key2", "0");
            }
            var spp = new StandardProtectionPolicy("12345", "", new AccessPermission());
            spp.EncryptionKeyLength = 40;
            spp.IsPreferAES = false;
            doc.Protect(spp);
            doc.Save(file);
        }

        using (var doc = Loader.LoadPDF(file)) {
            JavaAssertions.True(doc.IsEncrypted, null);
            for (int i = 0; i < TESTCOUNT; ++i) {
                var dict = doc
                    .GetPage(0)
                    .COSObject.GetCOSDictionary(
                        COSName.GetPDFName(Support.TestPath("pdfbox", $"_Test-{i}"))
                    );
                JavaAssertions.Equal("3", dict.GetString("key1"), null);
                JavaAssertions.Equal("0", dict.GetString("key2"), null);
            }
        }
    }

    internal virtual void TestPDFBox5639() {
        var file = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", "target/pdfs"),
            Support.TestPath("pdfbox", "PDFBOX-5639.pdf")
        );
        using (var document = Loader.LoadPDF(file, "JUL2023rfi")) {
            JavaAssertions.Equal(2, document.NumberOfPages, null);
        }
    }

    void TestSymmEncrForKeySize(
        string filename,
        int keyLength,
        bool preferAES,
        int sizePriorToEncr,
        byte[] inputFileAsByteArray,
        string userpassword,
        string ownerpassword,
        AccessPermission permission
    ) {
        var document = Loader.LoadPDF(inputFileAsByteArray);
        var prefix = $"{filename}-Simple-";
        var numSrcPages = document.NumberOfPages;
        var pdfRenderer = new PDFRenderer(document);
        IList<Bitmap> srcImgTab = new List<Bitmap>();
        IList<byte[]> srcContentStreamTab = new List<byte[]>();
        for (int i = 0; i < numSrcPages; ++i) {
            srcImgTab.Add(pdfRenderer.RenderImage(i));
            using (var unfilteredStream = document.GetPage(i).GetContents()) {
                srcContentStreamTab.Add(IOUtils.ToByteArray(unfilteredStream));
            }
        }
        using (var encryptedDoc = Encrypt(
            keyLength,
            preferAES,
            sizePriorToEncr,
            document,
            Support.TestPath("pdfbox", prefix),
            permission,
            Support.TestPath("pdfbox", userpassword),
            Support.TestPath("pdfbox", ownerpassword)
        )) {
            JavaAssertions.Equal(numSrcPages, encryptedDoc.NumberOfPages, null);
            pdfRenderer = new PDFRenderer(encryptedDoc);
            for (int i = 0; i < encryptedDoc.NumberOfPages; ++i) {
                var bim = pdfRenderer.RenderImage(i);
                ValidateXImage.CheckIdent(bim, srcImgTab[i]);
                using (var unfilteredStream = encryptedDoc.GetPage(i).GetContents()) {
                    var bytes = IOUtils.ToByteArray(unfilteredStream);
                    JavaAssertions.Equal(
                        srcContentStreamTab[i],
                        bytes,
                        Support.TestPath("pdfbox", $"content stream of page {i} not identical")
                    );
                }
            }
            var pdfFile = JavaCompat.NewJavaFile(
                TESTRESULTSDIR,
                Support.TestPath(
                    "pdfbox",
                    $"{prefix}{keyLength}-bit-{(preferAES ? "AES" : "RC4")}-decrypted.pdf"
                )
            );
            encryptedDoc.IsAllSecurityToBeRemoved = true;
            encryptedDoc.Save(pdfFile);
        }
    }

    PDDocument Encrypt(
        int keyLength,
        bool preferAES,
        int sizePriorToEncr,
        PDDocument doc,
        string prefix,
        AccessPermission permission,
        string userpassword,
        string ownerpassword
    ) {
        var spp = new StandardProtectionPolicy(
            Support.TestPath("pdfbox", ownerpassword),
            Support.TestPath("pdfbox", userpassword),
            permission
        );
        spp.EncryptionKeyLength = keyLength;
        spp.IsPreferAES = preferAES;
        doc.IsAllSecurityToBeRemoved = true;
        doc.Protect(spp);
        var pdfFile = JavaCompat.NewJavaFile(
            TESTRESULTSDIR,
            Support.TestPath(
                "pdfbox",
                $"{prefix}{keyLength}-bit-{(preferAES ? "AES" : "RC4")}-encrypted.pdf"
            )
        );
        doc.Save(pdfFile);
        doc.Dispose();
        var sizeEncrypted = pdfFile.Length;
        JavaAssertions.NotEqual(
            sizeEncrypted,
            (long)sizePriorToEncr,
            Support.TestPath(
                "pdfbox",
                $"{keyLength}-bit {(preferAES ? "AES" : "RC4")} encrypted pdf should not have same size as plain one"
            )
        );
        using (var encryptedDoc = Loader.LoadPDF(pdfFile, Support.TestPath("pdfbox", ownerpassword))) {
            JavaAssertions.True(encryptedDoc.IsEncrypted, null);
            JavaAssertions.True(encryptedDoc.CurrentAccessPermission.IsOwnerPermission, null);
            var encryption = encryptedDoc.Encryption;
            var revision = encryption.Revision;
            if (revision < 5) {
                var standardSecurityHandler = new StandardSecurityHandler();
                int keyLengthInBytes = encryption.Version == 1 ? 5 : encryption.Length / 8;
                var computedUserPassword = standardSecurityHandler.GetUserPassword(
                    JavaCompat.StringGetBytes(ownerpassword, JavaStandardCharsets.ISO88591),
                    encryption.OwnerKey,
                    revision,
                    keyLengthInBytes
                );
                JavaAssertions.Equal(
                    userpassword.Substring(0, 32),
                    JavaCompat.NewString(computedUserPassword, JavaStandardCharsets.ISO88591),
                    null
                );
            }
        }
        var encryptedDoc2 = Loader.LoadPDF(pdfFile, Support.TestPath("pdfbox", userpassword));
        JavaAssertions.True(encryptedDoc2.IsEncrypted, null);
        JavaAssertions.False(encryptedDoc2.CurrentAccessPermission.IsOwnerPermission, null);
        JavaAssertions.Equal(
            permission.PermissionBytes,
            encryptedDoc2.CurrentAccessPermission.PermissionBytes,
            null
        );
        return encryptedDoc2;
    }

    JavaFile ExtractEmbeddedFile(IRandomAccessRead pdfSource, string name) {
        var docWithEmbeddedFile = Loader.LoadPDF(pdfSource);
        var catalog = docWithEmbeddedFile.DocumentCatalog;
        var names = catalog.Names;
        var embeddedFiles = names.EmbeddedFiles;
        var embeddedFileNames = embeddedFiles.Names;
        JavaAssertions.Equal(1, embeddedFileNames.Count, null);
        var entry = JavaCompat.Iterator(JavaCompat.MapEntrySet(embeddedFileNames)).Next();
        LOG.LogInformation("Processing embedded file {Key}:", entry.Key);
        var complexFileSpec = entry.Value;
        var embeddedFile = complexFileSpec.EmbeddedFile;
        var resultFile = JavaCompat.NewJavaFile(TESTRESULTSDIR, Support.TestPath("pdfbox", name));
        using (var fos = JavaCompat.OpenFileOutput(resultFile))
        using (Stream @is = embeddedFile.CreateInputStream()) {
            IOUtils.Copy(@is, fos);
        }
        LOG.LogInformation("  size: {Size}", embeddedFile.Size);
        JavaAssertions.Equal((long)embeddedFile.Size, resultFile.Length, null);
        return resultFile;
    }

    void TestSymmEncrForKeySizeInner(
        int keyLength,
        bool preferAES,
        int sizePriorToEncr,
        byte[] inputFileWithEmbeddedFileAsByteArray,
        JavaFile embeddedFilePriorToEncryption,
        string userpassword,
        string ownerpassword
    ) {
        var document = Loader.LoadPDF(inputFileWithEmbeddedFileAsByteArray);
        using (var encryptedDoc = Encrypt(
            keyLength,
            preferAES,
            sizePriorToEncr,
            document,
            "ContainsEmbedded-",
            permission,
            Support.TestPath("pdfbox", userpassword),
            Support.TestPath("pdfbox", ownerpassword)
        )) {
            var decryptedFile = JavaCompat.NewJavaFile(
                TESTRESULTSDIR,
                Support.TestPath(
                    "pdfbox",
                    $"DecryptedContainsEmbedded-{keyLength}-bit-{(preferAES ? "AES" : "RC4")}.pdf"
                )
            );
            encryptedDoc.IsAllSecurityToBeRemoved = true;
            encryptedDoc.Save(decryptedFile);
            var extractedEmbeddedFile = ExtractEmbeddedFile(
                new RandomAccessReadBufferedFile(decryptedFile),
                Support.TestPath(
                    "pdfbox",
                    $"decryptedInnerFile-{keyLength}-bit-{(preferAES ? "AES" : "RC4")}.pdf"
                )
            );
            JavaAssertions.Equal(
                embeddedFilePriorToEncryption.Length,
                extractedEmbeddedFile.Length,
                Support.TestPath(
                    "pdfbox",
                    $"{keyLength}-bit {(preferAES ? "AES" : "RC4")} decrypted inner attachment pdf should have same size as plain one"
                )
            );
            JavaAssertions.Equal(
                GetFileAsByteArray(embeddedFilePriorToEncryption),
                GetFileAsByteArray(extractedEmbeddedFile),
                null
            );
        }
    }

    byte[] GetFileResourceAsByteArray(string testFileName) {
        using (var @is = Support.ResourceStream(
            typeof(TestSymmetricKeyEncryption),
            Support.TestPath("pdfbox", testFileName)
        )) {
            return IOUtils.ToByteArray(@is);
        }
    }

    byte[] GetFileAsByteArray(JavaFile f) {
        return JavaCompat.ReadAllBytes(JavaCompat.FileToPath(f));
    }

    [Xunit.Fact]
    public void __Upstream_1724576242_4459f72977251ee5() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox4308();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724577353_3198f63b52824b24() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox4453();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724609010_d8e61df4956f8486() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox5639();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724611951_dd74655c6a0b4561() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox5955();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2621712530_7e4e521e97dc4798() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPermissions();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4043582731_31ca50be216c0505() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestProtection();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1034060686_ebe07a730db2cbd9() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestProtectionInnerAttachment();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static TestSymmetricKeyEncryption() {
        LOG = NullLogger.Instance;
        TESTRESULTSDIR = Support.TestFile(Support.TestPath("pdfbox", "target/test-output/crypto"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
