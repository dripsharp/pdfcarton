// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

// Behaves like the Java library where .NET has no direct counterpart.
#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace DripSharp.Runtime;

// JDK compatibility area: Java.Nio

static class JavaStandardCharsets {
    static Encoding WithJavaDecoderReplacement(Encoding encoding) {
        var result = (Encoding)encoding.Clone();
        result.DecoderFallback = new DecoderReplacementFallback("\ufffd");
        return result;
    }

    internal static readonly Encoding UTF8 = WithJavaDecoderReplacement(new UTF8Encoding(false));

    // Java UTF-16 consumes an optional BOM and defaults to big-endian.
    // Keep a distinct instance so JavaCompat can retain that contract while
    // UTF-16BE remains a BOM-agnostic fixed-endian charset.
    internal static readonly Encoding UTF16 =
        WithJavaDecoderReplacement(new UnicodeEncoding(true, true));
    internal static readonly Encoding UTF16BE = WithJavaDecoderReplacement(Encoding.BigEndianUnicode);
    internal static readonly Encoding UTF16LE = WithJavaDecoderReplacement(Encoding.Unicode);
    internal static readonly Encoding USASCII = WithJavaDecoderReplacement(Encoding.ASCII);
    internal static readonly Encoding ISO88591 =
        WithJavaDecoderReplacement(Encoding.GetEncoding(28591));
}

sealed class JavaByteBuffer : IDisposable {
    readonly byte[]? bytes;
    readonly MemoryMappedFile? mappedFile;
    readonly MemoryMappedViewAccessor? mappedView;
    readonly bool ownsMapping;
    readonly bool direct;
    readonly bool readOnly;
    readonly int storageOffset;
    readonly int bufferCapacity;
    int cursor;
    int upperBound;
    int markedCursor = -1;
    bool disposed;

    JavaByteBuffer(
        byte[] bytes,
        bool direct = false,
        int storageOffset = 0,
        int? viewCapacity = null,
        bool readOnly = false
    ) {
        this.bytes = bytes;
        this.direct = direct;
        this.readOnly = readOnly;
        this.storageOffset = storageOffset;
        bufferCapacity = viewCapacity ?? bytes.Length;
        upperBound = bufferCapacity;
    }

    JavaByteBuffer(
        MemoryMappedFile mappedFile,
        MemoryMappedViewAccessor mappedView,
        int capacity,
        bool ownsMapping,
        int storageOffset = 0
    ) {
        this.mappedFile = mappedFile;
        this.mappedView = mappedView;
        bufferCapacity = capacity;
        this.ownsMapping = ownsMapping;
        this.storageOffset = storageOffset;
        direct = true;
        readOnly = true;
        upperBound = bufferCapacity;
    }

    internal static JavaByteBuffer Direct(byte[] bytes) => new(bytes, direct: true);

    internal static JavaByteBuffer Direct(
        MemoryMappedFile mappedFile,
        MemoryMappedViewAccessor mappedView,
        int capacity
    ) => new(mappedFile, mappedView, capacity, ownsMapping: true);

    public static JavaByteBuffer allocate(int capacity) => capacity < 0
        ? throw new ArgumentOutOfRangeException(nameof(capacity))
        : new JavaByteBuffer(new byte[capacity]);

    public static JavaByteBuffer wrap(byte[] bytes) =>
        new(bytes ?? throw new ArgumentNullException(nameof(bytes)));

    public byte[] array() {
        ThrowIfDisposed();
        if (direct || readOnly || bytes is null) {
            throw new NotSupportedException("This Java byte buffer has no accessible array.");
        }
        return bytes;
    }

    public JavaByteBuffer clear() {
        ThrowIfDisposed();
        cursor = 0;
        upperBound = bufferCapacity;
        markedCursor = -1;
        return this;
    }

    public JavaByteBuffer duplicate() {
        ThrowIfDisposed();
        var duplicate = mappedView is null
            ? new JavaByteBuffer(bytes!, direct, storageOffset, bufferCapacity, readOnly)
            : new JavaByteBuffer(
                mappedFile!,
                mappedView,
                bufferCapacity,
                ownsMapping: false,
                storageOffset
            );
        duplicate.cursor = cursor;
        duplicate.upperBound = upperBound;
        duplicate.markedCursor = markedCursor;
        return duplicate;
    }

    public byte get() {
        ThrowIfDisposed();
        if (cursor >= upperBound) {
            throw new EndOfStreamException();
        }
        return ReadByte(cursor++);
    }

    public byte get(int index) {
        ThrowIfDisposed();
        if ((uint)index >= (uint)upperBound) {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        return ReadByte(index);
    }

    public JavaByteBuffer get(byte[] destination, int offset, int length) {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(destination);
        if (offset < 0 || length < 0 || offset > destination.Length - length) {
            throw new ArgumentOutOfRangeException();
        }
        if (length > upperBound - cursor) {
            throw new EndOfStreamException();
        }
        if (mappedView is null) {
            Array.Copy(bytes!, storageOffset + cursor, destination, offset, length);
        } else {
            var unsigned = new byte[length];
            var read = mappedView.ReadArray(storageOffset + cursor, unsigned, 0, length);
            if (read != length) {
                throw new EndOfStreamException();
            }
            Buffer.BlockCopy(unsigned, 0, destination, offset, length);
        }
        cursor += length;
        return this;
    }

    public JavaByteBuffer get(byte[] destination) => get(destination, 0, destination.Length);

    public JavaByteBuffer mark() {
        ThrowIfDisposed();
        markedCursor = cursor;
        return this;
    }

    public JavaByteBuffer reset() {
        ThrowIfDisposed();
        if (markedCursor < 0) {
            throw new InvalidOperationException("ByteBuffer mark is not set.");
        }
        cursor = markedCursor;
        return this;
    }

    public bool isDirect() {
        ThrowIfDisposed();
        return direct;
    }

    public int limit() {
        ThrowIfDisposed();
        return upperBound;
    }

    public JavaByteBuffer limit(int value) {
        ThrowIfDisposed();
        if (value < 0 || value > bufferCapacity) {
            throw new ArgumentOutOfRangeException(nameof(value));
        }
        upperBound = value;
        if (cursor > upperBound) {
            cursor = upperBound;
        }
        if (markedCursor > upperBound) {
            markedCursor = -1;
        }
        return this;
    }

    public int position() {
        ThrowIfDisposed();
        return cursor;
    }

    public JavaByteBuffer position(int value) {
        ThrowIfDisposed();
        if (value < 0 || value > upperBound) {
            throw new ArgumentOutOfRangeException(nameof(value));
        }
        cursor = value;
        if (markedCursor > cursor) {
            markedCursor = -1;
        }
        return this;
    }

    public JavaByteBuffer put(byte value) {
        ThrowIfDisposed();
        ThrowIfReadOnly();
        if (cursor >= upperBound) {
            throw new EndOfStreamException();
        }
        WriteByte(cursor++, value);
        return this;
    }

    public JavaByteBuffer put(byte[] source) => put(source, 0, source.Length);

    public JavaByteBuffer put(byte[] source, int offset, int length) {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(source);
        if (offset < 0 || length < 0 || offset > source.Length - length) {
            throw new ArgumentOutOfRangeException();
        }
        ThrowIfReadOnly();
        if (length > upperBound - cursor) {
            throw new EndOfStreamException();
        }
        Array.Copy(source, offset, bytes!, storageOffset + cursor, length);
        cursor += length;
        return this;
    }

    // FileChannel.read(ByteBuffer): one read of up to remaining() bytes from
    // the channel's FileStream straight into the backing array. Like
    // IOUtil.read, a read-only destination is an IllegalArgumentException
    // even when it has nothing remaining.
    internal int ReadFrom(FileStream stream) {
        ThrowIfDisposed();
        if (readOnly) {
            throw new ArgumentException("Read-only buffer");
        }
        var count = upperBound - cursor;
        if (count == 0) {
            return 0;
        }
        var read = stream.Read(bytes!, storageOffset + cursor, count);
        if (read == 0) {
            return -1;
        }
        cursor += read;
        return read;
    }

    public JavaByteBuffer rewind() {
        ThrowIfDisposed();
        cursor = 0;
        markedCursor = -1;
        return this;
    }

    internal int Remaining {
        get {
            ThrowIfDisposed();
            return upperBound - cursor;
        }
    }

    internal byte[] ReadRemaining(int count) {
        count = Math.Min(count, Remaining);
        var result = new byte[count];
        get(result, 0, count);
        return result;
    }

    public override bool Equals(object? value) {
        if (ReferenceEquals(this, value)) {
            return true;
        }
        if (value is not JavaByteBuffer other) {
            return false;
        }
        ThrowIfDisposed();
        other.ThrowIfDisposed();
        if (Remaining != other.Remaining) {
            return false;
        }
        for (var offset = 0; offset < Remaining; offset++) {
            if (ReadByte(cursor + offset) != other.ReadByte(other.cursor + offset)) {
                return false;
            }
        }
        return true;
    }

    public override int GetHashCode() {
        ThrowIfDisposed();
        var result = 1;
        for (var index = upperBound - 1; index >= cursor; index--) {
            result = unchecked(31 * result + ((sbyte)ReadByte(index)));
        }
        return result;
    }

    public void Dispose() {
        if (disposed) {
            return;
        }
        disposed = true;
        if (!ownsMapping) {
            return;
        }
        mappedView?.Dispose();
        mappedFile?.Dispose();
    }

    byte ReadByte(int index) => mappedView is null
        ? bytes![storageOffset + index]
        : unchecked((byte)mappedView.ReadByte(storageOffset + index));

    void WriteByte(int index, byte value) {
        if (mappedView is null) {
            bytes![storageOffset + index] = value;
        } else {
            mappedView.Write(storageOffset + index, unchecked((byte)value));
        }
    }

    void ThrowIfReadOnly() {
        if (readOnly) {
            throw new NotSupportedException("A read-only Java byte buffer cannot be written.");
        }
    }

    void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(disposed, this);
}

enum JavaCodingErrorAction {
    Report,
    Replace,
}

sealed class JavaCharsetDecoder {
    readonly Encoding encoding;
    readonly bool javaUtf16;

    public JavaCharsetDecoder(Encoding encoding) {
        ArgumentNullException.ThrowIfNull(encoding);
        javaUtf16 = ReferenceEquals(encoding, JavaStandardCharsets.UTF16);
        this.encoding = (Encoding)encoding.Clone();
        this.encoding.DecoderFallback = DecoderFallback.ExceptionFallback;
    }

    public JavaCharsetDecoder ReportErrors(JavaCodingErrorAction action) {
        encoding.DecoderFallback = action switch {
            JavaCodingErrorAction.Report => DecoderFallback.ExceptionFallback,
            JavaCodingErrorAction.Replace => new DecoderReplacementFallback("\ufffd"),
            _ => throw new ArgumentOutOfRangeException(nameof(action)),
        };
        return this;
    }

    public string Decode(JavaByteBuffer buffer) {
        ArgumentNullException.ThrowIfNull(buffer);
        var start = buffer.position();
        using var view = buffer.duplicate();
        var bytes = view.ReadRemaining(view.Remaining);
        try {
            var result = Decode(bytes);
            buffer.position(start + bytes.Length);
            return result;
        } catch (DecoderFallbackException error) {
            var bom = javaUtf16
                && bytes.Length >= 2
                && (
                    (bytes[0] == 0xfe && bytes[1] == 0xff) || (bytes[0] == 0xff && bytes[1] == 0xfe)
                )
                    ? 2
                    : 0;
            buffer.position(start + Math.Max(0, Math.Min(bom + error.Index, bytes.Length)));
            throw;
        }
    }

    string Decode(byte[] bytes) {
        if (!javaUtf16) {
            return encoding.GetString(bytes);
        }
        var offset = 0;
        Encoding selected = Encoding.BigEndianUnicode;
        if (bytes.Length >= 2 && bytes[0] == 0xfe && bytes[1] == 0xff) {
            offset = 2;
        } else if (bytes.Length >= 2 && bytes[0] == 0xff && bytes[1] == 0xfe) {
            selected = Encoding.Unicode;
            offset = 2;
        }
        selected = (Encoding)selected.Clone();
        selected.DecoderFallback = encoding.DecoderFallback;
        return selected.GetString(bytes, offset, bytes.Length - offset);
    }
}

sealed class JavaPath : IEquatable<JavaPath> {
    internal string Value { get; }

    public JavaPath(string value) =>
        Value = value ?? throw new ArgumentNullException(nameof(value));

    public bool Equals(JavaPath? other) => other is not null
        && string.Equals(
            Value,
            other.Value,
            JavaCompat.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal
        );

    public override bool Equals(object? obj) => Equals(obj as JavaPath);

    public override int GetHashCode() => (
        JavaCompat.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal
    ).GetHashCode(Value);

    public override string ToString() => Value;

    public static implicit operator string(JavaPath? path) => path?.Value!;

    public static implicit operator JavaPath(string path) => new(path);
}

enum JavaFileChannelMapMode {
    READ_ONLY,
}

enum JavaStandardOpenOption {
    READ,
}

[Flags]
enum JavaUnixFileMode : uint {
    OtherExecute = 0x001,
    OtherWrite = 0x002,
    OtherRead = 0x004,
    GroupExecute = 0x008,
    GroupWrite = 0x010,
    GroupRead = 0x020,
    UserExecute = 0x040,
    UserWrite = 0x080,
    UserRead = 0x100,
}

sealed class JavaFileChannel : IDisposable {
    readonly FileStream stream;
    bool disposed;

    JavaFileChannel(string path) =>
        stream = new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.ReadWrite | FileShare.Delete
        );

    internal static JavaFileChannel open(string path, params object?[] _) => new(path);

    internal long size() {
        ThrowIfDisposed();
        return stream.Length;
    }

    internal JavaFileChannel position(long value) {
        ThrowIfDisposed();
        stream.Position = value;
        return this;
    }

    internal int read(JavaByteBuffer destination) {
        ThrowIfDisposed();
        return destination.ReadFrom(stream);
    }

    internal void close() => Dispose();

    internal JavaByteBuffer map(JavaFileChannelMapMode mode, long offset, long size) {
        ThrowIfDisposed();
        if (mode != JavaFileChannelMapMode.READ_ONLY) {
            throw new NotSupportedException($"Unsupported file-channel map mode {mode}.");
        }
        if (offset < 0
            || size < 0
            || size > int.MaxValue
            || offset > stream.Length
            || size > stream.Length - offset
        ) {
            throw new ArgumentOutOfRangeException();
        }
        if (size == 0) {
            return JavaByteBuffer.Direct(Array.Empty<byte>());
        }
        var mappedFile = MemoryMappedFile.CreateFromFile(
            stream,
            null,
            0,
            MemoryMappedFileAccess.Read,
            HandleInheritability.None,
            leaveOpen: true
        );
        var mappedView = mappedFile.CreateViewAccessor(offset, size, MemoryMappedFileAccess.Read);
        return JavaByteBuffer.Direct(mappedFile, mappedView, (int)size);
    }

    public void Dispose() {
        if (disposed) {
            return;
        }
        disposed = true;
        stream.Dispose();
    }

    void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(disposed, this);
}

sealed class JavaFileSystem : IDisposable {
    internal void Close() { }

    public void Dispose() => Close();

    internal ISet<string> SupportedFileAttributeViews() => JavaCompat.IsWindows()
        ? new HashSet<string>(StringComparer.Ordinal)
        : new HashSet<string>(new[] { "posix" }, StringComparer.Ordinal);
}

static class JavaFileSystems {
    internal static JavaFileSystem GetDefault() => new();
}

sealed record JavaUserPrincipal(string Name);

enum JavaAclEntryPermission {
    APPEND_DATA,
    DELETE,
    DELETE_CHILD,
    EXECUTE,
    READ_ACL,
    READ_ATTRIBUTES,
    READ_DATA,
    READ_NAMED_ATTRS,
    SYNCHRONIZE,
    WRITE_ACL,
    WRITE_ATTRIBUTES,
    WRITE_DATA,
    WRITE_NAMED_ATTRS,
}

enum JavaAclEntryType {
    ALLOW,
}

sealed record JavaAclEntry(
    JavaAclEntryType Type,
    JavaUserPrincipal Principal,
    ISet<JavaAclEntryPermission> Permissions
) {
    internal static JavaAclEntryBuilder newBuilder() => new();
}

sealed class JavaAclEntryBuilder {
    JavaAclEntryType type;
    JavaUserPrincipal principal = new(Environment.UserName);
    ISet<JavaAclEntryPermission> permissions = new HashSet<JavaAclEntryPermission>();

    internal JavaAclEntryBuilder setType(JavaAclEntryType value) { type = value; return this; }

    internal JavaAclEntryBuilder setPrincipal(JavaUserPrincipal value) {
        principal = value;
        return this;
    }

    internal JavaAclEntryBuilder setPermissions(ISet<JavaAclEntryPermission> value) {
        permissions = value;
        return this;
    }

    internal JavaAclEntry build() => new(type, principal, permissions);
}

sealed class JavaAclFileAttributeView {
    internal JavaUserPrincipal getOwner() => new(Environment.UserName);

    internal void setAcl(IList<JavaAclEntry> _) { }
}

sealed record JavaFileAttribute<T>(T Value);

static partial class JavaCompat {
    internal static Encoding CharsetForName(string name) {
        ArgumentException.ThrowIfNullOrEmpty(name);
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        if (name.Equals("UTF-8", StringComparison.OrdinalIgnoreCase)
            || name.Equals("UTF8", StringComparison.OrdinalIgnoreCase)
        ) {
            return JavaStandardCharsets.UTF8;
        }
        if (name.Equals("UTF-16", StringComparison.OrdinalIgnoreCase)) {
            return JavaStandardCharsets.UTF16;
        }
        if (name.Equals("UTF-16BE", StringComparison.OrdinalIgnoreCase)) {
            return JavaStandardCharsets.UTF16BE;
        }
        if (name.Equals("UTF-16LE", StringComparison.OrdinalIgnoreCase)) {
            return JavaStandardCharsets.UTF16LE;
        }
        if (name.Equals("US-ASCII", StringComparison.OrdinalIgnoreCase)
            || name.Equals("ASCII", StringComparison.OrdinalIgnoreCase)
        ) {
            return JavaStandardCharsets.USASCII;
        }
        if (name.Equals("ISO-8859-1", StringComparison.OrdinalIgnoreCase)
            || name.Equals("ISO8859-1", StringComparison.OrdinalIgnoreCase)
        ) {
            return JavaStandardCharsets.ISO88591;
        }
        var encoding = (Encoding)Encoding.GetEncoding(name).Clone();
        encoding.DecoderFallback = new DecoderReplacementFallback("\ufffd");
        return encoding;
    }

    internal static string CharsetName(Encoding encoding) {
        ArgumentNullException.ThrowIfNull(encoding);
        return encoding.WebName;
    }

    internal static string CharBufferWrap(char[] value, int start, int length) =>
        new(value, start, length);

    internal static bool Exists(string path) => File.Exists(path) || Directory.Exists(path);

    internal static bool IsDirectory(string path) => Directory.Exists(path);

    internal static bool DeleteIfExists(string path) {
        if (File.Exists(path)) {
            File.Delete(path);
            return true;
        }
        if (Directory.Exists(path)) {
            Directory.Delete(path);
            return true;
        }
        return false;
    }

    internal static void CreateDirectories(string path) => Directory.CreateDirectory(path);

    internal static string PathOf(string first, params string[] more) {
        // Path.of(first, more...) joins name elements even when a later string
        // begins with a platform separator. Path.Combine instead discards the
        // prefix for such strings, which can move translated cache paths out of
        // their intended root.
        var result = first;
        foreach (var value in more) {
            result = Path.Combine(
                result,
                value.TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            );
        }
        return result;
    }

    internal static string PathOfUri(Uri uri) =>
        uri.IsFile ? Uri.UnescapeDataString(uri.AbsolutePath) : uri.OriginalString;

    internal static JavaPath? PathParent(string path) {
        var parent = Path.GetDirectoryName(path);
        return parent is null ? null : new JavaPath(parent);
    }

    internal static byte[] ReadAllBytes(string path) {
        using var stream = OpenFileRead(path);
        return ReadAllBytes(stream);
    }

    static FileStream OpenFileRead(string path) {
        if (Directory.Exists(path)) {
            throw new IOException("Is a directory");
        }
        try {
            return File.OpenRead(path);
        } catch (DirectoryNotFoundException error) {
            throw new FileNotFoundException(error.Message, path, error);
        }
    }

    internal static byte[] ReadAllBytes(Stream stream) {
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return buffer.ToArray();
    }

    internal static int InputStreamAvailable(Stream stream) => stream.CanSeek
        ? checked((int)Math.Min(int.MaxValue, Math.Max(0, stream.Length - stream.Position)))
        : 0;

    sealed class JavaByteArrayInputStream : MemoryStream {
        internal JavaByteArrayInputStream(byte[] bytes) : base(bytes, writable: false) { }

        internal JavaByteArrayInputStream(byte[] bytes, int offset, int length)
            : base(bytes, offset, length, writable: false) { }

        // java.io.ByteArrayInputStream keeps its mark in the stream and starts
        // it at the initial position, so no side table entry is needed.
        internal long MarkPosition;

        internal int ReadJava(byte[] buffer, int offset, int count) {
            if (Position >= Length) {
                return -1;
            }
            return Read(buffer, offset, count);
        }

        protected override void Dispose(bool disposing) {
            // java.io.ByteArrayInputStream.close() has no effect. Reads,
            // available, skip, mark, and reset remain usable after close.
        }
    }

    // Like java.io.ByteArrayInputStream, these read the caller's array, not a copy.
    internal static MemoryStream NewMemoryStream(byte[] bytes) =>
        new JavaByteArrayInputStream(bytes);

    internal static StringBuilder StringBuilderAppendInvariant(
        StringBuilder builder,
        object value
    ) {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.Append(StringValueOf(value));
    }

    internal static MemoryStream NewMemoryStream(byte[] bytes, int offset, int length) {
        ArgumentNullException.ThrowIfNull(bytes);
        if (offset < 0 || length < 0 || offset > bytes.Length - length) {
            throw new IndexOutOfRangeException();
        }
        return new JavaByteArrayInputStream(bytes, offset, length);
    }

    internal static string Copy(string source, string destination, params object?[] _) {
        File.Copy(source, destination, true);
        return destination;
    }

    internal static string Copy(Stream source, string destination, params object?[] _) {
        using var output = File.Create(destination);
        source.CopyTo(output);
        return destination;
    }

    internal static FileStream NewOutputStream(string path, params object?[] _) => File.Create(path);

    internal static JavaStream<JavaPath> walk(JavaPath path, params object?[] _) => new(
        Directory
            .EnumerateFileSystemEntries(path.Value, "*", SearchOption.AllDirectories)
            .Prepend(path.Value)
            .Select(value => new JavaPath(value))
    );

    internal static bool PathIsRegularFile(string path) => File.Exists(path);

    [DllImport("libc", EntryPoint = "chmod", SetLastError = true)]
    static extern int Chmod(string path, uint mode);

    internal static void SetPosixFilePermissions(string path, ISet<JavaUnixFileMode> permissions) {
        if (!IsWindows()) {
            var mode = permissions.Aggregate(
                (JavaUnixFileMode)0,
                (value, permission) => value | permission
            );
            if (Chmod(path, (uint)mode) != 0) {
                throw new IOException(
                    $"chmod failed for `{path}` with native error {Marshal.GetLastWin32Error()}."
                );
            }
        }
    }

    internal static void setPosixFilePermissions(string path, ISet<JavaUnixFileMode> permissions) =>
        SetPosixFilePermissions(path, permissions);

    internal static ISet<JavaUnixFileMode> fromString(string permissions) {
        if (permissions.Length != 9) {
            throw new ArgumentException(
                "POSIX permissions must contain exactly nine characters.",
                nameof(permissions)
            );
        }
        var result = new HashSet<JavaUnixFileMode>();
        var modes = new[] {
            JavaUnixFileMode.UserRead,
            JavaUnixFileMode.UserWrite,
            JavaUnixFileMode.UserExecute,
            JavaUnixFileMode.GroupRead,
            JavaUnixFileMode.GroupWrite,
            JavaUnixFileMode.GroupExecute,
            JavaUnixFileMode.OtherRead,
            JavaUnixFileMode.OtherWrite,
            JavaUnixFileMode.OtherExecute,
        };
        for (var index = 0; index < permissions.Length; index++) {
            var expected = (index % 3) switch {
                0 => 'r',
                1 => 'w',
                _ => 'x',
            };
            if (permissions[index] == expected) {
                result.Add(modes[index]);
            } else if (permissions[index] != '-') {
                throw new ArgumentException(
                    $"Invalid POSIX permission `{permissions[index]}`.",
                    nameof(permissions)
                );
            }
        }
        return result;
    }

    internal static JavaFileAttribute<ISet<JavaUnixFileMode>> asFileAttribute(
        ISet<JavaUnixFileMode> permissions
    ) => new(permissions);

    internal static string createTempDirectory(
        string prefix,
        params JavaFileAttribute<ISet<JavaUnixFileMode>>[] attributes
    ) {
        var path = Path.Combine(Path.GetTempPath(), prefix + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        if (attributes.Length > 0) {
            SetPosixFilePermissions(path, attributes[0].Value);
        }
        return path;
    }

    internal static string createTempFile(string prefix, string suffix) =>
        createTempFile(Path.GetTempPath(), prefix, suffix);

    internal static string createTempFile(string directory, string prefix, string suffix) {
        var path = Path.Combine(directory, prefix + Guid.NewGuid().ToString("N") + suffix);
        using (new FileStream(path, FileMode.CreateNew, FileAccess.Write)) { }
        return path;
    }

    /// <summary>
    /// Creates a new file with mode 0600 in one step, so that no other user can open it before its
    /// permissions are set. FileStreamOptions.UnixCreateMode does this too, but only from .NET 7,
    /// and these libraries are netstandard2.0. Not for Windows, which has no mkstemps.
    /// </summary>
    internal static string CreateOwnerOnlyTempFile(string directory, string prefix, string suffix) {
        suffix ??= "";
        var template =
            Encoding.UTF8.GetBytes(Path.Combine(directory, prefix + "XXXXXX" + suffix) + "\0");
        var descriptor = MakeTempFile(template, Encoding.UTF8.GetByteCount(suffix));
        if (descriptor < 0) {
            const int NotPermitted = 1;
            const int NoSuchEntry = 2;
            const int AccessDenied = 13;
            var error = Marshal.GetLastWin32Error();
            var message = $"Creating a temporary file in `{directory}` failed with native error {error}.";
            // The exceptions that File.Create throws for these.
            throw error switch {
                NotPermitted or AccessDenied => new UnauthorizedAccessException(message),
                NoSuchEntry => new DirectoryNotFoundException(message),
                _ => new IOException(message),
            };
        }
        new SafeFileHandle((IntPtr)descriptor, ownsHandle: true).Dispose();
        return Encoding.UTF8.GetString(template, 0, template.Length - 1);
    }

    [DllImport("libc", EntryPoint = "mkstemps", SetLastError = true)]
    static extern int MakeTempFile([In, Out] byte[] template, int suffixLength);

    internal static JavaAclFileAttributeView? getFileAttributeView(
        string _,
        Type __,
        params object?[] ___
    ) => IsWindows() ? new JavaAclFileAttributeView() : null;

    internal static bool FileDelete(FileInfo file) {
        try {
            if (Directory.Exists(file.FullName)) {
                Directory.Delete(file.FullName);
            } else if (File.Exists(file.FullName)) {
                File.Delete(file.FullName);
            }
            return true;
        } catch {
            return false;
        }
    }

    internal static bool SetFileReadable(FileInfo _, bool __, bool ___) => true;

    internal static bool SetFileWritable(FileInfo _, bool __, bool ___) => true;

    internal static bool SetFileExecutable(FileInfo _, bool __, bool ___) => true;
}
