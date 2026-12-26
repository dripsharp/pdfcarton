// Mechanically translated from: org/apache/pdfbox/io/IOUtils.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.IO;

public sealed class IOUtils {
    static readonly ILogger LOG;

    static readonly StreamCacheCreateFunction streamCache;

    static readonly ISet<JavaUnixFileMode> POSIX_DIR_PERMS;

    static readonly ISet<JavaUnixFileMode> POSIX_FILE_PERMS;

    static readonly JavaFileAttribute<ISet<JavaUnixFileMode>> POSIX_DIR_PERMISSIONS;

    static readonly JavaFileAttribute<ISet<JavaUnixFileMode>> POSIX_FILE_PERMISSIONS;

    static readonly IList<JavaPath> TEMP_DIRS_TO_DELETE;

    static readonly JavaAtomicBoolean SHUTDOWN_HOOK_REGISTERED;

    static IOUtils() {
        LOG = PdfCartonLogger.For(typeof(IOUtils));
        streamCache = () => new RandomAccessStreamCacheImpl();
        POSIX_DIR_PERMS = JavaCompat.fromString("rwx------");
        POSIX_FILE_PERMS = JavaCompat.fromString("rw-------");
        POSIX_DIR_PERMISSIONS = JavaCompat.asFileAttribute(POSIX_DIR_PERMS);
        POSIX_FILE_PERMISSIONS = JavaCompat.asFileAttribute(POSIX_FILE_PERMS);
        TEMP_DIRS_TO_DELETE = JavaCompat.SynchronizedList(new List<JavaPath>());
        SHUTDOWN_HOOK_REGISTERED = new JavaAtomicBoolean(false);
    }

    IOUtils() { }

    public static byte[] ToByteArray(Stream @in) {
        var baout = new JavaByteArrayOutputStream();
        Copy(@in, baout);
        return baout.ToArray();
    }

    public static long Copy(Stream input, Stream output) {
        var buffer = spareCopyBuffer ?? new byte[4096];
        // Reading or writing can copy another stream.
        spareCopyBuffer = null;
        long count = 0;
        int n = 0;
        while (-1 != (n = JavaCompat.InputStreamRead(input, buffer))) {
            output.Write(buffer, 0, n);
            count += n;
        }
        spareCopyBuffer = buffer;
        return count;
    }

    [ThreadStatic]
    static byte[] spareCopyBuffer;

    public static long PopulateBuffer(Stream @in, byte[] buffer) {
        var remaining = buffer.Length;
        while (remaining > 0) {
            var bufferWritePos = buffer.Length - remaining;
            var bytesRead = JavaCompat.InputStreamRead(@in, buffer, bufferWritePos, remaining);
            if (bytesRead < 0) {
                break;
            }
            remaining -= bytesRead;
        }
        return (long)buffer.Length - remaining;
    }

    public static void CloseQuietly(IDisposable closeable) {
        try {
            if (closeable != null) {
                closeable.Dispose();
            }
        } catch (IOException ioe) {
            LOG.LogDebug(ioe, "An exception occurred while trying to close - ignoring");
        }
    }

    public static IOException CloseAndLogException(
        IDisposable closeable,
        ILogger logger,
        string resourceName,
        IOException initialException
    ) {
        try {
            closeable.Dispose();
        } catch (IOException ioe) {
            logger.LogWarning(ioe, "Error closing {ResourceName}", resourceName);
            if (initialException == null) {
                return ioe;
            }
        }
        return initialException;
    }

    internal static void Unmap(JavaByteBuffer buf) {
        try {
            if (buf != null && buf.isDirect()) {
                buf.Dispose();
            }
        } catch (Exception e) when (e is not TypeInitializationException) {
            LOG.LogError(e, "Unable to unmap ByteBuffer.");
        }
    }

    public static StreamCacheCreateFunction CreateMemoryOnlyStreamCache() {
        return streamCache;
    }

    public static StreamCacheCreateFunction CreateTempFileOnlyStreamCache() {
        return MemoryUsageSetting.SetupTempFileOnly().StreamCache;
    }

    internal static JavaPath CreateProtectedTempDir() {
        JavaPath tempPath;
        if (JavaFileSystems.GetDefault().SupportedFileAttributeViews().Contains("posix")) {
            tempPath = JavaCompat.createTempDirectory("pdfbox-", POSIX_DIR_PERMISSIONS);
        } else {
            JavaPath p = JavaCompat.createTempDirectory("pdfbox-");
            tempPath = p;
            ApplyOwnerOnlyPermissions(tempPath, true);
        }
        RegisterForDeletion(tempPath);
        return tempPath;
    }

    static void RegisterForDeletion(JavaPath path) {
        TEMP_DIRS_TO_DELETE.Add(path);
        if (SHUTDOWN_HOOK_REGISTERED.CompareAndSet(false, true)) {
            JavaRuntime
                .getRuntime()
                .addShutdownHook(
                    new JavaThread(() =>
                        JavaCompat.ForEach(TEMP_DIRS_TO_DELETE, DeletePathRecursively)
                    )
                );
        }
    }

    static void DeletePathRecursively(JavaPath path) {
        try {
            using (var entries = JavaCompat.walk(path)) {
                JavaCompat.ForEach(
                    JavaCompat.StreamSorted(entries, JavaCompat.ReverseComparer<JavaPath>()),
                    (p) => JavaCompat.FileDelete(JavaCompat.NewJavaFile(p))
                );
            }
        } catch (IOException) { }
    }

    internal static JavaPath CreateProtectedTempFile(JavaPath dir, string prefix, string suffix) {
        if (JavaFileSystems.GetDefault().SupportedFileAttributeViews().Contains("posix")) {
            return dir == null
                ? JavaCompat.createTempFile(prefix, suffix, POSIX_FILE_PERMISSIONS)
                : JavaCompat.createTempFile(dir, prefix, suffix, POSIX_FILE_PERMISSIONS);
        }
        JavaPath tempFile = dir == null
            ? JavaCompat.createTempFile(prefix, suffix)
            : JavaCompat.createTempFile(dir, prefix, suffix);
        ApplyOwnerOnlyPermissions(tempFile, false);
        return tempFile;
    }

    static void ApplyOwnerOnlyPermissions(JavaPath path, bool isDirectory) {
        if (JavaFileSystems.GetDefault().SupportedFileAttributeViews().Contains("posix")) {
            ISet<JavaUnixFileMode> permissions = isDirectory ? POSIX_DIR_PERMS : POSIX_FILE_PERMS;
            JavaCompat.setPosixFilePermissions(path, permissions);
        } else {
            var aclView = JavaCompat.getFileAttributeView(path, typeof(JavaAclFileAttributeView));
            if (aclView == null) {
                var pathAsFile = JavaCompat.NewJavaFile(path);
                var isReadable = JavaCompat.SetFileReadable(pathAsFile, true, true);
                var isWritable = JavaCompat.SetFileWritable(pathAsFile, true, true);
                var isProtected = isReadable && isWritable;
                if (isDirectory) {
                    isProtected &= JavaCompat.SetFileExecutable(pathAsFile, true, true);
                }
                if (!isProtected) {
                    LOG.LogWarning(
                        "Unable to set owner-only permissions on: {Path}. Please ensure that the file or directory is protected against unauthorized access.",
                        path
                    );
                }
                return;
            }
            var owner = aclView.getOwner();
            ISet<JavaAclEntryPermission> aclPermissions = new HashSet<JavaAclEntryPermission>(
                JavaCompat.AsList(
                    JavaAclEntryPermission.READ_DATA,
                    JavaAclEntryPermission.WRITE_DATA,
                    JavaAclEntryPermission.APPEND_DATA,
                    JavaAclEntryPermission.READ_NAMED_ATTRS,
                    JavaAclEntryPermission.WRITE_NAMED_ATTRS,
                    JavaAclEntryPermission.READ_ATTRIBUTES,
                    JavaAclEntryPermission.WRITE_ATTRIBUTES,
                    JavaAclEntryPermission.DELETE,
                    JavaAclEntryPermission.READ_ACL,
                    JavaAclEntryPermission.WRITE_ACL,
                    JavaAclEntryPermission.SYNCHRONIZE
                )
            );
            if (isDirectory) {
                aclPermissions.Add(JavaAclEntryPermission.EXECUTE);
                aclPermissions.Add(JavaAclEntryPermission.DELETE_CHILD);
            }
            var ownerFullControl = JavaAclEntry
                .newBuilder()
                .setType(JavaAclEntryType.ALLOW)
                .setPrincipal(owner)
                .setPermissions(aclPermissions)
                .build();
            aclView.setAcl(JavaCompat.ListOf(ownerFullControl));
        }
    }
}
