// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Preflight.Parser;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace DripSharp.PdfCarton.Preflight.Integration;

public class TestValidFiles : System.IDisposable {
    const string RESULTS_FILE = "results.file";

    const string ISARTOR_FILES = "valid.files";

    protected internal static Stream IsartorResultFile = null;

    internal JavaFile path = null;

    protected internal static readonly ILogger Log = NullLogger.Instance;

    protected internal ILogger Logger = null;

    public TestValidFiles() {
        BeforeClass();
    }

    public void Dispose() {
        AfterClass();
    }

    protected internal static ICollection<FileInfo> StopIfExpected() {
        IList<FileInfo> ret = new List<FileInfo>();
        ret.Add(null);
        return ret;
    }

    public static ICollection<FileInfo> InitializeParameters() {
        var isartor = JavaCompat.GetProperty(Support.TestPath("preflight", ISARTOR_FILES));
        if (isartor == null || isartor.Length == 0) {
            Log.LogWarning(
                "{ISARTORFILES} (where are isartor pdf files) is not defined.",
                ISARTOR_FILES
            );
            return StopIfExpected();
        }
        var root = Support.TestFile(Support.TestPath("preflight", isartor));
        IList<FileInfo> data = new List<FileInfo>();
        var files = Support.ListFilesObjects(root, new string[] { "pdf" }, true);
        foreach (var @object in files) {
            var file = (JavaFile)@object;
            data.Add(file);
        }
        return data;
    }

    internal static void BeforeClass() {
        var irp = JavaCompat.GetProperty(Support.TestPath("preflight", RESULTS_FILE));
        if (irp == null) {
            Support.ErrorStream.WriteLine("No result file defined, will use standard error");
            IsartorResultFile = Support.ErrorStream;
        } else {
            IsartorResultFile = JavaCompat.OpenFileOutput(Support.TestPath("preflight", irp));
        }
    }

    internal static void AfterClass() {
        IOUtils.CloseQuietly(IsartorResultFile);
    }

    internal virtual void Validate(JavaFile path) {
        this.Logger = NullLogger.Instance;
        if (path == null) {
            this.Logger.LogWarning("This is an empty test");
            return;
        }
        var result = PreflightParser.Validate(path);
        JavaAssertions.False(
            result.IsValid,
            Support.TestPath(
                "preflight",
                $"{JavaCompat.StringValueOf(path)} : Isartor file should be invalid ({JavaCompat.StringValueOf(path)})"
            )
        );
        JavaAssertions.True(
            result.ErrorsList.Count > 0,
            Support.TestPath(
                "preflight",
                $"{JavaCompat.StringValueOf(path)} : Should find at least one error"
            )
        );
        if (result.ErrorsList.Count > 0) {
            JavaAssertions.Fail("Assertion failed.");
        }
    }

    public static IEnumerable<object[]> ValidateData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] { Support.TheoryArgument<object>(row[0]) };
        }
    }

    [Theory]
    [MemberData(nameof(ValidateData))]
    public void ValidatePath(object path) { Validate(Support.ToJavaFile(path)); }
}
