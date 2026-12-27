// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Preflight.Parser;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Preflight;

public class TestValidDirectory {
    internal virtual void Validate(JavaFile target) {
        if (target != null) {
            JavaCompat.@out.WriteLine(target);
            var result = PreflightParser.Validate(target);
            JavaAssertions.True(
                result.IsValid,
                Support.TestPath("preflight", $"Validation of {JavaCompat.StringValueOf(target)}")
            );
        }
    }

    public static ICollection<FileInfo> InitializeParameters() {
        JavaFile directory = null;
        var pdfPath =
            JavaCompat.GetProperty(Support.TestPath("preflight", "pdfa.valid"), (string)null);
        if ("${user.pdfa.valid}" == pdfPath) {
            pdfPath = null;
        }
        if (pdfPath != null) {
            directory = Support.TestFile(Support.TestPath("preflight", pdfPath));
            if (!File.Exists(directory.FullName)) {
                throw new IOException(
                    Support.TestPath(
                        "preflight",
                        $"directory does not exists : {JavaCompat.FileGetAbsolutePath(directory)}"
                    )
                );
            }
            if (!JavaCompat.FileIsDirectory(directory)) {
                throw new IOException(
                    Support.TestPath(
                        "preflight",
                        $"not a directory : {JavaCompat.FileGetAbsolutePath(directory)}"
                    )
                );
            }
        } else {
            Support.ErrorStream.WriteLine(
                Support.TestPath(
                    "preflight",
                    "System property 'pdfa.valid' not defined, will not run TestValidaDirectory"
                )
            );
        }
        if (directory == null) {
            IList<FileInfo> data = new List<FileInfo>(1);
            data.Add(null);
            return data;
        } else {
            var files = JavaCompat.FileListFiles(directory);
            IList<FileInfo> data = new List<FileInfo>(files.Length);
            foreach (var file in files) {
                if (JavaCompat.FileIsFile(file)) {
                    data.Add(file);
                }
            }
            return data;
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
    public void ValidatePath(object target) { Validate(Support.ToJavaFile(target)); }
}
