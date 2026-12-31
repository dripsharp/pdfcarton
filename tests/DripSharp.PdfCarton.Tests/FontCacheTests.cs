// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Fonts;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Testing;
using DripSharp.Runtime;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// The file with the fonts of the system. These tests have a home folder of their own, with four fonts and
/// a folder for the cache. The settings are global, and no tests here run at the same time.
/// </summary>
public sealed class FontCacheTests : IDisposable {
    const string CacheName = ".pdfbox.cache";

    static readonly string[] Changed = ["os.name", "user.home", "java.io.tmpdir"];

    readonly Dictionary<string, string?> properties =
        Changed.ToDictionary(name => name, JavaCompat.GetProperty);

    readonly string root = Directory.CreateTempSubdirectory("pdfcarton-font-cache-").FullName;
    readonly string home;
    readonly string fonts;
    readonly string temporary;
    readonly string folder;
    readonly string cache;

    public FontCacheTests() {
        home = Path.Combine(root, "home");
        fonts = Path.Combine(home, ".fonts");
        temporary = Path.Combine(root, "tmp");
        folder = Path.Combine(root, "chosen");
        cache = Path.Combine(folder, CacheName);
        foreach (var directory in new[] { fonts, temporary, folder }) {
            Directory.CreateDirectory(directory);
        }
        foreach (var name in new[] {
            "DejaVuSansMono.ttf",
            "NotoMono-Regular.ttf",
            "OpenSans-Regular.pfb",
            "SourceSansProBold.otf",
        }) {
            File.Copy(TestFont(name), Path.Combine(fonts, name));
        }
        // On OS/400, fonts are looked for in the home folder, and in no folder that other systems have.
        JavaCompat.SetProperty("os.name", "OS/400");
        JavaCompat.SetProperty("user.home", home);
        JavaCompat.SetProperty("java.io.tmpdir", temporary);
        PdfCartonSettings.FontCacheDirectory = folder;
    }

    public void Dispose() {
        foreach (var (name, value) in properties) {
            JavaCompat.SetProperty(name, value!);
        }
        PdfCartonSettings.UseFontCache = true;
        PdfCartonSettings.FontCacheDirectory = TestFontCache.Folder;
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;
        Directory.Delete(root, true);
    }

    static string TestFont(string name) =>
        Path.Combine(AppContext.BaseDirectory, "Fixtures", "modules", "fontbox", "fonts", name);

    static FileSystemFontProvider Provider() => new(new FontCache());

    static string Names(FontProvider provider) => string.Join(
        ",",
        provider.FontInfo.Select(info => $"{info.PostScriptName} {info.WeightClass}")
    );

    string[] BuildCache() {
        Provider();
        return File.ReadAllLines(cache);
    }

    string LineOf(string file) => BuildCache().Single(line => line.Contains(file));

    [Fact]
    public void TheOtherTestsDoNotUseTheProfile() {
        var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        Assert.NotEqual(profile, TestFontCache.Folder);
        Assert.StartsWith(Path.GetTempPath(), TestFontCache.Folder);
    }

    [Fact]
    public void AGoodCacheIsRead() {
        var lines = BuildCache();
        var written = File.GetLastWriteTimeUtc(cache);

        var provider = Provider();

        Assert.All(
            provider.FontInfo,
            info => Assert.True(((FileSystemFontProvider.FSFontInfo)info).FromDiskCache)
        );
        Assert.All(provider.FontInfo, info => Assert.True(provider.Check(info)));
        Assert.Equal(lines, File.ReadAllLines(cache));
        Assert.Equal(written, File.GetLastWriteTimeUtc(cache));
    }

    // {0} is a font file.
    [Theory]
    [InlineData("garbage")]
    [InlineData("\0\u0001\ufffd|||")]
    [InlineData("|||||||||||")]
    [InlineData("Name|WOFF||190|0|0|0|0||{0}|0|0")]
    [InlineData("Name|TTF|Adobe|190|0|0|0|0||{0}|0|0")]
    [InlineData("Name|TTF|Adobe-Japan1-x|190|0|0|0|0||{0}|0|0")]
    [InlineData("Name|TTF||weight|0|0|0|0||{0}|0|0")]
    [InlineData("Name|TTF||190|0||0|0||{0}|0|0")]
    [InlineData("Name|TTF||190|0|0|0|0|0102|{0}|0|0")]
    [InlineData("Name|TTF||190|0|0|0|0|zz000000000000000000|{0}|0|0")]
    [InlineData("Name|TTF||190|0|0|0|0||{0}|0|99999999999999999999")]
    public void ACacheWithADamagedLineIsBuiltAgain(string damaged) {
        var lines = BuildCache();
        var names = Names(Provider());
        damaged = string.Format(damaged, Path.Combine(fonts, "NotoMono-Regular.ttf"));

        foreach (var content in new[] { [damaged], lines.Append(damaged), lines.Prepend(damaged) }) {
            File.WriteAllLines(cache, content);

            Assert.Equal(names, Names(Provider()));
            Assert.Equal(lines, File.ReadAllLines(cache));
        }
    }

    [Fact]
    public void ACacheThatIsCutOffIsBuiltAgain() {
        var lines = BuildCache();
        var names = Names(Provider());
        var bytes = File.ReadAllBytes(cache);
        var lastTime = Array.LastIndexOf(bytes, (byte)'|') + 1;

        for (var length = 0; length <= lastTime; length += 37) {
            File.WriteAllBytes(cache, bytes[..length]);

            Assert.Equal(names, Names(Provider()));
            Assert.Equal(lines, File.ReadAllLines(cache));
        }

        // If only the last time is cut off, the checksum still shows that the font is the same.
        File.WriteAllBytes(cache, bytes[..(lastTime + 1)]);
        var provider = Provider();

        Assert.Equal(names, Names(provider));
        Assert.All(
            provider.FontInfo,
            info => Assert.True(((FileSystemFontProvider.FSFontInfo)info).FromDiskCache)
        );
    }

    [Fact]
    public void ACacheThatIsTooLargeIsBuiltAgain() {
        var lines = BuildCache();
        using (var file = File.OpenWrite(cache)) {
            file.SetLength(16_000_001);
        }

        Assert.Equal(4, Provider().FontInfo.Count);
        Assert.Equal(lines, File.ReadAllLines(cache));
    }

    // The size and time of the files are right, so only the fonts themselves show what is wrong.
    [Fact]
    public void ACacheThatExchangesTwoFontsDoesNotGiveTheWrongOne() {
        var lines = BuildCache();
        File.WriteAllText(
            cache,
            File.ReadAllText(cache)
                .Replace("DejaVuSansMono|", "x|")
                .Replace("NotoMono|", "DejaVuSansMono|")
                .Replace("NotoMono-Regular|", "DejaVuSansMono|")
                .Replace("x|", "NotoMono|")
        );
        Assert.NotEqual(lines, File.ReadAllLines(cache));
        var mapper = new FontMapperImpl { Provider = Provider() };

        var mapping = mapper.GetTrueTypeFont("DejaVuSansMono", null);

        Assert.False(mapping.IsFallback);
        Assert.Equal("DejaVuSansMono", mapping.Font.Name);
        Assert.Equal(lines, File.ReadAllLines(cache));
        // The fonts that were not asked for are right too.
        Assert.StartsWith(
            "NotoMono",
            mapper.GetTrueTypeFont(NameIn(lines, "NotoMono"), null).Font.Name
        );
    }

    static string NameIn(string[] lines, string file) =>
        lines.Single(line => line.Contains(file + "-Regular.ttf")).Split('|')[0];

    [Theory]
    [InlineData("TTF", "OTF")]
    [InlineData("TTF", "PFB")]
    public void ACacheWithTheWrongFormatDoesNotStopAFontFromLoading(string right, string wrong) {
        var lines = BuildCache();
        File.WriteAllLines(cache, lines.Select(line => line.Replace($"|{right}|", $"|{wrong}|")));
        var mapper = new FontMapperImpl { Provider = Provider() };

        Assert.Equal("DejaVuSansMono", mapper.GetFontBoxFont("DejaVuSansMono", null).Font.Name);
        Assert.Equal(lines, File.ReadAllLines(cache));
    }

    // It is the only font here for Japanese, but only the cache says so.
    [Fact]
    public void ACacheThatIsWrongAboutTheCharactersOfAFontDoesNotGetItChosen() {
        var line = LineOf("DejaVuSansMono.ttf");
        var fields = line.Split('|');
        fields[5] = "20000";
        File.WriteAllText(cache, File.ReadAllText(cache).Replace(line, string.Join("|", fields)));
        var mapper = new FontMapperImpl { Provider = Provider() };

        var mapping = mapper.GetCIDFont(
            "Unknown",
            new PDFontDescriptor(new COSDictionary()),
            new PDCIDSystemInfo("Adobe", "Japan1", 0)
        );

        Assert.Equal("LiberationSans", mapping.TrueTypeFont.Name);
        Assert.Contains(line, File.ReadAllLines(cache));
    }

    [Fact]
    public void AFontIsComparedWithTheCacheOnlyOnce() {
        var line = LineOf("DejaVuSansMono.ttf");
        var fields = line.Split('|');
        fields[3] = "2bc";
        File.WriteAllText(cache, File.ReadAllText(cache).Replace(line, string.Join("|", fields)));
        var provider = Provider();
        var wrong = provider.FontInfo.Single(info => info.PostScriptName == "DejaVuSansMono");
        Assert.Equal(700, wrong.WeightClass);

        Assert.False(provider.Check(wrong));
        // Another thread can still have it.
        Assert.False(provider.Check(wrong));
        Assert.All(provider.FontInfo, info => Assert.True(provider.Check(info)));
        Assert.Equal(
            400,
            provider.FontInfo.Single(info => info.PostScriptName == "DejaVuSansMono").WeightClass
        );
    }

    [Fact]
    public void ACacheCannotAddAFileThatIsNotASystemFont() {
        var line = LineOf("DejaVuSansMono.ttf");
        var elsewhere = Path.Combine(root, "elsewhere.ttf");
        File.Copy(TestFont("DejaVuSansMono.ttf"), elsewhere);
        var fields = line.Split('|');
        fields[0] = "Elsewhere";
        fields[9] = elsewhere;
        fields[11] = new DateTimeOffset(File.GetLastWriteTimeUtc(elsewhere))
            .ToUnixTimeMilliseconds()
            .ToString();
        File.AppendAllText(cache, string.Join("|", fields) + "\n");

        var provider = Provider();

        Assert.Equal(4, provider.FontInfo.Count);
        Assert.DoesNotContain(provider.FontInfo, info => info.PostScriptName == "Elsewhere");
    }

    [Fact]
    public void WithoutTheCacheNoFileIsReadOrWritten() {
        BuildCache();
        File.WriteAllText(cache, "garbage");
        PdfCartonSettings.UseFontCache = false;
        var before = Directory.GetFileSystemEntries(root, "*", SearchOption.AllDirectories);

        var mapper = new FontMapperImpl { Provider = Provider() };

        Assert.Equal("DejaVuSansMono", mapper.GetTrueTypeFont("DejaVuSansMono", null).Font.Name);
        Assert.Equal("garbage", File.ReadAllText(cache));
        Assert.Equal(
            before,
            Directory.GetFileSystemEntries(root, "*", SearchOption.AllDirectories)
        );
    }

    [Fact]
    public void TheCacheGoesNowhereElseIfTheChosenFolderDoesNotExist() {
        PdfCartonSettings.FontCacheDirectory = Path.Combine(root, "missing");

        Assert.Equal(4, Provider().FontInfo.Count);

        Assert.Empty(Directory.GetFiles(root, CacheName, SearchOption.AllDirectories));
        Assert.False(Directory.Exists(Path.Combine(root, "missing")));
    }

    [Fact]
    public void TheCacheIsInTheHomeFolderByDefault() {
        Assert.True(PdfCartonSettings.UseFontCache);
        PdfCartonSettings.FontCacheDirectory = null;

        Provider();

        Assert.True(File.Exists(Path.Combine(home, CacheName)));
        Assert.False(File.Exists(cache));
    }

    [Fact]
    public void TheFolderIsAFullPath() {
        PdfCartonSettings.FontCacheDirectory = "fonts";

        Assert.Equal(Path.GetFullPath("fonts"), PdfCartonSettings.FontCacheDirectory);
        Assert.Throws<ArgumentException>(() => PdfCartonSettings.FontCacheDirectory = "");
        Assert.Equal(Path.GetFullPath("fonts"), PdfCartonSettings.FontCacheDirectory);
    }

    [Fact]
    public void ThePageThatNeedsTheFontsFirstDoesNotCutTheScanShort() {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        using var budget = PageBudget.Begin();
        Thread.Sleep(100);

        Assert.DoesNotContain("*skip", Names(Provider()));
        Assert.DoesNotContain("*skip", File.ReadAllText(cache));
        Assert.Throws<PageLimitException>(PageBudget.Check);
    }
}
