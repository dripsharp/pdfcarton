// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Globalization;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class CFFParserTest {
    static CFFType1Font testCFFType1Font = null;

    internal static void LoadCFFFont() {
        var fonts = ReadFont(Support.TestPath("fontbox", "target/fonts/SourceSansProBold.otf"));
        testCFFType1Font = (CFFType1Font)fonts[0];
    }

    [Fact]
    public void TestFontname() {
        JavaAssertions.Equal("SourceSansPro-Bold", testCFFType1Font.Name, null);
    }

    [Fact]
    public void TestFontBBox() {
        var fontBBox = testCFFType1Font.FontBBox;
        JavaAssertions.NotNull(fontBBox, "FontBBox must not be null");
        JavaAssertions.Equal(-231.0F, fontBBox.LowerLeftX, null);
        JavaAssertions.Equal(-384.0F, fontBBox.LowerLeftY, null);
        JavaAssertions.Equal(1223.0F, fontBBox.UpperRightX, null);
        JavaAssertions.Equal(974.0F, fontBBox.UpperRightY, null);
    }

    [Fact]
    public void TestFontMatrix() {
        var fontMatrix = testCFFType1Font.FontMatrix;
        JavaAssertions.NotNull(fontMatrix, "FontMatrix must not be null");
        AssertNumberList(
            Support.TestPath(
                "fontbox",
                $"FontMatrix values are different than expected{JavaCompat.StringValueOf(fontMatrix)}"
            ),
            new float[] { 0.001F, 0.0F, 0.0F, 0.001F, 0.0F, 0.0F },
            fontMatrix
        );
    }

    [Fact]
    public void TestCharset() {
        var charset = testCFFType1Font.Charset;
        JavaAssertions.NotNull(charset, "Charset must not be null");
        JavaAssertions.False(charset.IsCIDFont, "isCIDFont has to be false");
        JavaAssertions.Equal(
            "Format1Charset",
            ((object)charset).GetType().Name,
            "Charset is not an instance of Format1Charset"
        );
        JavaAssertions.Equal(
            ".notdef",
            charset.GetNameForGID(0),
            "Unexpected value for gid2name mapping"
        );
        JavaAssertions.Equal(
            "space",
            charset.GetNameForGID(1),
            "Unexpected value for gid2name mapping"
        );
        JavaAssertions.Equal(
            "F",
            charset.GetNameForGID(7),
            "Unexpected value for gid2name mapping"
        );
        JavaAssertions.Equal(
            "jcircumflex",
            charset.GetNameForGID(300),
            "Unexpected value for gid2name mapping"
        );
        JavaAssertions.Equal(
            "infinity",
            charset.GetNameForGID(700),
            "Unexpected value for gid2name mapping"
        );
        JavaAssertions.Equal(0, charset.GetSIDForGID(0), "Unexpected value for gid2sid mapping");
        JavaAssertions.Equal(1, charset.GetSIDForGID(1), "Unexpected value for gid2sid mapping");
        JavaAssertions.Equal(39, charset.GetSIDForGID(7), "Unexpected value for gid2sid mapping");
        JavaAssertions.Equal(
            585,
            charset.GetSIDForGID(300),
            "Unexpected value for gid2sid mapping"
        );
        JavaAssertions.Equal(
            872,
            charset.GetSIDForGID(700),
            "Unexpected value for gid2sid mapping"
        );
        JavaAssertions.Equal(
            0,
            charset.GetSID(Support.TestPath("fontbox", ".notdef")),
            "Unexpected value for name2sid mapping"
        );
        JavaAssertions.Equal(1, charset.GetSID("space"), "Unexpected value for name2sid mapping");
        JavaAssertions.Equal(39, charset.GetSID("F"), "Unexpected value for name2sid mapping");
        JavaAssertions.Equal(
            585,
            charset.GetSID("jcircumflex"),
            "Unexpected value for name2sid mapping"
        );
        JavaAssertions.Equal(
            872,
            charset.GetSID("infinity"),
            "Unexpected value for name2sid mapping"
        );
    }

    [Fact]
    public void VoidEncoding() {
        var encoding = testCFFType1Font.Encoding;
        JavaAssertions.NotNull(encoding, "Encoding must not be null");
        JavaAssertions.InstanceOf<CFFStandardEncoding>(
            encoding,
            "Encoding is not an instance of CFFStandardEncoding"
        );
    }

    [Fact]
    public void TestCharStringBytess() {
        var charStringBytes = testCFFType1Font.CharStringBytes;
        JavaAssertions.False(charStringBytes.Count == 0, null);
        JavaAssertions.Equal(824, testCFFType1Font.NumCharStrings, null);
        JavaAssertions.Equal(
            new byte[] { (byte)0xFC, (byte)15, (byte)14 },
            charStringBytes[1],
            "Other char strings byte values than expected"
        );
        JavaAssertions.Equal(
            new byte[] {
                (byte)72,
                (byte)29,
                (byte)0xF3,
                (byte)29,
                (byte)0xF7,
                (byte)0xB6,
                (byte)0xF7,
                (byte)43,
                (byte)3,
                (byte)33,
                (byte)29,
                (byte)14,
            },
            charStringBytes[16],
            "Other char strings byte values than expected"
        );
        JavaAssertions.Equal(
            new byte[] {
                (byte)0xD7,
                (byte)88,
                (byte)29,
                (byte)0xD1,
                (byte)0xF7,
                (byte)12,
                (byte)1,
                (byte)0x85,
                (byte)10,
                (byte)3,
                (byte)35,
                (byte)29,
                (byte)0xF7,
                (byte)0xCE,
                (byte)0xF7,
                (byte)62,
                (byte)0xF7,
                (byte)3,
                (byte)10,
                (byte)85,
                (byte)0xC8,
                (byte)61,
                (byte)10,
            },
            charStringBytes[195],
            "Other char strings byte values than expected"
        );
        JavaAssertions.Equal(
            new byte[] {
                (byte)0xFB,
                (byte)0xBB,
                (byte)0xC3,
                (byte)0xF8,
                (byte)28,
                (byte)1,
                (byte)0xF7,
                (byte)57,
                (byte)0xD9,
                (byte)0xBF,
                (byte)29,
                (byte)14,
            },
            charStringBytes[525],
            "Other char strings byte values than expected"
        );
        JavaAssertions.Equal(
            new byte[] {
                (byte)107,
                (byte)0xD0,
                (byte)10,
                (byte)0xF7,
                (byte)20,
                (byte)0xF7,
                (byte)123,
                (byte)3,
                (byte)0xF7,
                (byte)0x90,
                (byte)0xF8,
                (byte)0xD2,
                (byte)21,
                (byte)0xF6,
                (byte)115,
                (byte)10,
            },
            charStringBytes[738],
            "Other char strings byte values than expected"
        );
    }

    [Fact]
    public void TestGlobalSubrIndex() {
        var globalSubrIndex = testCFFType1Font.GlobalSubrIndex;
        JavaAssertions.False(globalSubrIndex.Count == 0, null);
        JavaAssertions.Equal(278, globalSubrIndex.Count, null);
        JavaAssertions.Equal(
            new byte[] {
                (byte)21,
                (byte)0xBA,
                (byte)0xAD,
                (byte)0xAB,
                (byte)0xB8,
                (byte)0xB8,
                (byte)105,
                (byte)0xAB,
                (byte)92,
                (byte)91,
                (byte)105,
                (byte)107,
                (byte)10,
                (byte)0xAD,
                (byte)0xF7,
                (byte)62,
                (byte)10,
            },
            globalSubrIndex[12],
            "Other global subr index values than expected"
        );
        JavaAssertions.Equal(
            new byte[] { (byte)58, (byte)122, (byte)29, (byte)0xFB, (byte)48, (byte)6, (byte)11 },
            globalSubrIndex[120],
            "Other global subr index values than expected"
        );
        JavaAssertions.Equal(
            new byte[] {
                (byte)68,
                (byte)80,
                (byte)29,
                (byte)0xD3,
                (byte)0xF7,
                (byte)16,
                (byte)0xF8,
                (byte)0xA4,
                (byte)119,
                (byte)11,
            },
            globalSubrIndex[253],
            "Other global subr index values than expected"
        );
    }

    [Fact]
    public void TestDeltaLists() {
        var blues = JavaCompat.CastList<IConvertible>(
            JavaCompat.MapGet(testCFFType1Font.PrivateDict, "BlueValues")
        );
        AssertNumberList(
            Support.TestPath(
                "fontbox",
                $"Blue values are different than expected: {JavaCompat.StringValueOf(blues)}"
            ),
            new int[] { -12, 0, 496, 508, 578, 590, 635, 647, 652, 664, 701, 713 },
            blues
        );
        var otherBlues = JavaCompat.CastList<IConvertible>(
            JavaCompat.MapGet(testCFFType1Font.PrivateDict, "OtherBlues")
        );
        AssertNumberList(
            Support.TestPath(
                "fontbox",
                $"Other blues are different than expected: {JavaCompat.StringValueOf(otherBlues)}"
            ),
            new int[] { -196, -184 },
            otherBlues
        );
        var familyBlues = JavaCompat.CastList<IConvertible>(
            JavaCompat.MapGet(testCFFType1Font.PrivateDict, "FamilyBlues")
        );
        AssertNumberList(
            Support.TestPath(
                "fontbox",
                $"Other blues are different than expected: {JavaCompat.StringValueOf(familyBlues)}"
            ),
            new int[] { -12, 0, 486, 498, 574, 586, 638, 650, 656, 668, 712, 724 },
            familyBlues
        );
        var familyOtherBlues = JavaCompat.CastList<IConvertible>(
            JavaCompat.MapGet(testCFFType1Font.PrivateDict, "FamilyOtherBlues")
        );
        AssertNumberList(
            Support.TestPath(
                "fontbox",
                $"Other blues are different than expected: {JavaCompat.StringValueOf(familyOtherBlues)}"
            ),
            new int[] { -217, -205 },
            familyOtherBlues
        );
        var stemSnapH = JavaCompat.CastList<IConvertible>(
            JavaCompat.MapGet(testCFFType1Font.PrivateDict, "StemSnapH")
        );
        AssertNumberList(
            Support.TestPath(
                "fontbox",
                $"StemSnapH values are different than expected: {JavaCompat.StringValueOf(stemSnapH)}"
            ),
            new int[] { 115 },
            stemSnapH
        );
        var stemSnapV = JavaCompat.CastList<IConvertible>(
            JavaCompat.MapGet(testCFFType1Font.PrivateDict, "StemSnapV")
        );
        AssertNumberList(
            Support.TestPath(
                "fontbox",
                $"StemSnapV values are different than expected: {JavaCompat.StringValueOf(stemSnapV)}"
            ),
            new int[] { 146, 150 },
            stemSnapV
        );
    }

    [Fact]
    public void TestMultiThreadParse() {
        var latch = new CountdownEvent(2);
        var pathRunner1 = new PathRunner(latch, this);
        var pathRunner2 = new PathRunner(latch, this);
        var wasCalled = new JavaAtomicBoolean(false);
        Action<JavaTestThread, Exception> handler = (t, e) => wasCalled.Set(true);
        var thread1 = new JavaTestThread(pathRunner1);
        thread1.SetUncaughtExceptionHandler(handler);
        var thread2 = new JavaTestThread(pathRunner2);
        thread2.SetUncaughtExceptionHandler(handler);
        thread1.Start();
        thread2.Start();
        latch.Wait(TestContext.Current.CancellationToken);
        JavaAssertions.False(wasCalled.Get(), null);
    }

    internal class PathRunner {
        internal readonly CountdownEvent latch = null;

        internal PathRunner(CountdownEvent latch, CFFParserTest outer) {
            this.outer = outer;

            this.latch = latch;
        }

        public virtual void Run() {
            try {
                for (char i = (char)33; (int)i < 126; i++) {
                    testCFFType1Font.GetPath(
                        Support.TestPath("fontbox", JavaCompat.StringValueOf(i))
                    );
                }
            } catch (Exception e) when (e is not TypeInitializationException) {
                throw new InvalidOperationException(null, e);
            } finally {
                this.latch.Signal();
            }
        }

        static PathRunner() {
            LoadCFFFont();
        }

        readonly CFFParserTest outer;

        public static implicit operator Action(PathRunner value) => value.Run;
    }

    static IList<CFFFont> ReadFont(string filename) {
        var randomAccessRead =
            new RandomAccessReadBufferedFile(Support.TestPath("fontbox", filename));
        var parser = new CFFParser();
        return parser.Parse(randomAccessRead);
    }

    void AssertNumberList(string message, int[] expected, IList<IConvertible> found) {
        JavaAssertions.Equal(expected.Length, found.Count, Support.TestPath("fontbox", message));
        for (int i = 0; i < expected.Length; i++) {
            JavaAssertions.Equal(
                expected[i],
                JavaCompat.NumberIntValue(found[i]),
                Support.TestPath("fontbox", message)
            );
        }
    }

    void AssertNumberList(string message, float[] expected, IList<IConvertible> found) {
        JavaAssertions.Equal(expected.Length, found.Count, Support.TestPath("fontbox", message));
        for (int i = 0; i < expected.Length; i++) {
            JavaAssertions.Equal(
                expected[i],
                Convert.ToSingle(found[i], CultureInfo.InvariantCulture),
                Support.TestPath("fontbox", message)
            );
        }
    }

    static CFFParserTest() {
        LoadCFFFont();
    }
}
