// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using DripSharp.PdfCarton;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace DripSharp.Runtime;

/// <summary>
/// A class's logger. It asks for <see cref="PdfCartonSettings.LoggerFactory"/>
/// on every call, so a class that was already in use when the factory was set
/// logs to it too.
/// </summary>
internal sealed class PdfCartonLogger : ILogger
{
    private readonly string category;
    private volatile Target? target;

    private PdfCartonLogger(string category) => this.category = category;

    internal static ILogger For(Type type) =>
        new PdfCartonLogger((type.FullName ?? type.Name).Split('`')[0].Replace('+', '.'));

    public bool IsEnabled(LogLevel logLevel) => Current.IsEnabled(logLevel);

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull =>
        Current.BeginScope(state);

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter) =>
        Current.Log(logLevel, eventId, state, exception, formatter);

    private ILogger Current
    {
        get
        {
            var factory = PdfCartonSettings.LoggerFactory;
            if (factory is null)
            {
                target = null;
                return NullLogger.Instance;
            }
            var current = target;
            if (current is null || !ReferenceEquals(current.Factory, factory))
                target = current = new Target(factory, factory.CreateLogger(category));
            return current.Logger;
        }
    }

    private sealed class Target(ILoggerFactory factory, ILogger logger)
    {
        internal readonly ILoggerFactory Factory = factory;
        internal readonly ILogger Logger = logger;
    }
}
