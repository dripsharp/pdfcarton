// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.IO;

public class ScratchFileBufferTest {
    const int PAGE_SIZE = 4096;

    const int NUM_ITERATIONS = 3;

    internal virtual void TestEOFBugInSeek() {
        using (var scratchFile = new ScratchFile(MemoryUsageSetting.SetupMainMemoryOnly())) {
            var scratchFileBuffer = scratchFile.CreateBuffer();
            var bytes = new byte[PAGE_SIZE];
            for (int i = 0; i < NUM_ITERATIONS; i++) {
                var p0 = scratchFileBuffer.Position;
                scratchFileBuffer.Write(bytes);
                var p1 = scratchFileBuffer.Position;
                JavaAssertions.Equal((long)PAGE_SIZE, p1 - p0, null);
                scratchFileBuffer.Write(bytes);
                var p2 = scratchFileBuffer.Position;
                JavaAssertions.Equal((long)PAGE_SIZE, p2 - p1, null);
                scratchFileBuffer.Seek(0);
                scratchFileBuffer.Seek(i * 2 * PAGE_SIZE);
            }
        }
    }

    internal virtual void TestBufferLength() {
        using (var scratchFile = new ScratchFile(MemoryUsageSetting.SetupMainMemoryOnly())) {
            var bytes = new byte[PAGE_SIZE];
            var scratchFileBuffer1 = scratchFile.CreateBuffer();
            scratchFileBuffer1.Write(bytes);
            JavaAssertions.Equal((long)PAGE_SIZE, scratchFileBuffer1.Length, null);
        }
    }

    internal virtual void TestBufferSeek() {
        using (var scratchFile = new ScratchFile(MemoryUsageSetting.SetupMainMemoryOnly())) {
            var bytes = new byte[PAGE_SIZE];
            var scratchFileBuffer1 = scratchFile.CreateBuffer();
            scratchFileBuffer1.Write(bytes);
            JavaAssertions.Throws<IOException>(() => scratchFileBuffer1.Seek(-1), null);
            JavaAssertions.Throws<EndOfStreamException>(
                () => scratchFileBuffer1.Seek(unchecked(PAGE_SIZE + 1)),
                null
            );
        }
    }

    internal virtual void TestBufferEOF() {
        using (var scratchFile = new ScratchFile(MemoryUsageSetting.SetupMainMemoryOnly())) {
            var bytes = new byte[PAGE_SIZE];
            var scratchFileBuffer1 = scratchFile.CreateBuffer();
            scratchFileBuffer1.Write(bytes);
            scratchFileBuffer1.Seek(0);
            JavaAssertions.False(scratchFileBuffer1.IsEOF, null);
            scratchFileBuffer1.Seek(PAGE_SIZE);
            JavaAssertions.True(scratchFileBuffer1.IsEOF, null);
        }
    }

    internal virtual void TestAlreadyClose() {
        using (var scratchFile = new ScratchFile(MemoryUsageSetting.SetupMainMemoryOnly())) {
            var bytes = new byte[PAGE_SIZE];
            var scratchFileBuffer = scratchFile.CreateBuffer();
            scratchFileBuffer.Write(bytes);
            scratchFileBuffer.Dispose();
            JavaAssertions.Throws<IOException>(() => scratchFileBuffer.Seek(0), null);
        }
    }

    internal virtual void TestBuffersClosed() {
        using (var scratchFile = new ScratchFile(MemoryUsageSetting.SetupMainMemoryOnly())) {
            var bytes = new byte[PAGE_SIZE];
            var scratchFileBuffer1 = scratchFile.CreateBuffer();
            scratchFileBuffer1.Write(bytes);
            var scratchFileBuffer2 = scratchFile.CreateBuffer();
            scratchFileBuffer2.Write(bytes);
            var scratchFileBuffer3 = scratchFile.CreateBuffer();
            scratchFileBuffer3.Write(bytes);
            var scratchFileBuffer4 = scratchFile.CreateBuffer();
            scratchFileBuffer4.Write(bytes);
            scratchFileBuffer1.Dispose();
            scratchFileBuffer3.Dispose();
            JavaAssertions.True(scratchFileBuffer1.IsClosed, null);
            JavaAssertions.False(scratchFileBuffer2.IsClosed, null);
            JavaAssertions.True(scratchFileBuffer3.IsClosed, null);
            JavaAssertions.False(scratchFileBuffer4.IsClosed, null);
            scratchFile.Dispose();
            JavaAssertions.True(scratchFileBuffer2.IsClosed, null);
            JavaAssertions.True(scratchFileBuffer4.IsClosed, null);
        }
    }

    internal virtual void TestView() {
        using (var scratchFile = new ScratchFile(MemoryUsageSetting.SetupMainMemoryOnly())) {
            var scratchFileBuffer = scratchFile.CreateBuffer();
            var inputValues = new byte[] {
                (byte)0,
                (byte)1,
                (byte)2,
                (byte)3,
                (byte)4,
                (byte)5,
                (byte)6,
                (byte)7,
                (byte)8,
                (byte)9,
                (byte)10,
            };
            scratchFileBuffer.Write(inputValues);
            JavaAssertions.Throws<NotSupportedException>(
                () => scratchFileBuffer.CreateView(0, 10),
                null
            );
        }
    }

    [Xunit.Fact]
    public void __Upstream_2559771186_9034b2f0f5a45715() {
        try {
            TestAlreadyClose();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2878664746_ed413d68326dafec() {
        try {
            TestBufferEOF();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0911464696_711aaab1d5ff743e() {
        try {
            TestBufferLength();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3339700490_f590266cd25e8fc0() {
        try {
            TestBufferSeek();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1763506189_9e5560aae333b2ed() {
        try {
            TestBuffersClosed();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0069909735_2a95cc55f9f745d2() {
        try {
            TestEOFBugInSeek();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1000757847_a6daf21eb4ab457b() {
        try {
            TestView();
        } finally { }
    }
}
