// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Buffers.Binary;
using System.Collections;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Imaging;
using DripSharp.Runtime;
using SkiaSharp;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

namespace DripSharp.PdfCarton.Tests;

sealed class UpstreamTestCaseOrderer : ITestCaseOrderer {
    public IReadOnlyCollection<TTestCase> OrderTestCases<TTestCase>(
        IReadOnlyCollection<TTestCase> testCases
    )
        where TTestCase : notnull, ITestCase => testCases
        .OrderBy(
            testCase => testCase.TestMethod?.MethodName ?? string.Empty,
            StringComparer.Ordinal
        )
        .ToArray();
}

static class Support {
    static readonly object WorkingFixtureLock = new();
    static bool WorkingFixturesInitialized;
    static readonly object MaterializedResourceLock = new();
    static readonly (string Prefix, string Root)[] MutablePathMappings = {
        ("target/test-output-ext", "TestOutputExternal"),
        ("target/test-input-ext", "TestInputExternal"),
        ("target/test-output", "TestOutput"),
    };
    static readonly object DeleteOnExitLock = new();
    static readonly HashSet<string> DeleteOnExitPaths = new(StringComparer.Ordinal);
    static readonly (UnixFileMode Source, JavaUnixFileMode Target)[] PosixPermissionMappings = {
        (UnixFileMode.UserRead, JavaUnixFileMode.UserRead),
        (UnixFileMode.UserWrite, JavaUnixFileMode.UserWrite),
        (UnixFileMode.UserExecute, JavaUnixFileMode.UserExecute),
        (UnixFileMode.GroupRead, JavaUnixFileMode.GroupRead),
        (UnixFileMode.GroupWrite, JavaUnixFileMode.GroupWrite),
        (UnixFileMode.GroupExecute, JavaUnixFileMode.GroupExecute),
        (UnixFileMode.OtherRead, JavaUnixFileMode.OtherRead),
        (UnixFileMode.OtherWrite, JavaUnixFileMode.OtherWrite),
        (UnixFileMode.OtherExecute, JavaUnixFileMode.OtherExecute),
    };
    static bool DeleteOnExitRegistered;
    internal static JavaErrorStream ErrorStream { get; } = new();

    [ModuleInitializer]
    internal static void InitializeTestEnvironment() {
        Environment.SetEnvironmentVariable("TZ", "UTC");
        TimeZoneInfo.ClearCachedData();
        foreach ((string _, string root) in MutablePathMappings) {
            Directory.CreateDirectory(MutableArtifactRoot(root));
        }
    }

    internal static TextReader NewInputStreamReader(Stream input, string encoding) =>
        new StreamReader(input, EncodingByName(encoding), true, 1024, false);

    internal static TextReader NewInputStreamReader(Stream input, Encoding encoding) =>
        new StreamReader(input, encoding, true, 1024, false);

    internal static StreamWriter NewFileWriter(JavaFile file) => new(file.OpenPath(), false);

    internal static void WriteAllBytes(string path, byte[] values) {
        var bytes = new byte[values.Length];
        Buffer.BlockCopy(values, 0, bytes, 0, values.Length);
        File.WriteAllBytes(path, bytes);
    }

    internal static void RunWithTimeout(Action action, long milliseconds) {
        var task = Task.Run(action);
        if (!task.Wait(TimeSpan.FromMilliseconds(milliseconds))) {
            throw new TimeoutException($"Upstream JUnit timeout expired after {milliseconds} ms.");
        }
        task.GetAwaiter().GetResult();
    }

    internal static T TheoryArgument<T>(object? value) {
        if (value is null) {
            return default!;
        }
        if (value is T typed) {
            return typed;
        }
        Type target = typeof(T);
        if (target.IsGenericType && value is IEnumerable values) {
            var definition = target.GetGenericTypeDefinition();
            if (definition == typeof(IEnumerable<>)
                || definition == typeof(ICollection<>)
                || definition == typeof(IList<>)
                || definition == typeof(IReadOnlyCollection<>)
                || definition == typeof(IReadOnlyList<>)
            ) {
                var listType = typeof(List<>).MakeGenericType(target.GetGenericArguments()[0]);
                var converted = (IList)Activator.CreateInstance(listType)!;
                foreach (var item in values) {
                    converted.Add(item);
                }
                return (T)converted;
            }
        }
        return (T)value;
    }

    internal static Stream ResourceStream(Type owner, string name) {
        var logicalName = ResourceLogicalName(owner, name);
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();
        Array.Sort(
            assemblies,
            (left, right) => StringComparer.Ordinal.Compare(left.FullName, right.FullName)
        );
        foreach (var assembly in assemblies) {
            var stream = assembly.GetManifestResourceStream(logicalName);
            if (stream is not null) {
                return stream;
            }
        }
        return File.OpenRead(ResourcePath(owner, name));
    }

    internal static Uri ResourceUri(Type owner, string name) {
        try {
            return new Uri(ResourcePath(owner, name));
        } catch (FileNotFoundException) {
            var logicalName = ResourceLogicalName(owner, name);
            var root =
                Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "MaterializedResources"));
            var path = Path.GetFullPath(Path.Combine(root, logicalName));
            lock (MaterializedResourceLock) {
                if (!File.Exists(path)) {
                    using var source = ResourceStream(owner, name);
                    Directory.CreateDirectory(root);
                    using var destination = File.Create(path);
                    source.CopyTo(destination);
                }
            }
            return new Uri(path);
        }
    }

    internal static DriveInfo FileStore(string path) {
        var fullPath = Path.GetFullPath(path);
        var root = Path.GetPathRoot(fullPath)!;
        return new DriveInfo(root);
    }

    internal static bool SupportsFileAttributeView(DriveInfo _, string view) =>
        view.Equals("posix", StringComparison.OrdinalIgnoreCase) && !OperatingSystem.IsWindows();

    internal static ISet<JavaUnixFileMode> GetPosixFilePermissions(string path) =>
        ToJavaUnixFileModes(File.GetUnixFileMode(path));

    internal static ISet<JavaUnixFileMode> ToJavaUnixFileModes(UnixFileMode mode) {
        var result = new HashSet<JavaUnixFileMode>();
        foreach ((UnixFileMode source, JavaUnixFileMode target) in PosixPermissionMappings) {
            if ((mode & source) == source) {
                result.Add(target);
            }
        }
        return result;
    }

    internal static StreamWriter NewBufferedWriter(string path, params object?[] _) =>
        new(path, false, new UTF8Encoding(false));

    internal static string OutputText(MemoryStream output) =>
        Encoding.UTF8.GetString(output.ToArray());

    internal static void SetDefaultTimeZone(TimeZoneInfo zone) {
        Environment.SetEnvironmentVariable("TZ", zone.Id);
        TimeZoneInfo.ClearCachedData();
    }

    internal static Encoding EncodingByName(string name) => name.Equals(
            "UnicodeBig",
            StringComparison.OrdinalIgnoreCase
        )
        ? JavaStandardCharsets.UTF16
        : Encoding.GetEncoding(name);

    internal static bool Mkdirs(JavaFile directory) {
        if (!directory.Queryable) {
            return false;
        }
        var absent = !directory.IsDirectory;
        Directory.CreateDirectory(directory.Pathname);
        return absent;
    }

    internal static JavaFile? ParentFile(JavaFile file) => file.Parent is null ? null : new(file.Parent);

    internal static JavaFile[] ListFiles(JavaFile directory, Func<JavaFile, string, bool> filter) =>
        directory.ListFiles()?.Where(file => filter(directory, file.Name)).ToArray()!;

    internal static ICollection<JavaFile> ListFiles(
        JavaFile directory,
        string[]? extensions,
        bool recursive
    ) {
        SearchOption search = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        HashSet<string>? accepted = extensions is null
            ? null
            : new HashSet<string>(
                extensions.Select(extension => extension.TrimStart('.')),
                StringComparer.OrdinalIgnoreCase
            );
        return Directory
            .EnumerateFiles(directory.Pathname, "*", search)
            .Where(path =>
                accepted is null || accepted.Contains(Path.GetExtension(path).TrimStart('.'))
            )
            .Select(path => new JavaFile(path))
            .ToArray();
    }

    internal static ICollection<object> ListFilesObjects(
        JavaFile directory,
        string[]? extensions,
        bool recursive
    ) => ListFiles(directory, extensions, recursive).Cast<object>().ToArray();

    internal static void DeleteOnExit(JavaFile file) {
        lock (DeleteOnExitLock) {
            DeleteOnExitPaths.Add(file.FullName);
            if (DeleteOnExitRegistered) {
                return;
            }
            AppDomain.CurrentDomain.ProcessExit += (_, _) => {
                lock (DeleteOnExitLock) {
                    foreach (var path in DeleteOnExitPaths) {
                        try {
                            File.Delete(path);
                        } catch (IOException) { } catch (UnauthorizedAccessException) { }
                    }
                }
            };
            DeleteOnExitRegistered = true;
        }
    }

    internal static bool IsWhitespace(int codePoint) =>
        System.Text.Rune.IsWhiteSpace(new System.Text.Rune(codePoint));

    internal static char[] ToChars(int codePoint) => char.ConvertFromUtf32(codePoint).ToCharArray();

    internal static bool IsISOControl(int codePoint) =>
        codePoint is >= 0 and <= 0x1f or >= 0x7f and <= 0x9f;

    internal static decimal DecimalPow(decimal value, int exponent, object _) {
        decimal result = decimal.One;
        for (int remaining = Math.Abs(exponent); remaining > 0; remaining--) {
            result *= value;
        }
        return exponent < 0 ? decimal.One / result : result;
    }

    internal static long? MaxLong(IEnumerable<long> values) {
        using var iterator = values.GetEnumerator();
        if (!iterator.MoveNext()) {
            return null;
        }
        var maximum = iterator.Current;
        while (iterator.MoveNext()) {
            maximum = Math.Max(maximum, iterator.Current);
        }
        return maximum;
    }

    internal static DateTimeOffset CalendarFromUnixTimeMilliseconds(long milliseconds) {
        const long minimum = -62135596800000;
        const long maximum = 253402300799999;
        var range = (BigInteger)maximum - minimum + 1;
        var offset = ((BigInteger)milliseconds - minimum) % range;
        if (offset.Sign < 0) {
            offset += range;
        }
        return DateTimeOffset.FromUnixTimeMilliseconds(minimum + (long)offset);
    }

    internal static DateTimeOffset GregorianCalendar(int year, int zeroBasedMonth, int day) {
        var local = new DateTime(year, zeroBasedMonth + 1, day);
        return new DateTimeOffset(local, TimeZoneInfo.Local.GetUtcOffset(local));
    }

    internal static DateTimeOffset GregorianCalendar(
        int year,
        int zeroBasedMonth,
        int day,
        int hour,
        int minute,
        int second
    ) {
        var local = new DateTime(year, zeroBasedMonth + 1, day, hour, minute, second);
        return new DateTimeOffset(local, TimeZoneInfo.Local.GetUtcOffset(local));
    }

    internal static void SetDefaultCulture(CultureInfo culture) {
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }

    internal static IEnumerable<T> Limit<T>(IEnumerable<T> values, long count) =>
        values.Take(checked((int)count));

    internal static int ColorRgb(RgbColor color) => (int)(uint)(SKColor)color;

    internal static Bitmap CreateCompatibleImage(int width, int height, int transparency) =>
        DrawingHelpers.CreateCompatibleImage(width, height, transparency);

    internal static bool IsAlphaPremultiplied(Bitmap image) => image.AlphaType == SKAlphaType.Premul;

    // A copy of the region (the tests only read subimages).
    internal static Bitmap Subimage(Bitmap source, int x, int y, int width, int height) {
        if (x < 0
            || y < 0
            || width <= 0
            || height <= 0
            || (long)x + width > source.Width
            || (long)y + height > source.Height
        ) {
            throw new ArgumentException("Requested subimage is outside the source image.");
        }
        var result = new Bitmap(source.Info.WithSize(width, height));
        var from = source.PixelSpan;
        var to = result.PixelSpan;
        var rowLength = width * source.BytesPerPixel;
        for (int row = 0; row < height; row++) {
            from.Slice((y + row) * source.RowBytes + x * source.BytesPerPixel, rowLength)
                .CopyTo(to.Slice(row * result.RowBytes, rowLength));
        }
        DrawingHelpers.RegisterImageType(result, DrawingHelpers.GetImageType(source));
        return result;
    }

    internal static Raster CopyImageData(Bitmap source, Raster? destination) {
        var sourceRaster = DrawingHelpers.GetRaster(source);
        if (destination is null) {
            return sourceRaster.DeepCopy();
        }
        for (int y = 0; y < sourceRaster.Height; y++) {
            for (int x = 0; x < sourceRaster.Width; x++) {
                destination.SetPixel(x, y, sourceRaster.GetPixel(x, y, (int[]?)null));
            }
        }
        return destination;
    }

    internal static int ColorModelTransparency(ColorModel model) => model.Transparency;

    internal static int[] ComponentSizes(ColorModel model) {
        var components = model.NumberOfComponents;
        var componentBits = model.PixelSize / components;
        return Enumerable.Repeat(componentBits, components).ToArray();
    }

    internal static void SetDataElements(
        Raster raster,
        int x,
        int y,
        int width,
        int height,
        object values
    ) {
        if (height == 1 && values is int[] integers && integers.Length >= width) {
            for (int offset = 0; offset < width; offset++) {
                raster.SetDataElements(x + offset, y, new[] { integers[offset] });
            }
            return;
        }
        throw new ArgumentException("Unsupported rectangular raster data layout.", nameof(values));
    }

    internal static Bitmap ReadImage(Uri uri) {
        using Stream input = uri.IsFile
            ? File.OpenRead(uri.LocalPath)
            : new HttpClient().GetStreamAsync(uri).GetAwaiter().GetResult();
        return DrawingHelpers.ReadImage(input);
    }

    internal static bool WriteImage(Bitmap image, string format, JavaFile destination) {
        SKEncodedImageFormat encodedFormat = format.Equals(
                "jpg",
                StringComparison.OrdinalIgnoreCase
            ) || format.Equals("jpeg", StringComparison.OrdinalIgnoreCase)
                ? SKEncodedImageFormat.Jpeg
                : SKEncodedImageFormat.Png;
        Directory.CreateDirectory(destination.DirectoryName!);
        var data = image.Encode(encodedFormat, 100);
        using Stream output = new FileStream(
            destination.OpenPath(),
            FileMode.Create,
            FileAccess.Write,
            FileShare.None
        );
        output.Write(data, 0, data.Length);
        return true;
    }

    internal static bool WriteImage(Bitmap image, string format, Stream output) {
        SKEncodedImageFormat encodedFormat = format.Equals(
                "jpg",
                StringComparison.OrdinalIgnoreCase
            ) || format.Equals("jpeg", StringComparison.OrdinalIgnoreCase)
                ? SKEncodedImageFormat.Jpeg
                : SKEncodedImageFormat.Png;
        var data = image.Encode(encodedFormat, 100);
        output.Write(data, 0, data.Length);
        return true;
    }

    internal static IJavaIterator<ImageReader> GetImageReaders(object _) =>
        JavaCompat.Iterator(new[] { new ImageReader("TIFF") });

    internal static int ImageCount(ImageReader reader) {
        var inputField =
            typeof(ImageReader).GetField("input", BindingFlags.Instance | BindingFlags.NonPublic);
        var input = (ImageInputStream?)inputField?.GetValue(reader);
        if (input is null) {
            return 0;
        }
        var bytes = input.Bytes;
        if (bytes.Length < 8) {
            return 1;
        }
        var littleEndian = bytes[0] == (byte)'I' && bytes[1] == (byte)'I';
        var bigEndian = bytes[0] == (byte)'M' && bytes[1] == (byte)'M';
        if (!littleEndian && !bigEndian) {
            return 1;
        }

        ushort ReadUInt16(int offset) => littleEndian
            ? BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(offset, 2))
            : BinaryPrimitives.ReadUInt16BigEndian(bytes.AsSpan(offset, 2));
        uint ReadUInt32(int offset) => littleEndian
            ? BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(offset, 4))
            : BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(offset, 4));

        var offset = ReadUInt32(4);
        var visited = new HashSet<uint>();
        int count = 0;
        while (offset != 0 && offset <= bytes.Length - 2 && visited.Add(offset)) {
            var directory = checked((int)offset);
            var nextOffset = checked(directory + 2 + 12 * ReadUInt16(directory));
            if (nextOffset > bytes.Length - 4) {
                break;
            }
            count++;
            offset = ReadUInt32(nextOffset);
        }
        return Math.Max(1, count);
    }

    internal static Raster CreatePackedRaster(
        int dataType,
        int width,
        int height,
        int[] masks,
        PixelPoint _
    ) {
        ArgumentNullException.ThrowIfNull(masks);
        return new Raster(dataType, width, height, 1);
    }

    // The schema tests build accessor names such as "getTitle" and "setTitle"
    // from property names. Those are properties here, or methods where the
    // setter takes another type than the getter returns.
    internal static System.Reflection.MethodInfo ReflectMethod(
        Type type,
        string name,
        params Type[] parameterTypes
    ) {
        const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance
            | System.Reflection.BindingFlags.Static
            | System.Reflection.BindingFlags.Public
            | System.Reflection.BindingFlags.NonPublic;
        var method = char.ToUpperInvariant(name[0]) + name.Substring(1);
        return type.GetMethod(method, flags, null, parameterTypes, null)
            ?? (method.StartsWith("Get") || method.StartsWith("Set")
                    ? type.GetMethod(
                        method.Substring(0, 3).ToLowerInvariant() + "_" + method.Substring(3),
                        flags,
                        null,
                        parameterTypes,
                        null
                    )
                    : null
            )
            ?? throw new MissingMethodException(type.FullName, name);
    }

    internal static JavaFile ToJavaFile(object? value) =>
        value as JavaFile ?? ((JavaFile?)(value as FileInfo))!;

    internal static JavaFile TestFile(string path) => new(
        path is null || path.Length == 0 || path.IndexOf('\0') >= 0
            ? path!
            : TestPath(string.Empty, path)
    );

    internal static string TestPath(string path) => TestPath(string.Empty, path);

    internal static string TestPath(string module, string path) {
        if (path is null) {
            return null!;
        }
        if (path.Equals("target/fonts/Keyboard.ttf", StringComparison.Ordinal)) {
            path = "target/fonts/PdfCartonCmap01.ttf";
        }
        if (Uri.TryCreate(path, UriKind.Absolute, out Uri? uri)
            && uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase)
            && uri.Host.Equals("issues.apache.org", StringComparison.OrdinalIgnoreCase)
        ) {
            var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length >= 5
                && segments[0].Equals("jira", StringComparison.Ordinal)
                && segments[1].Equals("secure", StringComparison.Ordinal)
                && segments[2].Equals("attachment", StringComparison.Ordinal)
                && Enumerable.All(segments[3], char.IsAsciiDigit)
            ) {
                var fixture = ContainedFixturePath(
                    Path.Combine("remote", segments[3]),
                    allowDirectory: false
                );
                return new Uri(fixture).AbsoluteUri;
            }
        }
        // Paths the tests join themselves use '\' on Windows.
        if (path.StartsWith("src\\test\\resources\\", StringComparison.Ordinal)) {
            path = path.Replace('\\', '/');
        }
        const string sourceFixturePrefix = "src/test/resources/";
        if (path.StartsWith(sourceFixturePrefix, StringComparison.Ordinal)) {
            return WritableFixture(path.Substring(sourceFixturePrefix.Length)).FullName;
        }
        string[] fixturePrefixes = { "target/test-classes/", "build/resources/test/" };
        foreach (var prefix in fixturePrefixes) {
            if (!path.StartsWith(prefix, StringComparison.Ordinal)) {
                continue;
            }
            return ContainedFixturePath(path.Substring(prefix.Length), allowDirectory: true);
        }
        if (path.StartsWith("src/test/java/", StringComparison.Ordinal)
            || path.Equals("target/fonts", StringComparison.Ordinal)
            || path.StartsWith("target/fonts/", StringComparison.Ordinal)
            || path.Equals("target/imgs", StringComparison.Ordinal)
            || path.StartsWith("target/imgs/", StringComparison.Ordinal)
            || path.Equals("target/pdfs", StringComparison.Ordinal)
            || path.StartsWith("target/pdfs/", StringComparison.Ordinal)
        ) {
            string relative = string.IsNullOrEmpty(module)
                ? path
                : Path.Combine(
                    "modules",
                    module,
                    path.StartsWith("target/", StringComparison.Ordinal)
                        ? path.Substring("target/".Length)
                        : path
                );
            return ContainedFixturePath(relative, allowDirectory: true);
        }
        foreach ((string prefix, string root) in MutablePathMappings) {
            if (!path.Equals(prefix, StringComparison.Ordinal)
                && !path.StartsWith(prefix + "/", StringComparison.Ordinal)
            ) {
                continue;
            }
            var relative = path.Substring(prefix.Length).TrimStart('/');
            return MutableArtifactPath(root, relative);
        }
        return path;
    }

    static JavaFile WritableFixture(string relative) {
        var source = ContainedFixturePath(relative, allowDirectory: true);
        var root = MutableArtifactRoot("WritableFixtures");
        var destination = MutableArtifactPath("WritableFixtures", relative);
        lock (WorkingFixtureLock) {
            if (!WorkingFixturesInitialized) {
                ResetMutableArtifactRoot("WritableFixtures");
                Directory.CreateDirectory(root);
                WorkingFixturesInitialized = true;
            }
            if (Directory.Exists(source)) {
                CopyFixtureDirectory(source, destination);
            } else if (!File.Exists(destination)) {
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                File.Copy(source, destination);
            }
        }
        return new JavaFile(destination);
    }

    internal static string ResetMutableTestArtifactsForContract() {
        var name = Path.Combine("LifecycleContractArtifacts", Guid.NewGuid().ToString("N"));
        var probe = MutableArtifactPath(name, "probe.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(probe)!);
        File.WriteAllText(probe, "mutable lifecycle probe");
        ResetMutableArtifactRoot(name);
        return probe;
    }

    internal static string NewLifecycleContractArtifactRoot() {
        var root = MutableArtifactRoot(
            Path.Combine("LifecycleContractArtifacts", Guid.NewGuid().ToString("N"))
        );
        Directory.CreateDirectory(root);
        return root;
    }

    static void ResetMutableArtifactRoot(string name) {
        var root = MutableArtifactRoot(name);
        if (Directory.Exists(root)) {
            Directory.Delete(root, recursive: true);
        }
    }

    static string MutableArtifactRoot(string name) {
        var baseDirectory =
            Path.TrimEndingDirectorySeparator(Path.GetFullPath(AppContext.BaseDirectory));
        var root = Path.GetFullPath(Path.Combine(baseDirectory, name));
        if (!root.StartsWith(baseDirectory + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            || root.Equals(Path.Combine(baseDirectory, "Fixtures"), StringComparison.Ordinal)
        ) {
            throw new IOException($"Mutable test artifact root escapes the test output: {name}");
        }
        return root;
    }

    static string MutableArtifactPath(string rootName, string relative) {
        var root = MutableArtifactRoot(rootName);
        var path = Path.GetFullPath(Path.Combine(root, relative));
        if (!path.Equals(root, StringComparison.Ordinal)
            && !path.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal)
        ) {
            throw new IOException($"Mutable test artifact path escapes its contained root: {relative}");
        }
        return path;
    }

    static void CopyFixtureDirectory(string source, string destination) {
        Directory.CreateDirectory(destination);
        foreach (var directory in Directory.EnumerateDirectories(source, "*", SearchOption.AllDirectories)) {
            Directory.CreateDirectory(
                Path.Combine(destination, Path.GetRelativePath(source, directory))
            );
        }
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories)) {
            var copy = Path.Combine(destination, Path.GetRelativePath(source, file));
            if (!File.Exists(copy)) {
                File.Copy(file, copy);
            }
        }
    }

    static string ResourceLogicalName(Type owner, string name) {
        string relative;
        if (name.StartsWith("/", StringComparison.Ordinal)) {
            relative = name.TrimStart('/');
        } else {
            var ownerNamespace = owner.Namespace ?? string.Empty;
            var ownerPackage = ownerNamespace
                .Replace(
                    "DripSharp.PdfCarton.Preflight",
                    "org.apache.pdfbox.preflight",
                    StringComparison.Ordinal
                )
                .Replace(
                    "DripSharp.PdfCarton.Fonts",
                    "org.apache.fontbox",
                    StringComparison.Ordinal
                )
                .Replace("DripSharp.PdfCarton.Xmp", "org.apache.xmpbox", StringComparison.Ordinal)
                .Replace("DripSharp.PdfCarton.IO", "org.apache.pdfbox.io", StringComparison.Ordinal)
                .Replace("DripSharp.PdfCarton", "org.apache.pdfbox", StringComparison.Ordinal);
            relative = string.IsNullOrEmpty(ownerPackage) ? name : ownerPackage + "." + name;
        }
        return relative.Replace('/', '.');
    }

    static string ResourcePath(Type owner, string name) {
        string relative;
        if (name.StartsWith("/", StringComparison.Ordinal)) {
            relative = name.TrimStart('/');
        } else {
            var ownerNamespace = owner.Namespace ?? string.Empty;
            (string Prefix, string Package)[] mappings = {
                ("DripSharp.PdfCarton.Preflight", "org/apache/pdfbox/preflight"),
                ("DripSharp.PdfCarton.Fonts", "org/apache/fontbox"),
                ("DripSharp.PdfCarton.Xmp", "org/apache/xmpbox"),
                ("DripSharp.PdfCarton.IO", "org/apache/pdfbox/io"),
                ("DripSharp.PdfCarton", "org/apache/pdfbox"),
            };
            var package = string.Empty;
            foreach ((string prefix, string sourcePackage) in mappings) {
                if (!ownerNamespace.Equals(prefix, StringComparison.Ordinal)
                    && !ownerNamespace.StartsWith(prefix + ".", StringComparison.Ordinal)
                ) {
                    continue;
                }
                var suffix = ownerNamespace.Substring(prefix.Length).TrimStart('.');
                package = string.IsNullOrEmpty(suffix)
                    ? sourcePackage
                    : sourcePackage
                        + "/"
                        + string.Join(
                            '/',
                            Enumerable.Select(suffix.Split('.'), JavaCompat.PackageSegment)
                        );
                break;
            }
            relative = string.IsNullOrEmpty(package) ? name : package + "/" + name;
        }
        return ContainedFixturePath(
            relative.Replace('/', Path.DirectorySeparatorChar),
            allowDirectory: false
        );
    }

    static string ContainedFixturePath(string relative, bool allowDirectory) {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "Fixtures"));
        var path = Path.GetFullPath(Path.Combine(root, relative));
        if (!path.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            || (!allowDirectory && !File.Exists(path))
        ) {
            throw new FileNotFoundException(
                $"PdfCarton fixture is missing or escapes its contained root: {relative}",
                path
            );
        }
        return path;
    }
}

// The mapped mutable roots are shared by every test class, and upstream
// @BeforeAll setup creates subdirectories in them once per class (sometimes
// early, when another class calls a static helper). This collection never
// runs alongside other collections, even if parallelization is enabled.
[CollectionDefinition(
    PdfCartonTestSupportContractTests.MutableArtifactRootsCollection,
    DisableParallelization = true
)]
public sealed class PdfCartonMutableArtifactRootsCollection { }

[Collection(MutableArtifactRootsCollection)]
public sealed class PdfCartonTestSupportContractTests {
    internal const string MutableArtifactRootsCollection = "PdfCarton mutable artifact roots";

    [Fact]
    public void MutableArtifactCleanupPreservesGovernedFixturesAndBuildInputs() {
        string[] mappedMutableRoots = {
            Support.TestPath("pdfbox", "target/test-output-ext"),
            Support.TestPath("pdfbox", "target/test-input-ext"),
            Support.TestPath("pdfbox", "target/test-output"),
        };
        var neighbourArtifact =
            Support.TestPath("pdfbox", "target/test-output/lifecycle-neighbour/artifact.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(neighbourArtifact)!);
        File.WriteAllText(neighbourArtifact, "artifact owned by another test class");
        var setAside = Support.NewLifecycleContractArtifactRoot();
        var setAsideRoots = new string[mappedMutableRoots.Length];
        try {
            for (int i = 0; i < mappedMutableRoots.Length; i++) {
                var root = mappedMutableRoots[i];
                setAsideRoots[i] = Path.Combine(setAside, i.ToString(CultureInfo.InvariantCulture));
                if (Directory.Exists(root)) {
                    Directory.Move(root, setAsideRoots[i]);
                }
                Assert.False(Directory.Exists(root), root);
            }
            Support.InitializeTestEnvironment();
            Support.InitializeTestEnvironment();
            foreach (var root in mappedMutableRoots) {
                Assert.True(Directory.Exists(root), root);
            }
        } finally {
            for (int i = 0; i < mappedMutableRoots.Length; i++) {
                if (setAsideRoots[i] is null || !Directory.Exists(setAsideRoots[i])) {
                    continue;
                }
                if (Directory.Exists(mappedMutableRoots[i])) {
                    Directory.Delete(mappedMutableRoots[i], recursive: true);
                }
                Directory.Move(setAsideRoots[i], mappedMutableRoots[i]);
            }
            Directory.Delete(setAside, recursive: true);
        }
        Assert.True(File.Exists(neighbourArtifact), neighbourArtifact);
        Directory.Delete(Path.GetDirectoryName(neighbourArtifact)!, recursive: true);

        GeneratedSuiteIntegrityTests.VerifyGovernedFixtures();
        var assembly = typeof(PdfCartonTestSupportContractTests).Assembly.Location;
        Assert.True(File.Exists(assembly), assembly);

        var writableFixture = Support.TestPath(
            "io",
            "src/test/resources/org/apache/pdfbox/io/RandomAccessReadFile1.txt"
        );
        var testOutput = Support.TestPath("pdfbox", "target/test-output/lifecycle/probe.txt");
        var separator = Path.DirectorySeparatorChar.ToString();
        Assert.Contains(
            separator + "WritableFixtures" + separator,
            writableFixture,
            StringComparison.Ordinal
        );
        Assert.Contains(separator + "TestOutput" + separator, testOutput, StringComparison.Ordinal);

        var lifecycleProbe = Support.ResetMutableTestArtifactsForContract();

        Assert.False(File.Exists(lifecycleProbe));
        GeneratedSuiteIntegrityTests.VerifyGovernedFixtures();
        Assert.True(File.Exists(assembly), assembly);
        var restoredFixture = Support.TestPath(
            "io",
            "src/test/resources/org/apache/pdfbox/io/RandomAccessReadFile1.txt"
        );
        Assert.True(File.Exists(restoredFixture), restoredFixture);
    }

    [Fact]
    public void MutableArtifactCleanupRunsInNonParallelCollection() {
        var collection = Assert.Single(
            typeof(PdfCartonTestSupportContractTests).GetCustomAttributesData(),
            data => data.AttributeType == typeof(CollectionAttribute)
        );
        Assert.Equal(
            MutableArtifactRootsCollection,
            Assert.Single(collection.ConstructorArguments).Value
        );

        var definition = Assert.Single(
            typeof(PdfCartonMutableArtifactRootsCollection).GetCustomAttributesData(),
            data => data.AttributeType == typeof(CollectionDefinitionAttribute)
        );
        Assert.Equal(
            MutableArtifactRootsCollection,
            Assert.Single(definition.ConstructorArguments).Value
        );
        var disable = Assert.Single(
            definition.NamedArguments,
            argument => argument.MemberName == "DisableParallelization"
        );
        Assert.True(disable.TypedValue.Value is true);
    }

    [Fact]
    public void PosixPermissionsUseTranslatedJavaContract() {
        var mappings = new[] {
            (UnixFileMode.UserRead, JavaUnixFileMode.UserRead),
            (UnixFileMode.UserWrite, JavaUnixFileMode.UserWrite),
            (UnixFileMode.UserExecute, JavaUnixFileMode.UserExecute),
            (UnixFileMode.GroupRead, JavaUnixFileMode.GroupRead),
            (UnixFileMode.GroupWrite, JavaUnixFileMode.GroupWrite),
            (UnixFileMode.GroupExecute, JavaUnixFileMode.GroupExecute),
            (UnixFileMode.OtherRead, JavaUnixFileMode.OtherRead),
            (UnixFileMode.OtherWrite, JavaUnixFileMode.OtherWrite),
            (UnixFileMode.OtherExecute, JavaUnixFileMode.OtherExecute),
        };

        foreach ((UnixFileMode source, JavaUnixFileMode expected) in mappings) {
            var actual = Support.ToJavaUnixFileModes(source);

            Assert.Single(actual);
            Assert.Contains(expected, actual);
        }
    }
}

public sealed class JavaRandom {
    const long Multiplier = 0x5deece66dL;
    const long Addend = 0xbL;
    const long Mask = (1L << 48) - 1;
    long Seed;

    internal JavaRandom() : this(DateTime.UtcNow.Ticks) { }

    internal JavaRandom(long seed) {
        SetSeed(seed);
    }

    internal void SetSeed(long seed) => Seed = (seed ^ Multiplier) & Mask;

    int Next(int bits) {
        Seed = (Seed * Multiplier + Addend) & Mask;
        return (int)(Seed >>> (48 - bits));
    }

    internal void NextBytes(byte[] destination) {
        ArgumentNullException.ThrowIfNull(destination);
        for (int index = 0; index < destination.Length; ) {
            var value = NextInt();
            for (
                int remaining = Math.Min(destination.Length - index, sizeof(int));
                remaining-- > 0;
                value >>= 8
            ) {
                destination[index++] = (byte)value;
            }
        }
    }

    internal int NextInt() => Next(32);

    internal int NextInt(int bound) {
        if (bound <= 0) {
            throw new ArgumentException("bound must be positive");
        }
        if ((bound & -bound) == bound) {
            return (int)((bound * (long)Next(31)) >> 31);
        }
        int bits;
        int value;
        do {
            bits = Next(31);
            value = bits % bound;
        } while (bits - value + (bound - 1) < 0);
        return value;
    }

    internal bool NextBoolean() => Next(1) != 0;

    internal float NextFloat() => Next(24) / (float)(1 << 24);

    internal double NextDouble() => (((long)Next(26) << 27) + Next(27)) / (double)(1L << 53);

    internal long NextLong() => ((long)Next(32) << 32) + Next(32);
}

sealed class JavaErrorStream : Stream {
    readonly Stream Output = Console.OpenStandardError();

    internal void WriteLine(object? value) => Console.Error.WriteLine(value);

    internal void WriteLine(string? value) => Console.Error.WriteLine(value);

    public override bool CanRead => false;
    public override bool CanSeek => false;
    public override bool CanWrite => true;
    public override long Length => throw new NotSupportedException();
    public override long Position {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override void Flush() => Output.Flush();

    public override int Read(byte[] buffer, int offset, int count) =>
        throw new NotSupportedException();

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) =>
        Output.Write(buffer, offset, count);

    protected override void Dispose(bool disposing) {
        // Java tests may close System.err through IOUtils; keep the process stream alive.
    }
}

sealed class JavaTestThread {
    readonly Action Runnable;
    readonly Thread Thread;
    Action<JavaTestThread, Exception>? Handler;

    internal JavaTestThread(Action runnable) {
        Runnable = runnable;
        Thread = new Thread(Run);
    }

    internal JavaTestThread(Action runnable, string name) : this(runnable) {
        Thread.Name = name;
    }

    internal void SetUncaughtExceptionHandler(Action<JavaTestThread, Exception> handler) =>
        Handler = handler;

    internal void Start() => Thread.Start();

    void Run() {
        try {
            Runnable();
        } catch (Exception error) {
            Handler?.Invoke(this, error);
        }
    }
}

sealed class JavaLocaleBuilder {
    string LanguageTag = CultureInfo.InvariantCulture.Name;

    internal JavaLocaleBuilder SetLanguageTag(string languageTag) {
        LanguageTag = languageTag;
        return this;
    }

    internal CultureInfo Build() {
        var baseTag = LanguageTag.Split("-u-", 2, StringSplitOptions.None)[0];
        return CultureInfo.GetCultureInfo(baseTag);
    }
}

sealed class JavaDirectColorModel : ColorModel {
    readonly int[] Masks;

    internal JavaDirectColorModel(
        ColorSpace colorSpace,
        int bits,
        int redMask,
        int greenMask,
        int blueMask,
        int alphaMask,
        bool isAlphaPremultiplied,
        int dataType
    )
        : base(
            colorSpace,
            alphaMask != 0,
            dataType,
            alphaMask == 0
                ? new[] { redMask, greenMask, blueMask }
                : new[] { redMask, greenMask, blueMask, alphaMask },
            true) {
        _ = bits;
        _ = isAlphaPremultiplied;
        Masks = alphaMask == 0
            ? new[] { redMask, greenMask, blueMask }
            : new[] { redMask, greenMask, blueMask, alphaMask };
    }

    internal int[] GetMasks() => (int[])Masks.Clone();
}

public static class JavaTestXPathConstants {
    public static readonly XmlQualifiedName NODE = new("NODE");
    public static readonly XmlQualifiedName NODESET = new("NODESET");
}

public sealed class JavaTestXPathFactory {
    public static readonly JavaTestXPathFactory Instance = new();

    public JavaTestXPath NewXPath() => new();
}

public sealed class JavaTestXPath {
    public string Evaluate(string expression, object context) {
        ArgumentException.ThrowIfNullOrEmpty(expression);
        var node = context as XmlNode
            ?? throw new ArgumentException("XPath context must be an XML node.", nameof(context));
        return node.SelectSingleNode(expression)?.InnerText ?? string.Empty;
    }

    public object? Evaluate(string expression, object context, XmlQualifiedName returnType) {
        ArgumentException.ThrowIfNullOrEmpty(expression);
        var node = context as XmlNode
            ?? throw new ArgumentException("XPath context must be an XML node.", nameof(context));
        if (returnType == JavaTestXPathConstants.NODESET) {
            return node.SelectNodes(expression);
        }
        if (returnType == JavaTestXPathConstants.NODE) {
            return node.SelectSingleNode(expression);
        }
        return Evaluate(expression, context);
    }
}

static class JavaDiffUtils {
    internal static JavaPatch<T> Diff<T>(IList<T> original, IList<T> revised) {
        var patch = new JavaPatch<T>();
        if (!original.SequenceEqual(revised)) {
            patch.AddDelta(
                new JavaChangeDelta<T>(new JavaChunk<T>(original), new JavaChunk<T>(revised))
            );
        }
        return patch;
    }
}

sealed class JavaPatch<T> {
    readonly List<JavaDelta<T>> deltas = new();

    internal void AddDelta(JavaDelta<T> delta) => this.deltas.Add(delta);

    internal IList<JavaDelta<T>> Deltas => this.deltas;
}

abstract class JavaDelta<T> {
    readonly JavaChunk<T> original;
    readonly JavaChunk<T> revised;

    protected JavaDelta(JavaChunk<T> original, JavaChunk<T> revised) {
        this.original = original;
        this.revised = revised;
    }

    internal JavaChunk<T> Original => this.original;

    internal JavaChunk<T> Revised => this.revised;

    public override string ToString() => $"{this.original} -> {this.revised}";
}

interface IJavaChangeDelta { }

sealed class JavaChangeDelta<T> : JavaDelta<T>, IJavaChangeDelta {
    internal JavaChangeDelta(JavaChunk<T> original, JavaChunk<T> revised)
        : base(original, revised) { }
}

interface IJavaDeleteDelta { }

sealed class JavaDeleteDelta<T> : JavaDelta<T>, IJavaDeleteDelta {
    internal JavaDeleteDelta(JavaChunk<T> original, JavaChunk<T> revised)
        : base(original, revised) { }
}

interface IJavaInsertDelta { }

sealed class JavaInsertDelta<T> : JavaDelta<T>, IJavaInsertDelta {
    internal JavaInsertDelta(JavaChunk<T> original, JavaChunk<T> revised)
        : base(original, revised) { }
}

sealed class JavaChunk<T> {
    readonly IList<T> Lines;

    internal JavaChunk(IList<T> lines) => Lines = new List<T>(lines);

    public override string ToString() => $"[{string.Join(", ", Lines)}]";
}
