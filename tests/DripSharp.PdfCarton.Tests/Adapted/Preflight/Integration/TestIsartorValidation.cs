// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace DripSharp.PdfCarton.Preflight.Integration;

public class TestIsartorValidation : System.IDisposable {
    const string RESULTS_FILE = "results.file";

    const string EXPECTED_ERRORS = "isartor.errors";

    const string ISARTOR_FILES = "isartor.files";

    protected internal static readonly ILogger Log = NullLogger.Instance;

    static InvalidFileTester tester = null;

    public TestIsartorValidation() {
        Setup();
    }

    public void Dispose() {
        CloseDown();
    }

    internal static void Setup() {
        tester = new InvalidFileTester(Support.TestPath("preflight", RESULTS_FILE));
    }

    internal static void CloseDown() {
        tester.After();
    }

    internal virtual void Validate(JavaFile path, string expectedError) {
        tester.Validate(path, Support.TestPath("preflight", expectedError));
    }

    protected internal static ICollection<object[]> StopIfExpected() {
        IList<object[]> ret = new List<object[]>();
        ret.Add(new object[] { (object[])null, (object[])null });
        return ret;
    }

    public static ICollection<object[]> InitializeParameters() {
        var isartor = JavaCompat.GetProperty(Support.TestPath("preflight", ISARTOR_FILES));
        if (isartor == null) {
            Log.LogWarning(
                "{ISARTORFILES} (where are isartor pdf files) is not defined.",
                ISARTOR_FILES
            );
            return StopIfExpected();
        }
        var root = Support.TestFile(Support.TestPath("preflight", isartor));
        var expectedPath = JavaCompat.GetProperty(Support.TestPath("preflight", EXPECTED_ERRORS));
        if (expectedPath == null) {
            Log.LogWarning("'expected.errors' not defined, so cannot execute tests");
            return StopIfExpected();
        }
        var expectedFile = Support.TestFile(Support.TestPath("preflight", expectedPath));
        if (!File.Exists(expectedFile.FullName) || !JavaCompat.FileIsFile(expectedFile)) {
            Log.LogWarning(
                "'expected.errors' does not reference valid file, so cannot execute tests : {ExpectedFile}",
                JavaCompat.FileGetAbsolutePath(expectedFile)
            );
            return StopIfExpected();
        }
        var expected = JavaCompat.OpenFileInput(Support.TestPath("preflight", expectedPath));
        var props = new JavaProperties();
        props.Load(expected);
        IOUtils.CloseQuietly(expected);
        IList<object[]> data = new List<object[]>();
        var files = Support.ListFilesObjects(root, new string[] { "pdf" }, true);
        foreach (var @object in files) {
            var file = (JavaFile)@object;
            var fn = file.Name;
            if (props.GetProperty(Support.TestPath("preflight", fn)) != null) {
                var expectedError = JavaCompat.StringTrim(
                    new JavaStringTokenizer(
                        Support.TestPath(
                            "preflight",
                            props.GetProperty(Support.TestPath("preflight", fn))
                        ),
                        Support.TestPath("preflight", "//")
                    ).nextToken()
                );
                data.Add(new object[] { file, expectedError });
            } else {
                Support.ErrorStream.WriteLine(
                    Support.TestPath(
                        "preflight",
                        $"No expected result for this file, will not try to validate : {JavaCompat.FileGetAbsolutePath(file)}"
                    )
                );
            }
        }
        return data;
    }

    public static IEnumerable<object[]> ValidateData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<object>(row[0]),
                Support.TheoryArgument<string>(row[1]),
            };
        }
    }

    [Theory]
    [MemberData(nameof(ValidateData))]
    public void ValidatePath(
        object path,
        string expectedError
    ) { Validate(Support.ToJavaFile(path), expectedError); }
}
