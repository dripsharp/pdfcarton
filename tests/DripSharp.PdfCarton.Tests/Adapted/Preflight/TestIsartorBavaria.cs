// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Preflight.Parser;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Preflight;

public class TestIsartorBavaria : System.IDisposable {
    const string FILTER_FILE = "isartor.filter";

    const string SKIP_BAVARIA = "skip-bavaria";

    static Stream isartorResultFile = null;

    public TestIsartorBavaria() {
        BeforeClass();
    }

    public void Dispose() {
        AfterClass();
    }

    public static ICollection<object[]> InitializeParameters() {
        var filter = JavaCompat.GetProperty(Support.TestPath("preflight", FILTER_FILE));
        var skipBavaria = JavaCompat.GetProperty(Support.TestPath("preflight", SKIP_BAVARIA));
        var f = Support.TestFile(
            Support.TestPath("preflight", "src/test/resources/expected_errors.txt")
        );
        var expected = JavaCompat.OpenFileInput(f);
        var props = new JavaProperties();
        props.Load(expected);
        IOUtils.CloseQuietly(expected);
        IList<object[]> data = new List<object[]>();
        var isartor = Support.TestFile(Support.TestPath("preflight", "target/pdfs/Isartor"));
        if (JavaCompat.FileIsDirectory(isartor)) {
            var pdfFiles = Support.ListFilesObjects(isartor, new string[] { "pdf", "PDF" }, true);
            foreach (var pdfFile in pdfFiles) {
                var fn = ((JavaFile)pdfFile).Name;
                if (filter == null || fn.Contains(filter)) {
                    var path = props.GetProperty(Support.TestPath("preflight", fn));
                    var error = JavaCompat.StringTrim(
                        new JavaStringTokenizer(
                            Support.TestPath("preflight", path),
                            Support.TestPath("preflight", "//")
                        ).nextToken()
                    );
                    var errTab = JavaCompat.StringSplit(error, ",", 0);
                    ISet<string> errorSet = new HashSet<string>(JavaCompat.AsList(errTab));
                    data.Add(new object[] { pdfFile, errorSet });
                }
            }
        } else {
            JavaAssertions.Fail("Assertion failed.");
        }
        if ("false" == skipBavaria) {
            var bavaria =
                Support.TestFile(Support.TestPath("preflight", "target/pdfs/Bavaria testsuite"));
            if (JavaCompat.FileIsDirectory(bavaria)) {
                var pdfFiles =
                    Support.ListFilesObjects(bavaria, new string[] { "pdf", "PDF" }, true);
                foreach (var pdfFile in pdfFiles) {
                    var fn = ((JavaFile)pdfFile).Name;
                    if (filter == null || fn.Contains(filter)) {
                        var path = props.GetProperty(Support.TestPath("preflight", fn));
                        ISet<string> errorSet = new HashSet<string>();
                        if (path.Length != 0) {
                            var error = JavaCompat.StringTrim(
                                new JavaStringTokenizer(
                                    Support.TestPath("preflight", path),
                                    Support.TestPath("preflight", "//")
                                ).nextToken()
                            );
                            JavaCompat.AddAll(
                                errorSet,
                                JavaCompat.AsList(JavaCompat.StringSplit(error, ",", 0))
                            );
                        }
                        data.Add(new object[] { pdfFile, errorSet });
                    }
                }
            } else {
                JavaAssertions.Fail("Assertion failed.");
            }
        } else {
            JavaCompat.@out.WriteLine(
                Support.TestPath(
                    "preflight",
                    "Bavaria tests are skipped. You can enable them in Maven with -Dskip-bavaria=false"
                )
            );
            JavaCompat.@out.WriteLine(
                Support.TestPath(
                    "preflight",
                    "About the tests: http://www.pdflib.com/knowledge-base/pdfa/validation-report/"
                )
            );
        }
        return data;
    }

    internal static void BeforeClass() {
        var irp = JavaCompat.GetProperty(Support.TestPath("preflight", "isartor.results.path"));
        if (irp != null) {
            var f = Support.TestFile(Support.TestPath("preflight", irp));
            if (File.Exists(f.FullName) && JavaCompat.FileIsFile(f)) {
                JavaCompat.FileDelete(f);
                isartorResultFile = JavaCompat.OpenFileOutput(f);
            } else {
                if (!File.Exists(f.FullName)) {
                    isartorResultFile = JavaCompat.OpenFileOutput(f);
                } else {
                    throw new ArgumentException(
                        Support.TestPath("preflight", $"Invalid result file : {irp}")
                    );
                }
            }
        }
    }

    internal static void AfterClass() {
        if (isartorResultFile != null) {
            IOUtils.CloseQuietly(isartorResultFile);
        }
    }

    internal virtual void Validate(JavaFile file, ISet<string> expectedErrorSet) {
        var result = PreflightParser.Validate(file);
        if (result != null) {
            if (expectedErrorSet.Count == 0) {
                ISet<string> errorSet = new HashSet<string>();
                foreach (var error in result.ErrorsList) {
                    errorSet.Add(error.ErrorCode);
                }
                var message = new StringBuilder();
                message.Append(Support.TestPath("preflight", file.Name));
                message.Append(
                    Support.TestPath("preflight", " : PDF/A file should be valid, but has error")
                );
                if (errorSet.Count > 1) {
                    message.Append('s');
                }
                message.Append(':');
                foreach (var errMsg in errorSet) {
                    message.Append(' ');
                    message.Append(Support.TestPath("preflight", errMsg));
                }
                JavaAssertions.True(
                    result.IsValid,
                    Support.TestPath("preflight", message.ToString())
                );
                JavaAssertions.True(
                    result.ErrorsList.Count == 0,
                    Support.TestPath("preflight", message.ToString())
                );
            } else {
                JavaAssertions.False(
                    result.IsValid,
                    Support.TestPath(
                        "preflight",
                        $"{file.Name} : PDF/A file should be invalid (expected {JavaCompat.StringValueOf(expectedErrorSet)})"
                    )
                );
                JavaAssertions.True(
                    result.ErrorsList.Count > 0,
                    Support.TestPath("preflight", $"{file.Name} : Should find at least one error")
                );
                bool logged = false;
                bool allFound = true;
                foreach (var expectedError in expectedErrorSet) {
                    bool oneFound = false;
                    foreach (var error in result.ErrorsList) {
                        if (error.ErrorCode == expectedError) {
                            oneFound = true;
                        }
                        if (isartorResultFile != null && !logged) {
                            var log = $"{JavaCompat.ReplaceOrdinal(file.Name,
                ".pdf", "")}#{error.ErrorCode}#{error.Details}\n";
                            JavaCompat.OutputStreamWrite(
                                isartorResultFile,
                                JavaCompat.StringGetBytes(log, Encoding.UTF8)
                            );
                        }
                    }
                    if (!oneFound) {
                        allFound = false;
                        break;
                    }
                    logged = true;
                }
                if (!allFound) {
                    ISet<string> errorSet = new HashSet<string>();
                    foreach (var error in result.ErrorsList) {
                        errorSet.Add(error.ErrorCode);
                    }
                    var message = new StringBuilder();
                    foreach (var errMsg in errorSet) {
                        if (message.Length > 0) {
                            message.Append(", ");
                        }
                        message.Append(Support.TestPath("preflight", errMsg));
                    }
                    JavaAssertions.Fail("Assertion failed.");
                }
            }
        }
    }

    public static IEnumerable<object[]> ValidateData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<object>(row[0]),
                Support.TheoryArgument<ISet<string>>(row[1]),
            };
        }
    }

    [Theory]
    [MemberData(nameof(ValidateData))]
    public void ValidatePath(
        object file,
        ISet<string> expectedErrorSet
    ) { Validate(Support.ToJavaFile(file), expectedErrorSet); }
}
