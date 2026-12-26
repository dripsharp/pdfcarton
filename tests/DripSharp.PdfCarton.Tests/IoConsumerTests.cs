using DripSharp.PdfCarton.IO;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

public sealed class IoConsumerTests {
    [Fact]
    public void RandomAccessBufferPreservesUnsignedReadsSeekingAndViews() {
        using var input = new RandomAccessReadBuffer(new byte[] { 1, 0xFE, 3, 4 });
        Assert.Equal(1, input.Read());
        Assert.Equal(254, input.Read());
        input.Seek(1);
        Assert.Equal(254, input.Read());

        using IRandomAccessRead view = input.CreateView(2, 2);
        Assert.Equal(3, view.Read());
        Assert.Equal(4, view.Read());
        Assert.Equal(-1, view.Read());
    }

    // IOUtils.copy moves 4 KiB chunks between Java and .NET streams; each chunk
    // used to cost one to three temporary arrays, so copies allocated a
    // multiple of the data size.
    [Fact]
    public void IOUtilsCopyAcrossTheStreamBoundaryAllocatesIndependentlyOfSize() {
        const int size = 4 << 20;
        var payload = Payload(size);
        var path = Path.GetTempFileName();
        try {
            File.WriteAllBytes(path, payload);
            var sink = new MemoryStream(size);
            var writer = new CountingWrite();
            var copies = new (string Name, Func<long> Copy)[] {
                (
                    "FileStream to MemoryStream",
                    () => {
                        sink.SetLength(0);
                        using var input = new FileStream(path, FileMode.Open, FileAccess.Read);
                        return IOUtils.Copy(input, sink);
                    }
                ),
                (
                    "MemoryStream to RandomAccessOutputStream",
                    () => {
                        writer.Clear();
                        using var output = new RandomAccessOutputStream(writer);
                        return IOUtils.Copy(new MemoryStream(payload, writable: false), output);
                    }
                ),
                (
                    "RandomAccessInputStream to FileStream",
                    () => {
                        using var input = new RandomAccessInputStream(new RandomAccessReadBuffer(payload));
                        using var output =
                            new FileStream(path + ".out", FileMode.Create, FileAccess.Write);
                        return IOUtils.Copy(input, output);
                    }
                ),
                (
                    "RandomAccessInputStream to MemoryStream with Stream.CopyTo",
                    () => {
                        sink.SetLength(0);
                        using var input = new RandomAccessInputStream(new RandomAccessReadBuffer(payload));
                        input.CopyTo(sink);
                        return sink.Length;
                    }
                ),
            };
            foreach (var (name, copy) in copies) {
                Assert.Equal(size, copy());
                var allocated = GC.GetAllocatedBytesForCurrentThread();
                Assert.Equal(size, copy());
                allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
                Assert.True(
                    allocated < 256 * 1024,
                    $"{name} allocated {allocated} bytes for {size}."
                );
            }
            Assert.Equal(size, writer.Count);
            Assert.Equal(payload, sink.ToArray());
            Assert.Equal(payload, File.ReadAllBytes(path + ".out"));
        } finally {
            File.Delete(path);
            File.Delete(path + ".out");
        }
    }

    [Fact]
    public void JavaStreamOverridesSeeCallerArraysAndShortReads() {
        var payload = Payload(10_000);
        var output = new RecordingOutput();
        Assert.Equal(payload.Length, IOUtils.Copy(new MemoryStream(payload), output));
        Assert.Equal(payload, output.Bytes.ToArray());
        // IOUtils.copy reuses one buffer, and the override receives that array.
        Assert.Single(output.Arrays);

        var copied = new MemoryStream();
        new TrickleInput(payload).CopyTo(copied);
        Assert.Equal(payload, copied.ToArray());

        var sliced = new byte[8];
        Assert.Equal(3, new TrickleInput(payload).ReadBytes(sliced, 2, 6));
        Assert.Equal(new byte[] { 0, 0, payload[0], payload[1], payload[2], 0, 0, 0 }, sliced);
    }

    // A read from a .NET stream is one read of the same size into the caller's
    // array, with end of stream reported as -1.
    [Fact]
    public void ReadBytesPassesTheRequestToTheUnderlyingStream() {
        const int offset = 7;
        const int request = 200_000;
        var payload = Payload(request);

        (int Result, byte[] Destination, ScriptedStream Stream) Read(
            int available,
            bool seekable,
            int failingRead = 0
        ) {
            var stream =
                new ScriptedStream(payload.AsSpan(0, available).ToArray(), seekable, failingRead);
            var destination = new byte[offset + request + 3];
            Array.Fill(destination, (byte)0x55);
            var result = new Filter(stream).ReadBytes(destination, offset, request);
            return (result, destination, stream);
        }

        void AssertFilled(byte[] destination, int count) {
            var expected = new byte[destination.Length];
            Array.Fill(expected, (byte)0x55);
            Array.Copy(payload, 0, expected, offset, count);
            Assert.Equal(expected, destination);
        }

        foreach (var seekable in new[] { true, false }) {
            foreach (var available in new[] { request, 100_000 }) {
                var read = Read(available, seekable);
                Assert.Equal(available, read.Result);
                Assert.Equal(1, read.Stream.Reads);
                AssertFilled(read.Destination, available);
            }

            var empty = Read(0, seekable);
            Assert.Equal(-1, empty.Result);
            AssertFilled(empty.Destination, 0);
        }

        var failure =
            Assert.Throws<IOException>(() => Read(request, seekable: true, failingRead: 1));
        Assert.Same(ScriptedStream.Failure, failure);
    }

    static byte[] Payload(int size) {
        var payload = new byte[size];
        for (var index = 0; index < size; index++) {
            payload[index] = (byte)(index * 31 + (index >> 12));
        }
        return payload;
    }

    sealed class Filter(Stream input) : FilterInputStream(input);

    sealed class ScriptedStream(byte[] data, bool seekable, int failingRead) : Stream {
        internal static readonly IOException Failure = new("scripted read failure");
        int position;
        internal int Reads;
        public override bool CanRead => true;
        public override bool CanSeek => seekable;
        public override bool CanWrite => false;
        public override long Length => seekable ? data.Length : throw new NotSupportedException();
        public override long Position {
            get => seekable ? position : throw new NotSupportedException();
            set => position = seekable ? checked((int)value) : throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count) {
            if (++Reads == failingRead) {
                throw Failure;
            }
            var length = Math.Min(count, data.Length - position);
            Buffer.BlockCopy(data, position, buffer, offset, length);
            position += length;
            return length;
        }

        public override void Flush() { }

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();
    }

    sealed class CountingWrite : IRandomAccessWrite {
        internal long Count;

        public void Write(int b) => Count++;

        public void Write(byte[] b) => Count += b.Length;

        public void Write(byte[] b, int offset, int length) => Count += length;

        public void Clear() => Count = 0;

        public void Dispose() { }
    }

    sealed class RecordingOutput : OutputStream {
        internal readonly MemoryStream Bytes = new();
        internal readonly HashSet<byte[]> Arrays = new(ReferenceEqualityComparer.Instance);

        internal override void Write(int value) => Bytes.WriteByte((byte)value);

        public override void Write(byte[] buffer, int offset, int count) {
            Arrays.Add(buffer);
            Bytes.Write(buffer, offset, count);
        }
    }

    // Returns at most three bytes per bulk read, through System.arraycopy-like
    // Array.Copy into the caller's array.
    sealed class TrickleInput(byte[] bytes) : InputStream {
        readonly byte[] source = (byte[])bytes.Clone();
        int position;

        internal override int Read() => position < source.Length ? source[position++] : -1;

        internal override int ReadBytes(byte[] buffer, int offset, int count) {
            if (position >= source.Length) {
                return -1;
            }
            var length = Math.Min(Math.Min(3, count), source.Length - position);
            Array.Copy(source, position, buffer, offset, length);
            position += length;
            return length;
        }
    }
}
