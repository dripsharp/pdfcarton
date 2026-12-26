// Mechanically translated from: org/apache/pdfbox/util/DateConverter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Globalization;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Util;

public sealed class DateConverter {
    static readonly ILogger LOG;

    DateConverter() { }

    const int MINUTES_PER_HOUR = 60;

    const int SECONDS_PER_MINUTE = 60;

    static readonly int MILLIS_PER_MINUTE;

    static readonly int MILLIS_PER_HOUR;

    static readonly int HALF_DAY;

    static readonly int DAY;

    static readonly string[] ALPHA_START_FORMATS;

    static readonly string[] DIGIT_START_FORMATS;

    public static string ToString(DateTimeOffset? cal) {
        if (cal == null) {
            return null;
        }
        var offset =
            FormatTZoffset(JavaCompat.CalendarGet(cal, 15) + JavaCompat.CalendarGet(cal, 16), "'");
        return JavaCompat.JavaStringFormat(
            CultureInfo.InvariantCulture,
            "D:%1$4tY%1$2tm%1$2td%1$2tH%1$2tM%1$2tS%2$s'",
            cal,
            offset
        );
    }

    public static string ToISO8601(DateTimeOffset? cal) {
        var offset =
            FormatTZoffset(JavaCompat.CalendarGet(cal, 15) + JavaCompat.CalendarGet(cal, 16), ":");
        return JavaCompat.JavaStringFormat(
            CultureInfo.InvariantCulture,
            "%1$4tY-%1$2tm-%1$2tdT%1$2tH:%1$2tM:%1$2tS%2$s",
            cal,
            offset
        );
    }

    static int RestrainTZoffset(long proposedOffset) {
        if (proposedOffset <= 14 * MILLIS_PER_HOUR && proposedOffset >= -14 * MILLIS_PER_HOUR) {
            return (int)proposedOffset;
        }
        proposedOffset = JavaCompat.IntegralRemainder(
            JavaCompat.IntegralRemainder(proposedOffset + HALF_DAY, DAY) + DAY,
            DAY
        );
        if (proposedOffset == 0) {
            return HALF_DAY;
        }
        proposedOffset = JavaCompat.IntegralRemainder(proposedOffset - HALF_DAY, HALF_DAY);
        return (int)proposedOffset;
    }

    internal static string FormatTZoffset(long millis, string sep) {
        var sdf = new JavaSimpleDateFormat("Z", CultureInfo.InvariantCulture);
        sdf.SetTimeZone(JavaCompat.NewSimpleTimeZone(RestrainTZoffset(millis), "unknown"));
        var tz = sdf.Format((DateTimeOffset?)DateTimeOffset.Now);
        return $"{tz.Substring(0, 3)}{sep}{tz.Substring(3)}";
    }

    static int ParseTimeField(string text, JavaParsePosition where, int maxlen, int remedy) {
        if (text == null) {
            return remedy;
        }
        int retval = 0;
        var index = where.GetIndex();
        var limit = index + Math.Min(maxlen, text.Length - index);
        for (; index < limit; index++) {
            var cval = text[index] - '0';
            if (cval < 0 || cval > 9) {
                break;
            }
            retval = retval * 10 + cval;
        }
        if (index == where.GetIndex()) {
            return remedy;
        }
        where.SetIndex(index);
        return retval;
    }

    static char SkipOptionals(string text, JavaParsePosition where, string optionals) {
        char retval = ' ';
        char currch;
        while (where.GetIndex() < text.Length
            && JavaCompat.StringIndexOf(optionals, (int)(currch = text[where.GetIndex()])) >= 0
        ) {
            retval = (int)currch != (int)' ' ? currch : retval;
            where.SetIndex(where.GetIndex() + 1);
        }
        return retval;
    }

    static bool SkipString(string text, string victim, JavaParsePosition where) {
        if (JavaCompat.StringStartsWith(text, victim, where.GetIndex())) {
            where.SetIndex(where.GetIndex() + victim.Length);
            return true;
        }
        return false;
    }

    internal static DateTimeOffset? NewGreg() {
        DateTimeOffset? retCal =
            JavaCompat.CalendarInstance(JavaCompat.NewSimpleTimeZone(0, "UTC"));
        JavaCompat.CalendarSetLenient(retCal, false);
        retCal = JavaCompat.CalendarSet(retCal, 14, 0);
        return retCal;
    }

    static void AdjustTimeZoneNicely(ref DateTimeOffset? cal, TimeZoneInfo tz) {
        cal = JavaCompat.CalendarSetTimeZone(cal, tz);
        var offset = JavaCompat.IntegralDivide(
            JavaCompat.CalendarGet(cal, 15) + JavaCompat.CalendarGet(cal, 16),
            MILLIS_PER_MINUTE
        );
        cal = JavaCompat.CalendarAdd(cal, 12, -offset);
    }

    internal static bool ParseTZoffset(
        string text,
        ref DateTimeOffset? cal,
        JavaParsePosition initialWhere
    ) {
        var where = new JavaParsePosition(initialWhere.GetIndex());
        var tz = JavaCompat.NewSimpleTimeZone(0, "GMT");
        int tzHours;
        int tzMin;
        var sign = SkipOptionals(text, where, "Z+- ");
        var hadGMT = (int)sign == (int)'Z'
            || SkipString(text, "GMT", where)
            || SkipString(text, "UTC", where);
        sign = !hadGMT ? sign : SkipOptionals(text, where, "+- ");
        tzHours = ParseTimeField(text, where, 2, -999);
        SkipOptionals(text, where, "': ");
        tzMin = ParseTimeField(text, where, 2, 0);
        SkipOptionals(text, where, "' ");
        if (tzHours != -999) {
            int hrSign = (int)sign == (int)'-' ? -1 : 1;
            JavaCompat.TimeZoneSetRawOffset(
                tz,
                RestrainTZoffset(
                    hrSign * (tzHours * (long)MILLIS_PER_HOUR + tzMin * (long)MILLIS_PER_MINUTE)
                )
            );
            UpdateZoneId(tz);
        } else {
            if (!hadGMT) {
                var tzText = JavaCompat.StringTrim(text.Substring(initialWhere.GetIndex()));
                tz = JavaCompat.GetTimeZone(tzText);
                if ("GMT" == JavaCompat.TimeZoneId(tz)) {
                    return false;
                } else {
                    where.SetIndex(text.Length);
                }
            }
        }
        AdjustTimeZoneNicely(ref cal, tz);
        initialWhere.SetIndex(where.GetIndex());
        return true;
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

    static DateTimeOffset? ParseBigEndianDate(string text, JavaParsePosition initialWhere) {
        var where = new JavaParsePosition(initialWhere.GetIndex());
        var year = ParseTimeField(text, where, 4, 0);
        if (where.GetIndex() != 4 + initialWhere.GetIndex()) {
            return null;
        }
        SkipOptionals(text, where, "/- ");
        var month = ParseTimeField(text, where, 2, 1) - 1;
        SkipOptionals(text, where, "/- ");
        var day = ParseTimeField(text, where, 2, 1);
        SkipOptionals(text, where, " T");
        var hour = ParseTimeField(text, where, 2, 0);
        SkipOptionals(text, where, ": ");
        var minute = ParseTimeField(text, where, 2, 0);
        SkipOptionals(text, where, ": ");
        var second = ParseTimeField(text, where, 2, 0);
        var nextC = SkipOptionals(text, where, ".");
        if ((int)nextC == (int)'.') {
            ParseTimeField(text, where, 19, 0);
        }
        var dest = NewGreg();
        try {
            dest = JavaCompat.CalendarSet(dest, year, month, day, hour, minute, second);
            JavaCompat.CalendarGetTimeInMillis(dest);
        } catch (ArgumentException ill) {
            LOG.LogDebug(
                ill,
                "Couldn't parse arguments text:{Text} initialWhere:{InitialWhere}",
                text,
                initialWhere
            );
            return null;
        }
        initialWhere.SetIndex(where.GetIndex());
        SkipOptionals(text, initialWhere, " ");
        return dest;
    }

    static DateTimeOffset? ParseSimpleDate(
        string text,
        string[] fmts,
        JavaParsePosition initialWhere
    ) {
        foreach (var fmt in fmts) {
            var where = new JavaParsePosition(initialWhere.GetIndex());
            var sdf = new JavaSimpleDateFormat(fmt, CultureInfo.InvariantCulture);
            var retCal = NewGreg();
            sdf.SetCalendar(retCal);
            if (sdf.Parse(text, where, ref retCal) != null) {
                initialWhere.SetIndex(where.GetIndex());
                SkipOptionals(text, initialWhere, " ");
                return retCal;
            }
        }
        return null;
    }

    static DateTimeOffset? ParseDate(string text, JavaParsePosition initialWhere) {
        if (text == null || text.Length == 0 || "D:" == JavaCompat.StringTrim(text)) {
            return null;
        }
        int longestLen = -999999;
        DateTimeOffset? longestDate = null;
        int whereLen;
        var where = new JavaParsePosition(initialWhere.GetIndex());
        SkipOptionals(text, where, " ");
        var startPosition = where.GetIndex();
        var retCal = ParseBigEndianDate(text, where);
        if (retCal != null
            && (where.GetIndex() == text.Length || ParseTZoffset(text, ref retCal, where))
        ) {
            whereLen = where.GetIndex();
            if (whereLen == text.Length) {
                initialWhere.SetIndex(whereLen);
                return retCal;
            }
            longestLen = whereLen;
            longestDate = retCal;
        }
        where.SetIndex(startPosition);
        string[] formats =
            JavaCompat.IsDigit(text[startPosition]) ? DIGIT_START_FORMATS : ALPHA_START_FORMATS;
        retCal = ParseSimpleDate(text, formats, where);
        if (retCal != null
            && (where.GetIndex() == text.Length || ParseTZoffset(text, ref retCal, where))
        ) {
            whereLen = where.GetIndex();
            if (whereLen == text.Length) {
                initialWhere.SetIndex(whereLen);
                return retCal;
            }
            if (whereLen > longestLen) {
                longestLen = whereLen;
                longestDate = retCal;
            }
        }
        if (longestDate != null) {
            initialWhere.SetIndex(longestLen);
            return longestDate;
        }
        return retCal;
    }

    public static DateTimeOffset? ToCalendar(COSString text) {
        if (text == null) {
            return null;
        }
        return ToCalendar(text.String);
    }

    public static DateTimeOffset? ToCalendar(string text) {
        if (text == null || JavaCompat.StringTrim(text).Length == 0) {
            return null;
        }
        var where = new JavaParsePosition(0);
        SkipOptionals(text, where, " ");
        SkipString(text, "D:", where);
        var calendar = ParseDate(text, where);
        if (calendar == null || where.GetIndex() != text.Length) {
            return null;
        }
        return calendar;
    }

    static DateConverter() {
        LOG = PdfCartonLogger.For(typeof(DateConverter));
        MILLIS_PER_MINUTE = unchecked(SECONDS_PER_MINUTE * 1000);
        MILLIS_PER_HOUR = MINUTES_PER_HOUR * MILLIS_PER_MINUTE;
        HALF_DAY = unchecked(12 * MINUTES_PER_HOUR) * MILLIS_PER_MINUTE;
        DAY = 2 * HALF_DAY;
        ALPHA_START_FORMATS = new string[] {
            "EEEE, dd MMM yy hh:mm:ss a",
            "EEEE, MMM dd, yy hh:mm:ss a",
            "EEEE, MMM dd, yy 'at' hh:mma",
            "EEEE, MMM dd, yy",
            "EEEE MMM dd, yy HH:mm:ss",
            "EEEE MMM dd HH:mm:ss z yy",
            "EEEE MMM dd HH:mm:ss yy",
        };
        DIGIT_START_FORMATS = new string[] {
            "dd MMM yy HH:mm:ss",
            "dd MMM yy HH:mm",
            "yyyy MMM d",
            "yyyymmddhh:mm:ss",
            "H:m M/d/yy",
            "M/d/yy HH:mm:ss",
            "M/d/yy HH:mm",
            "M/d/yy",
        };
    }
}
