// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.Diagnostics;
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

/// <summary>
/// Limits what generating the appearances of the fields of one form takes together: thousands of
/// small fields can share one long value or list of options. It may take
/// <see cref="PdfCartonSettings.MaxPageTime"/>, and the appearances
/// <see cref="PdfCartonSettings.MaxDecodedStreamBytes"/>. Only the time spent on appearances counts,
/// not that spent on finding the fields.
/// </summary>
sealed class FormAppearanceBudget {
    // About what one takes, written and then parsed: four numbers and two operators.
    const int BytesPerDivider = 350;

    [ThreadStatic]
    static FormAppearanceBudget? current;

    readonly Stopwatch time = new();
    readonly uint allowedMilliseconds = PdfCartonSettings.AllowedPageMilliseconds;
    readonly long allowedBytes = PdfCartonSettings.AllowedDecodedBytes(0);
    long bytes;

    /// <summary>
    /// Until the result is disposed, all fields for which this thread calls <see cref="Generate"/>
    /// share one budget.
    /// </summary>
    internal static Scope Begin() {
        var outer = current;
        current ??= new FormAppearanceBudget();
        return new Scope(outer);
    }

    /// <summary>
    /// Generates the appearances of a field. Going over the budget throws a
    /// <see cref="LimitExceededException"/>, or a <see cref="PageLimitException"/> if it is the time
    /// of a page that this is part of.
    /// </summary>
    internal static void Generate(PDTerminalField field) {
        using var scope = Begin();
        current!.Run(field);
    }

    void Run(PDTerminalField field) {
        var spent = time.ElapsedMilliseconds;
        using var budget =
            PageBudget.Begin(spent < allowedMilliseconds ? (uint)(allowedMilliseconds - spent) : 0);
        // Not in the filter below: that runs before the scopes inside this one are disposed.
        bool isPartOfPage = budget.IsNested;
        // The handler of a script can set the value of another field.
        bool isOutermost = !time.IsRunning;
        time.Start();
        try {
            PageBudget.Check();
            if (!isPartOfPage && spent > allowedMilliseconds) {
                throw TookTooLong();
            }
            field.ConstructAppearances();
            budget.Complete();
        } catch (PageLimitException) when (!isPartOfPage) {
            throw TookTooLong();
        } finally {
            if (isOutermost) {
                time.Stop();
            }
        }
    }

    void Count(int written) {
        PageBudget.Check();
        bytes += written;
        if (bytes > allowedBytes) {
            throw new LimitExceededException(
                FormattableString.Invariant(
                    $"Appearances of the form's fields take more than {allowedBytes} bytes; raise {nameof(PdfCartonSettings)}.{nameof(PdfCartonSettings.MaxDecodedStreamBytes)} to allow them."
                )
            );
        }
    }

    /// <summary>
    /// Throws before the dividers between the characters of a comb field are drawn if they would take
    /// more memory than all appearances may. Their number is that of the file, whatever the value.
    /// </summary>
    internal static void CheckDividers(long count) {
        if (current is { } budget && count > budget.allowedBytes / BytesPerDivider) {
            throw new LimitExceededException(
                FormattableString.Invariant(
                    $"The {count} dividers of a comb field take more than {budget.allowedBytes} bytes; raise {nameof(PdfCartonSettings)}.{nameof(PdfCartonSettings.MaxDecodedStreamBytes)} to allow them."
                )
            );
        }
    }

    IOException TookTooLong() =>
        new LimitExceededException(
            FormattableString.Invariant(
                $"Appearances of the form's fields took longer than the limit of {allowedMilliseconds / 1000.0} seconds; raise {nameof(PdfCartonSettings)}.{nameof(PdfCartonSettings.MaxPageTime)} to allow them."
            )
        );

    internal static IOException FlattenedWithoutAppearances() =>
        new LimitExceededException(
            $"Some fields have no up-to-date appearance, because those of the form are over a limit, and flattening would lose their values; raise {nameof(PdfCartonSettings)}.{nameof(PdfCartonSettings.MaxDecodedStreamBytes)} or {nameof(PdfCartonSettings.MaxPageTime)} and refresh the appearances first."
        );

    internal readonly struct Scope : IDisposable {
        readonly FormAppearanceBudget? outer;

        internal Scope(FormAppearanceBudget? outer) => this.outer = outer;

        public void Dispose() => current = outer;
    }

    /// <summary>Where the content of an appearance is written, so that a single one is limited too.</summary>
    internal sealed class Output : JavaByteArrayOutputStream {
        readonly FormAppearanceBudget? budget = current;

        public override void Write(byte[] buffer, int offset, int count) {
            budget?.Count(count);
            base.Write(buffer, offset, count);
        }

        public override void WriteByte(byte value) {
            budget?.Count(1);
            base.WriteByte(value);
        }
    }
}
