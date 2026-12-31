using System.Text;
using System.Text.RegularExpressions;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Preflight;
using DripSharp.PdfCarton.Preflight.Parser;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Messages say which object is wrong. They used to hold the text of all that can be reached from it,
/// which took the cube of the file size when many wrong objects share a large part of the file.
/// </summary>
[Collection(nameof(PreflightMessageCollection))]
public sealed class PreflightMessageTests {
    // Object 4 is an array of dictionaries that all have the array. It is in each wrong object.
    const string Graph = "/G 4 0 R";
    const string Form = "/Type/XObject/Subtype/Form/BBox[0 0 9 9]/Resources<<>>";
    const string Image =
        "/Type/XObject/Subtype/Image/Width 1/Height 1/BitsPerComponent 8/ColorSpace/DeviceGray";

    /// <summary>The catalog entries, the page entries, object 7 and what the message has to end with.</summary>
    public static TheoryData<string, string, string, string> WrongObjects => new() {
        {
            "",
            "",
            $"<<{Graph}/Length 3>>\nstream\nabc endstream",
            "Stream length is invalid [defined length=3; actual length=3, starting offset=#"
        },
        {
            "",
            "/Resources<</XObject<</X 7 0 R>>>>",
            Stream($"{Image}{Graph}/SMask/Foo", "a"),
            "Soft Mask must be null or None [COSStream{7 0 R}]"
        },
        {
            "",
            "/Resources<</XObject<</X 7 0 R>>>>",
            Stream($"{Form}{Graph}/Group<</Type/Group/S/Transparency>>", ""),
            "Group has a transparency S entry or the S entry is null [COSStream{7 0 R}]"
        },
        {
            $"/OpenAction<</S/GoToR/F(a)/D[<<{Graph}>>/Fit]>>",
            "",
            "null",
            "must be a page number, but is COSDictionary"
        },
        {
            $"/OpenAction<</S/GoToR/F(a)/D[[<<{Graph}>>]/Fit]>>",
            "",
            "null",
            "must be a page number, but is COSArray"
        },
        // Other objects are still shown.
        {
            "/OpenAction<</S/GoToR/F(a)/D[(b)/Fit]>>",
            "",
            "null",
            "must be a page number, but is COSString{b}"
        },
        {
            "/OpenAction<</S/GoToR/F(a)/D[7 0 R/Fit]>>",
            "",
            $"<<{Graph}>>",
            "must be a page number, but is COSObject{7 0 R}"
        },
        {
            "/Outlines<</First 7 0 R/Last 7 0 R/Count 1>>",
            "",
            $"<</Title(a)/Prev<<{Graph}>>>>",
            "/Prev of first object COSObject{7 0 R} on a level is COSDictionary, but shouldn't exist"
        },
        {
            "/OutputIntents[<</S/GTS_PDFA1/OutputConditionIdentifier(a)"
                + $"/DestOutputProfile<<{Graph}>>>>]",
            "",
            "null",
            "OutputIntent object should be a reference: COSDictionary"
        },
        {
            "",
            "/Resources<</Font<</F<</Type/Font/Subtype/TrueType/BaseFont/A/FontDescriptor 7 0 R>>>>>>/Contents 8 0 R",
            $"<</Type<<{Graph}>>/FontName/A>>",
            "/Type in FontDescriptor must be /FontDescriptor, but is COSDictionary"
        },
        {
            "",
            "/Resources<<>>/Contents 7 0 R",
            Stream("", "<</A[1]>> cs"),
            "The operand COSDictionary for colorSpace operator cs doesn't have the expected type"
        },
        // The messages of the document classes, which preflight repeats.
        {
            "",
            "/Resources<</Shading<</S<</ShadingType 2/ColorSpace 7 0 R>>>>>>",
            $"<<{Graph}>>",
            "Expected a name or array but got: COSDictionary{7 0 R}"
        },
        {
            "",
            "/Resources<</Shading<</S<</ShadingType 2/ColorSpace[/Indexed/DeviceRGB 1 7 0 R]>>>>>>",
            $"[<<{Graph}>>]",
            "Unknown type for lookup table COSArray{7 0 R}"
        },
        {
            "",
            "/Annots[<</Type/Annot/Subtype/Link/Rect[0 0 9 9]/F 4/Dest 7 0 R>>]",
            $"<<{Graph}>>",
            "can't convert to Destination COSDictionary{7 0 R}"
        },
        {
            "",
            "/Resources<</Shading<</S<</ShadingType 2/ColorSpace[/Separation/A 7 0 R 6 0 R]>>>>>>",
            "[/DeviceN[/A/B]/DeviceRGB 6 0 R<</Colorants<</C[/Separation/C/DeviceRGB"
                + $"<</FunctionType 2/N 1/Domain[0 1]/C0[<<{Graph}>>]>>]>>>>]",
            "less output parameters (1) than the alternate colorspace DeviceN (2)"
        },
    };

    [Theory]
    [MemberData(nameof(WrongObjects))]
    public void MessagesNameTheWrongObject(
        string catalog,
        string page,
        string wrong,
        string expected
    ) {
        var pdf = File(
            1,
            catalog,
            page,
            "<</FunctionType 2/N 1/Domain[0 1]/Range[0 1]/C0[0]/C1[1]>>",
            wrong,
            Stream("", "BT /F 1 Tf (a) Tj ET")
        );
        var details =
            Errors(pdf).Select(error => Regex.Replace(error.Details, "offset=[0-9]+$", "offset=#"));
        Assert.Contains(
            details,
            detail => detail.Contains(expected) && !detail.Contains("COSInt{")
        );
    }

    // Preflight took 25 seconds for the first of these with 2,000, and 8 times as long with twice as many.
    [Theory]
    [InlineData("streams with a wrong length", 10_000)]
    [InlineData("streams with a wrong length", 10)]
    [InlineData("color spaces that are dictionaries", 10_000)]
    public async Task ManyWrongObjectsCanShareALargePartOfTheFile(string attack, int limit) {
        const int count = 3_000;
        const int first = 5 + count;
        string Entries(string value) => string.Concat(
            Enumerable
                .Range(first, count)
                .Select(number => $"/N{number} {string.Format(value, number)}")
        );
        var (page, wrong, message) = attack switch {
            "streams with a wrong length" => (
                "",
                $"<<{Graph}/Length 3>>\nstream\nabc endstream",
                "Stream length is invalid"
            ),
            _ => (
                $"/Resources<</Shading<<{Entries("<</ShadingType 2/ColorSpace {0} 0 R>>")}>>>>",
                $"<<{Graph}>>",
                "Expected a name or array"
            ),
        };
        var pdf = File(count, "", page, [.. Enumerable.Repeat(wrong, count)]);

        var errors = await InTime(() => Errors(pdf, limit));

        var found = errors.Count(error => error.Details.Contains(message));
        if (limit < count) {
            Assert.InRange(found, 1, limit);
        } else {
            Assert.Equal(count, found);
        }
    }

    // The text of a dictionary looked for each object in a list of all the ones before it.
    [Fact]
    public async Task TheTextOfADictionaryTakesLinearTime() {
        const int count = 200_000;
        var array = new COSArray();
        var dictionary = new COSDictionary();
        dictionary.SetItem(COSName.A, array);
        for (var i = 0; i < count; i++) {
            array.Add(new COSArray());
        }
        array.Add(dictionary);

        var text = await InTime(dictionary.ToString);

        var empty = string.Concat(Enumerable.Repeat("COSArray{};", count));
        Assert.Equal(
            $"COSDictionary{{COSName{{A}}:COSArray{{{empty}hash:{dictionary.GetHashCode()};}};}}",
            text
        );
    }

    /// <summary>Fails if it takes longer. Its thread is then left behind.</summary>
    static Task<T> InTime<T>(Func<T> get) {
        var cancellation = TestContext.Current.CancellationToken;
        return Task.Factory
            .StartNew(get, cancellation, TaskCreationOptions.LongRunning, TaskScheduler.Default)
            .WaitAsync(TimeSpan.FromSeconds(30), cancellation);
    }

    static IList<ValidationResult.ValidationError> Errors(byte[] pdf, int limit = 10_000) {
        var configuration = PreflightConfiguration.CreatePdfA1BConfiguration();
        configuration.MaxErrors = limit;
        using var input = new RandomAccessReadBuffer(pdf);
        using var document =
            (PreflightDocument)new PreflightParser(input).Parse(Format.PdfA1b, configuration);
        return document.Validate().ErrorsList;
    }

    /// <summary>A file with so many dictionaries in the array. The other objects are after them.</summary>
    static byte[] File(int dictionaries, string catalog, string page, params string[] objects) {
        var shared =
            string.Concat(Enumerable.Range(5, dictionaries).Select(number => $"{number} 0 R "));
        return HostileFileTests.Numbered([
            Bytes($"<</Type/Catalog/Pages 2 0 R{catalog}>>"),
            Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"),
            Bytes($"<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]{page}>>"),
            Bytes($"[{shared}]"),
            .. Enumerable.Range(0, dictionaries).Select(i => Bytes($"<</I {i}/A 4 0 R>>")),
            .. objects.Select(Bytes),
        ]);
    }

    static string Stream(string entries, string data) =>
        $"<<{entries}/Length {data.Length}>>\nstream\n{data}\nendstream";

    static byte[] Bytes(string text) => Encoding.Latin1.GetBytes(text);
}

// Not beside other tests: these have time limits, and others measure the memory of the whole process.
[CollectionDefinition(nameof(PreflightMessageCollection), DisableParallelization = true)]
public sealed class PreflightMessageCollection { }
