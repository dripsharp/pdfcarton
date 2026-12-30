// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Encryption;

/// <summary>
/// Decrypts a stream of the file each time it is read, and keeps nothing. Streams can
/// lie inside each other, so what they decrypt to can be far larger than the file.
/// </summary>
sealed class StreamDecryption {
    const int BlockSize = 16;

    readonly byte[] key;
    readonly bool aes;
    readonly bool ignoreBadEnd;

    /// <param name="key">The key for this stream.</param>
    /// <param name="aes">Whether the cipher is AES, or else RC4.</param>
    /// <param name="ignoreBadEnd">Whether AES data may end without valid padding.</param>
    /// <param name="encrypted">The encrypted data, of which only the end is read.</param>
    internal StreamDecryption(
        byte[] key,
        bool aes,
        bool ignoreBadEnd,
        IRandomAccessRead encrypted
    ) {
        this.key = key;
        this.aes = aes;
        this.ignoreBadEnd = ignoreBadEnd;
        Length = aes ? AesLength(encrypted) : encrypted.Length;
    }

    /// <summary>The number of bytes after decryption.</summary>
    internal long Length { get; }

    internal InputStream Decrypt(Stream encrypted) => new DecryptingStream(this, encrypted, Length);

    // The padding, and so the length, depends on the last two blocks only. The first of
    // them takes the place of the initialization vector.
    long AesLength(IRandomAccessRead encrypted) {
        var skipped = Math.Max(0, encrypted.Length / BlockSize - 2) * BlockSize;
        using var end = new DecryptingStream(
            this,
            new RandomAccessInputStream(
                new RandomAccessReadView(encrypted, skipped, encrypted.Length - skipped)
            ),
            0
        );
        var length = skipped;
        var buffer = new byte[3 * BlockSize];
        int read;
        while ((read = end.ReadBytes(buffer, 0, buffer.Length)) > 0) {
            length += read;
        }
        return length;
    }

    sealed class DecryptingStream(StreamDecryption owner, Stream encrypted, long length)
        : InputStream {
        readonly byte[] buffer = new byte[4096];
        RC4Cipher? rc4;
        JavaCipher? cipher;

        // The last block so far, which can be the one with the padding.
        byte[] lastBlock = [];
        byte[] decrypted = [];
        int offset;
        int end;
        long position;
        bool ended;

        internal override int Available() =>
            (int)Math.Max(0, Math.Min(length - position, int.MaxValue));

        internal override int Read() {
            if (!Fill()) {
                return -1;
            }
            position++;
            return decrypted[offset++];
        }

        internal override int ReadBytes(byte[] target, int start, int count) {
            if (count == 0) {
                return 0;
            }
            var copied = 0;
            while (copied < count && Fill()) {
                var part = Math.Min(count - copied, end - offset);
                Buffer.BlockCopy(decrypted, offset, target, start + copied, part);
                offset += part;
                copied += part;
            }
            position += copied;
            return copied == 0 ? -1 : copied;
        }

        // Decrypts the next part once the last one is used up. False at the end.
        bool Fill() {
            while (offset == end) {
                if (ended) {
                    return false;
                }
                if (owner.aes) {
                    FillAes();
                } else {
                    FillRc4();
                }
            }
            return true;
        }

        void FillRc4() {
            if (rc4 == null) {
                rc4 = new RC4Cipher();
                rc4.SetKey(owner.key);
            }
            var read = JavaCompat.InputStreamRead(encrypted, buffer);
            ended = read <= 0;
            offset = 0;
            end = Math.Max(0, read);
            rc4.Apply(buffer, end);
            decrypted = buffer;
        }

        void FillAes() {
            if (cipher == null && !StartAes()) {
                ended = true;
                return;
            }
            var read = JavaCompat.InputStreamRead(encrypted, buffer);
            ended = read <= 0;
            offset = 0;
            if (ended) {
                decrypted = lastBlock;
                end = LengthWithoutPadding();
                return;
            }
            var blocks = cipher!.Update(buffer, 0, read);
            if (blocks == null) {
                // No block is complete yet, and the last part is used up.
                end = 0;
                return;
            }
            decrypted = [.. lastBlock, .. blocks];
            end = decrypted.Length - BlockSize;
            lastBlock = decrypted.AsSpan(end).ToArray();
        }

        int LengthWithoutPadding() {
            try {
                // Throws if the data ends in the middle of a block.
                cipher!.DoFinal();
                if (lastBlock.Length == 0) {
                    return 0;
                }
                var padding = lastBlock[BlockSize - 1];
                var length = BlockSize - padding;
                if (padding == 0 || length < 0 || lastBlock.Skip(length).Any(value => value != padding)) {
                    throw new CryptographicException("The data does not end with valid padding.");
                }
                return length;
            } catch (CryptographicException e) {
                if (!owner.ignoreBadEnd) {
                    throw new IOException(null, e);
                }
                return 0;
            }
        }

        // The data starts with the initialization vector. False if there is no data.
        bool StartAes() {
            var vector = new byte[BlockSize];
            var read = IOUtils.PopulateBuffer(encrypted, vector);
            if (read == 0) {
                return false;
            }
            if (read != BlockSize) {
                throw new IOException(
                    $"AES initialization vector not fully read: only {read} bytes read instead of {BlockSize}"
                );
            }
            cipher = JavaCipher.GetInstance("AES/CBC/NoPadding");
            try {
                cipher.Init(
                    JavaCipher.DECRYPT_MODE,
                    new JavaSecretKeySpec(owner.key, "AES"),
                    new JavaIvParameterSpec(vector)
                );
            } catch (CryptographicException e) {
                throw new IOException(null, e);
            }
            return true;
        }

        public override void Dispose() {
            cipher?.Dispose();
            encrypted.Dispose();
            base.Dispose();
        }
    }
}
