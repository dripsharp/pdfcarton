// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Preflight.Parser;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Preflight;

public class TestInvalidDirectory {
    internal virtual void Validate(JavaFile target) {
        if (target != null) {
            JavaCompat.@out.WriteLine(target);
            var result = PreflightParser.Validate(target);
            JavaAssertions.False(
                result.IsValid,
                Support.TestPath("preflight", $"Test of {JavaCompat.StringValueOf(target)}")
            );
        }
    }

    public static ICollection<FileInfo> InitializeParameters() {
        JavaFile directory = null;
        var pdfPath =
            JavaCompat.GetProperty(Support.TestPath("preflight", "pdfa.invalid"), (string)null);
        if ("${user.pdfa.invalid}" == pdfPath) {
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
                    "System property 'pdfa.invalid' not defined, will not run TestValidaDirectory"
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

    public static IEnumerable<object[]> __Data_96304bcc76199075() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] { Support.TheoryArgument<object>(row[0]) };
        }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_96304bcc76199075))]
    public void __Upstream_0726210838_2eb90c1cace5df2a(object target) {
        try {
            Validate(Support.ToJavaFile(target));
        } finally { }
    }
}
