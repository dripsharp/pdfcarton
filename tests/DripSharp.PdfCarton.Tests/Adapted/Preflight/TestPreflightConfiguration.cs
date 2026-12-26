// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Preflight.Process;
using DripSharp.PdfCarton.Preflight.Process.Reflect;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Preflight;

public class TestPreflightConfiguration {
    [Fact]
    public void TestGetValidationProcess_MissingProcess() {
        var configuration = PreflightConfiguration.CreatePdfA1BConfiguration();
        JavaAssertions.Throws<MissingValidationProcessException>(
            () => {
                configuration.GetInstanceOfProcess("unknownProcess");
            },
            null
        );
    }

    [Fact]
    public void TestGetValidationProcess_MissingProcess_NoError() {
        var configuration = PreflightConfiguration.CreatePdfA1BConfiguration();
        configuration.IsErrorOnMissingProcess = false;
        JavaAssertions.DoesNotThrow(
            () => {
                configuration.GetInstanceOfProcess("unknownProcess");
            },
            null
        );
    }

    [Fact]
    public void TestReplaceValidationProcess() {
        var configuration = PreflightConfiguration.CreatePdfA1BConfiguration();
        string processName = "mock-process";
        configuration.ReplaceProcess(
            Support.TestPath("preflight", processName),
            typeof(MockProcess)
        );
        JavaAssertions.Equal(
            typeof(MockProcess),
            ((object)
                configuration.GetInstanceOfProcess(
                    Support.TestPath("preflight", processName)
                )).GetType(),
            null
        );
        configuration.ReplaceProcess(
            Support.TestPath("preflight", processName),
            typeof(MockProcess2)
        );
        JavaAssertions.Equal(
            typeof(MockProcess2),
            ((object)
                configuration.GetInstanceOfProcess(
                    Support.TestPath("preflight", processName)
                )).GetType(),
            null
        );
    }

    [Fact]
    public void TestGetValidationProcess() {
        var confg = PreflightConfiguration.CreatePdfA1BConfiguration();
        var vp = confg.GetInstanceOfProcess(
            Support.TestPath("preflight", PreflightConfiguration.BookmarkProcess)
        );
        JavaAssertions.NotNull(vp, null);
        JavaAssertions.True(vp is BookmarkValidationProcess, null);
    }

    [Fact]
    public void TestGetValidationPageProcess() {
        var confg = PreflightConfiguration.CreatePdfA1BConfiguration();
        var vp = confg.GetInstanceOfProcess(
            Support.TestPath("preflight", PreflightConfiguration.ResourcesProcess)
        );
        JavaAssertions.NotNull(vp, null);
        JavaAssertions.True(vp is ResourcesValidationProcess, null);
    }

    [Fact]
    public void TestGetValidationProcess_noError() {
        var confg = PreflightConfiguration.CreatePdfA1BConfiguration();
        confg.IsErrorOnMissingProcess = false;
        confg.RemoveProcess(Support.TestPath("preflight", PreflightConfiguration.BookmarkProcess));
        var vp = confg.GetInstanceOfProcess(
            Support.TestPath("preflight", PreflightConfiguration.BookmarkProcess)
        );
        JavaAssertions.NotNull(vp, null);
        JavaAssertions.True(vp is EmptyValidationProcess, null);
    }

    [Fact]
    public void TestGetValidationPageProcess_noError() {
        var confg = PreflightConfiguration.CreatePdfA1BConfiguration();
        confg.IsErrorOnMissingProcess = false;
        confg.RemovePageProcess(
            Support.TestPath("preflight", PreflightConfiguration.ResourcesProcess)
        );
        var vp = confg.GetInstanceOfProcess(
            Support.TestPath("preflight", PreflightConfiguration.ResourcesProcess)
        );
        JavaAssertions.NotNull(vp, null);
        JavaAssertions.True(vp is EmptyValidationProcess, null);
    }

    [Fact]
    public void TestGetMissingValidationProcess() {
        var confg = PreflightConfiguration.CreatePdfA1BConfiguration();
        confg.RemoveProcess(Support.TestPath("preflight", PreflightConfiguration.BookmarkProcess));
        JavaAssertions.Throws<ValidationException>(
            () => {
                confg.GetInstanceOfProcess(
                    Support.TestPath("preflight", PreflightConfiguration.BookmarkProcess)
                );
            },
            null
        );
    }

    [Fact]
    public void TestGetMissingValidationPageProcess() {
        var confg = PreflightConfiguration.CreatePdfA1BConfiguration();
        confg.RemovePageProcess(
            Support.TestPath("preflight", PreflightConfiguration.ResourcesProcess)
        );
        JavaAssertions.Throws<ValidationException>(
            () => {
                confg.GetInstanceOfProcess(
                    Support.TestPath("preflight", PreflightConfiguration.ResourcesProcess)
                );
            },
            null
        );
    }

    [Fact]
    public void TestGetMissingValidationProcess2() {
        var confg = PreflightConfiguration.CreatePdfA1BConfiguration();
        confg.ReplaceProcess(
            Support.TestPath("preflight", PreflightConfiguration.BookmarkProcess),
            (Type)null
        );
        JavaAssertions.Throws<ValidationException>(
            () => {
                confg.GetInstanceOfProcess(
                    Support.TestPath("preflight", PreflightConfiguration.BookmarkProcess)
                );
            },
            null
        );
    }

    [Fact]
    public void TestGetMissingValidationPageProcess2() {
        var confg = PreflightConfiguration.CreatePdfA1BConfiguration();
        confg.ReplacePageProcess(
            Support.TestPath("preflight", PreflightConfiguration.ResourcesProcess),
            (Type)null
        );
        JavaAssertions.Throws<ValidationException>(
            () => {
                confg.GetInstanceOfProcess(
                    Support.TestPath("preflight", PreflightConfiguration.ResourcesProcess)
                );
            },
            null
        );
    }

    internal class MockProcess : IValidationProcess {
        public virtual void Validate(PreflightContext ctx) { }
    }

    internal class MockProcess2 : MockProcess {
        public override void Validate(PreflightContext ctx) { }
    }
}
