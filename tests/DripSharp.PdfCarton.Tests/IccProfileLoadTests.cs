// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using Xunit;
using static DripSharp.PdfCarton.Tests.IccRenderFixtures;

namespace DripSharp.PdfCarton.Tests;

/// <summary>Documents load their ICC profiles independently of each other.</summary>
public sealed class IccProfileLoadTests {
    // A load takes milliseconds. This leaves room for a slow machine.
    static readonly TimeSpan Limit = TimeSpan.FromSeconds(60);

    public enum Step {
        Read,
        Build,
    }

    [Theory]
    [InlineData(Step.Read)]
    [InlineData(Step.Build)]
    public async Task AProfileLoadsWhileAnotherLoadIsInProgress(Step step) {
        var cancelled = TestContext.Current.CancellationToken;
        using var slowStream = new PausedStream(step);
        using (var output = slowStream.CreateOutputStream()) {
            output.Write(RgbGammaProfile());
        }
        slowStream.SetInt(COSName.N, 3);
        var array = new COSArray();
        array.Add(COSName.Iccbased);
        array.Add(slowStream);

        var slow = Start(() => Describe(PDICCBased.Create(array, null!)));
        try {
            await slowStream.Paused.Task.WaitAsync(Limit, cancelled);
            var others = Start(LoadAll);
            await Task.WhenAny(others, Task.Delay(Limit, cancelled));
            Assert.True(others.IsCompleted, "A load waited for the one in another document.");
            await others;
            Assert.False(slow.IsCompleted);
        } finally {
            slowStream.Resume.Set();
        }
        Assert.Equal(Load(RgbGammaProfile(), 3), await slow.WaitAsync(Limit, cancelled));
    }

    [Fact]
    public void ManyThreadsCanLoadProfilesFromAColdStart() {
        var expected = LoadAll();
        // Without this, loads that all fail in the same way would be equal too.
        Assert.Equal(expected.Length, expected.Distinct().Count());
        for (var round = 0; round < 5; round++) {
            Standard14FontsTests.RunCold(
                typeof(IccProfileLoadTests),
                nameof(LoadOnAllThreads),
                (object)expected
            );
        }
    }

    static void LoadOnAllThreads(string[] expected) {
        var profiles = Profiles();
        Standard14FontsTests.RunTogether(thread => {
            for (var i = 0; i < 20 * profiles.Length; i++) {
                var item = (i + thread) % profiles.Length;
                Assert.Equal(expected[item], Load(profiles[item].Data, profiles[item].Components));
            }
        });
    }

    /// <summary>One for each way to load: a curve, a matrix, a table, sRGB, and no valid profile.</summary>
    static (byte[] Data, int Components)[] Profiles() {
        var srgb = RgbGammaProfile();
        Encoding.ASCII.GetBytes("sRGB").CopyTo(srgb, IccProfile.icHdrModel);
        return [
            (GrayProfile(), 1),
            (RgbGammaProfile(), 3),
            (WideGamutProfile(), 3),
            // Not a display profile, so it is changed into one.
            (LutIntentProfile("prtr"), 3),
            (srgb, 3),
            (new byte[200], 4),
        ];
    }

    static string[] LoadAll() =>
        Profiles().Select(item => Load(item.Data, item.Components)).ToArray();

    static string Load(byte[] profile, int components) {
        using var document = new PDDocument();
        return Describe(IccSpace(document, profile, components));
    }

    static string Describe(PDICCBased space) {
        float[] color = [0.2f, 0.4f, 0.6f, 0.1f];
        var rgb = space.ToRGB(color[..space.NumberOfComponents]);
        var initial = space.InitialColor.Components;
        return $"{space.ColorSpaceType} {space.IsSRGB} [{string.Join(' ', initial)}] [{string.Join(' ', rgb)}]";
    }

    // On a thread of its own, so that a busy thread pool does not delay it.
    static Task<T> Start<T>(Func<T> function) => Task.Factory.StartNew(
        function,
        CancellationToken.None,
        TaskCreationOptions.LongRunning,
        TaskScheduler.Default
    );

    /// <summary>
    /// Stops the thread that loads the profile, either when it reads the first bytes or when it
    /// has parsed the profile and gets the ranges of the components.
    /// </summary>
    sealed class PausedStream(Step step) : COSStream {
        internal readonly TaskCompletionSource Paused =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly ManualResetEventSlim Resume = new();

        void Pause() {
            Paused.TrySetResult();
            Resume.Wait();
        }

        public override Stream CreateRawInputStream() {
            var input = base.CreateRawInputStream();
            return step == Step.Read ? new PausedInput(input, Pause) : input;
        }

        public override COSArray GetCOSArray(COSName key) {
            if (step == Step.Build && key == COSName.Range) {
                Pause();
            }
            return base.GetCOSArray(key);
        }
    }

    sealed class PausedInput(Stream input, Action pause) : FilterInputStream(input) {
        internal override int ReadBytes(byte[] buffer, int offset, int count) {
            pause();
            return base.ReadBytes(buffer, offset, count);
        }
    }
}
