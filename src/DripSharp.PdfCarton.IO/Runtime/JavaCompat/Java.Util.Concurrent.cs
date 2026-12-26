// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

// Ordinary generated-product support for Java contracts with no direct .NET API.
// Each JDK-area source is copied unchanged into disposable projects; these files
// are not a second AST and contain no destination-product behavior.
#nullable enable

using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

namespace DripSharp.Runtime;

// JDK compatibility area: Java.Util.Concurrent

internal static class JavaCancellation
{
    private sealed record Binding(object Owner, CancellationToken Token);
    private static readonly AsyncLocal<IReadOnlyList<Binding>?> Bindings = new();

    internal static CancellationToken CurrentToken =>
        Bindings.Value is { Count: > 0 } bindings
            ? bindings[^1].Token
            : CancellationToken.None;
}

internal sealed class JavaThread
{
    private readonly Thread thread;

    internal JavaThread(Action runnable) => thread = new Thread(() => runnable());
    private JavaThread(Thread thread) => this.thread = thread;
    internal static JavaThread CurrentThread() => new(Thread.CurrentThread);
    internal void Start() => thread.Start();
    internal long getId() => thread.ManagedThreadId;
}

internal sealed class JavaAtomicBoolean
{
    private int value;

    internal JavaAtomicBoolean(bool value = false) => this.value = value ? 1 : 0;
    internal bool Get() => Volatile.Read(ref value) != 0;
    internal void Set(bool replacement) => Volatile.Write(ref value, replacement ? 1 : 0);
    internal bool CompareAndSet(bool expected, bool replacement) =>
        Interlocked.CompareExchange(ref value, replacement ? 1 : 0, expected ? 1 : 0) ==
        (expected ? 1 : 0);
}
