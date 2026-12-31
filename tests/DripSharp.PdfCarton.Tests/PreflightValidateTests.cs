using System.Text;
using System.Xml;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Preflight;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Preflight.Parser;
using DripSharp.PdfCarton.Preflight.Process;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// <see cref="PreflightParser.Validate(FileInfo)"/> gives a result for a damaged file, where it threw
/// what the validation ran into, and closes the file whatever happens.
/// </summary>
public sealed class PreflightValidateTests : IDisposable {
    const int Deep = 3000;
    const string Tint = "<</FunctionType 2/N 1/Domain[0 1]/C0[0 0 0]/C1[1 1 1]>>";
    const string Popup = "/Type/Annot/Subtype/Popup/Rect[0 0 9 9]/F 4";
    const string Unknown = PreflightConstants.ErrorUnknownError;
    const string Processing = PreflightConstants.ErrorPdfProcessing;
    const string Outlines = PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid;
    const string BadDictionary = PreflightConstants.ErrorSyntaxDictInvalid;
    const string BadColorSpace = PreflightConstants.ErrorGraphicInvalidColorSpace;
    const string Early = "The validation ended early with ";

    readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("preflight-validate-");

    public void Dispose() => folder.Delete(true);

    /// <summary>The entries of the catalog and the page, the objects from 4, and the error.</summary>
    public static TheoryData<string, string, string[], string, string> DamagedFiles => new() {
        {
            "/Metadata 4 0 R",
            "",
            [Stream("/Type/Metadata/Subtype/XML", Xmp("end="))],
            Unknown,
            Early + "ValidationException: Unable to parse font metadata"
        },
        // Direct entries where the outline must have references.
        {
            "/Outlines 4 0 R",
            "",
            ["<</First 5 0 R/Last 5 0 R/Count 1>>", "<</Title(a)/Parent 4 0 R/Next<</Title(b)>>>>"],
            Outlines,
            "/Next entry must be an indirect object"
        },
        {
            "/Outlines 4 0 R",
            "",
            [
                "<</First 5 0 R/Last 6 0 R/Count 2>>",
                "<</Title(a)/Parent 4 0 R/Next 6 0 R>>",
                "<</Title(b)/Parent 4 0 R/Prev<</Title(a)>>>>",
            ],
            Outlines,
            "/Prev entry must be an indirect object"
        },
        {
            "",
            "/Resources<</Font[1]>>",
            [],
            PreflightConstants.ErrorFontsInvalidData,
            "The Font entry of the resources must be a dictionary, but is COSArray"
        },
        {
            "/OutputIntents[1]",
            "",
            [],
            PreflightConstants.ErrorGraphicOutputIntentInvalidEntry,
            "OutputIntent object is null or isn't a dictionary"
        },
        // Its color needs the profile, which is looked for in the output intents.
        {
            "/OutputIntents[1]",
            $"/Annots[<<{Popup}/C[1 0 0]>>]",
            [],
            PreflightConstants.ErrorAnnotForbiddenColor,
            "Annotation uses a Color profile"
        },
        {
            "",
            "/Annots[4 0 R]",
            [$"<<{Popup}/Popup 5 0 R>>", $"<<{Popup}/Popup 4 0 R>>"],
            BadDictionary,
            "The Popup entries of an Annotation are a cycle"
        },
        {
            "",
            "/Annots[4 0 R]",
            Chain(20_000, next => $"<<{Popup}{(next > 0 ? $"/Popup {next} 0 R" : "")}>>"),
            BadDictionary,
            "Popup annotations are nested over 200 levels"
        },
        {
            "/Outlines<</First 4 0 R/Last 4 0 R/Count 1>>",
            "",
            Chain(
                Deep,
                next => $"<</Title(a){(next > 0 ? $"/First {next} 0 R/Last {next} 0 R/Count 1" : "")}>>"
            ),
            Outlines,
            "Outline items are nested over 200 levels"
        },
        {
            "/AcroForm<</Fields[4 0 R]>>",
            "",
            Chain(Deep, next => $"<</T(a){(next > 0 ? $"/Kids[{next} 0 R]" : "/FT/Tx")}>>"),
            Processing,
            "Fields are nested over 200 levels"
        },
        {
            "/AcroForm<</Fields[4 0 R]>>",
            "",
            Chain(20_000, next => $"<</T(a){(next > 0 ? $"/Parent {next} 0 R" : "/FT/Tx")}>>"),
            Processing,
            "Fields are nested over 200 levels"
        },
        {
            "",
            "/Resources<</XObject<</F 4 0 R>>>>",
            Chain(
                Deep,
                next => Stream(
                    "/Type/XObject/Subtype/Form/BBox[0 0 9 9]/Resources<<"
                        + $"{(next > 0 ? $"/XObject<</F {next} 0 R>>" : "")}>>",
                    ""
                )
            ),
            Processing,
            "Objects are nested over 200 levels"
        },
        {
            "",
            "/Resources<</Pattern<</P 4 0 R>>>>",
            Chain(
                Deep,
                next => Stream(
                    "/PatternType 1/PaintType 1/TilingType 1/BBox[0 0 9 9]/XStep 9/YStep 9/Resources<<"
                        + $"{(next > 0 ? $"/Pattern<</P {next} 0 R>>" : "")}>>",
                    ""
                )
            ),
            Processing,
            "Objects are nested over 200 levels"
        },
        ColorSpace(
            Chain(
                Deep,
                next => $"[/Separation/A {(next > 0 ? $"{next} 0 R" : "/DeviceRGB")}{Tint}]"
            )
        ),
        ColorSpace($"[/Separation/A 4 0 R{Tint}]"),
        ColorSpace($"[/Separation/A/C{Tint}]"),
        ColorSpace("[/Indexed 4 0 R 1<000000ffffff>]"),
        ColorSpace("[/Pattern 4 0 R]"),
        ColorSpace("<</ColorSpace 5 0 R>>", "<</ColorSpace 4 0 R>>"),
        ColorSpace("[/ICCBased 5 0 R]", Stream("/N 3/Alternate 4 0 R", "damaged")),
        ColorSpace($"[/DeviceN[/A]4 0 R{Tint}]"),
        ColorSpace($"[/DeviceN[/A]/DeviceRGB{Tint}<</Process<</ColorSpace 4 0 R/Components[/A]>>>>]"),
        ColorSpace($"[/DeviceN[/A]/DeviceRGB{Tint}<</Colorants<</A[/Separation/A 4 0 R{Tint}]>>>>]"),
        {
            "",
            $"/Resources<</ColorSpace<</DefaultRGB[/Separation/A/DeviceRGB{Tint}]>>>>",
            [],
            BadColorSpace,
            "Color spaces are nested over 200 levels"
        },
        {
            "",
            "/Resources<</Shading<</S<</ShadingType 2/ColorSpace 4 0 R>>>>>>",
            [$"[/Separation/A 4 0 R{Tint}]"],
            PreflightConstants.ErrorGraphicInvalidUnknownColorSpace,
            "Color spaces are nested over 200 levels"
        },
    };

    static TheoryDataRow<string, string, string[], string, string> ColorSpace(params string[] objects) => new(
        "",
        "/Resources<</ColorSpace<</C 4 0 R>>>>",
        objects,
        BadColorSpace,
        "Color spaces are nested over 200 levels"
    );

    [Theory]
    [MemberData(nameof(DamagedFiles))]
    public void ADamagedFileGivesAResultWithTheError(
        string catalog,
        string page,
        string[] objects,
        string code,
        string message
    ) {
        var file = Write(Pdf(catalog, page, objects));

        var result = Validate(file);

        Assert.False(result.IsValid);
        // Once, though each level and each use could report it again.
        var error = Assert.Single(
            result.ErrorsList,
            error => error.ErrorCode == code && error.Details.Contains(message)
        );
        Assert.Equal(page == "" ? null : 0, error.PageNumber);
        AssertIsClosed(file);
    }

    // None of these is nested too deeply, or in itself.
    [Theory]
    [InlineData("/ColorSpace<</DefaultRGB/DeviceRGB/C/DeviceRGB>>", "null")]
    [InlineData("/ColorSpace<</DefaultRGB[/DeviceRGB]/C[/DeviceRGB]>>", "null")]
    [InlineData("/ColorSpace<</DefaultGray 4 0 R/C 4 0 R>>", "[/CalGray<</WhitePoint[1 1 1]>>]")]
    [InlineData("/ColorSpace<</C[/Indexed 4 0 R 1<0001>]/D[/Pattern 4 0 R]>>", "/DeviceGray")]
    [InlineData("/ColorSpace<</C[/Indexed 4 0 R 1<0001>]/D 4 0 R/E 4 0 R>>", "/DeviceGray")]
    // This name is always the Pattern color space, never the one that the resources give it.
    [InlineData("/ColorSpace<</Pattern/Pattern>>", "null")]
    [InlineData("/ColorSpace<</Pattern[/Pattern]/C/Pattern>>", "null")]
    [InlineData("/ColorSpace<</Pattern 4 0 R/DefaultRGB/Pattern/C/DeviceRGB>>", "/Pattern")]
    [InlineData("/ColorSpace<</DefaultRGB 4 0 R/C/DeviceRGB>>", "<</ColorSpace/DeviceRGB>>")]
    [InlineData("/ColorSpace<</DefaultRGB 4 0 R/C/DeviceRGB>>", "<</ColorSpace[/DeviceRGB]>>")]
    public void OrdinaryColorSpacesAreNotNestedTooDeeply(string resources, string shared) {
        var result = Validate(Write(Pdf("", $"/Resources<<{resources}>>", shared)));

        Assert.DoesNotContain(result.ErrorsList, error => error.Details.Contains("nested over"));
        Assert.DoesNotContain(result.ErrorsList, error => error.ErrorCode == Unknown);
    }

    /// <summary>
    /// Reading these ends, but checking a device color space goes on with the default one, which
    /// has the device color space in it.
    /// </summary>
    [Theory]
    [InlineData("/DefaultRGB 6 0 R", "/DeviceRGB", "/DeviceGray", "/DeviceRGB")]
    [InlineData("/DefaultGray 6 0 R", "/DeviceGray", "/DeviceRGB", "/DeviceGray")]
    [InlineData("/DefaultCMYK 6 0 R", "/DeviceCMYK", "/DeviceRGB", "/DeviceCMYK")]
    [InlineData("/DefaultRGB 6 0 R/DefaultGray 7 0 R", "/DeviceRGB", "/DeviceCMYK", "/DeviceGray")]
    [InlineData("/DefaultGray 6 0 R/DefaultCMYK 7 0 R", "/DeviceGray", "/DeviceRGB", "/DeviceCMYK")]
    public void ADefaultColorSpaceThatNeedsItselfIsAnError(
        string defaults,
        string used,
        string alternate,
        string process
    ) {
        string DeviceN(string itsProcess) =>
            $"[/DeviceN[/A]{alternate}{Tint}<</Process<</ColorSpace{itsProcess}/Components[/A]>>>>]";
        var file = Write(
            WithProfile(
                $"/ColorSpace<<{defaults}>>/Shading<</S<</ShadingType 2/ColorSpace{used}>>>>",
                DeviceN(process),
                DeviceN(used)
            )
        );

        var result = Validate(file);

        Assert.False(result.IsValid);
        var error =
            Assert.Single(result.ErrorsList, error => error.Details.Contains("needs itself"));
        Assert.Equal(BadColorSpace, error.ErrorCode);
        Assert.Equal(0, error.PageNumber);
        Assert.DoesNotContain(result.ErrorsList, error => error.Details.Contains("ended early"));
        AssertIsClosed(file);
    }

    // A device color space as the default one is just that, as when it is read.
    [Theory]
    [InlineData("/DefaultRGB/DeviceRGB", "/DeviceRGB", true)]
    [InlineData("/DefaultGray/DeviceGray", "/DeviceGray", true)]
    [InlineData("/DefaultRGB/DeviceGray/DefaultGray/DeviceRGB", "/DeviceRGB", true)]
    [InlineData("/DefaultCMYK/DeviceRGB/DefaultRGB/DeviceCMYK", "/DeviceCMYK", false)]
    [InlineData("/DefaultCMYK/DeviceCMYK", "/DeviceCMYK", false)]
    public void ADeviceColorSpaceCanBeADefaultOne(string defaults, string used, bool isAllowed) {
        var resources = $"/ColorSpace<<{defaults}>>/Shading<</S<</ShadingType 2/ColorSpace{used}>>>>";

        var errors = Validate(Write(WithProfile(resources))).ErrorsList;

        Assert.DoesNotContain(errors, error => error.Details.Contains("ended early"));
        Assert.DoesNotContain(errors, error => error.ErrorCode == BadColorSpace);
        Assert.Equal(
            !isAllowed,
            errors.Any(error => error.ErrorCode == PreflightConstants.ErrorGraphicInvalidColorSpaceCmyk)
        );
    }

    [Theory]
    [InlineData(200, false)]
    [InlineData(201, true)]
    public void TheLimitIsOnTheLevels(int levels, bool isOver) {
        var outline = Pdf(
            "/Outlines<</First 4 0 R/Last 4 0 R/Count 1>>",
            "",
            Chain(
                levels,
                next => $"<</Title(a){(next > 0 ? $"/First {next} 0 R/Last {next} 0 R/Count 1" : "")}>>"
            )
        );
        var fields = Pdf(
            "/AcroForm<</Fields[4 0 R]>>",
            "",
            Chain(levels, next => $"<</T(a){(next > 0 ? $"/Kids[{next} 0 R]" : "/FT/Tx")}>>")
        );
        // The names of a device color space are not levels of the file, but one is counted.
        var colorSpaces = Pdf(
            "",
            "/Resources<</ColorSpace<</C 4 0 R>>>>",
            Chain(
                levels - 1,
                next => $"[/Separation/A {(next > 0 ? $"{next} 0 R" : "/DeviceRGB")}{Tint}]"
            )
        );

        foreach (var pdf in new[] { outline, fields, colorSpaces }) {
            Assert.Equal(
                isOver,
                Validate(Write(pdf)).ErrorsList.Any(error => error.Details.Contains("nested over"))
            );
        }
    }

    [Theory]
    [InlineData("not a PDF")]
    [InlineData("%PDF-1.4\n1 0 obj\n<<>>\nendobj\nxref\n0 1\n0000000000 65535 f \ntrailer\n<<>>\nstartxref\n999999\n%%EOF\n")]
    public void AFileThatCannotBeParsedIsClosed(string text) {
        var file = Write(Encoding.Latin1.GetBytes(text));

        var result = Validate(file);

        Assert.False(result.IsValid);
        Assert.Equal(PreflightConstants.ErrorSyntaxCommon, result.ErrorsList[^1].ErrorCode);
        AssertIsClosed(file);

        // Nobody else can close the file here either.
        Assert.Throws<SyntaxValidationException>(() => new PreflightParser(file).Parse());
        Assert.Throws<SyntaxValidationException>(() => new PreflightParser(file.FullName).Parse());
        AssertIsClosed(file);
    }

    [Fact]
    public void AFailedParserLeavesTheSourceOfItsCallerOpen() {
        using var source = new RandomAccessReadBuffer("not a PDF"u8.ToArray());

        Assert.Throws<SyntaxValidationException>(() => new PreflightParser(source).Parse());

        Assert.False(source.IsClosed);
    }

    [Fact]
    public void AMissingFileIsStillAnException() => Assert.ThrowsAny<IOException>(() =>
        PreflightParser.Validate(new FileInfo(Path.Combine(folder.FullName, "missing.pdf")))
    );

    [Theory]
    [InlineData(typeof(InvalidCastException))]
    [InlineData(typeof(NullReferenceException))]
    [InlineData(typeof(IOException))]
    [InlineData(typeof(InsufficientExecutionStackException))]
    [InlineData(typeof(PageLimitException), "time")]
    [InlineData(typeof(TypeInitializationException), "Type", null)]
    public void AnUnexpectedExceptionIsTheLastError(Type type, params object?[] arguments) {
        var file = Write(Pdf("/OutputIntents[1]", ""));

        var result = Failing(file, (Exception)Activator.CreateInstance(type, arguments)!);

        Assert.False(result.IsValid);
        Assert.Equal(
            [
                PreflightConstants.ErrorSyntaxHeader,
                PreflightConstants.ErrorGraphicOutputIntentInvalidEntry,
                Unknown,
            ],
            result.ErrorsList.Select(error => error.ErrorCode)
        );
        Assert.Contains(Early + type.Name, result.ErrorsList[^1].Details);
        Assert.IsType(type, result.ErrorsList[^1].Cause);
        AssertIsClosed(file);
    }

    [Fact]
    public void OnlyRunningOutOfMemoryReachesTheCallerAndTheFileIsClosed() {
        var file = Write(Pdf("", ""));
        var error = new OutOfMemoryException();

        Assert.Same(error, Record.Exception(() => Failing(file, error)));

        AssertIsClosed(file);
    }

    [Fact]
    public void AReportWithControlCharactersCanBeWritten() {
        // Too long for PDF/A, so that the error has the name.
        const string name = "#01#02#1F#3Cx#3E&amp;#5D#5D#3E";
        var file = Write(Pdf($"/{name}{new string('A', 200)} 1", ""));

        var report = new XmlResultParser().Validate(file);

        var text = new StringBuilder();
        using (var writer = XmlWriter.Create(text)) {
            report.WriteTo(writer);
        }
        var read = new XmlDocument();
        read.LoadXml(text.ToString());
        Assert.Contains(
            read.SelectNodes("//details")!.Cast<XmlNode>(),
            details => details.InnerText.Contains(@"\u0001\u0002\u001F<x>&amp;]]>AAA")
        );
        AssertIsClosed(file);
    }

    [Fact]
    public void AReportHasOnlyCharactersOfXml() {
        // Not the data of a theory, which has no place for half a surrogate pair.
        AssertReport("\0a\uFFFF", @"\u0000a\uFFFF");
        AssertReport("a\uD83D", @"a\uD83D");
        AssertReport("\uDE00\uD83D\uDE00\t\n<", "\\uDE00\uD83D\uDE00\t\n<");
    }

    static void AssertReport(string details, string expected) {
        var document = new XmlDocument();
        var report = document.CreateElement("preflight");
        var result = new ValidationResult(new ValidationResult.ValidationError("1") { Details = details });

        new XmlResultParser().CreateResponseWithError(document, "type", result, report);
        var skeleton = new XmlResultParser().GenerateResponseSkeleton(document, details, 1);

        Assert.Equal(expected, report.SelectSingleNode("//details")!.InnerText);
        Assert.Equal(expected, skeleton.GetAttribute("name"));
    }

    [Theory]
    [InlineData("[(a)(b)]", "[(b)(a)]", true)]
    [InlineData("[(a)(a)]", "[(a)(b)]", true)]
    [InlineData("[(a)(b)]", "[(a)(c)]", false)]
    [InlineData("[1(b)]", "[(a)(b)]", false)]
    [InlineData("[(a)(b)]", "[(a)1]", false)]
    [InlineData("(a)", "[(a)]", false)]
    public void TheIdentifiersOfALinearizedFileAreCompared(
        string first,
        string last,
        bool isEqual
    ) {
        var file = Write(Linearized(first, last));

        var errors = Validate(file).ErrorsList;

        Assert.Equal(
            !isEqual,
            errors.Any(error => error.ErrorCode == PreflightConstants.ErrorSyntaxTrailerIdConsistency)
        );
        Assert.DoesNotContain(errors, error => error.ErrorCode == Unknown);
        AssertIsClosed(file);
    }

    // 100,000 on each side would be 5,000,000,000 comparisons.
    [Fact]
    public async Task LongIdentifiersAreComparedInLinearTime() {
        const int count = 100_000;
        static COSDictionary Trailer(IEnumerable<int> values) {
            var id = new COSArray();
            foreach (var value in values) {
                id.Add(new COSString($"{value}"));
            }
            var trailer = new COSDictionary();
            trailer.SetItem(COSName.Id, id);
            return trailer;
        }
        var first = Trailer(Enumerable.Range(0, count));
        var last = Trailer(Enumerable.Range(0, count).Reverse());
        var cancellation = TestContext.Current.CancellationToken;

        var isEqual = await Task.Factory
            .StartNew(
                () => new TrailerValidationProcess().CompareIds(first, last),
                cancellation,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default
            )
            .WaitAsync(TimeSpan.FromSeconds(10), cancellation);

        Assert.True(isEqual);
    }

    static Exception? toThrow;

    sealed class FailingProcess : AbstractProcess {
        public override void Validate(PreflightContext context) => throw toThrow!;
    }

    /// <summary>Validates the catalog, and then fails.</summary>
    static ValidationResult Failing(FileInfo file, Exception error) {
        toThrow = error;
        var configuration = new PreflightConfiguration();
        configuration.ReplaceProcess("catalog", typeof(CatalogValidationProcess));
        configuration.ReplaceProcess("failing", typeof(FailingProcess));
        configuration.ReplacePageProcess(
            PreflightConfiguration.ActionsProcess,
            typeof(EmptyValidationProcess)
        );
        return PreflightParser.Validate(file, configuration);
    }

    /// <summary>With the usual stack, as a larger one could hold all the levels.</summary>
    static ValidationResult Validate(FileInfo file) {
        ValidationResult? result = null;
        Exception? error = null;
        var thread = new Thread(
            () => error = Record.Exception(() => { result = PreflightParser.Validate(file); }),
            maxStackSize: 1024 * 1024
        ) {
            IsBackground = true,
        };
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "It takes too long.");
        Assert.Null(error);
        return result!;
    }

    // Deleting alone would succeed on Linux, and with some ways to open a file on Windows.
    static void AssertIsClosed(FileInfo file) {
        using (file.Open(FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
        var copy = new FileInfo(file.FullName + ".moved");
        File.Move(file.FullName, copy.FullName);
        File.Move(copy.FullName, file.FullName);
    }

    FileInfo Write(byte[] pdf) {
        var path = Path.Combine(folder.FullName, $"{Guid.NewGuid()}.pdf");
        File.WriteAllBytes(path, pdf);
        return new FileInfo(path);
    }

    /// <summary>Objects from 4 that each have the number of the next one, or 0 in the last.</summary>
    static string[] Chain(int count, Func<int, string> build) => [
        .. Enumerable.Range(4, count).Select(i => build(i < count + 3 ? i + 1 : 0)),
    ];

    static byte[] Pdf(string catalog, string page, params string[] objects) =>
        HostileFileTests.Numbered([
            Bytes($"<</Type/Catalog/Pages 2 0 R{catalog}>>"),
            Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"),
            Bytes($"<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]{page}>>"),
            .. objects.Select(Bytes),
        ]);

    /// <summary>With an RGB profile as the output intent, and the other objects from 6.</summary>
    static byte[] WithProfile(string resources, params string[] objects) {
        var profile = IccRenderFixtures.Signed(IccRenderFixtures.RgbGammaProfile());
        return Pdf(
            "/OutputIntents[4 0 R]",
            $"/Resources<<{resources}>>",
            [
                "<</Type/OutputIntent/S/GTS_PDFA1/OutputConditionIdentifier(a)/Info(a)/DestOutputProfile 5 0 R>>",
                Stream("/N 3", Encoding.Latin1.GetString(profile)),
                .. objects,
            ]
        );
    }

    /// <summary>Two trailers, in the order in which they are in the file.</summary>
    static byte[] Linearized(string first, string last) {
        string Build(int length) {
            var text = new StringBuilder("%PDF-1.4\n%\u00e2\u00e3\u00cf\u00d3\n");
            var offsets = new List<int>();
            void Add(string body) {
                offsets.Add(text.Length);
                text.Append($"{offsets.Count} 0 obj\n{body}\nendobj\n");
            }
            Add($"<</Linearized 1/L {length:D10}/H[0 0]/O 4/E 0/N 1/T 0>>");
            Add("<</Type/Catalog/Pages 3 0 R>>");
            Add("<</Type/Pages/Kids[4 0 R]/Count 1>>");
            Add("<</Type/Page/Parent 3 0 R/MediaBox[0 0 9 9]/Resources<<>>>>");
            var previous = text.Length;
            text.Append($"xref\n0 1\n0000000000 65535 f \ntrailer\n<</Size 5/Root 2 0 R/ID {first}>>\n");
            var xref = text.Length;
            text.Append("xref\n1 4\n");
            offsets.ForEach(offset => text.Append($"{offset:D10} 00000 n \n"));
            text.Append($"trailer\n<</Size 5/Root 2 0 R/Prev {previous}/ID {last}>>\n");
            text.Append($"startxref\n{xref}\n%%EOF\n");
            return text.ToString();
        }
        return Bytes(Build(Build(0).Length));
    }

    static string Xmp(string end) => "<?xpacket begin=\"\" id=\"W5M0MpCehiHzreSzNTczkc9d\"?><x:xmpmeta xmlns:x=\"adobe:ns:meta/\">"
        + "<rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\"/></x:xmpmeta>"
        + $"<?xpacket {end}?>";

    static string Stream(string entries, string data) =>
        $"<<{entries}/Length {data.Length}>>\nstream\n{data}\nendstream";

    static byte[] Bytes(string text) => Encoding.Latin1.GetBytes(text);
}
