// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Globalization;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp;

public class DateConverterTest {
    internal virtual void TestDateConversion() {
        var convDate = DateConverter.ToCalendar("2015");
        JavaAssertions.Equal(2015, JavaCompat.CalendarGet(convDate, 1), null);
        convDate = DateConverter.ToCalendar("2015-05");
        JavaAssertions.Equal(4, JavaCompat.CalendarGet(convDate, 2), null);
        convDate = DateConverter.ToCalendar("2015-05-02");
        JavaAssertions.Equal(2015, JavaCompat.CalendarGet(convDate, 1), null);
        JavaAssertions.Equal(4, JavaCompat.CalendarGet(convDate, 2), null);
        JavaAssertions.Equal(2, JavaCompat.CalendarGet(convDate, 5), null);
        convDate = DateConverter.ToCalendar(Support.TestPath("xmpbox", "D:2015-02-02"));
        JavaAssertions.Equal(2015, JavaCompat.CalendarGet(convDate, 1), null);
        convDate = DateConverter.ToCalendar(Support.TestPath("xmpbox", "D:2015-02-03T10:11:12"));
        JavaAssertions.Equal(2015, JavaCompat.CalendarGet(convDate, 1), null);
        JavaAssertions.Equal(1, JavaCompat.CalendarGet(convDate, 2), null);
        JavaAssertions.Equal(3, JavaCompat.CalendarGet(convDate, 5), null);
        JavaAssertions.Equal(10, JavaCompat.CalendarGet(convDate, 11), null);
        JavaAssertions.Equal(11, JavaCompat.CalendarGet(convDate, 12), null);
        JavaAssertions.Equal(12, JavaCompat.CalendarGet(convDate, 13), null);
        convDate = DateConverter.ToCalendar(Support.TestPath("xmpbox", "D:2015-02-03T10:11:12Z"));
        JavaAssertions.Equal(2015, JavaCompat.CalendarGet(convDate, 1), null);
        JavaAssertions.Equal(1, JavaCompat.CalendarGet(convDate, 2), null);
        JavaAssertions.Equal(3, JavaCompat.CalendarGet(convDate, 5), null);
        JavaAssertions.Equal(10, JavaCompat.CalendarGet(convDate, 11), null);
        JavaAssertions.Equal(11, JavaCompat.CalendarGet(convDate, 12), null);
        JavaAssertions.Equal(12, JavaCompat.CalendarGet(convDate, 13), null);
        convDate = DateConverter.ToCalendar(
            Support.TestPath("xmpbox", "2025-09-03T15:43:47.989082+00:00")
        );
        JavaAssertions.Equal(989, JavaCompat.CalendarGet(convDate, 14), null);
        JavaAssertions.Throws<IOException>(() => DateConverter.ToCalendar("123"), null);
        JavaAssertions.Throws<IOException>(
            () => DateConverter.ToCalendar(Support.TestPath("xmpbox", "2008-12-31T19:48:30+19:00")),
            null
        );
        JavaAssertions.Throws<IOException>(
            () => DateConverter.ToCalendar(Support.TestPath("xmpbox", "2008-12-31T19:48:30-19:00")),
            null
        );
        JavaAssertions.Throws<IOException>(
            () => DateConverter.ToCalendar(Support.TestPath("xmpbox", "2008-12-02T21:04:0Z")),
            null
        );
        JavaAssertions.Throws<IOException>(
            () => DateConverter.ToCalendar(Support.TestPath("xmpbox", "0-01-01T00:00:00Z")),
            null
        );
        JavaAssertions.Throws<IOException>(
            () =>
                DateConverter.ToCalendar(Support.TestPath("xmpbox", "2009-03-16T01:15:19-0-4:00")),
            null
        );
        JavaAssertions.Throws<IOException>(
            () => DateConverter.ToCalendar(Support.TestPath("xmpbox", "0-00-00T00:00:00-04:00")),
            null
        );
        JavaAssertions.Equal(
            DateConverter.ToCalendar(Support.TestPath("xmpbox", "2015-12-08T12:07:00-05:00")),
            DateConverter.ToCalendar(Support.TestPath("xmpbox", "2015-12-08T12:07-05:00")),
            null
        );
        JavaAssertions.Equal(
            DateConverter.ToCalendar(Support.TestPath("xmpbox", "2011-11-20T10:09:00Z")),
            DateConverter.ToCalendar(Support.TestPath("xmpbox", "2011-11-20T10:09Z")),
            null
        );
        string testString1 = "";
        string testString2 = "";
        var dateTimeFormatter = JavaDateTimeFormatter.IsoLocalDateTimeOffset();
        testString1 = "2015-12-08T12:07:00-05:00";
        testString2 = "2015-12-08T12:07-05:00";
        JavaAssertions.Equal(
            DateConverter.ToCalendar(Support.TestPath("xmpbox", testString1)),
            DateConverter.ToCalendar(Support.TestPath("xmpbox", testString2)),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ToInstant(DateConverter.ToCalendar(Support.TestPath("xmpbox", testString1))),
            JavaCompat.ToInstant(JavaCompat.ParseZonedDateTime(testString1, dateTimeFormatter)),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ToInstant(DateConverter.ToCalendar(Support.TestPath("xmpbox", testString2))),
            JavaCompat.ToInstant(JavaCompat.ParseZonedDateTime(testString2, dateTimeFormatter)),
            null
        );
        testString1 = "2015-02-02T16:37:19.192Z";
        testString2 = "2015-02-02T16:37:19.192Z";
        JavaAssertions.Equal(
            JavaCompat.ToInstant(DateConverter.ToCalendar(Support.TestPath("xmpbox", testString2))),
            JavaCompat.ToInstant(JavaCompat.ParseZonedDateTime(testString1, dateTimeFormatter)),
            null
        );
        testString1 = "2015-02-02T16:37:19.192+00:00";
        testString2 = "2015-02-02T16:37:19.192Z";
        JavaAssertions.Equal(
            JavaCompat.ToInstant(DateConverter.ToCalendar(Support.TestPath("xmpbox", testString2))),
            JavaCompat.ToInstant(JavaCompat.ParseZonedDateTime(testString1, dateTimeFormatter)),
            null
        );
        testString1 = "2015-02-02T16:37:19.192+02:00";
        testString2 = "2015-02-02T16:37:19.192+02:00";
        JavaAssertions.Equal(
            JavaCompat.ToInstant(DateConverter.ToCalendar(Support.TestPath("xmpbox", testString2))),
            JavaCompat.ToInstant(JavaCompat.ParseZonedDateTime(testString1, dateTimeFormatter)),
            null
        );
        testString1 = "2015-02-02T16:37:19.192+05:30";
        JavaAssertions.Equal(
            JavaCompat.ToInstant(DateConverter.ToCalendar(Support.TestPath("xmpbox", testString1))),
            JavaCompat.ToInstant(JavaCompat.ParseZonedDateTime(testString1, dateTimeFormatter)),
            null
        );
        testString1 = "2015-02-02T16:37:19.192-05:30";
        JavaAssertions.Equal(
            JavaCompat.ToInstant(DateConverter.ToCalendar(Support.TestPath("xmpbox", testString1))),
            JavaCompat.ToInstant(JavaCompat.ParseZonedDateTime(testString1, dateTimeFormatter)),
            null
        );
        testString1 = "2015-02-02T16:37:19.192+10:30";
        JavaAssertions.Equal(
            JavaCompat.ToInstant(DateConverter.ToCalendar(Support.TestPath("xmpbox", testString1))),
            JavaCompat.ToInstant(JavaCompat.ParseZonedDateTime(testString1, dateTimeFormatter)),
            null
        );
        testString1 = "2024-04-09T14:41:38";
        JavaAssertions.Equal(
            JavaCompat.ToInstant(DateConverter.ToCalendar(Support.TestPath("xmpbox", testString1))),
            JavaCompat.ToInstant(
                JavaCompat.LocalDateTimeAtZone(
                    JavaCompat.ParseLocalDateTime(
                        testString1,
                        JavaDateTimeFormatter.IsoLocalDateTime
                    ),
                    JavaCompat.ZoneIdOf("UTC")
                )
            ),
            null
        );
        JavaAssertions.Null(DateConverter.ToCalendar((string)null), null);
        JavaAssertions.Null(DateConverter.ToCalendar(""), null);
    }

    internal virtual void TestDateFormatting() {
        var dateFormat = new JavaSimpleDateFormat(
            Support.TestPath("xmpbox", "yyyy-MM-dd'T'HH:mm:ss.SSSZ"),
            CultureInfo.InvariantCulture
        );
        var cal = DateConverter.ToCalendar(Support.TestPath("xmpbox", "2015-02-02T16:37:19.192Z"));
        JavaAssertions.Equal(
            dateFormat.Format(cal),
            dateFormat.Format(
                DateConverter.ToCalendar(
                    Support.TestPath("xmpbox", DateConverter.ToISO8601(cal, true))
                )
            ),
            null
        );
        cal = DateConverter.ToCalendar(Support.TestPath("xmpbox", "2015-02-02T16:37:19.192+09:09"));
        JavaAssertions.Equal(
            dateFormat.Format(cal),
            dateFormat.Format(
                DateConverter.ToCalendar(
                    Support.TestPath("xmpbox", DateConverter.ToISO8601(cal, true))
                )
            ),
            null
        );
        cal = DateConverter.ToCalendar(Support.TestPath("xmpbox", "2015-02-02T16:37:19.192+10:10"));
        JavaAssertions.Equal(
            dateFormat.Format(cal),
            dateFormat.Format(
                DateConverter.ToCalendar(
                    Support.TestPath("xmpbox", DateConverter.ToISO8601(cal, true))
                )
            ),
            null
        );
        cal = DateConverter.ToCalendar("0000-01-01");
        cal = JavaCompat.CalendarSetTimeZone(cal, JavaCompat.GetTimeZone("UTC"));
        JavaAssertions.Equal("0001-01-01T00:00:00+00:00", DateConverter.ToISO8601(cal), null);
    }

    [Xunit.Fact]
    public void __Upstream_4210391190_d8514de537a71abf() {
        try {
            TestDateConversion();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2491919077_1603a915d7c171c4() {
        try {
            TestDateFormatting();
        } finally { }
    }
}
