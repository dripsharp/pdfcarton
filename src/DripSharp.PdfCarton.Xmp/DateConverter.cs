// Mechanically translated from: org/apache/xmpbox/DateConverter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Globalization;
using System.IO;
using System.Text;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp;

public sealed class DateConverter {
    internal static readonly JavaDateTimeFormatter DateTimeFormatter = new JavaDateTimeFormatterBuilder()
        .ParseCaseInsensitive()
        .Append(JavaDateTimeFormatter.IsoLocalDateTime)
        .ParseLenient()
        .AppendOffset("+HH:MM", "Z")
        .ParseStrict()
        .ToFormatter();

    DateConverter() { }

    public static DateTimeOffset? ToCalendar(string date) {
        DateTimeOffset? retval = null;
        if (date != null && JavaCompat.StringTrim(date).Length > 0) {
            date = JavaCompat.StringTrim(date);
            int month = 1;
            int day = 1;
            int hour = 0;
            int minute = 0;
            int second = 0;
            try {
                TimeZoneInfo zone = null;
                if (JavaCompat.StringMatches(date, "^\\d{4}-\\d{2}-\\d{2}T.*")) {
                    try {
                        return FromISO8601(date);
                    } catch (FormatException ex) {
                        throw new IOException(null, ex);
                    }
                }
                if (date.StartsWith("D:", StringComparison.Ordinal)) {
                    date = date.Substring(2);
                }
                var posOfT = JavaCompat.StringIndexOf(date, (int)'T');
                if (posOfT != 10 && posOfT != -1) {
                    throw new IOException($"Error converting date:{date}");
                }
                date = JavaCompat.StringReplaceAll(date, "[-:T]", "");
                if (date.Length < 4) {
                    throw new IOException($"Error: Invalid date format '{date}'");
                }
                var year = JavaCompat.ParseInt(date.Substring(0, 4), 10);
                if (date.Length >= 6) {
                    month = JavaCompat.ParseInt(date.Substring(4, 6 - 4), 10);
                }
                if (date.Length >= 8) {
                    day = JavaCompat.ParseInt(date.Substring(6, 8 - 6), 10);
                }
                if (date.Length >= 10) {
                    hour = JavaCompat.ParseInt(date.Substring(8, 10 - 8), 10);
                }
                if (date.Length >= 12) {
                    minute = JavaCompat.ParseInt(date.Substring(10, 12 - 10), 10);
                }
                int timeZonePos = 12;
                if (date.Length == 14
                    || date.Length - 12 > 5
                    || (date.Length - 12 == 3 && date.EndsWith("Z", StringComparison.Ordinal))
                ) {
                    second = JavaCompat.ParseInt(date.Substring(12, 14 - 12), 10);
                    timeZonePos = 14;
                }
                if (date.Length >= timeZonePos + 1) {
                    var sign = date[timeZonePos];
                    if ((int)sign == (int)'Z') {
                        zone = JavaCompat.NewSimpleTimeZone(0, "Unknown");
                    } else {
                        int hours = 0;
                        int minutes = 0;
                        if (date.Length >= timeZonePos + 3) {
                            if ((int)sign == (int)'+') {
                                hours = JavaCompat.ParseInt(
                                    JavaCompat.StringSubstring(
                                        date,
                                        timeZonePos + 1,
                                        timeZonePos + 3
                                    ),
                                    10
                                );
                            } else {
                                hours = -JavaCompat.ParseInt(
                                    date.Substring(timeZonePos, timeZonePos + 2 - timeZonePos),
                                    10
                                );
                            }
                        }
                        if ((int)sign == (int)'+') {
                            if (date.Length >= timeZonePos + 5) {
                                minutes = JavaCompat.ParseInt(
                                    JavaCompat.StringSubstring(
                                        date,
                                        timeZonePos + 3,
                                        timeZonePos + 5
                                    ),
                                    10
                                );
                            }
                        } else {
                            if (date.Length >= timeZonePos + 4) {
                                minutes = JavaCompat.ParseInt(
                                    JavaCompat.StringSubstring(
                                        date,
                                        timeZonePos + 2,
                                        timeZonePos + 4
                                    ),
                                    10
                                );
                            }
                        }
                        zone = JavaCompat.NewSimpleTimeZone(
                            hours * 60 * 60 * 1000 + minutes * 60 * 1000,
                            "Unknown"
                        );
                    }
                }
                if (zone == null) {
                    retval = DateTimeOffset.Now;
                } else {
                    UpdateZoneId(zone);
                    retval = JavaCompat.CalendarInstance(zone);
                }
                retval = JavaCompat.CalendarClear(retval);
                retval = JavaCompat.CalendarSet(retval, year, month - 1, day, hour, minute, second);
            } catch (JavaNumberFormatException e) {
                throw new IOException($"Error converting date:{date}", e);
            }
        }
        return retval;
    }

    static void UpdateZoneId(TimeZoneInfo tz) {
        var offset = JavaCompat.TimeZoneRawOffset(tz);
        char pm = '+';
        if (offset < 0) {
            pm = '-';
            offset = -offset;
        }
        var hh = offset / 3600000;
        var mm = (offset % 3600000) / 60000;
        if (offset == 0) {
            JavaCompat.TimeZoneSetId(tz, "GMT");
        } else {
            if ((int)pm == (int)'+' && hh <= 12) {
                JavaCompat.TimeZoneSetId(
                    tz,
                    JavaCompat.JavaStringFormat(
                        CultureInfo.InvariantCulture,
                        "GMT+%02d:%02d",
                        hh,
                        mm
                    )
                );
            } else {
                if ((int)pm == (int)'-' && hh <= 14) {
                    JavaCompat.TimeZoneSetId(
                        tz,
                        JavaCompat.JavaStringFormat(
                            CultureInfo.InvariantCulture,
                            "GMT-%02d:%02d",
                            hh,
                            mm
                        )
                    );
                } else {
                    JavaCompat.TimeZoneSetId(tz, "unknown");
                }
            }
        }
    }

    public static string ToISO8601(DateTimeOffset? cal) {
        return ToISO8601(cal, false);
    }

    public static string ToISO8601(DateTimeOffset? cal, bool printMillis) {
        var retval = new StringBuilder();
        retval.Append(
            JavaCompat.JavaStringFormat(
                CultureInfo.InvariantCulture,
                "%04d",
                JavaCompat.CalendarGet(cal, 1)
            )
        );
        retval.Append('-');
        retval.Append(
            JavaCompat.JavaStringFormat(
                CultureInfo.InvariantCulture,
                "%02d",
                JavaCompat.CalendarGet(cal, 2) + 1
            )
        );
        retval.Append('-');
        retval.Append(
            JavaCompat.JavaStringFormat(
                CultureInfo.InvariantCulture,
                "%02d",
                JavaCompat.CalendarGet(cal, 5)
            )
        );
        retval.Append('T');
        retval.Append(
            JavaCompat.JavaStringFormat(
                CultureInfo.InvariantCulture,
                "%02d",
                JavaCompat.CalendarGet(cal, 11)
            )
        );
        retval.Append(':');
        retval.Append(
            JavaCompat.JavaStringFormat(
                CultureInfo.InvariantCulture,
                "%02d",
                JavaCompat.CalendarGet(cal, 12)
            )
        );
        retval.Append(':');
        retval.Append(
            JavaCompat.JavaStringFormat(
                CultureInfo.InvariantCulture,
                "%02d",
                JavaCompat.CalendarGet(cal, 13)
            )
        );
        if (printMillis) {
            retval.Append('.');
            retval.Append(
                JavaCompat.JavaStringFormat(
                    CultureInfo.InvariantCulture,
                    "%03d",
                    JavaCompat.CalendarGet(cal, 14)
                )
            );
        }
        var timeZone = JavaCompat.CalendarGet(cal, 15) + JavaCompat.CalendarGet(cal, 16);
        if (timeZone < 0) {
            retval.Append('-');
        } else {
            retval.Append('+');
        }
        timeZone = Math.Abs(timeZone);
        var hours = timeZone / 1000 / 60 / 60;
        var minutes = (timeZone - hours * 1000 * 60 * 60) / 1000 / 60;
        if (hours < 10) {
            retval.Append('0');
        }
        retval.Append(hours);
        retval.Append(':');
        if (minutes < 10) {
            retval.Append('0');
        }
        retval.Append(minutes);
        return retval.ToString();
    }

    static DateTimeOffset? FromISO8601(string dateString) {
        try {
            var zonedDateTime = JavaCompat.ParseZonedDateTime(dateString, DateTimeFormatter);
            return zonedDateTime;
        } catch (FormatException) {
            var localDateTime =
                JavaCompat.ParseLocalDateTime(dateString, JavaDateTimeFormatter.IsoLocalDateTime);
            return JavaCompat.LocalDateTimeAtZone(localDateTime, JavaCompat.ZoneIdOf("UTC"));
        }
    }
}
