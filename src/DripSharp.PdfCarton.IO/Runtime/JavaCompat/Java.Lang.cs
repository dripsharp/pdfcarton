// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

// Ordinary generated-product support for Java contracts with no direct .NET API.
// Each JDK-area source is copied unchanged into disposable projects; these files
// are not a second AST and contain no destination-product behavior.
#nullable enable

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace DripSharp.Runtime;

// JDK compatibility area: Java.Lang

sealed class JavaAssertionError : Exception {
    internal JavaAssertionError(object? detail)
        : base(JavaCompat.StringValueOf(detail), detail as Exception) { }
}

[Serializable]
sealed class JavaNumberFormatException : ArgumentException {
    internal JavaNumberFormatException(string message) : base(message) { }

    internal JavaNumberFormatException(string message, Exception cause) : base(message, cause) { }
}

abstract class JavaReference<T>
    where T : class {
    public abstract T? Get();
}

// Java keeps a softly reachable referent until the collector needs the memory,
// whereas a .NET WeakReference is cleared by the next collection of any
// generation, which made every translated soft cache (FontCache,
// DefaultResourceCache, PDResources, PDImageXObject) forget its entries
// constantly. A soft reference therefore holds its referent strongly through a
// JavaSoftReferenceSlot, whose clock demotes it to a weak hold once two full
// collections have passed without a use. Full collections are rare while memory is plentiful and frequent under
// memory pressure, so used entries survive ordinary gen0/gen1 collections while
// unused ones become collectible as the heap fills. A demoted referent that is
// still reachable elsewhere is promoted again by Get, like a Java soft
// reference whose referent was never cleared.
sealed class JavaSoftReference<T> : JavaReference<T>
    where T : class {
    JavaSoftReferenceSlot? slot;

    public JavaSoftReference(T? value) {
        if (value is not null) {
            slot = new JavaSoftReferenceSlot(value);
        }
    }

    public override T? Get() => (T?)Volatile.Read(ref slot)?.Get();
}

sealed class JavaSoftReferenceSlot {
    readonly WeakReference<object> reference;
    object? strong;
    int usedEpoch;

    internal JavaSoftReferenceSlot(object value) {
        strong = value;
        reference = new WeakReference<object>(value);
        usedEpoch = Clock.Register(this);
    }

    internal object? Get() {
        var value = Volatile.Read(ref strong);
        if (value is null) {
            if (!reference.TryGetTarget(out value)) {
                return null;
            }
            Volatile.Write(ref strong, value);
        } else if (Volatile.Read(ref usedEpoch) == Clock.Epoch) {
            return value;
        }
        Volatile.Write(ref usedEpoch, Clock.Register(this));
        return value;
    }

    internal void Expire(int throughEpoch) {
        if (Volatile.Read(ref usedEpoch) <= throughEpoch) {
            Volatile.Write(ref strong, null);
        }
    }

    // Counts full (max-generation) collections with a self-reregistering
    // finalizable sentinel and remembers the slots used in the current and the
    // previous epoch. Each full collection expires the slots whose last use is
    // older than the previous epoch. Every slot is demoted, however recently
    // used, when the heap is under pressure: several full collections happened
    // before the sentinel's finalizer could run, or the runtime reports a
    // memory load at its high-load threshold. The sentinel stops rearming when
    // its collectible load context unloads, so it never keeps that alive.
    static class Clock {
        const int MinimumPrune = 1024;
        static readonly object Gate = new();
        static List<WeakReference<JavaSoftReferenceSlot>> current = new();
        static List<WeakReference<JavaSoftReferenceSlot>> previous = new();
        static int pruneAt = MinimumPrune;
        static int epoch;
        static int observedFullCollections = GC.CollectionCount(GC.MaxGeneration);
        static volatile bool stopped;
        static readonly MethodInfo? MemoryInfo =
            typeof(GC).GetMethod("GetGCMemoryInfo", Type.EmptyTypes);

        static Clock() {
            StopWhenTheLoadContextUnloads();
            _ = new Sentinel();
        }

        internal static int Epoch => Volatile.Read(ref epoch);

        internal static int Register(JavaSoftReferenceSlot slot) {
            lock (Gate) {
                if (current.Count >= pruneAt) {
                    current.RemoveAll(entry => !entry.TryGetTarget(out _));
                    pruneAt = Math.Max(MinimumPrune, current.Count * 2);
                }
                current.Add(new WeakReference<JavaSoftReferenceSlot>(slot));
                return epoch;
            }
        }

        static void Advance(bool underPressure) {
            // Allocate before rotating, so an OutOfMemoryException leaves
            // every bucket in place for the next attempt.
            var fresh = new List<WeakReference<JavaSoftReferenceSlot>>();
            var freshPrevious = underPressure ? new List<WeakReference<JavaSoftReferenceSlot>>() : null;
            List<WeakReference<JavaSoftReferenceSlot>> expired;
            List<WeakReference<JavaSoftReferenceSlot>>? alsoExpired = null;
            int throughEpoch;
            lock (Gate) {
                expired = previous;
                if (freshPrevious is not null) {
                    alsoExpired = current;
                    previous = freshPrevious;
                    throughEpoch = epoch;
                } else {
                    previous = current;
                    throughEpoch = epoch - 1;
                }
                current = fresh;
                pruneAt = MinimumPrune;
                Volatile.Write(ref epoch, epoch + 1);
            }
            Expire(expired, throughEpoch);
            if (alsoExpired is not null) {
                Expire(alsoExpired, throughEpoch);
            }
        }

        static void Expire(List<WeakReference<JavaSoftReferenceSlot>> entries, int throughEpoch) {
            foreach (var entry in entries) {
                if (entry.TryGetTarget(out var slot)) {
                    slot.Expire(throughEpoch);
                }
            }
        }

        static bool MemoryLoadIsHigh() {
            if (MemoryInfo is null) {
                return false;
            }
            try {
                object info = MemoryInfo.Invoke(null, null)!;
                Type type = info.GetType();
                long load = (long)type.GetProperty("MemoryLoadBytes")!.GetValue(info)!;
                long high = (long)type.GetProperty("HighMemoryLoadThresholdBytes")!.GetValue(info)!;
                return high > 0 && load >= high;
            } catch (Exception) {
                // A runtime without the memory-load contract, or no memory to
                // ask: count full collections only.
                return false;
            }
        }

        // netstandard2.0 has no AssemblyLoadContext, so its Unloading event is
        // found by name; a runtime without it cannot unload this assembly.
        static void StopWhenTheLoadContextUnloads() {
            try {
                Type? loadContextType = Type.GetType(
                    "System.Runtime.Loader.AssemblyLoadContext, System.Runtime.Loader",
                    false
                );
                EventInfo? unloading = loadContextType?.GetEvent("Unloading");
                object? context = loadContextType
                    ?.GetMethod("GetLoadContext", new[] { typeof(Assembly) })
                    ?.Invoke(null, new object[] { typeof(Clock).Assembly });
                MethodInfo stop = typeof(Clock).GetMethod(
                    nameof(Stop),
                    BindingFlags.NonPublic | BindingFlags.Static
                )!;
                if (context is not null && unloading?.EventHandlerType is { } handlerType) {
                    unloading.AddEventHandler(context, Delegate.CreateDelegate(handlerType, stop));
                }
            } catch (Exception) {
                // Without the event the sentinel rearms until process shutdown.
            }
        }

        static void Stop(object? context) => stopped = true;

        sealed class Sentinel {
            ~Sentinel() {
                if (stopped || Environment.HasShutdownStarted) {
                    return;
                }
                try {
                    int full = GC.CollectionCount(GC.MaxGeneration);
                    int passed = full - observedFullCollections;
                    if (passed > 0) {
                        Advance(passed > 1 || MemoryLoadIsHigh());
                        observedFullCollections = full;
                    }
                } catch (OutOfMemoryException) {
                    // Retry at the next collection; the epoch did not advance.
                } finally {
                    GC.ReRegisterForFinalize(this);
                }
            }
        }
    }
}

sealed class JavaWeakReference<T> : JavaReference<T>
    where T : class {
    WeakReference<T>? reference;

    public JavaWeakReference(T? value) {
        if (value is not null) {
            reference = new WeakReference<T>(value);
        }
    }

    public override T? Get() {
        var current = reference;
        return current is not null && current.TryGetTarget(out var value) ? value : null;
    }
}

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
sealed class JavaEnumNameAttribute(string name) : Attribute {
    internal string Name { get; } = name;
}

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
sealed class JavaEnumOrdinalAttribute(int ordinal) : Attribute {
    internal int Ordinal { get; } = ordinal;
}

sealed class JavaRuntime {
    static readonly JavaRuntime Instance = new();

    internal static JavaRuntime getRuntime() => Instance;

    internal void addShutdownHook(JavaThread thread) =>
        AppDomain.CurrentDomain.ProcessExit += (_, _) => thread.Start();
}

sealed class JavaProcess : IDisposable {
    readonly Process process;
    readonly Stream inputStream;
    readonly Stream outputStream;
    readonly CancellationTokenRegistration cancellationRegistration;
    int disposeStarted;

    internal JavaProcess(Process process) {
        this.process = process;
        inputStream = process.StandardOutput.BaseStream;
        outputStream = process.StandardInput.BaseStream;
        var cancellation = JavaCancellation.CurrentToken;
        if (cancellation.CanBeCanceled) {
            cancellationRegistration = cancellation.Register(
                static state => ((JavaProcess)state!).CancelForEvaluation(),
                this
            );
        }
    }

    internal bool IsAlive() {
        try {
            return Volatile.Read(ref disposeStarted) == 0 && !process.HasExited;
        } catch (Exception error)
            when (error is InvalidOperationException or ObjectDisposedException) {
            return false;
        }
    }

    internal JavaProcess DestroyForcibly() {
        try {
            if (IsAlive()) {
                Kill(process);
            }
        } catch (Exception error)
            when (error
                    is InvalidOperationException
                        or ObjectDisposedException
                        or ThreadInterruptedException
            ) { }
        return this;
    }

    void CancelForEvaluation() {
        // CancellationToken callbacks run synchronously on the thread closing
        // the evaluation context. Never let process teardown replace the
        // product's stable timeout/cancellation diagnostic.
        try { Terminate(); } catch (Exception error)
            when (error is not StackOverflowException and not OutOfMemoryException) { }
    }

    // Killing the owned process tree and closing both redirected pipes are
    // separate operations on .NET. Do both so a reader blocked in a pipe read
    // is released even when process-exit notification races disposal.
    internal JavaProcess Terminate() {
        DestroyForcibly();
        ClosePipes();
        return this;
    }

    internal void ClosePipes() {
        DisposePipe(outputStream);
        DisposePipe(inputStream);
    }

    static void DisposePipe(Stream stream) {
        while (true) {
            try {
                stream.Dispose();
                return;
            }
            // Thread.Interrupt may race the SafePipeHandle spin wait used by
            // Stream.Dispose. The exception clears the interrupt; retry so the
            // redirected pipe is still deterministically released.
            catch (ThreadInterruptedException) { } catch (Exception error)
                when (error is IOException or ObjectDisposedException) { return; }
        }
    }

    public void Dispose() {
        if (Interlocked.Exchange(ref disposeStarted, 1) != 0) {
            return;
        }
        try {
            try {
                if (!process.HasExited) {
                    Kill(process);
                }
            } catch (Exception error)
                when (error
                        is InvalidOperationException
                            or ObjectDisposedException
                            or ThreadInterruptedException
                ) { }
            ClosePipes();
        } finally {
            cancellationRegistration.Dispose();
            process.Dispose();
        }
    }

    static void Kill(Process process) {
#if NETSTANDARD2_0
        process.Kill();
#else
        process.Kill(entireProcessTree: true);
#endif
    }
}

static partial class JavaCompat {
    static readonly bool AssertionsEnabled = string.Equals(
        Environment.GetEnvironmentVariable("DRIPSHARP_JAVA_ASSERTIONS"),
        "true",
        StringComparison.OrdinalIgnoreCase
    );

    internal static void Assert(Func<bool> condition, Func<object?>? message = null) {
        if (AssertionsEnabled && !condition()) {
            throw new JavaAssertionError(message?.Invoke()?.ToString());
        }
    }

    // CLR signed division traps MIN_VALUE / -1 even in unchecked code.
    // Java wraps the quotient and defines a zero remainder in this case.
    internal static int IntegralDivide(int left, int right) =>
        left == int.MinValue && right == -1 ? int.MinValue : left / right;

    internal static long IntegralDivide(long left, long right) =>
        left == long.MinValue && right == -1 ? long.MinValue : left / right;

    internal static int IntegralRemainder(int left, int right) =>
        left == int.MinValue && right == -1 ? 0 : left % right;

    internal static long IntegralRemainder(long left, long right) =>
        left == long.MinValue && right == -1 ? 0L : left % right;

    // Evaluate the location once (including null/bounds checks), then save its
    // value before the deferred RHS. The RHS may mutate that very location.
    internal static T CompoundAssign<T>(ref T target, Func<T, T> operation) {
        T previous = target;
        return target = operation(previous);
    }

    internal static int AddAssign(ref int target, double value) =>
        target = NarrowToInt(target + value);

    internal static int MultiplyAssign(ref int target, float value) =>
        target = NarrowToInt(target * value);

    internal static int DivideAssign(ref int target, float value) =>
        target = NarrowToInt(target / value);

    static int NarrowToInt(float value) => float.IsNaN(value)
        ? 0
        : value >= int.MaxValue
            ? int.MaxValue
            : value <= int.MinValue
                ? int.MinValue
                : (int)value;

    static int NarrowToInt(double value) => double.IsNaN(value)
        ? 0
        : value >= int.MaxValue
            ? int.MaxValue
            : value <= int.MinValue
                ? int.MinValue
                : (int)value;

    internal static NumberFormatInfo DecimalFormatSymbols(CultureInfo culture) {
        var symbols = (NumberFormatInfo)culture.NumberFormat.Clone();
        symbols.PositiveInfinitySymbol = "∞";
        // Java 17 CLDR's neutral Arabic uses Arabic-Indic digits. .NET's
        // neutral Arabic locale uses Latin digits on some ICU releases.
        if (culture.Name == "ar") {
            symbols.NumberDecimalSeparator = "\u066b";
            symbols.NumberGroupSeparator = "\u066c";
            symbols.NegativeSign = "\u061c-";
            symbols.NaNSymbol = "ليس\u00a0رقم";
            symbols.NativeDigits = new[] { "٠", "١", "٢", "٣", "٤", "٥", "٦", "٧", "٨", "٩" };
        }
        return symbols;
    }

    internal static long NumberLongValue(IConvertible value) => value switch {
        float number => NumberLongValue(number),
        double number => NumberLongValue(number),
        _ => value.ToInt64(CultureInfo.InvariantCulture),
    };

    // Primitive overloads keep Java's (int)/(long) casts in per-pixel loops
    // from boxing. Integral ones stop int/long arguments binding to float.
    internal static long NumberLongValue(float number) => float.IsNaN(number)
        ? 0
        : number >= long.MaxValue
            ? long.MaxValue
            : number <= long.MinValue
                ? long.MinValue
                : (long)number;

    internal static long NumberLongValue(double number) => double.IsNaN(number)
        ? 0
        : number >= long.MaxValue
            ? long.MaxValue
            : number <= long.MinValue
                ? long.MinValue
                : (long)number;

    internal static long NumberLongValue(long number) => number;

    internal static long NumberLongValue(ulong number) => checked((long)number);

    internal static int NumberIntValue(float number) => NarrowToInt(number);

    internal static int NumberIntValue(double number) => NarrowToInt(number);

    internal static int NumberIntValue(long number) => unchecked((int)number);

    internal static int NumberIntValue(IConvertible value) => value switch {
        float number => NarrowToInt(number),
        double number => NarrowToInt(number),
        decimal number when number >= int.MaxValue => int.MaxValue,
        decimal number when number <= int.MinValue => int.MinValue,
        decimal number => (int)decimal.Truncate(number),
        _ => unchecked((int)value.ToInt64(CultureInfo.InvariantCulture)),
    };

    internal static readonly TextWriter @out = Console.Out;

    internal static bool IsWindows() => RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

    internal static bool IsMacOS() => RuntimeInformation.IsOSPlatform(OSPlatform.OSX);

    internal static bool IsLinux() => RuntimeInformation.IsOSPlatform(OSPlatform.Linux);

    static readonly Dictionary<string, string> SystemProperties = new(StringComparer.Ordinal) {
        ["os.name"] = IsMacOS()
            ? "Mac OS X"
            : IsWindows()
                ? "Windows"
                : IsLinux()
                    ? "Linux"
                    : Environment.OSVersion.Platform.ToString(),
        ["os.version"] = Environment.OSVersion.VersionString,
        ["os.arch"] = RuntimeInformation.OSArchitecture switch {
            Architecture.X64 => "amd64",
            Architecture.Arm64 => "aarch64",
            Architecture.X86 => "x86",
            Architecture.Arm => "arm",
            var architecture => architecture.ToString().ToLowerInvariant(),
        },
        ["java.version"] = Environment.Version.ToString(),
        ["user.home"] = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        ["user.dir"] = Environment.CurrentDirectory,
        ["java.io.tmpdir"] = Path.GetTempPath(),
        ["file.separator"] = Path.DirectorySeparatorChar.ToString(),
        ["path.separator"] = Path.PathSeparator.ToString(),
        ["line.separator"] = Environment.NewLine,
    };

    internal static T RequireNonNull<T>(T? value, string? message = null) =>
        value is null ? throw new NullReferenceException(message) : value;

    internal static string? Getenv(string name) => Environment.GetEnvironmentVariable(name);

    internal static string ExceptionMessage(Exception? exception) {
        if (exception is null) {
            return null!;
        }
        var method = exception.GetType().GetMethod("GetMessage", Type.EmptyTypes);
        return method is null ? exception.Message : (method.Invoke(exception, null) as string)!;
    }

    internal static string ClassName(Type type, string destinationNamespace, string sourcePackage) {
        var fullName = type.FullName ?? type.Name;
        if (!fullName.Equals(destinationNamespace, StringComparison.Ordinal)
            && !fullName.StartsWith(destinationNamespace + ".", StringComparison.Ordinal)
        ) {
            return fullName.Replace('+', '$');
        }
        var relative = fullName.Substring(destinationNamespace.Length).TrimStart('.');
        var typeSeparator = relative.LastIndexOf('.');
        if (typeSeparator < 0) {
            return sourcePackage + "." + relative.Replace('+', '$');
        }
        var package = string.Join(
            ".",
            relative.Substring(0, typeSeparator).Split('.').Select(PackageSegment)
        );
        var className = relative.Substring(typeSeparator + 1).Replace('+', '$');
        return sourcePackage + "." + package + "." + className;
    }

    internal static string PackageSegment(string segment) => segment switch {
        "FileTypes" => "filetypedetector",
        "Filters"
        or "Operators"
        or "Exceptions"
        or "Actions"
        or "Annotations"
        or "Encodings"
        or "Types" => segment.Substring(0, segment.Length - 1).ToLowerInvariant(),
        _ => segment.ToLowerInvariant(),
    };

    internal static string Concat(object? left, object? right) =>
        JavaString(left) + JavaString(right);

    static string JavaString(object? value) => StringValueOf(value);

    // Character queries run for every character PDF, CMap and Type 1 tokenizers
    // read. ASCII is answered directly, and other BMP code points use the char
    // overload, which never allocates on any target framework. Surrogate code
    // units and values outside Unicode have no category, as before.
    static bool TryGetUnicodeCategory(int codePoint, out UnicodeCategory category) {
        if ((uint)codePoint <= char.MaxValue) {
            category = CharUnicodeInfo.GetUnicodeCategory((char)codePoint);
            return category != UnicodeCategory.Surrogate;
        }
        if (!Rune.IsValid(codePoint)) {
            category = UnicodeCategory.OtherNotAssigned;
            return false;
        }
        category = Rune.GetUnicodeCategory(new Rune(codePoint));
        return true;
    }

    static bool IsLetterCategory(UnicodeCategory category) =>
        category
            is UnicodeCategory.UppercaseLetter
                or UnicodeCategory.LowercaseLetter
                or UnicodeCategory.TitlecaseLetter
                or UnicodeCategory.ModifierLetter
                or UnicodeCategory.OtherLetter;

    internal static bool IsDigit(int codePoint) {
        if ((uint)codePoint < 0x80) {
            return (uint)(codePoint - '0') <= 9;
        }
        return TryGetUnicodeCategory(codePoint, out var category)
            && category == UnicodeCategory.DecimalDigitNumber;
    }

    internal static bool IsLetterOrDigit(int codePoint) {
        if ((uint)codePoint < 0x80) {
            return (uint)(codePoint - '0') <= 9 || (uint)((codePoint | 0x20) - 'a') <= 'z' - 'a';
        }
        return TryGetUnicodeCategory(codePoint, out var category)
            && (IsLetterCategory(category) || category == UnicodeCategory.DecimalDigitNumber);
    }

    internal static string CodePointToString(int codePoint) {
        // Character.toString(int) preserves every BMP char value, including an
        // unpaired surrogate. ConvertFromUtf32 is stricter and rejects those.
        if (codePoint is >= char.MinValue and <= char.MaxValue) {
            return ((char)codePoint).ToString();
        }
        return char.ConvertFromUtf32(codePoint);
    }

    internal static int CodePointAt(string value, int index) {
        ArgumentNullException.ThrowIfNull(value);
        if ((uint)index >= (uint)value.Length) {
            throw new IndexOutOfRangeException();
        }
        var first = value[index];
        return char.IsHighSurrogate(first)
            && index + 1 < value.Length
            && char.IsLowSurrogate(value[index + 1])
                ? char.ConvertToUtf32(first, value[index + 1])
                : first;
    }

    // A nested holder keeps the table independent of JavaCompat's static
    // initialization order across its partial files.
    static class AsciiCharacterTypes {
        internal static readonly byte[] Values = Table();

        static byte[] Table() {
            var types = new byte[0x80];
            for (var index = 0; index < types.Length; index++) {
                types[index] = (byte)CharacterType(CharUnicodeInfo.GetUnicodeCategory((char)index));
            }
            return types;
        }
    }

    internal static int CharacterType(int codePoint) {
        if ((uint)codePoint < 0x80) {
            return ((sbyte)AsciiCharacterTypes.Values[codePoint]);
        }
        return TryGetUnicodeCategory(codePoint, out var category) ? CharacterType(category) : 0;
    }

    static int CharacterType(UnicodeCategory category) => category switch {
        UnicodeCategory.UppercaseLetter => 1,
        UnicodeCategory.LowercaseLetter => 2,
        UnicodeCategory.TitlecaseLetter => 3,
        UnicodeCategory.ModifierLetter => 4,
        UnicodeCategory.OtherLetter => 5,
        UnicodeCategory.NonSpacingMark => 6,
        UnicodeCategory.EnclosingMark => 7,
        UnicodeCategory.SpacingCombiningMark => 8,
        UnicodeCategory.DecimalDigitNumber => 9,
        UnicodeCategory.LetterNumber => 10,
        UnicodeCategory.OtherNumber => 11,
        UnicodeCategory.SpaceSeparator => 12,
        UnicodeCategory.LineSeparator => 13,
        UnicodeCategory.ParagraphSeparator => 14,
        UnicodeCategory.Control => 15,
        UnicodeCategory.Format => 16,
        UnicodeCategory.PrivateUse => 18,
        UnicodeCategory.Surrogate => 19,
        UnicodeCategory.DashPunctuation => 20,
        UnicodeCategory.OpenPunctuation => 21,
        UnicodeCategory.ClosePunctuation => 22,
        UnicodeCategory.ConnectorPunctuation => 23,
        UnicodeCategory.OtherPunctuation => 24,
        UnicodeCategory.MathSymbol => 25,
        UnicodeCategory.CurrencySymbol => 26,
        UnicodeCategory.ModifierSymbol => 27,
        UnicodeCategory.OtherSymbol => 28,
        UnicodeCategory.InitialQuotePunctuation => 29,
        UnicodeCategory.FinalQuotePunctuation => 30,
        _ => 0,
    };

    internal static int CharacterDigit(char value, int radix) {
        var digit = value is >= '0' and <= '9'
            ? value - '0'
            : value is >= 'a' and <= 'z'
                ? value - 'a' + 10
                : value is >= 'A' and <= 'Z'
                    ? value - 'A' + 10
                    : (int)char.GetNumericValue(value);
        return digit >= 0 && digit < radix ? digit : -1;
    }

    internal static bool IsWhitespace(char value) => char.IsWhiteSpace(value);

    internal static int ToUpperCase(int codePoint) {
        if ((uint)codePoint < 0x80) {
            return (uint)(codePoint - 'a') <= 'z' - 'a' ? codePoint - ('a' - 'A') : codePoint;
        }
        if ((uint)codePoint <= char.MaxValue) {
            return char.IsSurrogate((char)codePoint)
                ? codePoint
                : char.ToUpperInvariant((char)codePoint);
        }
        return Rune.IsValid(codePoint)
            ? Rune.ToUpperInvariant(new Rune(codePoint)).Value
            : codePoint;
    }

    internal static StringBuilder AppendCodePoint(StringBuilder builder, int codePoint) =>
        builder.Append(CodePointToString(codePoint));

    internal static bool EqualsIgnoreCase(string value, string? other) =>
        string.Equals(value, other, StringComparison.OrdinalIgnoreCase);

    internal static bool StringStartsWith(string value, string prefix) =>
        value.StartsWith(prefix, StringComparison.Ordinal);

    internal static bool StringStartsWith(string value, string prefix, int offset) => offset >= 0
        && offset <= value.Length
        && value.AsSpan(offset).StartsWith(prefix.AsSpan(), StringComparison.Ordinal);

    internal static bool StringEndsWith(string value, string suffix) =>
        value.EndsWith(suffix, StringComparison.Ordinal);

    internal static string StringSubstring(string value, int beginIndex, int endIndex) =>
        value.Substring(beginIndex, endIndex - beginIndex);

    internal static int StringIndexOf(string value, int character) => value.IndexOf((char)character);

    internal static int StringLastIndexOf(string value, int character) =>
        value.LastIndexOf((char)character);

    internal static int StringLastIndexOf(string value, int character, int fromIndex) =>
        value.Length == 0 || fromIndex < 0
            ? -1
            : value.LastIndexOf((char)character, Math.Min(fromIndex, value.Length - 1));

    internal static bool StringContains(string value, string part) =>
        value.Contains(part, StringComparison.Ordinal);

    internal static string StringTrim(string value) {
        var start = 0;
        while (start < value.Length && value[start] <= '\u0020') {
            start++;
        }
        var end = value.Length;
        while (end > start && value[end - 1] <= '\u0020') {
            end--;
        }
        return value.Substring(start, end - start);
    }

    internal static int LongHashCode(long value) =>
        unchecked((int)(value ^ (long)((ulong)value >> 32)));

    internal static int StringHashCode(string value) {
        var result = 0;
        foreach (var character in value) {
            result = unchecked(31 * result + character);
        }
        return result;
    }

    internal static string StringValueOf(object? value) => value switch {
        null => "null",
        bool boolean => boolean ? "true" : "false",
        double number => JavaFloatingString(number),
        float number => JavaFloatingString(number),
        Uri uri => UriToString(uri),
        Regex regex => JavaCompat.RegexPattern(regex),
        System.Xml.XmlNode node => $"[{node.Name}: {node.Value ?? "null"}]",
        System.Collections.IDictionary map
            when value.GetType().GetMethod(nameof(ToString), Type.EmptyTypes)?.DeclaringType
                == typeof(object) => "{"
            + string.Join(
                ", ",
                map.Keys
                    .Cast<object?>()
                    .Select(key => StringValueOf(key) + "=" + StringValueOf(map[key!]))
            )
            + "}",
        System.Collections.IEnumerable values
            when value is not string
                && !value.GetType().IsArray
                && value.GetType().GetMethod(nameof(ToString), Type.EmptyTypes)?.DeclaringType
                    == typeof(object) => "["
            + string.Join(", ", values.Cast<object?>().Select(StringValueOf))
            + "]",
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? "null",
    };

    internal static string StringValueOf(char value) => value.ToString();

    internal static string StringValueOf(char[] value) => new(value);

    internal static string StringValueOf(bool value) => value ? "true" : "false";

    internal static string StringValueOf(int value) => value.ToString(CultureInfo.InvariantCulture);

    internal static string StringValueOf(long value) => value.ToString(CultureInfo.InvariantCulture);

    internal static string StringValueOf(float value) => JavaFloatingString(value);

    internal static string StringValueOf(double value) => JavaFloatingString(value);

    internal static string Normalize(string value, NormalizationForm form) => value.Normalize(form);

    internal static byte[] StringGetBytes(string value, Encoding encoding) {
        if (ReferenceEquals(encoding, JavaStandardCharsets.UTF16)) {
            return Utf16WithByteOrderMark(value);
        }
        if (encoding.CodePage == Encoding.UTF8.CodePage) {
            encoding = JavaUtf8Encoder;
        }
        return encoding.GetBytes(value);
    }

    // String.getBytes(UTF_8) replaces unpaired surrogates with '?'. The
    // replacement fallback is immutable, so one shared encoder is thread-safe.
    static readonly Encoding JavaUtf8Encoder = CreateJavaUtf8Encoder();

    static Encoding CreateJavaUtf8Encoder() {
        var encoding = (Encoding)new UTF8Encoding(false, false).Clone();
        encoding.EncoderFallback = new EncoderReplacementFallback("?");
        return encoding;
    }

    static byte[] Utf16WithByteOrderMark(string value) {
        var payload = Encoding.BigEndianUnicode.GetBytes(value);
        var result = new byte[payload.Length + 2];
        result[0] = unchecked((byte)0xFE);
        result[1] = unchecked((byte)0xFF);
        Buffer.BlockCopy(payload, 0, result, 2, payload.Length);
        return result;
    }

    internal static byte[] StringGetBytes(string value, string encoding) {
        if (encoding.Equals("UTF-16", StringComparison.OrdinalIgnoreCase)) {
            return Utf16WithByteOrderMark(value);
        }
        if (encoding.Equals("UTF-16BE", StringComparison.OrdinalIgnoreCase)) {
            return Encoding.BigEndianUnicode.GetBytes(value);
        }
        if (encoding.Equals("UTF-16LE", StringComparison.OrdinalIgnoreCase)) {
            return Encoding.Unicode.GetBytes(value);
        }
        if (encoding.Equals("ISO-8859-1", StringComparison.OrdinalIgnoreCase)) {
            var bytes = new List<byte>();
            foreach (var rune in value.EnumerateRunes()) {
                bytes.Add(unchecked((byte)(rune.Value <= 0xff ? rune.Value : '?')));
            }
            return bytes.ToArray();
        }
        return StringGetBytes(value, Encoding.GetEncoding(encoding));
    }

    static string JavaFloatingString(double value) {
        if (double.IsNaN(value)) {
            return "NaN";
        }
        if (double.IsPositiveInfinity(value)) {
            return "Infinity";
        }
        if (double.IsNegativeInfinity(value)) {
            return "-Infinity";
        }
        if (value == 0) {
            return BitConverter.DoubleToInt64Bits(value) < 0 ? "-0.0" : "0.0";
        }
        // Double.ToString("R") uses "5E-324" for the minimum subnormal,
        // whereas Java's canonical Double.toString representation is
        // "4.9E-324". Keep the exact Java spelling at this boundary.
        if (BitConverter.DoubleToInt64Bits(value) == 1) {
            return "4.9E-324";
        }
        if (BitConverter.DoubleToInt64Bits(value) == unchecked((long)0x8000000000000001UL)) {
            return "-4.9E-324";
        }
        return JavaFiniteFloatingString(
            value.ToString("R", CultureInfo.InvariantCulture),
            Math.Abs(value)
        );
    }

    static string JavaFloatingString(float value) {
        if (float.IsNaN(value)) {
            return "NaN";
        }
        if (float.IsPositiveInfinity(value)) {
            return "Infinity";
        }
        if (float.IsNegativeInfinity(value)) {
            return "-Infinity";
        }
        if (value == 0) {
            return BitConverter.ToInt32(BitConverter.GetBytes(value), 0) < 0 ? "-0.0" : "0.0";
        }
        return JavaFloatDigits(value);
    }

    // Java 17's decimal interval is strict and symmetric; at exact powers
    // of two it uses the closer predecessor's spacing on both sides. The
    // integral fast path also retains digits that modern shortest printers omit.
    // Use exact rational arithmetic so these decisions do not depend on libm.
    static string JavaFloatDigits(float value) {
        var magnitude = Math.Abs((double)value);
        var bits =
            unchecked((uint)BitConverter.ToInt32(BitConverter.GetBytes(value), 0)) & 0x7fffffffU;
        var encodedExponent = (int)(bits >> 23);
        var significand = bits & 0x7fffffU;
        if (encodedExponent != 0) {
            significand |= 1U << 23;
        }
        var exponent = encodedExponent == 0 ? -149 : encodedExponent - 127 - 23;
        var length = 0;
        for (var n = significand; n != 0; n >>= 1) {
            length++;
        }
        var top = exponent + length - 1;
        var precision = encodedExponent == 0 ? length : 24;
        var numerator = new BigInteger(significand);
        var denominator = BigInteger.One;
        if (exponent >= 0) {
            numerator <<= exponent;
        } else {
            denominator <<= -exponent;
        }
        if (top <= 62 && numerator % denominator == 0) {
            var integer = numerator / denominator;
            var discardBits = top - precision - 1;
            var decimalPlaces = discardBits > 1
                ? (BigInteger.One << discardBits).ToString(CultureInfo.InvariantCulture).Length - 1
                : 0;
            var divisor = BigInteger.Pow(10, decimalPlaces);
            var coefficient = BigInteger.DivRem(integer, divisor, out var remainder);
            if (remainder * 2 >= divisor) {
                coefficient++;
            }
            var text = coefficient.ToString(CultureInfo.InvariantCulture)
                + "E"
                + decimalPlaces.ToString(CultureInfo.InvariantCulture);
            return JavaFiniteFloatingString(value < 0 ? "-" + text : text, magnitude);
        }
        // Half an ulp, narrowed to a quarter at a power-of-two boundary.
        var marginExponent = top - precision - ((significand & (significand - 1)) == 0 ? 1 : 0);
        var marginNumerator = BigInteger.One;
        var marginDenominator = BigInteger.One;
        if (marginExponent >= 0) {
            marginNumerator <<= marginExponent;
        } else {
            marginDenominator <<= -marginExponent;
        }
        var decimalExponent = (int)Math.Floor(Math.Log10(magnitude));
        for (var digits = 1; digits <= 12; digits++) {
            var scale = digits - 1 - decimalExponent;
            var n = numerator * (scale > 0 ? BigInteger.Pow(10, scale) : BigInteger.One);
            var d = denominator * (scale < 0 ? BigInteger.Pow(10, -scale) : BigInteger.One);
            var coefficient = BigInteger.DivRem(n, d, out var remainder);
            var compare = (remainder * 2).CompareTo(d);
            if (compare > 0 || (compare == 0 && !coefficient.IsEven)) {
                coefficient++;
            }
            var distance = BigInteger.Abs(coefficient * d - n);
            var scaledMargin =
                marginNumerator * (scale > 0 ? BigInteger.Pow(10, scale) : BigInteger.One);
            var scaledMarginDenominator =
                marginDenominator * (scale < 0 ? BigInteger.Pow(10, -scale) : BigInteger.One);
            if (distance * scaledMarginDenominator >= scaledMargin * d) {
                continue;
            }
            if (digits == 1 && (decimalExponent < -3 || decimalExponent >= 8)) {
                continue;
            }
            var text = coefficient.ToString(CultureInfo.InvariantCulture)
                + "E"
                + (-scale).ToString(CultureInfo.InvariantCulture);
            return JavaFiniteFloatingString(value < 0 ? "-" + text : text, magnitude);
        }
        throw new InvalidOperationException("Unable to format a finite float.");
    }

    static string JavaFiniteFloatingString(string text, double magnitude) {
        var negative = text[0] == '-';
        if (negative) {
            text = text[1..];
        }
        var exponentIndex = text.IndexOfAny(new[] { 'E', 'e' });
        var exponent = 0;
        if (exponentIndex >= 0) {
            exponent = int.Parse(text[(exponentIndex + 1)..], CultureInfo.InvariantCulture);
            text = text[..exponentIndex];
        }
        var decimalIndex = text.IndexOf('.');
        var decimalPosition = (decimalIndex < 0 ? text.Length : decimalIndex) + exponent;
        var digits = text.Replace(".", "", StringComparison.Ordinal);
        while (digits.Length > 1 && digits[0] == '0') {
            digits = digits[1..];
            decimalPosition--;
        }
        while (digits.Length > 1 && digits[^1] == '0') {
            digits = digits[..^1];
        }

        string result;
        if (magnitude >= 1e7 || magnitude < 1e-3) {
            result = digits.Length == 1 ? digits + ".0" : digits[0] + "." + digits[1..];
            result += "E" + (decimalPosition - 1).ToString(CultureInfo.InvariantCulture);
        } else if (decimalPosition <= 0) {
            result = "0." + new string('0', -decimalPosition) + digits;
        } else if (decimalPosition >= digits.Length) {
            result = digits + new string('0', decimalPosition - digits.Length) + ".0";
        } else {
            result = digits.Insert(decimalPosition, ".");
        }
        return negative ? "-" + result : result;
    }

    internal static string EnumName(object value) {
        var field = EnumConstantField(value, out _);
        if (field is not null) {
            return field.GetCustomAttribute<JavaEnumNameAttribute>()?.Name ?? field.Name;
        }
        // A translated enum's ToString calls EnumName, so only values that are
        // not translated enum constants may fall back to ToString.
        if (!IsTranslatedEnum(value.GetType())) {
            return value.ToString() ?? string.Empty;
        }
        throw new InvalidOperationException(
            $"{value.GetType().FullName} is not a declared enum constant yet; its enum is still initializing."
        );
    }

    internal static int EnumOrdinal(object value) {
        var type = value.GetType();
        if (type.IsEnum) {
            return Convert.ToInt32(value, CultureInfo.InvariantCulture);
        }
        if (EnumOrdinals.TryGetValue(value, out var known)) {
            return known.Value;
        }
        var field = EnumConstantField(value, out var constants);
        if (field is null) {
            throw new ArgumentException("Value is not a declared enum constant", nameof(value));
        }
        var ordinal = field.GetCustomAttribute<JavaEnumOrdinalAttribute>()?.Ordinal
            ?? Array.IndexOf(constants, field);
        EnumOrdinals.GetValue(value, _ => new StrongBox<int>(ordinal));
        return ordinal;
    }

    // Ordinals of the constants asked about so far (keyed by reference):
    // finding one takes reflection, and char strings ask for every operator.
    static readonly ConditionalWeakTable<object, StrongBox<int>> EnumOrdinals = new();

    // A constant with a body is an instance of a nested subclass that declares
    // no constants, so the declaring enum is the nearest type in the value's
    // base chain with a public static field holding the value.
    static FieldInfo? EnumConstantField(object value, out FieldInfo[] constants) {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        for (
            var type = value.GetType();
            type is not null && type != typeof(object);
            type = type.BaseType
        ) {
            var declaring = type;
            constants = declaring
                .GetFields(flags)
                .Where(field => declaring.IsAssignableFrom(field.FieldType))
                .OrderBy(field => field.MetadataToken)
                .ToArray();
            foreach (var field in constants) {
                if (ReferenceEquals(field.GetValue(null), value)) {
                    return field;
                }
            }
        }
        constants = Array.Empty<FieldInfo>();
        return null;
    }

    static bool IsTranslatedEnum(Type type) {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        for (
            var current = type;
            current is not null && current != typeof(object);
            current = current.BaseType
        ) {
            if (current.GetFields(flags).Any(field => field.IsDefined(typeof(JavaEnumNameAttribute), false))) {
                return true;
            }
        }
        return false;
    }

    internal static T EnumValueOf<T>(string name) {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;
        var field = typeof(T)
            .GetFields(flags)
            .Where(candidate => typeof(T).IsAssignableFrom(candidate.FieldType))
            .FirstOrDefault(candidate => string.Equals(
                candidate.GetCustomAttribute<JavaEnumNameAttribute>()?.Name ?? candidate.Name,
                name,
                StringComparison.Ordinal
            ));
        return field?.GetValue(null) is T value
            ? value
            : throw new ArgumentException(
                $"No enum constant {typeof(T).FullName}.{name}",
                nameof(name)
            );
    }

    internal static T[] EnumValues<T>() {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;
        return typeof(T)
            .GetFields(flags)
            .Where(field => typeof(T).IsAssignableFrom(field.FieldType))
            .OrderBy(field => field.MetadataToken)
            .Select(field => (T)field.GetValue(null)!)
            .ToArray();
    }

    internal static int ReflectionFieldModifiers(FieldInfo field) {
        ArgumentNullException.ThrowIfNull(field);
        var modifiers = 0;
        if (field.IsPublic) {
            modifiers |= 0x0001;
        }
        if (field.IsPrivate) {
            modifiers |= 0x0002;
        }
        if (field.IsFamily) {
            modifiers |= 0x0004;
        }
        if (field.IsStatic) {
            modifiers |= 0x0008;
        }
        if (field.IsInitOnly || field.IsLiteral) {
            modifiers |= 0x0010;
        }
        return modifiers;
    }

    internal static bool ReflectionModifierIsFinal(int modifiers) => (modifiers & 0x0010) != 0;

    internal static int ParseInt(string value, int radix) =>
        checked((int)ParseSignedRadix(value, radix, int.MinValue, int.MaxValue));

    internal static bool ParseBoolean(string value) =>
        string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);

    internal static long ParseLong(string value) {
        try {
            return long.Parse(value, CultureInfo.InvariantCulture);
        } catch (Exception error) when (error is FormatException or OverflowException) {
            throw new JavaNumberFormatException(error.Message, error);
        }
    }

    internal static long ParseLong(string value, int radix) =>
        ParseSignedRadix(value, radix, long.MinValue, long.MaxValue);

    static long ParseSignedRadix(string value, int radix, long minimum, long maximum) {
        if (radix is < 2 or > 36) {
            throw new ArgumentException($"Invalid radix {radix}.");
        }
        if (string.IsNullOrEmpty(value)) {
            throw new JavaNumberFormatException("Input string was empty.");
        }
        var index = 0;
        var negative = false;
        if (value[0] is '+' or '-') {
            negative = value[0] == '-';
            index++;
            if (index == value.Length) {
                throw new JavaNumberFormatException($"Invalid number `{value}`.");
            }
        }
        ulong magnitude = 0;
        var negativeLimit = unchecked((ulong)(-(minimum + 1))) + 1UL;
        var limit = negative ? negativeLimit : (ulong)maximum;
        for (; index < value.Length; index++) {
            var character = value[index];
            var digit = character is >= '0' and <= '9'
                ? character - '0'
                : character is >= 'a' and <= 'z'
                    ? character - 'a' + 10
                    : character is >= 'A' and <= 'Z'
                        ? character - 'A' + 10
                        : -1;
            if (digit < 0 || digit >= radix) {
                throw new JavaNumberFormatException($"Invalid number `{value}` for radix {radix}.");
            }
            if (magnitude > (limit - (uint)digit) / (uint)radix) {
                throw new JavaNumberFormatException($"Number `{value}` is out of range.");
            }
            magnitude = magnitude * (uint)radix + (uint)digit;
        }
        if (!negative) {
            return (long)magnitude;
        }
        return magnitude == negativeLimit ? minimum : -(long)magnitude;
    }

    enum FloatingLiteralKind {
        Decimal,
        Hexadecimal,
        NaN,
        PositiveInfinity,
        NegativeInfinity,
    }

    // Java accepts ASCII trim, decimal/hex literals and optional type suffixes,
    // but never locale grouping, localized digits, or case-insensitive specials.
    // The scanner validates that grammar in place, so a plain token is parsed
    // without a regular expression or a substring. On success [start, end) is
    // the literal without surrounding control characters or its type suffix,
    // and for hexadecimal literals [digits, exponent) holds the significand.
    static FloatingLiteralKind ScanFloatingLiteral(
        string value,
        out int start,
        out int end,
        out int digits,
        out int exponent
    ) {
        if (value is null) {
            throw new NullReferenceException();
        }
        start = 0;
        end = value.Length;
        while (start < end && value[start] <= ' ') {
            start++;
        }
        while (end > start && value[end - 1] <= ' ') {
            end--;
        }
        var index = start;
        var negative = false;
        if (index < end && value[index] is '+' or '-') {
            negative = value[index] == '-';
            index++;
        }
        digits = index;
        exponent = end;
        if (IsLiteralAt(value, index, end, "NaN")) {
            return FloatingLiteralKind.NaN;
        }
        if (IsLiteralAt(value, index, end, "Infinity")) {
            return negative
                ? FloatingLiteralKind.NegativeInfinity
                : FloatingLiteralKind.PositiveInfinity;
        }
        var hexadecimal = end - index >= 2 && value[index] == '0' && value[index + 1] is 'x' or 'X';
        if (hexadecimal) {
            index += 2;
        }
        digits = index;
        var significandDigits = SkipDigits(value, ref index, end, hexadecimal);
        if (index < end && value[index] == '.') {
            index++;
            significandDigits += SkipDigits(value, ref index, end, hexadecimal);
        }
        var valid = significandDigits > 0;
        exponent = index;
        if (valid
            && index < end
            && (hexadecimal ? value[index] is 'p' or 'P' : value[index] is 'e' or 'E')
        ) {
            index++;
            if (index < end && value[index] is '+' or '-') {
                index++;
            }
            valid = SkipDigits(value, ref index, end, false) > 0;
        } else if (hexadecimal) {
            valid = false;
        }
        var literalEnd = index;
        if (index < end && value[index] is 'f' or 'F' or 'd' or 'D') {
            index++;
        }
        if (!valid || index != end) {
            throw new JavaNumberFormatException(
                start == end
                    ? "empty String"
                    : $"For input string: \"{value.Substring(start, end - start)}\""
            );
        }
        end = literalEnd;
        return hexadecimal ? FloatingLiteralKind.Hexadecimal : FloatingLiteralKind.Decimal;
    }

    static bool IsLiteralAt(string value, int index, int end, string literal) => end - index
            == literal.Length
        && string.CompareOrdinal(value, index, literal, 0, literal.Length) == 0;

    static int SkipDigits(string value, ref int index, int end, bool hexadecimal) {
        var begin = index;
        while (index < end) {
            var character = value[index];
            if ((uint)(character - '0') > 9
                && (!hexadecimal || (uint)((character | 0x20) - 'a') > 'f' - 'a')
            ) {
                break;
            }
            index++;
        }
        return index - begin;
    }

    // Decimal text goes to the runtime's correctly rounded parser; only a literal
    // with surrounding control characters or a type suffix needs a copy.
    static string DecimalLiteralText(string value, int start, int end) =>
        start == 0 && end == value.Length ? value : value.Substring(start, end - start);

    static ulong HexFloatingBits(
        string text,
        bool negative,
        int begin,
        int p,
        int end,
        int precision,
        int minimumExponent,
        int maximumExponent
    ) {
        var sign = negative ? 1UL << (precision == 53 ? 63 : 31) : 0UL;
        var significand = BigInteger.Zero;
        var fractionDigits = 0;
        var fraction = false;
        for (var i = begin; i < p; i++) {
            if (text[i] == '.') { fraction = true; continue; }
            var c = char.ToLowerInvariant(text[i]);
            significand = (significand << 4) + (c <= '9' ? c - '0' : c - 'a' + 10);
            if (fraction) {
                fractionDigits++;
            }
        }
        if (significand.IsZero) {
            return sign;
        }
        var exponent = BigInteger.Parse(
                text.Substring(p + 1, end - p - 1),
                CultureInfo.InvariantCulture
            )
            - 4 * fractionDigits;
        var length = 0;
        for (var n = significand; n > 0; n >>= 1) {
            length++;
        }
        var top = exponent + length - 1;
        var infinity = precision == 53 ? 0x7ff0000000000000UL : 0x7f800000UL;
        if (top > maximumExponent) {
            return sign | infinity;
        }
        if (top < minimumExponent - precision) {
            return sign;
        }
        var unitExponent = Math.Max((int)top, minimumExponent) - (precision - 1);
        var shift = unitExponent - (int)exponent;
        BigInteger rounded;
        if (shift <= 0) {
            rounded = significand << -shift;
        } else {
            rounded = significand >> shift;
            var remainder = significand - (rounded << shift);
            var half = BigInteger.One << (shift - 1);
            if (remainder > half || (remainder == half && !rounded.IsEven)) {
                rounded++;
            }
        }
        if (rounded >= (BigInteger.One << precision)) { rounded >>= 1; unitExponent++; }
        var implicitBit = 1UL << (precision - 1);
        var mantissa = (ulong)rounded;
        if (mantissa < implicitBit) {
            return sign | mantissa;
        }
        var encodedExponent = unitExponent + precision - 1 - minimumExponent + 1;
        if (encodedExponent >= (precision == 53 ? 2047 : 255)) {
            return sign | infinity;
        }
        return sign | ((ulong)encodedExponent << (precision - 1)) | (mantissa - implicitBit);
    }

    internal static double ParseDouble(string value) {
        switch (ScanFloatingLiteral(value, out var start, out var end, out var digits, out var exponent)) {
            case FloatingLiteralKind.NaN: return double.NaN;
            case FloatingLiteralKind.PositiveInfinity: return double.PositiveInfinity;
            case FloatingLiteralKind.NegativeInfinity: return double.NegativeInfinity;
            case FloatingLiteralKind.Hexadecimal:
                return BitConverter.Int64BitsToDouble(
                    unchecked(
                        (long)HexFloatingBits(
                            value,
                            value[start] == '-',
                            digits,
                            exponent,
                            end,
                            53,
                            -1022,
                            1023
                        )
                    )
                );
            default:
                return double.Parse(
                    DecimalLiteralText(value, start, end),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture
                );
        }
    }

    internal static float ParseFloat(string value) {
        switch (ScanFloatingLiteral(value, out var start, out var end, out var digits, out var exponent)) {
            case FloatingLiteralKind.NaN: return float.NaN;
            case FloatingLiteralKind.PositiveInfinity: return float.PositiveInfinity;
            case FloatingLiteralKind.NegativeInfinity: return float.NegativeInfinity;
            case FloatingLiteralKind.Hexadecimal:
                return BitConverter.ToSingle(
                    BitConverter.GetBytes(
                        unchecked(
                            (uint)HexFloatingBits(
                                value,
                                value[start] == '-',
                                digits,
                                exponent,
                                end,
                                24,
                                -126,
                                127
                            )
                        )
                    ),
                    0
                );
            default:
                return float.Parse(
                    DecimalLiteralText(value, start, end),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture
                );
        }
    }

    internal static int CompareLong(long left, long right) => left.CompareTo(right);

    internal static int CompareInt(int left, int right) => left.CompareTo(right);

    internal static int SumInt(int left, int right) => unchecked(left + right);

    internal static int CompareFloat(float left, float right) => left.CompareTo(right);

    internal static int CompareDouble(double left, double right) {
        if (left < right) {
            return -1;
        }
        if (left > right) {
            return 1;
        }
        if (double.IsNaN(left)) {
            return double.IsNaN(right) ? 0 : 1;
        }
        if (double.IsNaN(right)) {
            return -1;
        }
        var leftBits = BitConverter.DoubleToInt64Bits(left);
        var rightBits = BitConverter.DoubleToInt64Bits(right);
        return leftBits == rightBits
            ? 0
            : leftBits < rightBits
                ? -1
                : 1;
    }

    internal static int StringCompareTo(string left, string right) =>
        string.Compare(left, right, StringComparison.Ordinal);

    internal static int IntLeadingZeros(int value) => LeadingZeroCount(unchecked((uint)value)) - 32;

    internal static int HighestOneBit(int value) => value == 0 ? 0 : 1 << (31 - IntLeadingZeros(value));

    internal static int FloatToIntBits(float value) =>
        float.IsNaN(value) ? 0x7fc00000 : new SingleBits { Single = value }.Int32;

    // netstandard2.0 has no BitConverter.SingleToInt32Bits; an overlapping
    // field reads the IEEE bits without allocating or unsafe code.
    [StructLayout(LayoutKind.Explicit)]
    struct SingleBits {
        [FieldOffset(0)]
        internal float Single;

        [FieldOffset(0)]
        internal int Int32;
    }

    static int LeadingZeroCount(ulong value) {
        if (value == 0) {
            return 64;
        }
        var count = 0;
        for (var bit = 1UL << 63; (value & bit) == 0; bit >>= 1) {
            count++;
        }
        return count;
    }

    internal static long DoubleToLongBits(double value) =>
        double.IsNaN(value) ? 0x7ff8000000000000L : BitConverter.DoubleToInt64Bits(value);

    internal static int DoubleHashCode(double value) {
        var bits = DoubleToLongBits(value);
        return unchecked((int)(bits ^ (long)((ulong)bits >> 32)));
    }

    internal static string ToHexString(int value) =>
        unchecked((uint)value).ToString("x", CultureInfo.InvariantCulture);

    internal static string ToHexString(long value) =>
        unchecked((ulong)value).ToString("x", CultureInfo.InvariantCulture);

    internal static string ToUnsignedString(long value, int radix) {
        const string digits = "0123456789abcdefghijklmnopqrstuvwxyz";
        if (radix is < 2 or > 36) {
            radix = 10;
        }
        var remaining = unchecked((ulong)value);
        if (remaining == 0) {
            return "0";
        }
        var buffer = new char[64];
        var index = buffer.Length;
        while (remaining != 0) {
            buffer[--index] = digits[(int)(remaining % (uint)radix)];
            remaining /= (uint)radix;
        }
        return new string(buffer, index, buffer.Length - index);
    }

    internal static string ToStringRadix(long value, int radix) {
        if (value >= 0) {
            return ToUnsignedString(value, radix);
        }
        return "-" + ToUnsignedString(unchecked(-value), radix);
    }

    internal static string ToStringRadix(int value, int radix) => ToStringRadix((long)value, radix);

    internal static string ToStringRadix(BigInteger value, int radix) {
        const string digits = "0123456789abcdefghijklmnopqrstuvwxyz";
        if (radix is < 2 or > 36) {
            radix = 10;
        }
        if (value.IsZero) {
            return "0";
        }
        var negative = value.Sign < 0;
        var remaining = BigInteger.Abs(value);
        var result = new StringBuilder();
        while (!remaining.IsZero) {
            remaining = BigInteger.DivRem(remaining, radix, out var remainder);
            result.Append(digits[(int)remainder]);
        }
        if (negative) {
            result.Append('-');
        }
        var characters = result.ToString().ToCharArray();
        Array.Reverse(characters);
        return new string(characters);
    }

    internal static int ToUnsignedInt(byte value) => value;

    internal static int CharacterCharCount(int codePoint) => codePoint >= 0x10000 ? 2 : 1;

    internal static string CharacterName(int codePoint) {
        if (!IsValidCodePoint(codePoint)) {
            throw new ArgumentException("Invalid Unicode code point.", nameof(codePoint));
        }
        if (codePoint is >= 'A' and <= 'Z') {
            return $"LATIN CAPITAL LETTER {(char)codePoint}";
        }
        if (codePoint is >= 'a' and <= 'z') {
            return $"LATIN SMALL LETTER {char.ToUpperInvariant((char)codePoint)}";
        }
        if (codePoint is >= '0' and <= '9') {
            string[] digitNames = [
                "ZERO",
                "ONE",
                "TWO",
                "THREE",
                "FOUR",
                "FIVE",
                "SIX",
                "SEVEN",
                "EIGHT",
                "NINE",
            ];
            return $"DIGIT {digitNames[codePoint - '0']}";
        }
        if (codePoint == ' ') {
            return "SPACE";
        }
        return $"U+{codePoint:X4}";
    }

    internal static bool CharacterIsDefined(int codePoint) {
        if (codePoint is >= 0xd800 and <= 0xdfff) {
            return true;
        }
        return TryGetUnicodeCategory(codePoint, out var category)
            && category != UnicodeCategory.OtherNotAssigned;
    }

    internal static bool IsBmpCodePoint(int codePoint) => (uint)codePoint <= 0xffff;

    internal static bool IsValidCodePoint(int codePoint) => (uint)codePoint <= 0x10ffff;

    internal static IEnumerable<int> StringCodePoints(string value) {
        ArgumentNullException.ThrowIfNull(value);
        for (var index = 0; index < value.Length; index++) {
            var first = value[index];
            if (char.IsHighSurrogate(first)
                && index + 1 < value.Length
                && char.IsLowSurrogate(value[index + 1])
            ) {
                yield return char.ConvertToUtf32(first, value[++index]);
            } else {
                yield return first;
            }
        }
    }

    internal static int StringCodePointCount(string value, int beginIndex, int endIndex) {
        ArgumentNullException.ThrowIfNull(value);
        if (beginIndex < 0 || endIndex > value.Length || beginIndex > endIndex) {
            throw new IndexOutOfRangeException();
        }
        var count = 0;
        for (var index = beginIndex; index < endIndex; index++, count++) {
            if (char.IsHighSurrogate(value[index])
                && index + 1 < endIndex
                && char.IsLowSurrogate(value[index + 1])
            ) {
                index++;
            }
        }
        return count;
    }

    internal static T ClassCast<T>(Type type, object value) => value is null
        ? default!
        : type.IsInstanceOfType(value)
            ? (T)value
            : throw new InvalidCastException();

    internal static Type ClassAsSubclass(Type type, Type parentType) => parentType.IsAssignableFrom(type)
        ? type
        : throw new InvalidCastException(
            $"{type.FullName ?? type.Name} is not a subclass of {parentType.FullName ?? parentType.Name}."
        );

    static string? ClassResourceName(Assembly assembly, Type? type, string name) {
        var absolute = name.TrimStart('/').Replace('/', '.');
        var relative = name.Length > 0 && name[0] == '/' || type?.Namespace is null
            ? absolute
            : type.Namespace + "." + absolute;
        if (assembly.GetManifestResourceInfo(relative) is not null) {
            return relative;
        }
        if (assembly.GetManifestResourceInfo(absolute) is not null) {
            return absolute;
        }
        var suffix = "." + absolute;
        var matches = assembly
            .GetManifestResourceNames()
            .Where(candidate => candidate.EndsWith(suffix, StringComparison.Ordinal))
            .Take(2)
            .ToArray();
        return matches.Length == 1 ? matches[0] : null;
    }

    internal static Stream? ClassGetResourceAsStream(Type type, string name) =>
        ClassResourceName(type.Assembly, type, name) is { } resource
            ? type.Assembly.GetManifestResourceStream(resource)
            : null;

    internal static T? ClassGetAnnotation<T>(Type type, Type annotationType)
        where T : class =>
        type.GetCustomAttributes(true).FirstOrDefault(annotationType.IsInstanceOfType) as T;

    internal static ConstructorInfo ClassGetDeclaredConstructor(
        Type type,
        params Type[] parameterTypes
    ) => type.GetConstructor(
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
            binder: null,
            types: parameterTypes,
            modifiers: null
        ) ?? throw new MissingMethodException(type.FullName, ".ctor");

    internal static T ConstructorInvoke<T>(
        ConstructorInfo constructor,
        params object?[] arguments
    ) => (T)constructor.Invoke(arguments);

    internal static T? FieldGetAnnotation<T>(FieldInfo field, Type annotationType)
        where T : class =>
        field.GetCustomAttributes(true).FirstOrDefault(annotationType.IsInstanceOfType) as T;

    internal static bool MemberIsAnnotationPresent(MemberInfo member, Type annotationType) =>
        member.GetCustomAttributes(true).Any(annotationType.IsInstanceOfType);

    internal static Exception NewThrowable() {
        try {
            throw new Exception();
        } catch (Exception throwable) {
            return throwable;
        }
    }

    internal static void PrintStackTrace(Exception exception, object writer) {
        if (writer is TextWriter textWriter) {
            textWriter.WriteLine(exception);
        } else {
            Console.Error.WriteLine(exception);
        }
    }

    internal static StringBuilder Reverse(StringBuilder builder) {
        var runes = builder.ToString().EnumerateRunes().ToArray();
        Array.Reverse(runes);
        builder.Clear();
        foreach (var rune in runes) {
            builder.Append(rune.ToString());
        }
        return builder;
    }

    internal static string? GetProperty(string name) =>
        SystemProperties.TryGetValue(name, out var value) ? value : null;

    internal static string? SetProperty(string name, string value) {
        var previous = GetProperty(name);
        SystemProperties[name] = value;
        return previous;
    }

    internal static string GetProperty(string name, string fallback) => GetProperty(name) ?? fallback;

    internal static T Clone<T>(T value) => value is TimeZoneInfo or string
        ? value
        : value is ICloneable cloneable
            ? (T)cloneable.Clone()!
            : throw new NotSupportedException(
                $"Java clone is not available for destination type {value!.GetType()}."
            );

    sealed class JavaCause {
        internal JavaCause(Exception? value) => Value = value;

        internal Exception? Value { get; }
    }

    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Exception, JavaCause> JavaCauses =
        new();
    static readonly object JavaCausesLock = new();
    static readonly System.Reflection.FieldInfo? ExceptionInnerExceptionField = typeof(Exception).GetField(
            "_innerException",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic
        )
        ?? typeof(Exception).GetField(
            "m_innerException",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic
        );

    // Generated assemblies can each contain their own internal JavaCompat.
    // Keep suppression on the exception so it survives assembly boundaries.
    const string JavaSuppressedKey = "DripSharp.JavaCompat.SuppressedExceptions";

    internal static void AddSuppressed(Exception exception, Exception suppressed) {
        if (exception is null || suppressed is null) {
            throw new NullReferenceException();
        }
        if (ReferenceEquals(exception, suppressed)) {
            throw new ArgumentException("Self-suppression is not permitted.");
        }
        lock (exception) {
            if (exception.Data[JavaSuppressedKey] is not List<Exception> values) {
                values = new List<Exception>();
                exception.Data[JavaSuppressedKey] = values;
            }
            values.Add(suppressed);
        }
    }

    internal static void CloseResource(IDisposable? resource, Exception? primary) {
        if (resource is null) {
            return;
        }
        if (primary is null) {
            resource.Dispose();
        } else {
            try {
                resource.Dispose();
            } catch (Exception closeFailure) { AddSuppressed(primary, closeFailure); }
        }
    }

    internal static Exception InitCause(Exception exception, Exception? cause) {
        ArgumentNullException.ThrowIfNull(exception);
        if (ReferenceEquals(exception, cause)) {
            throw new ArgumentException("Self-causation is not permitted.", nameof(cause));
        }
        lock (JavaCausesLock) {
            if (exception.InnerException is not null || JavaCauses.TryGetValue(exception, out _)) {
                throw new InvalidOperationException("Cause has already been initialized.");
            }
            JavaCauses.Add(exception, new JavaCause(cause));
            if (cause is not null) {
                ExceptionInnerExceptionField?.SetValue(exception, cause);
            }
        }
        return exception;
    }

    internal static Exception? GetCause(Exception exception) {
        ArgumentNullException.ThrowIfNull(exception);
        return JavaCauses.TryGetValue(exception, out var cause)
            ? cause.Value
            : exception.InnerException;
    }

    internal static V Unbox<V>(V? value)
        where V : struct =>
        value ?? throw new NullReferenceException("Cannot unbox a null Java boxed value.");

    internal static V UnboxObject<V>(object? value)
        where V : struct => value is V result
        ? result
        : value is null
            ? throw new NullReferenceException("Cannot unbox a null Java boxed value.")
            : throw new InvalidCastException($"Cannot unbox {value.GetType()} as {typeof(V)}.");

    internal static int Unbox(int value) => value;
}
