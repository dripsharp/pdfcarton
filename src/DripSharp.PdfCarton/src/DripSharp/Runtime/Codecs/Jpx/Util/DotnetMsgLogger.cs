// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using CoreJ2K.j2k.util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace CoreJ2K.Util;

/// <summary>Sends the decoder's messages to PdfCarton's logger.</summary>
internal sealed class DotnetMsgLogger : IMsgLogger
{
    private static readonly ILogger Log = PdfCartonLogger.For(typeof(J2kImage));

    public void printmsg(int sev, string msg) =>
        Log.Log(
            sev switch
            {
                MsgLogger_Fields.ERROR => LogLevel.Error,
                MsgLogger_Fields.WARNING => LogLevel.Warning,
                MsgLogger_Fields.INFO => LogLevel.Information,
                _ => LogLevel.Debug
            },
            0,
            msg,
            null,
            static (message, _) => message);

    // The indents are for a console.
    public void println(string str, int flind, int ind) =>
        printmsg(MsgLogger_Fields.INFO, str);

    public void flush()
    {
    }
}
