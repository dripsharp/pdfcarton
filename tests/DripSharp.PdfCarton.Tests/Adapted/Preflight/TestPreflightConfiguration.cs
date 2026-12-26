// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Preflight.Process;
using DripSharp.PdfCarton.Preflight.Process.Reflect;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Preflight;

public class TestPreflightConfiguration {
    internal virtual void TestGetValidationProcess_MissingProcess() {
        var configuration = PreflightConfiguration.CreatePdfA1BConfiguration();
        JavaAssertions.Throws<MissingValidationProcessException>(
            () => {
                configuration.GetInstanceOfProcess("unknownProcess");
            },
            null
        );
    }

    internal virtual void TestGetValidationProcess_MissingProcess_NoError() {
        var configuration = PreflightConfiguration.CreatePdfA1BConfiguration();
        configuration.IsErrorOnMissingProcess = false;
        JavaAssertions.DoesNotThrow(
            () => {
                configuration.GetInstanceOfProcess("unknownProcess");
            },
            null
        );
    }

    internal virtual void TestReplaceValidationProcess() {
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

    internal virtual void TestGetValidationProcess() {
        var confg = PreflightConfiguration.CreatePdfA1BConfiguration();
        var vp = confg.GetInstanceOfProcess(
            Support.TestPath("preflight", PreflightConfiguration.BookmarkProcess)
        );
        JavaAssertions.NotNull(vp, null);
        JavaAssertions.True(vp is BookmarkValidationProcess, null);
    }

    internal virtual void TestGetValidationPageProcess() {
        var confg = PreflightConfiguration.CreatePdfA1BConfiguration();
        var vp = confg.GetInstanceOfProcess(
            Support.TestPath("preflight", PreflightConfiguration.ResourcesProcess)
        );
        JavaAssertions.NotNull(vp, null);
        JavaAssertions.True(vp is ResourcesValidationProcess, null);
    }

    internal virtual void TestGetValidationProcess_noError() {
        var confg = PreflightConfiguration.CreatePdfA1BConfiguration();
        confg.IsErrorOnMissingProcess = false;
        confg.RemoveProcess(Support.TestPath("preflight", PreflightConfiguration.BookmarkProcess));
        var vp = confg.GetInstanceOfProcess(
            Support.TestPath("preflight", PreflightConfiguration.BookmarkProcess)
        );
        JavaAssertions.NotNull(vp, null);
        JavaAssertions.True(vp is EmptyValidationProcess, null);
    }

    internal virtual void TestGetValidationPageProcess_noError() {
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

    internal virtual void TestGetMissingValidationProcess() {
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

    internal virtual void TestGetMissingValidationPageProcess() {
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

    internal virtual void TestGetMissingValidationProcess2() {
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

    internal virtual void TestGetMissingValidationPageProcess2() {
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

    [Xunit.Fact]
    public void __Upstream_1101070437_7a3e822ee20bc303() {
        try {
            TestGetMissingValidationPageProcess();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4068412525_e2953a84275f774e() {
        try {
            TestGetMissingValidationPageProcess2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1417905268_a72d9052ca76e864() {
        try {
            TestGetMissingValidationProcess();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1005390398_b0196440235f28ea() {
        try {
            TestGetMissingValidationProcess2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2463355811_3da431647c1c9bdc() {
        try {
            TestGetValidationPageProcess();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3888933931_83092b4010808552() {
        try {
            TestGetValidationPageProcess_noError();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2821564082_b2c4505736914ad3() {
        try {
            TestGetValidationProcess();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1020071798_1d557acb1776beda() {
        try {
            TestGetValidationProcess_MissingProcess();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3858414814_1acb4e9b433a0d18() {
        try {
            TestGetValidationProcess_MissingProcess_NoError();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2879766586_45eca57255400ac6() {
        try {
            TestGetValidationProcess_noError();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0342147604_5060a631bb4ca631() {
        try {
            TestReplaceValidationProcess();
        } finally { }
    }
}
