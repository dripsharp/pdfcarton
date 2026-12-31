// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.IO;

namespace DripSharp.PdfCarton;

/// <summary>
/// Keeps the time spent on one page within <see cref="PdfCartonSettings.MaxPageTime"/>.
/// Work on a page happens on one thread, between <see cref="Begin"/> and the disposal
/// of what it returns; anything that can take long calls <see cref="Check"/> as it goes.
/// Outside a page, <see cref="Check"/> does nothing.
/// </summary>
static class PageBudget {
    [ThreadStatic]
    static State? current;

    /// <summary>
    /// Starts the clock, or joins the page this thread is already working on.
    /// </summary>
    internal static Scope Begin() => Begin(PdfCartonSettings.AllowedPageMilliseconds);

    /// <summary>
    /// The same with another time, in milliseconds, for work that is not a page. It has no effect
    /// if this thread is already working on a page.
    /// </summary>
    internal static Scope Begin(uint allowed) {
        var state = current ??= new State();
        if (state.Depth++ == 0) {
            state.Start = Environment.TickCount;
            state.Allowed = allowed;
            state.Exceeded = false;
        }
        return new Scope(state);
    }

    /// <summary>Throws once the page has taken longer than allowed, and again on every later call.</summary>
    internal static void Check() {
        var state = current;
        if (state != null
            && state.Depth > 0
            && (uint)(Environment.TickCount - state.Start) > state.Allowed
        ) {
            throw state.Exceed();
        }
    }

    /// <summary>Whether a <see cref="Check"/> has thrown for the page this thread is working on.</summary>
    internal static bool IsExceeded => current is { Depth: > 0, Exceeded: true };

    /// <summary>
    /// Until the result is disposed, <see cref="Check"/> does nothing on this thread, but the clock runs on.
    /// For what is kept after the page, such as the fonts of the system: it must not fail because of one page.
    /// </summary>
    internal static Suspension Suspend() {
        var suspension = new Suspension(current);
        current = null;
        return suspension;
    }

    internal readonly struct Suspension : IDisposable {
        readonly State? state;

        internal Suspension(State? state) => this.state = state;

        public void Dispose() => current = state;
    }

    internal readonly struct Scope : IDisposable {
        readonly State state;

        internal Scope(State state) => this.state = state;

        /// <summary>Whether a <see cref="Check"/> has thrown, even if something caught it.</summary>
        internal bool Exceeded => state.Exceeded;

        /// <summary>Whether this is part of a page that was begun earlier.</summary>
        internal bool IsNested => state.Depth > 1;

        /// <summary>
        /// Call when the work is done. A damaged font or image is often skipped by catching
        /// whatever it throws, which must not turn a page that ran out of time into a result.
        /// </summary>
        internal void Complete() {
            if (state.Exceeded) {
                throw state.Exceed();
            }
        }

        public void Dispose() => state.Depth--;
    }

    internal sealed class State {
        internal int Depth;
        internal int Start;
        internal uint Allowed;
        internal bool Exceeded;

        internal IOException Exceed() {
            Exceeded = true;
            return new PageLimitException(
                FormattableString.Invariant(
                    $"Page took longer than the limit of {Allowed / 1000.0} seconds; raise {nameof(PdfCartonSettings)}.{nameof(PdfCartonSettings.MaxPageTime)} to allow it."
                )
            );
        }
    }
}

/// <summary>Ends the page, unlike <see cref="LimitExceededException"/>, which leaves something out.</summary>
sealed class PageLimitException(string message) : IOException(message);
