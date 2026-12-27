// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace DripSharp.PdfCarton.IO;

public class TestIOUtils {
    [Fact]
    public void TestPopulateBuffer() {
        var data = JavaCompat.StringGetBytes("Hello World!", Encoding.UTF8);
        var buffer = new byte[data.Length];
        var count = IOUtils.PopulateBuffer(JavaCompat.NewMemoryStream(data), buffer);
        JavaAssertions.Equal((long)12, count, null);
        buffer = new byte[(data.Length - 2)];
        Stream @in = JavaCompat.NewMemoryStream(data);
        count = IOUtils.PopulateBuffer(@in, buffer);
        JavaAssertions.Equal((long)10, count, null);
        var leftOver = IOUtils.ToByteArray(@in);
        JavaAssertions.Equal(2, leftOver.Length, null);
        buffer = new byte[(data.Length + 2)];
        @in = JavaCompat.NewMemoryStream(data);
        count = IOUtils.PopulateBuffer(@in, buffer);
        JavaAssertions.Equal((long)12, count, null);
        JavaAssertions.Equal(-1, JavaCompat.InputStreamRead(@in), null);
    }

    [Fact]
    public void TestPopulateBufferEmpty() {
        var buffer = new byte[10];
        Stream @in = JavaCompat.NewMemoryStream(new byte[0]);
        var count = IOUtils.PopulateBuffer(@in, buffer);
        JavaAssertions.Equal((long)0, count, null);
    }

    [Fact]
    public void TestToByteArray() {
        var data = JavaCompat.StringGetBytes("Test Data", Encoding.UTF8);
        var result = IOUtils.ToByteArray(JavaCompat.NewMemoryStream(data));
        JavaAssertions.Equal(data.Length, result.Length, null);
        JavaAssertions.Equal(
            JavaCompat.NewString(data, Encoding.UTF8),
            JavaCompat.NewString(result, Encoding.UTF8),
            null
        );
    }

    [Fact]
    public void TestToByteArrayEmpty() {
        var result = IOUtils.ToByteArray(JavaCompat.NewMemoryStream(new byte[0]));
        JavaAssertions.Equal(0, result.Length, null);
    }

    [Fact]
    public void TestToByteArrayLarge() {
        var data = new byte[10000];
        for (int i = 0; i < data.Length; i++) {
            data[i] = (byte)(i % 256);
        }
        var result = IOUtils.ToByteArray(JavaCompat.NewMemoryStream(data));
        JavaAssertions.Equal(data.Length, result.Length, null);
    }

    [Fact]
    public void TestCopy() {
        var data = JavaCompat.StringGetBytes("Copy Test Content", Encoding.UTF8);
        Stream input = JavaCompat.NewMemoryStream(data);
        var output = new JavaByteArrayOutputStream();
        var copied = IOUtils.Copy(input, output);
        JavaAssertions.Equal((long)data.Length, copied, null);
        JavaAssertions.Equal(
            JavaCompat.NewString(data, Encoding.UTF8),
            Support.OutputText(output),
            null
        );
    }

    [Fact]
    public void TestCopyEmpty() {
        Stream input = JavaCompat.NewMemoryStream(new byte[0]);
        var output = new JavaByteArrayOutputStream();
        var copied = IOUtils.Copy(input, output);
        JavaAssertions.Equal((long)0, copied, null);
        JavaAssertions.Equal(0, checked((int)output.Length), null);
    }

    [Fact]
    public void TestCopyLarge() {
        var data = new byte[50000];
        for (int i = 0; i < data.Length; i++) {
            data[i] = (byte)(i % 256);
        }
        Stream input = JavaCompat.NewMemoryStream(data);
        var output = new JavaByteArrayOutputStream();
        var copied = IOUtils.Copy(input, output);
        JavaAssertions.Equal((long)data.Length, copied, null);
        JavaAssertions.Equal(data.Length, checked((int)output.Length), null);
    }

    [Fact]
    public void TestCloseQuietlyNull() {
        JavaAssertions.DoesNotThrow(() => IOUtils.CloseQuietly((IDisposable)null), null);
    }

    [Fact]
    public void TestCloseQuietly() {
        var stream = JavaCompat.NewMemoryStream(new byte[10]);
        JavaAssertions.DoesNotThrow(() => IOUtils.CloseQuietly(stream), null);
    }

    [Fact]
    public void TestCloseQuietlySuppressesException() {
        JavaAssertions.DoesNotThrow(
            () => {
                IDisposable failingCloseable = new JavaCloseableAdapter(() => {
                    throw new IOException("Test IOException");
                });
                IOUtils.CloseQuietly(failingCloseable);
            },
            null
        );
    }

    [Fact]
    public void TestCloseAndLogExceptionSuccess() {
        ILogger logger = NullLogger.Instance;
        var stream = JavaCompat.NewMemoryStream(new byte[10]);
        var result =
            IOUtils.CloseAndLogException(stream, logger, "testResource", (IOException)null);
        JavaAssertions.Null(result, null);
    }

    [Fact]
    public void TestCloseAndLogExceptionCloseThrows() {
        ILogger logger = NullLogger.Instance;
        var closeException = new IOException("Close error");
        IDisposable failingCloseable = new JavaCloseableAdapter(() => {
            throw closeException;
        });
        var result = IOUtils.CloseAndLogException(
            failingCloseable,
            logger,
            "testResource",
            (IOException)null
        );
        JavaAssertions.Equal(closeException, result, null);
    }

    [Fact]
    public void TestCloseAndLogExceptionPreservesInitialException() {
        ILogger logger = NullLogger.Instance;
        var initialException = new IOException("Initial error");
        IDisposable failingCloseable = new JavaCloseableAdapter(() => {
            throw new IOException("Close error");
        });
        var result = IOUtils.CloseAndLogException(
            failingCloseable,
            logger,
            "testResource",
            initialException
        );
        JavaAssertions.Equal(initialException, result, null);
    }

    [Fact]
    public void TestUnmapNull() {
        JavaAssertions.DoesNotThrow(() => IOUtils.Unmap((JavaByteBuffer)null), null);
    }

    [Fact]
    public void TestUnmapHeapBuffer() {
        var buffer = JavaByteBuffer.allocate(1024);
        JavaAssertions.DoesNotThrow(() => IOUtils.Unmap(buffer), null);
    }

    [Fact]
    public void TestCreateMemoryOnlyStreamCache() {
        var function = IOUtils.CreateMemoryOnlyStreamCache();
        JavaAssertions.NotNull(function, null);
    }

    [Fact]
    public void TestCreateTempFileOnlyStreamCache() {
        var function = IOUtils.CreateTempFileOnlyStreamCache();
        JavaAssertions.NotNull(function, null);
    }

    [Fact]
    public void TestCreateProtectedTempDir() {
        var tempDir = IOUtils.CreateProtectedTempDir();
        try {
            JavaAssertions.True(JavaCompat.Exists(tempDir), "Temporary directory should exist");
            JavaAssertions.True(JavaCompat.IsDirectory(tempDir), "Path should be a directory");
            JavaAssertions.True(
                Path.GetFileName(tempDir)
                    .ToString()
                    .StartsWith("pdfbox-", StringComparison.Ordinal),
                "Directory name should start with 'pdfbox-'"
            );
        } finally {
            if (JavaCompat.Exists(tempDir)) {
                JavaCompat.DeleteIfExists(tempDir);
            }
        }
    }

    [Fact]
    public void TestCreateProtectedTempDirPermissions() {
        var tempDir = IOUtils.CreateProtectedTempDir();
        try {
            if (Support.SupportsFileAttributeView(Support.FileStore(tempDir), "posix")) {
                var perms = Support.GetPosixFilePermissions(tempDir);
                JavaAssertions.True(perms.Contains(JavaUnixFileMode.UserRead), null);
                JavaAssertions.True(perms.Contains(JavaUnixFileMode.UserWrite), null);
                JavaAssertions.True(perms.Contains(JavaUnixFileMode.UserExecute), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.GroupRead), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.GroupWrite), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.GroupExecute), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.OtherRead), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.OtherWrite), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.OtherExecute), null);
            }
        } finally {
            if (JavaCompat.Exists(tempDir)) {
                JavaCompat.DeleteIfExists(tempDir);
            }
        }
    }

    [Fact]
    public void TestCreateProtectedTempDirMultiple() {
        var tempDir1 = IOUtils.CreateProtectedTempDir();
        var tempDir2 = IOUtils.CreateProtectedTempDir();
        try {
            JavaAssertions.True(JavaCompat.Exists(tempDir1), null);
            JavaAssertions.True(JavaCompat.Exists(tempDir2), null);
            JavaAssertions.NotEqual(tempDir1, tempDir2, null);
        } finally {
            if (JavaCompat.Exists(tempDir1)) {
                JavaCompat.DeleteIfExists(tempDir1);
            }
            if (JavaCompat.Exists(tempDir2)) {
                JavaCompat.DeleteIfExists(tempDir2);
            }
        }
    }

    [Fact]
    public void TestCreateProtectedTempFileDefaultDir() {
        var tempFile =
            IOUtils.CreateProtectedTempFile((JavaPath)null, "test", Support.TestPath("io", ".tmp"));
        try {
            JavaAssertions.True(JavaCompat.Exists(tempFile), "Temporary file should exist");
            JavaAssertions.True(JavaCompat.PathIsRegularFile(tempFile), "Path should be a file");
            JavaAssertions.True(
                Path.GetFileName(tempFile).ToString().StartsWith("test", StringComparison.Ordinal),
                "File name should start with 'test'"
            );
            JavaAssertions.True(
                Path.GetFileName(tempFile)
                    .ToString()
                    .EndsWith(Support.TestPath("io", ".tmp"), StringComparison.Ordinal),
                Support.TestPath("io", "File name should end with '.tmp'")
            );
        } finally {
            if (JavaCompat.Exists(tempFile)) {
                JavaCompat.DeleteIfExists(tempFile);
            }
        }
    }

    [Fact]
    public void TestCreateProtectedTempFileSpecifiedDir() {
        var tempDir = IOUtils.CreateProtectedTempDir();
        try {
            var tempFile =
                IOUtils.CreateProtectedTempFile(tempDir, "myfile", Support.TestPath("io", ".bin"));
            try {
                JavaAssertions.True(JavaCompat.Exists(tempFile), "Temporary file should exist");
                JavaAssertions.True(
                    JavaCompat.PathIsRegularFile(tempFile),
                    "Path should be a file"
                );
                JavaAssertions.Equal(
                    tempDir,
                    JavaCompat.PathParent(tempFile),
                    "File should be in specified directory"
                );
                JavaAssertions.True(
                    Path.GetFileName(tempFile)
                        .ToString()
                        .StartsWith("myfile", StringComparison.Ordinal),
                    "File name should start with 'myfile'"
                );
                JavaAssertions.True(
                    Path.GetFileName(tempFile)
                        .ToString()
                        .EndsWith(Support.TestPath("io", ".bin"), StringComparison.Ordinal),
                    Support.TestPath("io", "File name should end with '.bin'")
                );
            } finally {
                if (JavaCompat.Exists(tempFile)) {
                    JavaCompat.DeleteIfExists(tempFile);
                }
            }
        } finally {
            if (JavaCompat.Exists(tempDir)) {
                JavaCompat.DeleteIfExists(tempDir);
            }
        }
    }

    [Fact]
    public void TestCreateProtectedTempFilePermissions() {
        var tempFile = IOUtils.CreateProtectedTempFile(
            (JavaPath)null,
            "perm",
            Support.TestPath("io", ".test")
        );
        try {
            if (Support.SupportsFileAttributeView(Support.FileStore(tempFile), "posix")) {
                var perms = Support.GetPosixFilePermissions(tempFile);
                JavaAssertions.True(perms.Contains(JavaUnixFileMode.UserRead), null);
                JavaAssertions.True(perms.Contains(JavaUnixFileMode.UserWrite), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.UserExecute), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.GroupRead), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.GroupWrite), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.GroupExecute), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.OtherRead), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.OtherWrite), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.OtherExecute), null);
            }
        } finally {
            if (JavaCompat.Exists(tempFile)) {
                JavaCompat.DeleteIfExists(tempFile);
            }
        }
    }

    [Fact]
    public void TestCreateProtectedTempFileMultiple() {
        var tempFile1 = IOUtils.CreateProtectedTempFile(
            (JavaPath)null,
            "test1",
            Support.TestPath("io", ".tmp")
        );
        var tempFile2 = IOUtils.CreateProtectedTempFile(
            (JavaPath)null,
            "test1",
            Support.TestPath("io", ".tmp")
        );
        try {
            JavaAssertions.True(JavaCompat.Exists(tempFile1), null);
            JavaAssertions.True(JavaCompat.Exists(tempFile2), null);
            JavaAssertions.NotEqual(tempFile1, tempFile2, null);
        } finally {
            if (JavaCompat.Exists(tempFile1)) {
                JavaCompat.DeleteIfExists(tempFile1);
            }
            if (JavaCompat.Exists(tempFile2)) {
                JavaCompat.DeleteIfExists(tempFile2);
            }
        }
    }

    [Fact]
    public void TestCreateProtectedTempFileNullSuffix() {
        var tempFile = IOUtils.CreateProtectedTempFile((JavaPath)null, "test", (string)null);
        try {
            JavaAssertions.True(JavaCompat.Exists(tempFile), "Temporary file should exist");
            JavaAssertions.True(JavaCompat.PathIsRegularFile(tempFile), "Path should be a file");
        } finally {
            if (JavaCompat.Exists(tempFile)) {
                JavaCompat.DeleteIfExists(tempFile);
            }
        }
    }

    [Fact]
    public void TestCreateProtectedTempFileWriteable() {
        var tempFile = IOUtils.CreateProtectedTempFile(
            (JavaPath)null,
            "writable",
            Support.TestPath("io", ".dat")
        );
        try {
            var testData = JavaCompat.StringGetBytes("Test content", Encoding.UTF8);
            Support.WriteAllBytes(tempFile, testData);
            var readData = JavaCompat.ReadAllBytes(tempFile);
            JavaAssertions.Equal(testData.Length, readData.Length, null);
            JavaAssertions.Equal(
                "Test content",
                JavaCompat.NewString(readData, Encoding.UTF8),
                null
            );
        } finally {
            if (JavaCompat.Exists(tempFile)) {
                JavaCompat.DeleteIfExists(tempFile);
            }
        }
    }
}
