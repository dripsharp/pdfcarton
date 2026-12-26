// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Preflight.Parser;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace DripSharp.PdfCarton.Preflight.Integration;

public class InvalidFileTester {
    static readonly ILogger LOG = NullLogger.Instance;

    protected internal Stream OutputResult = null;

    internal JavaFile path = null;

    public InvalidFileTester(string resultKeyFile) {
        Before(Support.TestPath("preflight", resultKeyFile));
    }

    public void Validate(FileInfo path, string expectedError) {
        if (path == null) {
            LOG.LogWarning("This is an empty test");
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
        bool found = false;
        if (expectedError != null) {
            foreach (var error in result.ErrorsList) {
                if (error.ErrorCode == expectedError) {
                    found = true;
                    if (this.OutputResult == null) {
                        break;
                    }
                }
                if (this.OutputResult != null) {
                    var log = $"{JavaCompat.ReplaceOrdinal(path.Name,
            ".pdf", "")}#{error.ErrorCode}#{error.Details}\n";
                    JavaCompat.OutputStreamWrite(
                        this.OutputResult,
                        JavaCompat.StringGetBytes(log, Encoding.UTF8)
                    );
                }
            }
        }
        if (result.ErrorsList.Count > 0) {
            if (expectedError == null) {
                LOG.LogInformation(
                    "File invalid as expected (no expected code) :{Path}",
                    JavaCompat.FileGetAbsolutePath(this.path)
                );
            } else {
                if (!found) {
                    var message = new StringBuilder(100);
                    message
                        .Append(JavaCompat.StringValueOf(path))
                        .Append(
                            Support.TestPath(
                                "preflight",
                                " : Invalid error code returned. Expected "
                            )
                        );
                    message.Append(Support.TestPath("preflight", expectedError)).Append(", found ");
                    foreach (var error in result.ErrorsList) {
                        message.Append(Support.TestPath("preflight", error.ErrorCode)).Append(" ");
                    }
                    JavaAssertions.Fail("Assertion failed.");
                }
            }
        } else {
            JavaAssertions.Equal(
                $"{JavaCompat.StringValueOf(path)} : Invalid error code returned.",
                expectedError,
                Support.TestPath("preflight", result.ErrorsList[0].ErrorCode)
            );
        }
    }

    public virtual void Before(string resultKeyFile) {
        var irp = JavaCompat.GetProperty(Support.TestPath("preflight", resultKeyFile));
        if (irp == null) {
            this.OutputResult = Support.ErrorStream;
        } else {
            this.OutputResult = JavaCompat.OpenFileOutput(Support.TestPath("preflight", irp));
        }
    }

    public virtual void After() {
        IOUtils.CloseQuietly(this.OutputResult);
    }
}
