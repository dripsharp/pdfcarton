using System.Reflection;
using System.Runtime.Loader;
using DripSharp.PdfCarton;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
#if !PDFCARTON_PACKAGE_PROBE
using Xunit;
#endif

namespace DripSharp.PdfCarton.ReleaseSmoke;

#if !PDFCARTON_PACKAGE_PROBE
public sealed class ReleaseSmokePdfTests {
    [Fact]
    public void FontCacheFallbackPreservesJavaFileSemantics() => FontCacheRegression.RunAll();

    [Fact]
    public void DocumentCreationSaveAndReloadExposeObservableBehavior() {
        var file =
            Path.Combine(Path.GetTempPath(), $"pdfcarton-release-document-{Guid.NewGuid():N}.pdf");
        try {
            using (var document = new PDDocument()) {
                document.DocumentInformation.Title = "PdfCarton release smoke";
                document.AddPage(new PDPage(PDRectangle.A4));
                document.Save(file);
            }

            Assert.True(new FileInfo(file).Length > 100);
            using var reopened = Loader.LoadPDF(new FileInfo(file));
            Assert.Equal(1, reopened.NumberOfPages);
            Assert.Equal("PdfCarton release smoke", reopened.DocumentInformation.Title);
            Assert.Equal(PDRectangle.A4.Width, reopened.GetPage(0).MediaBox.Width);
            Assert.Equal(PDRectangle.A4.Height, reopened.GetPage(0).MediaBox.Height);
        } finally {
            File.Delete(file);
        }
    }

    [Fact]
    public void PromotedJavaRegressionCasesMatchStoredObservations() {
        var fixture =
            Path.Combine(AppContext.BaseDirectory, "Fixtures", "promoted-regressions.tsv");
        var lines = File.ReadAllLines(fixture);
        Assert.Equal(
            "layer\tfamily\tcase\tstep\toperation\tjava-contract\t"
                + "upstream-reference\texpected-exception\texpected-result\t"
                + "expected-state\targuments",
            lines[0]
        );

        var cases = lines
            .Skip(1)
            .Select(line => line.Split('\t'))
            .Where(fields => fields[0] == "public-pdfcarton")
            .ToArray();
        var regression = Assert.Single(cases);
        Assert.Equal(11, regression.Length);
        Assert.Equal("cos-identity", regression[1]);
        Assert.Equal("integer-cache", regression[2]);
        Assert.Equal("get", regression[4]);
        Assert.Equal("none", regression[7]);
        Assert.Equal("n:", regression[9]);

        var value = int.Parse(
            regression[10].Substring(2),
            System.Globalization.CultureInfo.InvariantCulture
        );
        string observation =
            ReferenceEquals(COSInteger.Get(value), COSInteger.Get(value)) ? "i:1" : "i:0";
        Assert.Equal(regression[8], observation);
    }
}
#endif

// Shared by the mandatory shipped smoke tests and the isolated one-package
// consumer. Each case loads fresh product statics before setting properties.
static class FontCacheRegression {
    internal static void RunAll() {
        RuntimeBoundaryRegression.RunAll();
        foreach (var scenario in new[] {
            "empty-home",
            "empty-both",
            "valid-cache",
            "valid-home",
            "missing-cache",
            "file-home",
            "nul-home",
            "spaces-cache",
        }) {
            var context = new IsolatedFonts();
            try {
                var assembly = context.LoadFromAssemblyPath(typeof(FontCacheRegression).Assembly.Location);
                assembly
                    .GetType(typeof(FontCacheRegression).FullName!, true)!
                    .GetMethod(nameof(ExecuteCase), BindingFlags.NonPublic | BindingFlags.Static)!
                    .Invoke(null, new object[] { scenario });
            } catch (TargetInvocationException error) when (error.InnerException is not null) {
                System.Runtime.ExceptionServices.ExceptionDispatchInfo
                    .Capture(error.InnerException)
                    .Throw();
                throw;
            } finally { context.Unload(); }
        }
    }

    sealed class IsolatedFonts : AssemblyLoadContext {
        readonly AssemblyDependencyResolver resolver = new(typeof(FontCacheRegression).Assembly.Location);

        internal IsolatedFonts() : base(isCollectible: true) { }

        protected override Assembly? Load(AssemblyName name) {
            var path = resolver.ResolveAssemblyToPath(name);
            return path is null ? null : LoadFromAssemblyPath(path);
        }

        protected override nint LoadUnmanagedDll(string name) {
            var path = resolver.ResolveUnmanagedDllToPath(name);
            return path is null ? 0 : LoadUnmanagedDllFromPath(path);
        }
    }

    static void ExecuteCase(string scenario) {
        if (scenario == "spaces-cache" && OperatingSystem.IsWindows()) {
            return;
        }
        var root = Path.Combine(
            Path.GetTempPath(),
            "pdfcarton-font-cache-" + Guid.NewGuid().ToString("N")
        );
        var temp = Path.Combine(root, "temporary");
        var home = Path.Combine(root, "home");
        var cache = Path.Combine(root, "cache");
        Directory.CreateDirectory(temp);
        Directory.CreateDirectory(home);
        Directory.CreateDirectory(cache);
        var plainFile = Path.Combine(root, "ordinary-file");
        File.WriteAllText(plainFile, "not a directory");
        string? cacheSetting = null;
        string homeSetting = "";
        var expected = temp;
        switch (scenario) {
            case "empty-home": break;
            case "empty-both": cacheSetting = ""; break;
            case "valid-cache": cacheSetting = cache; expected = cache; break;
            case "valid-home": homeSetting = home; expected = home; break;
            case "missing-cache":
                cacheSetting = Path.Combine(root, "missing");
                homeSetting = home;
                expected = home;
                break;
            case "file-home": homeSetting = plainFile; break;
            case "nul-home": homeSetting = "bad\0path"; break;
            case "spaces-cache":
                cacheSetting = Path.Combine(root, " ");
                Directory.CreateDirectory(cacheSetting);
                expected = cacheSetting;
                break;
            default: throw new ArgumentException(scenario);
        }
        try {
            // TestFontCache sets it, and it comes before the properties.
            PdfCartonSettings.FontCacheDirectory = null;
            var runtime = typeof(DripSharp.PdfCarton.IO.RandomAccessReadBuffer).Assembly.GetType(
                "DripSharp.Runtime.JavaCompat",
                true
            )!;
            var properties =
                (IDictionary<string, string>)
                    runtime
                        .GetField("SystemProperties", BindingFlags.NonPublic | BindingFlags.Static)!
                        .GetValue(null)!;
            properties.Remove("pdfbox.fontcache");
            if (cacheSetting is not null) {
                properties["pdfbox.fontcache"] = cacheSetting;
            }
            properties["user.home"] = homeSetting;
            properties["java.io.tmpdir"] = temp;
            // Exercise discovery and initialization without repeatedly hashing
            // every installed font; checksum behavior has separate coverage.
            properties["pdfbox.fontcache.skipchecksums"] = "true";

            // Public font initialization must complete with these properties.
            var font = new PDType1Font(Standard14Fonts.FontName.Helvetica);
            using var document = new PDDocument();
            var page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            using (var content = new PDPageContentStream(document, page)) {
                content.BeginText();
                content.SetFont(font, 12);
                content.NewLineAtOffset(40, 700);
                content.ShowText("Font cache fallback");
                content.EndText();
            }
            var output = Path.Combine(root, "font.pdf");
            document.Save(output);
            using var reopened = Loader.LoadPDF(new FileInfo(output));
            if (reopened.NumberOfPages != 1) {
                throw new Exception("Font PDF roundtrip failed: " + scenario);
            }

            // Observe the chosen directory even on hosts with no installed
            // fonts, where upstream legitimately does not create a cache.
            var provider = typeof(PDDocument).Assembly.GetType(
                "DripSharp.PdfCarton.PdModel.Font.FileSystemFontProvider",
                true
            )!;
            var instance = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(provider);
            var selected = provider
                .GetProperty("DiskCacheFile", BindingFlags.Instance | BindingFlags.NonPublic)!
                .GetValue(instance)!;
            if (Path.GetFullPath(selected.ToString()!) != Path.Combine(expected, ".pdfbox.cache")) {
                throw new Exception("Wrong cache directory: " + scenario + ": " + selected);
            }
        } finally { Directory.Delete(root, true); }
    }
}

// These assertions also run in the isolated combined-package consumer. Reflection
// reaches compatibility internals without adding a public testing/configuration API.
static class RuntimeBoundaryRegression {
    const BindingFlags Static = BindingFlags.Static | BindingFlags.NonPublic;
    const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;

    internal static void RunAll() {
        var io = typeof(DripSharp.PdfCarton.IO.RandomAccessReadBuffer).Assembly;
        var ioCompat = io.GetType("DripSharp.Runtime.JavaCompat", true)!;
        var fileType = io.GetType("DripSharp.Runtime.JavaFile", true)!;

        foreach (var text in new[] {
            "file:/C:/Windows/Fonts/font%20name.ttf",
            "file:/tmp/font%25name.ttf",
            "file:relative.ttf",
            "file:///C:",
            "http:///example",
            "https://example.test/a/%2e%2e/b",
            "file://server/share/font.ttf",
        }) {
            var uri = (Uri)Call(ioCompat, "CreateUri", typeof(string), text)!;
            Equal(text, Call(ioCompat, "UriToString", typeof(Uri), uri), "URI spelling");
            if (text.StartsWith("file:/C:/", StringComparison.Ordinal)
                || text.StartsWith("file:/tmp/", StringComparison.Ordinal)
            ) {
                var roundtrip = Call(ioCompat, "NewJavaFile", typeof(Uri), uri)!;
                var path = Uri.UnescapeDataString(text.Substring("file:".Length));
                if (OperatingSystem.IsWindows()) {
                    if (path.Length > 2 && path[2] == ':') {
                        path = path.Substring(1);
                    }
                    path = path.Replace('/', '\\');
                }
                Equal(path, roundtrip.ToString(), "File URI pathname");
            } else if (text == "file:relative.ttf"
                || text.StartsWith("file://server", StringComparison.Ordinal)
            ) {
                try {
                    Call(ioCompat, "NewJavaFile", typeof(Uri), uri);
                    throw new InvalidOperationException("Invalid Java File URI was accepted: " + text);
                } catch (ArgumentException) { }
            }
        }

        // A real host pathname exercises FileToUri, including the drive URI
        // carrier on Windows. Exact text assertions above also run on macOS.
        var filename = Path.Combine(Path.GetTempPath(), "font name%#é.ttf");
        var file = Call(ioCompat, "NewJavaFile", typeof(string), filename)!;
        var fileUri = (Uri)Call(ioCompat, "FileToUri", fileType, file)!;
        var restored = Call(ioCompat, "NewJavaFile", typeof(Uri), fileUri)!;
        Equal(filename, restored.ToString(), "FileToUri roundtrip");
    }

    static object? Call(Type type, string method, Type argumentType, object argument) {
        try {
            return type
                .GetMethod(method, Static, null, new[] { argumentType }, null)!
                .Invoke(null, new[] { argument });
        } catch (TargetInvocationException error) when (error.InnerException is not null) {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo
                .Capture(error.InnerException)
                .Throw();
            throw;
        }
    }

    static void Equal(object? expected, object? actual, string operation) {
        if (!Equals(expected, actual)) {
            throw new InvalidOperationException($"{operation}: expected <{expected}>, got <{actual}>.");
        }
    }
}
