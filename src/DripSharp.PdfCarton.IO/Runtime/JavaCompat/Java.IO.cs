// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

// Ordinary generated-product support for Java contracts with no direct .NET API.
// Each JDK-area source is copied unchanged into disposable projects; these files
// are not a second AST and contain no destination-product behavior.
#nullable enable

using System;
using System.Buffers;
using System.IO;
using System.Linq;
using System.Text;
using DripSharp.PdfCarton.IO;

namespace DripSharp.Runtime;

// JDK compatibility area: Java.IO

// A Java File is a pathname, not a validated CLR FileInfo. In particular the
// empty pathname and embedded NUL survive construction on Java 17. Keep the
// lexical value until the requested operation decides how to handle it.
sealed class JavaFile : IEquatable<JavaFile>, IComparable<JavaFile> {
    internal string Pathname { get; }
    readonly FileInfo? imported;
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<
        FileInfo,
        Tuple<JavaFile, string>
    > Imports = new();
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<JavaFile, FileInfo> Exports =
        new();
    static bool Windows => Path.DirectorySeparatorChar == '\\';

    internal JavaFile(string pathname) {
        if (pathname is null) {
            throw new NullReferenceException();
        }
        Pathname = Normalize(pathname);
    }

    JavaFile(FileInfo file) : this(file.FullName) { imported = file; }

    internal JavaFile(string? parent, string child) {
        if (child is null) {
            throw new NullReferenceException();
        }
        child = Normalize(child);
        if (parent is null) {
            Pathname = child;
        } else {
            parent = Normalize(parent);
            if (parent.Length == 0) {
                parent = Windows ? "\\" : "/";
            }
            bool driveRelative = Windows && parent.Length == 2 && IsDrive(parent);
            if (Windows && child.StartsWith("\\\\", StringComparison.Ordinal)) {
                child = child.Substring(2);
            } else if (!driveRelative) {
                child = child.TrimStart(Path.DirectorySeparatorChar);
            }
            Pathname = child.Length == 0
                ? parent
                : Normalize(
                    driveRelative
                        ? parent + child
                        : parent.TrimEnd(Path.DirectorySeparatorChar)
                            + Path.DirectorySeparatorChar
                            + child
                );
        }
    }

    internal JavaFile(JavaFile? parent, string child) : this(parent?.Pathname, child) { }

    internal JavaFile(Uri uri, string original) {
        if (uri is null) {
            throw new NullReferenceException();
        }
        int colon = original.IndexOf(':');
        string path = colon < 0 ? "" : original.Substring(colon + 1);
        if (colon < 0
            || !original.Substring(0, colon).Equals("file", StringComparison.OrdinalIgnoreCase)
            || !path.StartsWith("/", StringComparison.Ordinal)
            || path.IndexOf('?') >= 0
            || path.IndexOf('#') >= 0
            || (path.StartsWith("//", StringComparison.Ordinal)
                && !path.StartsWith("///", StringComparison.Ordinal)
            )
        ) {
            throw new ArgumentException(
                "File URI must be absolute, hierarchical, and have no authority, query or fragment.",
                nameof(uri)
            );
        }
        if (path.StartsWith("//", StringComparison.Ordinal)) {
            path = path.Substring(2);
        }
        path = Uri.UnescapeDataString(path);
        if (Windows && path.Length >= 3 && path[0] == '/' && path[2] == ':') {
            path = path.Substring(1);
        }
        Pathname = Normalize(path);
    }

    static string Normalize(string value) {
        if (Windows) {
            value = value.Replace('/', '\\');
            string withoutRoot = value.TrimStart('\\');
            if (IsDrive(withoutRoot)) {
                value = withoutRoot;
            }
        }
        char separator = Path.DirectorySeparatorChar;
        var result = new StringBuilder(value.Length);
        for (int index = 0; index < value.Length; index++) {
            char c = value[index];
            if (c != separator
                || result.Length == 0
                || result[result.Length - 1] != separator
                || (Windows && index == 1 && value[0] == separator)
            ) {
                result.Append(c);
            }
        }
        int rootLength = Windows && result.Length >= 3 && result[1] == ':' && result[2] == separator
            ? 3
            : Windows && value.StartsWith("\\\\", StringComparison.Ordinal)
                ? 2
                : 1;
        if (result.Length > rootLength && result[result.Length - 1] == separator) {
            result.Length--;
        }
        return result.ToString();
    }

    static bool IsDrive(string path) =>
        path.Length >= 2 && path[1] == ':' && (path[0] is >= 'A' and <= 'Z' or >= 'a' and <= 'z');

    int PrefixLength => Windows
        ? Pathname.StartsWith("\\\\", StringComparison.Ordinal)
            ? 2
            : Pathname.StartsWith("\\", StringComparison.Ordinal)
                ? 1
                : IsDrive(Pathname)
                    ? Pathname.Length > 2 && Pathname[2] == '\\'
                        ? 3
                        : 2
                    : 0
        : Pathname.StartsWith("/", StringComparison.Ordinal)
            ? 1
            : 0;
    internal bool Invalid => Pathname.IndexOf('\0') >= 0;
    internal bool Queryable => Pathname.Length != 0 && !Invalid;
    internal string Name {
        get {
            int prefix = PrefixLength;
            int last = Pathname.LastIndexOf(Path.DirectorySeparatorChar);
            return Pathname.Substring(Math.Max(prefix, last + 1));
        }
    }
    internal string? Parent {
        get {
            int last = Pathname.LastIndexOf(Path.DirectorySeparatorChar);
            int prefix = PrefixLength;
            if (last < prefix) {
                return prefix > 0 && Pathname.Length > prefix
                    ? Pathname.Substring(0, prefix)
                    : null;
            }
            return Pathname.Substring(0, last);
        }
    }
    internal bool IsAbsolute => Windows
        ? Pathname.StartsWith("\\\\", StringComparison.Ordinal)
            || (Pathname.Length >= 3 && Pathname[1] == ':' && Pathname[2] == '\\')
        : Pathname.StartsWith("/", StringComparison.Ordinal);
    internal string AbsolutePath {
        get {
            if (IsAbsolute) {
                return Pathname;
            }
            string current = Environment.CurrentDirectory;
            if (Pathname.Length == 0) {
                return current;
            }
            if (Windows && PrefixLength == 1) {
                return current.Substring(0, 2) + Pathname;
            }
            if (Windows && PrefixLength == 2) {
                string drive = Pathname.Substring(0, 2);
                string directory = current.StartsWith(drive, StringComparison.OrdinalIgnoreCase)
                    ? current
                    : Path.GetFullPath(drive + ".");
                return Normalize(directory + "\\" + Pathname.Substring(2));
            }
            return Normalize(current + Path.DirectorySeparatorChar + Pathname);
        }
    }
    internal string FullName => AbsolutePath;
    internal string? DirectoryName => Path.GetDirectoryName(AbsolutePath);

    // Explicit .NET API boundary: never turn an unrepresentable Java path into
    // an unrelated sentinel or current-directory FileInfo.
    internal FileInfo ToFileInfo() {
        if (!Queryable) {
            throw new ArgumentException(
                "The Java pathname cannot be represented by System.IO.FileInfo.",
                "path"
            );
        }
        try {
            string absolute = Path.GetFullPath(Pathname);
            lock (Imports) {
                FileInfo native = imported is not null && imported.FullName == absolute
                    ? imported
                    : Exports.GetValue(this, file => new FileInfo(file.Pathname));
                if (native.FullName != absolute) {
                    Exports.Remove(this);
                    native = Exports.GetValue(this, file => new FileInfo(file.Pathname));
                }
                _ = Imports.GetValue(native, file => Tuple.Create(this, file.FullName));
                return native;
            }
        } catch (NotSupportedException error) {
            throw new ArgumentException(
                "The Java pathname cannot be represented by System.IO.FileInfo.",
                "path",
                error
            );
        } catch (PathTooLongException error) {
            throw new ArgumentException(
                "The Java pathname cannot be represented by System.IO.FileInfo.",
                "path",
                error
            );
        }
    }

    internal static JavaFile? FromFileInfo(FileInfo? file) {
        if (file is null) {
            return null;
        }
        lock (Imports) {
            var value = Imports.GetValue(file, f => Tuple.Create(new JavaFile(f), f.FullName));
            if (value.Item2 == file.FullName) {
                return value.Item1;
            }
            Imports.Remove(file);
            return Imports.GetValue(file, f => Tuple.Create(new JavaFile(f), f.FullName)).Item1;
        }
    }

    public static implicit operator FileInfo?(JavaFile? file) => file?.ToFileInfo();

    public static implicit operator JavaFile?(FileInfo? file) => FromFileInfo(file);

    internal FileInfo OpenFileInfo() {
        try {
            return new FileInfo(OpenPath());
        } catch (global::System.ArgumentException error) {
            throw new FileNotFoundException(error.Message, Pathname, error);
        } catch (NotSupportedException error) {
            throw new FileNotFoundException(error.Message, Pathname, error);
        }
    }

    internal bool Exists => Queryable && (File.Exists(Pathname) || Directory.Exists(Pathname));
    internal bool IsDirectory => Queryable && Directory.Exists(Pathname);
    internal bool IsFile => Queryable && File.Exists(Pathname);
    internal long Length {
        get {
            if (!IsFile) {
                return 0;
            }
            try {
                return new FileInfo(Pathname).Length;
            } catch (IOException) { return 0; } catch (UnauthorizedAccessException) { return 0; }
        }
    }

    internal JavaFile[]? ListFiles() {
        if (!IsDirectory) {
            return null;
        }
        try {
            return Directory
                .EnumerateFileSystemEntries(Pathname)
                .Select(p => new JavaFile(p))
                .ToArray();
        } catch (IOException) { return null; } catch (UnauthorizedAccessException) { return null; }
    }

    internal string OpenPath() {
        if (!Queryable) {
            throw new FileNotFoundException("Invalid or empty Java pathname.", Pathname);
        }
        return Pathname;
    }

    public override string ToString() => Pathname;

    public bool Equals(JavaFile? other) => other is not null
        && string.Equals(
            Pathname,
            other.Pathname,
            Windows ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal
        );

    public override bool Equals(object? other) => other is JavaFile file && Equals(file);

    public override int GetHashCode() {
        int hash = 0;
        foreach (char c in Windows ? Pathname.ToLowerInvariant() : Pathname) {
            hash = unchecked(31 * hash + c);
        }
        return hash ^ 1234321;
    }

    public int CompareTo(JavaFile? other) {
        if (other is null) {
            throw new NullReferenceException();
        }
        string left = Windows ? Pathname.ToLowerInvariant() : Pathname;
        string right = Windows ? other.Pathname.ToLowerInvariant() : other.Pathname;
        for (int i = 0; i < Math.Min(left.Length, right.Length); i++) {
            if (left[i] != right[i]) {
                return left[i] - right[i];
            }
        }
        return left.Length - right.Length;
    }
}

// A Java lambda or method reference implementing java.io.Closeable or
// java.lang.AutoCloseable. Both interfaces translate to IDisposable, which a
// delegate cannot implement, so close() runs the delegate on every Dispose call
// exactly as each Java close() call runs the lambda body.
sealed class JavaCloseableAdapter : IDisposable {
    readonly Action close;

    internal JavaCloseableAdapter(Action close) =>
        this.close = close ?? throw new ArgumentNullException(nameof(close));

    public void Dispose() => close();
}

sealed class JavaRandomAccessFile : IDisposable {
    readonly FileStream stream;
    bool disposed;

    internal JavaRandomAccessFile(JavaFile file, string mode)
        : this(RandomAccessPath(file, mode), mode) { }

    static FileInfo RandomAccessPath(JavaFile file, string mode) {
        if (mode != "r" && mode != "rw") {
            throw new ArgumentException($"Unsupported random-access mode `{mode}`.", nameof(mode));
        }
        return file.OpenFileInfo();
    }

    internal JavaRandomAccessFile(FileInfo file, string mode) {
        ArgumentNullException.ThrowIfNull(file);
        stream = mode switch {
            "r" => new FileStream(
                file.FullName,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete
            ),
            "rw" => new FileStream(
                file.FullName,
                FileMode.OpenOrCreate,
                FileAccess.ReadWrite,
                FileShare.Read
            ),
            _ => throw new ArgumentException(
                $"Unsupported random-access mode `{mode}`.",
                nameof(mode)
            ),
        };
    }

    internal long length() {
        ThrowIfDisposed();
        return stream.Length;
    }

    internal int read(byte[] destination, int offset, int length) {
        ArgumentNullException.ThrowIfNull(destination);
        if (offset < 0 || length < 0 || offset > destination.Length - length) {
            throw new IndexOutOfRangeException();
        }
        if (length == 0) {
            return 0;
        }
        ThrowIfDisposed();
        var count = stream.Read(destination, offset, length);
        return count == 0 ? -1 : count;
    }

    internal void readFully(byte[] destination) {
        ArgumentNullException.ThrowIfNull(destination);
        if (destination.Length == 0) {
            return;
        }
        ThrowIfDisposed();
        var total = 0;
        while (total < destination.Length) {
            var count = read(destination, total, destination.Length - total);
            if (count < 0) {
                throw new EndOfStreamException();
            }
            total += count;
        }
    }

    internal void seek(long position) {
        ThrowIfDisposed();
        if (position < 0) {
            throw new IOException("Negative seek offset");
        }
        stream.Position = position;
    }

    internal void setLength(long length) {
        ThrowIfDisposed();
        if (length < 0) {
            throw new IOException("Negative file length");
        }
        try {
            stream.SetLength(length);
        } catch (NotSupportedException error) { throw new IOException(error.Message, error); }
        if (stream.Position > length) {
            stream.Position = length;
        }
    }

    internal void write(byte[] source) {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(source);
        try {
            stream.Write(source, 0, source.Length);
            stream.Flush();
        } catch (NotSupportedException error) { throw new IOException(error.Message, error); }
    }

    public void Dispose() {
        if (disposed) {
            return;
        }
        disposed = true;
        stream.Dispose();
    }

    void ThrowIfDisposed() {
        if (disposed) {
            throw new IOException("Random access file is closed.");
        }
    }
}

class JavaByteArrayOutputStream : MemoryStream, IDisposable {
    bool disposeDispatching;

    public JavaByteArrayOutputStream() { }

    public JavaByteArrayOutputStream(int capacity) : base(capacity) { }

    public new virtual void Dispose() {
        // java.io.ByteArrayOutputStream.close() has no effect. Keep the
        // public virtual surface so translated close() overrides dispatch.
    }

    void IDisposable.Dispose() => Dispose();

    protected override void Dispose(bool disposing) {
        if (disposing && !disposeDispatching) {
            disposeDispatching = true;
            try {
                Dispose();
            } finally {
                disposeDispatching = false;
            }
        }

        // Its content, size, reset, and write operations remain available
        // after close, so intentionally do not call MemoryStream.Dispose.
    }
}

sealed class JavaPushbackInputStream : Stream {
    readonly Stream source;
    readonly byte[] pushback;
    int position;

    internal JavaPushbackInputStream(Stream source, int size) {
        if (size <= 0) {
            throw new ArgumentOutOfRangeException(nameof(size));
        }
        this.source = JavaCompat.RequireNonNull(source);
        pushback = new byte[size];
        position = size;
    }

    internal void Unread(byte[] values, int offset, int length) {
        ArgumentNullException.ThrowIfNull(values);
        if (offset < 0 || length < 0 || offset > values.Length - length) {
            throw new IndexOutOfRangeException();
        }
        if (length > position) {
            throw new IOException("Push back buffer is full");
        }
        position -= length;
        for (var index = 0; index < length; index++) {
            pushback[position + index] = unchecked((byte)values[offset + index]);
        }
    }

    public override int ReadByte() {
        return position < pushback.Length ? pushback[position++] : source.ReadByte();
    }

    public override int Read(byte[] buffer, int offset, int count) {
        if (count == 0) {
            return 0;
        }
        var copied = 0;
        while (count > 0 && position < pushback.Length) {
            buffer[offset++] = pushback[position++];
            count--;
            copied++;
        }
        if (count == 0) {
            return copied;
        }
        return copied + source.Read(buffer, offset, count);
    }

    public override bool CanRead => source.CanRead;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override void Flush() { }

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) =>
        throw new NotSupportedException();

    protected override void Dispose(bool disposing) {
        if (disposing) {
            source.Dispose();
        }
        base.Dispose(disposing);
    }
}

sealed class JavaSequenceInputStream : Stream {
    readonly Stream first;
    readonly Stream second;
    bool readingFirst = true;

    internal JavaSequenceInputStream(Stream first, Stream second) {
        this.first = first ?? throw new ArgumentNullException(nameof(first));
        this.second = second ?? throw new ArgumentNullException(nameof(second));
    }

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override int Read(byte[] buffer, int offset, int count) {
        if (readingFirst) {
            var read = first.Read(buffer, offset, count);
            if (read != 0) {
                return read;
            }
            readingFirst = false;
        }
        return second.Read(buffer, offset, count);
    }

    public override void Flush() { }

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) =>
        throw new NotSupportedException();

    protected override void Dispose(bool disposing) {
        if (disposing) {
            try {
                first.Dispose();
            } finally {
                second.Dispose();
            }
        }
        base.Dispose(disposing);
    }
}

sealed class JavaDataOutputStream : Stream {
    readonly Stream output;

    internal JavaDataOutputStream(Stream output) =>
        this.output = output ?? throw new ArgumentNullException(nameof(output));

    internal void write(byte[] values, int offset, int count) =>
        JavaCompat.OutputStreamWrite(output, values, offset, count);

    internal void Write(byte[] values) => JavaCompat.OutputStreamWrite(output, values);

    internal void writeByte(int value) => output.WriteByte(unchecked((byte)value));

    internal void writeShort(int value) {
        var bytes = new byte[2];
        System.Buffers.Binary.BinaryPrimitives.WriteInt16BigEndian(bytes, unchecked((short)value));
        output.Write(bytes, 0, bytes.Length);
    }

    internal void writeInt(int value) {
        var bytes = new byte[4];
        System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(bytes, value);
        output.Write(bytes, 0, bytes.Length);
    }

    internal void writeLong(long value) {
        var bytes = new byte[8];
        System.Buffers.Binary.BinaryPrimitives.WriteInt64BigEndian(bytes, value);
        output.Write(bytes, 0, bytes.Length);
    }

    internal void flush() => output.Flush();

    public override bool CanRead => false;
    public override bool CanSeek => output.CanSeek;
    public override bool CanWrite => output.CanWrite;
    public override long Length => output.Length;
    public override long Position {
        get => output.Position;
        set => output.Position = value;
    }

    public override void Flush() => output.Flush();

    public override int Read(byte[] buffer, int offset, int count) =>
        throw new NotSupportedException();

    public override long Seek(long offset, SeekOrigin origin) => output.Seek(offset, origin);

    public override void SetLength(long value) => output.SetLength(value);

    public override void Write(byte[] buffer, int offset, int count) =>
        output.Write(buffer, offset, count);

    public override void WriteByte(byte value) => output.WriteByte(value);

    protected override void Dispose(bool disposing) {
        if (disposing) {
            output.Dispose();
        }
        base.Dispose(disposing);
    }
}

sealed class JavaLineNumberReader : IDisposable {
    readonly TextReader reader;

    internal JavaLineNumberReader(TextReader reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    internal string? ReadLine() => reader.ReadLine();

    public void Dispose() => reader.Dispose();
}

static partial class JavaCompat {
    internal static JavaFile NewJavaFile(string path) => new(path);

    internal static JavaFile NewJavaFile(string? parent, string child) => new(parent, child);

    internal static JavaFile NewJavaFile(JavaFile? parent, string child) => new(parent, child);

    internal static JavaFile NewJavaFile(Uri uri) => new(uri, uri is null ? "" : UriToString(uri));

    internal static bool FileExists(JavaFile file) => file.Exists;

    internal static bool FileIsFile(JavaFile file) => file.IsFile;

    internal static bool FileIsDirectory(JavaFile file) => file.IsDirectory;

    internal static string FileGetAbsolutePath(JavaFile file) => file.AbsolutePath;

    internal static bool FileEquals(JavaFile file, object? other) => file.Equals(other);

    internal static JavaFile[]? FileListFiles(JavaFile file) => file.ListFiles();

    internal static bool FileCanWrite(JavaFile file) => FileQuery(file, FileCanWrite);

    static bool FileQuery(JavaFile file, Func<FileInfo, bool> query) {
        if (!file.Queryable) {
            return false;
        }
        try {
            return query(file.ToFileInfo());
        } catch (global::System.ArgumentException) {
            return false;
        } catch (NotSupportedException) {
            return false;
        } catch (IOException) {
            return false;
        } catch (UnauthorizedAccessException) { return false; }
    }

    internal static long FileLastModified(JavaFile file) {
        if (!file.Exists) {
            return 0;
        }
        try {
            return new DateTimeOffset(File.GetLastWriteTimeUtc(file.Pathname)).ToUnixTimeMilliseconds();
        } catch (IOException) { return 0; } catch (UnauthorizedAccessException) { return 0; }
    }

    internal static bool FileDelete(JavaFile file) => file.Exists && FileQuery(file, FileDelete);

    internal static Stream OpenFileInput(JavaFile file) =>
        OpenJavaFile(file, FileMode.Open, FileAccess.Read);

    internal static Stream OpenFileOutput(JavaFile file) =>
        OpenJavaFile(file, FileMode.Create, FileAccess.Write);

    static Stream OpenJavaFile(JavaFile file, FileMode mode, FileAccess access) {
        try {
            return new FileStream(file.OpenPath(), mode, access, FileShare.ReadWrite);
        } catch (global::System.ArgumentException error) {
            throw new FileNotFoundException(error.Message, file.Pathname, error);
        } catch (NotSupportedException error) {
            throw new FileNotFoundException(error.Message, file.Pathname, error);
        } catch (UnauthorizedAccessException error) {
            throw new FileNotFoundException(error.Message, file.Pathname, error);
        } catch (DirectoryNotFoundException error) {
            throw new FileNotFoundException(error.Message, file.Pathname, error);
        }
    }

    internal static TextReader OpenFileReader(JavaFile file) =>
        new StreamReader(OpenFileInput(file));

    internal static JavaPath FileToPath(JavaFile file) {
        if (file.Invalid) {
            throw new ArgumentException("NUL character in Java pathname.", "path");
        }
        return new JavaPath(file.Pathname);
    }

    internal static Uri FileToUri(JavaFile file) {
        string path = file.AbsolutePath;
        if (file.IsDirectory
            && !path.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal)
        ) {
            path += Path.DirectorySeparatorChar;
        }
        Uri carrier = new UriBuilder("file", "") { Path = path }.Uri;
        if (IsWindows()) {
            path = path.Replace('\\', '/');
        }
        if (!path.StartsWith("/", StringComparison.Ordinal)) {
            path = "/" + path;
        }
        if (path.StartsWith("//", StringComparison.Ordinal)) {
            path = "//" + path;
        }
        string original = "file:" + QuoteUriComponent(path, ":@/!$&'()*+,;=");
        _ = JavaUriMetadata.OriginalUriTexts.GetValue(
            carrier,
            _ => new JavaUriMetadata.Text(original)
        );
        return carrier;
    }

    internal static bool SetFileReadable(JavaFile file, bool readable, bool ownerOnly) => FileQuery(
            file,
            native => native.Exists || Directory.Exists(native.FullName)
        ) && FileQuery(file, native => SetFileReadable(native, readable, ownerOnly));

    internal static bool SetFileWritable(JavaFile file, bool writable, bool ownerOnly) => FileQuery(
            file,
            native => native.Exists || Directory.Exists(native.FullName)
        ) && FileQuery(file, native => SetFileWritable(native, writable, ownerOnly));

    internal static bool SetFileExecutable(JavaFile file, bool executable, bool ownerOnly) =>
        FileQuery(file, native => native.Exists || Directory.Exists(native.FullName))
            && FileQuery(file, native => SetFileExecutable(native, executable, ownerOnly));

    sealed class StreamMark {
        internal long Position;
    }

    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Stream, StreamMark> StreamMarks =
        new();

    internal static bool ReaderReady(TextReader reader) {
        ArgumentNullException.ThrowIfNull(reader);
        return reader.Peek() >= 0;
    }

    internal static void ResetMemoryStream(MemoryStream stream) {
        ArgumentNullException.ThrowIfNull(stream);
        stream.SetLength(0);
        stream.Position = 0;
    }

    internal static string MemoryStreamToString(MemoryStream stream, string encodingName) {
        ArgumentNullException.ThrowIfNull(stream);
        return CharsetForName(encodingName).GetString(stream.ToArray());
    }

    internal static Stream OpenFileInput(string path) {
        ArgumentException.ThrowIfNullOrEmpty(path);
        return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
    }

    internal static Stream OpenFileOutput(string path) {
        ArgumentException.ThrowIfNullOrEmpty(path);
        return new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read);
    }

    internal static bool FileCanWrite(FileInfo file) {
        ArgumentNullException.ThrowIfNull(file);
        try {
            if (Directory.Exists(file.FullName)) {
                var probe = Path.Combine(file.FullName, $".dripsharp-write-{Guid.NewGuid():N}.tmp");
                using (new FileStream(probe, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { }
                File.Delete(probe);
                return true;
            }
            if (!file.Exists) {
                return false;
            }
            using var stream =
                new FileStream(file.FullName, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
            return true;
        } catch (Exception error) when (error is IOException or UnauthorizedAccessException) {
            return false;
        }
    }

    internal static void WriterWriteCharCode(TextWriter writer, int value) {
        ArgumentNullException.ThrowIfNull(writer);
        writer.Write(unchecked((char)value));
    }

    internal static void CheckStreamRange(byte[] buffer, int offset, int count) {
        ArgumentNullException.ThrowIfNull(buffer);
        if (offset < 0) {
            throw new ArgumentOutOfRangeException(nameof(offset));
        }
        if (count < 0) {
            throw new ArgumentOutOfRangeException(nameof(count));
        }
        if (offset > buffer.Length - count) {
            throw new ArgumentException("Offset and count exceed the buffer length.");
        }
    }

    internal static void OutputStreamWrite(Stream stream, byte[] values) {
        if (stream is OutputStream java) {
            java.Write(values);
        } else {
            OutputStreamWrite(stream, values, 0, values.Length);
        }
    }

    internal static void OutputStreamWrite(Stream stream, byte[] values, int offset, int count) {
        if (stream is OutputStream java) {
            java.Write(values, offset, count);
            return;
        }
        ArgumentNullException.ThrowIfNull(values);
        if (offset < 0 || count < 0 || offset > values.Length - count) {
            throw new IndexOutOfRangeException();
        }
        stream.Write(values, offset, count);
    }

    internal static void OutputStreamWrite(Stream stream, int value) =>
        stream.WriteByte(unchecked((byte)value));

    internal static bool InputStreamMarkSupported(Stream stream) => stream.CanSeek;

    internal static void InputStreamMark(Stream stream, int _) {
        if (stream is JavaByteArrayInputStream byteArray) {
            byteArray.MarkPosition = byteArray.Position;
        } else if (stream.CanSeek) {
            StreamMarks.GetOrCreateValue(stream).Position = stream.Position;
        }
    }

    internal static void InputStreamReset(Stream stream) {
        if (stream is JavaByteArrayInputStream byteArray) {
            byteArray.Position = byteArray.MarkPosition;
            return;
        }
        if (!stream.CanSeek || !StreamMarks.TryGetValue(stream, out var mark)) {
            throw new IOException("Stream mark is not available.");
        }
        stream.Position = mark.Position;
    }

    internal static long InputStreamSkip(Stream stream, long count) {
        if (count <= 0) {
            return 0;
        }
        if (stream.CanSeek) {
            var available = Math.Max(0, stream.Length - stream.Position);
            var skipped = Math.Min(available, count);
            stream.Position += skipped;
            return skipped;
        }
        var buffer = new byte[8192];
        long total = 0;
        while (total < count) {
            var read = stream.Read(buffer, 0, (int)Math.Min(buffer.Length, count - total));
            if (read == 0) {
                break;
            }
            total += read;
        }
        return total;
    }

    internal static int InputStreamRead(Stream stream) => stream.ReadByte();

    internal static int InputStreamRead(Stream stream, byte[] values) => stream is InputStream java
        ? java.ReadBytes(values)
        : InputStreamRead(stream, values, 0, values.Length);

    internal static int InputStreamRead(Stream stream, byte[] values, int offset, int count) {
        ArgumentNullException.ThrowIfNull(stream);
        if (stream is InputStream java) {
            return java.ReadBytes(values, offset, count);
        }
        ArgumentNullException.ThrowIfNull(values);
        if (offset < 0 || count < 0 || offset > values.Length - count) {
            throw new IndexOutOfRangeException();
        }
        if (count == 0) {
            return stream is JavaByteArrayInputStream byteArrayAtBoundary
                && byteArrayAtBoundary.Position >= byteArrayAtBoundary.Length
                    ? -1
                    : 0;
        }
        var read = stream is JavaByteArrayInputStream byteArray
            ? byteArray.ReadJava(values, offset, count)
            : stream.Read(values, offset, count);
        return read <= 0 ? -1 : read;
    }
}
