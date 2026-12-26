// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Globalization;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Util;

public class TestDateUtil {
    const int MINS = unchecked(60 * 1000);

    static readonly int HRS = unchecked(60 * MINS);

    const int BAD = -666;

    internal virtual void TestExtract() {
        var timezone = TimeZoneInfo.Local;
        Support.SetDefaultTimeZone(JavaCompat.GetTimeZone("UTC"));
        AssertCalendarEquals(
            Support.GregorianCalendar(2005, 4, 12),
            DateConverter.ToCalendar(Support.TestPath("pdfbox", "D:05/12/2005"))
        );
        AssertCalendarEquals(
            Support.GregorianCalendar(2005, 4, 12, 15, 57, 16),
            DateConverter.ToCalendar(Support.TestPath("pdfbox", "5/12/2005 15:57:16"))
        );
        Support.SetDefaultTimeZone(timezone);
        JavaAssertions.Null(DateConverter.ToCalendar((string)null), null);
    }

    void AssertCalendarEquals(DateTimeOffset? expect, DateTimeOffset? was) {
        JavaAssertions.Equal(
            JavaCompat.CalendarGetTimeInMillis(expect),
            JavaCompat.CalendarGetTimeInMillis(was),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.TimeZoneRawOffset(JavaCompat.CalendarGetTimeZone(expect)),
            JavaCompat.TimeZoneRawOffset(JavaCompat.CalendarGetTimeZone(was)),
            null
        );
    }

    internal virtual void TestDateConversion() {
        var c = DateConverter.ToCalendar(Support.TestPath("pdfbox", "D:20050526205258+01'00'"));
        JavaAssertions.Equal(2005, JavaCompat.CalendarGet(c, 1), null);
        JavaAssertions.Equal(unchecked(5 - 1), JavaCompat.CalendarGet(c, 2), null);
        JavaAssertions.Equal(26, JavaCompat.CalendarGet(c, 5), null);
        JavaAssertions.Equal(20, JavaCompat.CalendarGet(c, 11), null);
        JavaAssertions.Equal(52, JavaCompat.CalendarGet(c, 12), null);
        JavaAssertions.Equal(58, JavaCompat.CalendarGet(c, 13), null);
        JavaAssertions.Equal(0, JavaCompat.CalendarGet(c, 14), null);
    }

    static void CheckParse(
        int yr,
        int mon,
        int day,
        int hr,
        int min,
        int sec,
        int offsetHours,
        int offsetMinutes,
        string orig
    ) {
        var pdfDate = JavaCompat.JavaStringFormat(
            CultureInfo.GetCultureInfo("en-US"),
            Support.TestPath("pdfbox", "D:%04d%02d%02d%02d%02d%02d%+03d'%02d'"),
            yr,
            mon,
            day,
            hr,
            min,
            sec,
            offsetHours,
            offsetMinutes
        );
        var iso8601Date = JavaCompat.JavaStringFormat(
            CultureInfo.GetCultureInfo("en-US"),
            Support.TestPath("pdfbox", "%04d-%02d-%02dT%02d:%02d:%02d%+03d:%02d"),
            yr,
            mon,
            day,
            hr,
            min,
            sec,
            offsetHours,
            offsetMinutes
        );
        var cal = DateConverter.ToCalendar(Support.TestPath("pdfbox", orig));
        if (cal != null) {
            JavaAssertions.Equal(iso8601Date, DateConverter.ToISO8601(cal), null);
            JavaAssertions.Equal(pdfDate, DateConverter.ToString(cal), null);
        }
        cal = DateConverter.ToCalendar(Support.TestPath("pdfbox", orig));
        if (yr == BAD) {
            JavaAssertions.Equal((object)null, cal, null);
        } else {
            JavaAssertions.Equal(pdfDate, DateConverter.ToString(cal), null);
        }
    }

    internal virtual void TestDateConverter() {
        var year = JavaCompat.CalendarGet(DateTimeOffset.Now, 1);
        CheckParse(2010, 4, 23, 0, 0, 0, 0, 0, Support.TestPath("pdfbox", "D:20100423"));
        CheckParse(2011, 4, 23, 0, 0, 0, 0, 0, "20110423");
        CheckParse(2012, 1, 1, 0, 0, 0, 0, 0, Support.TestPath("pdfbox", "D:2012"));
        CheckParse(2013, 1, 1, 0, 0, 0, 0, 0, "2013");
        CheckParse(
            2001,
            1,
            31,
            10,
            33,
            0,
            +1,
            0,
            Support.TestPath("pdfbox", "2001-01-31T10:33+01:00  ")
        );
        CheckParse(
            2001,
            1,
            31,
            10,
            33,
            0,
            +1,
            0,
            Support.TestPath("pdfbox", "2001-01-31T10:33.123+01:00")
        );
        CheckParse(2002, 5, 12, 9, 47, 0, 0, 0, Support.TestPath("pdfbox", "9:47 5/12/2002"));
        CheckParse(2003, 12, 17, 2, 2, 3, 0, 0, Support.TestPath("pdfbox", "200312172:2:3"));
        CheckParse(2009, 3, 19, 20, 1, 22, 0, 0, "  20090319 200122");
        CheckParse(2014, 4, 1, 0, 0, 0, +2, 0, "20140401+0200");
        CheckParse(2115, 1, 11, 0, 0, 0, 0, 0, "Friday, January 11, 2115");
        CheckParse(1915, 1, 11, 0, 0, 0, 0, 0, "Monday, Jan 11, 1915");
        CheckParse(2215, 1, 11, 0, 0, 0, 0, 0, "Wed, January 11, 2215");
        CheckParse(2015, 1, 11, 0, 0, 0, 0, 0, " Sun, January 11, 2015 ");
        CheckParse(2016, 4, 1, 0, 0, 0, +4, 0, "20160401+04'00'");
        CheckParse(2017, 4, 1, 0, 0, 0, +9, 0, "20170401+09'00'");
        CheckParse(2017, 4, 1, 0, 0, 0, +9, 30, "20170401+09'30'");
        CheckParse(2018, 4, 1, 0, 0, 0, -2, 0, "20180401-02'00'");
        CheckParse(2019, 4, 1, 6, 1, 1, -11, 0, Support.TestPath("pdfbox", "20190401 6:1:1 -1100"));
        CheckParse(
            2020,
            5,
            26,
            11,
            25,
            10,
            0,
            0,
            Support.TestPath("pdfbox", "26 May 2020 11:25:10")
        );
        CheckParse(2021, 5, 26, 11, 23, 0, 0, 0, Support.TestPath("pdfbox", "26 May 2021 11:23"));
        CheckParse(2016, 4, 1, 0, 0, 0, +4, 30, "20160401+04'30'");
        CheckParse(2017, 4, 1, 0, 0, 0, +9, 30, "20170401+09'30'");
        CheckParse(2018, 4, 1, 0, 0, 0, -2, 30, "20180401-02'30'");
        CheckParse(
            2019,
            4,
            1,
            6,
            1,
            1,
            -11,
            30,
            Support.TestPath("pdfbox", "20190401 6:1:1 -1130")
        );
        CheckParse(
            2000,
            2,
            29,
            0,
            0,
            0,
            +11,
            30,
            Support.TestPath("pdfbox", " 2000 Feb 29 GMT + 11:30")
        );
        CheckParse(
            BAD,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            Support.TestPath("pdfbox", "Tuesday, May 32 2000 11:27 UCT")
        );
        CheckParse(BAD, 0, 0, 0, 0, 0, 0, 0, Support.TestPath("pdfbox", "32 May 2000 11:25"));
        CheckParse(
            BAD,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            Support.TestPath("pdfbox", "Tuesday, May 32 2000 11:25")
        );
        CheckParse(BAD, 0, 0, 0, 0, 0, 0, 0, Support.TestPath("pdfbox", "19921301 11:25"));
        CheckParse(BAD, 0, 0, 0, 0, 0, 0, 0, Support.TestPath("pdfbox", "19921232 11:25"));
        CheckParse(BAD, 0, 0, 0, 0, 0, 0, 0, Support.TestPath("pdfbox", "19921001 11:60"));
        CheckParse(BAD, 0, 0, 0, 0, 0, 0, 0, Support.TestPath("pdfbox", "19920401 24:25"));
        CheckParse(BAD, 0, 0, 0, 0, 0, 0, 0, "20070430193647+713'00' illegal tz hr");
        CheckParse(BAD, 0, 0, 0, 0, 0, 0, 0, "nodigits");
        CheckParse(BAD, 0, 0, 0, 0, 0, 0, 0, "Unknown");
        CheckParse(BAD, 0, 0, 0, 0, 0, 0, 0, "333three digit year");
        CheckParse(2000, 2, 29, 0, 0, 0, 0, 0, "2000 Feb 29");
        CheckParse(
            2000,
            2,
            29,
            0,
            0,
            0,
            +11,
            0,
            Support.TestPath("pdfbox", " 2000 Feb 29 GMT + 11:00")
        );
        CheckParse(
            2000,
            2,
            29,
            0,
            0,
            0,
            +11,
            0,
            Support.TestPath("pdfbox", " 2000 Feb 29 UTC + 11:00")
        );
        CheckParse(BAD, 0, 0, 0, 0, 0, 0, 0, "2100 Feb 29 GMT+11");
        CheckParse(2012, 2, 29, 0, 0, 0, +11, 0, "2012 Feb 29 GMT+11");
        CheckParse(BAD, 0, 0, 0, 0, 0, 0, 0, "2012 Feb 30 GMT+11");
        CheckParse(1970, 12, 23, 0, 8, 0, 0, 0, Support.TestPath("pdfbox", "1970 12 23:08"));
        CheckParse(
            1971,
            7,
            6,
            17,
            22,
            1,
            0,
            0,
            Support.TestPath("pdfbox", "Tuesday, 6 Jul 1971 5:22:1 PM")
        );
        CheckParse(
            1972,
            7,
            6,
            17,
            22,
            1,
            0,
            0,
            Support.TestPath("pdfbox", "Thu, July 6, 1972 5:22:1 pm")
        );
        CheckParse(1973, 7, 6, 17, 22, 1, 0, 0, Support.TestPath("pdfbox", "7/6/1973 17:22:1"));
        CheckParse(1974, 7, 6, 0, 0, 0, 0, 0, Support.TestPath("pdfbox", "7/6/1974"));
        CheckParse(
            1975,
            7,
            6,
            17,
            22,
            1,
            -10,
            0,
            Support.TestPath("pdfbox", "1975-7-6T17:22:1-1000")
        );
        CheckParse(
            1976,
            7,
            6,
            17,
            22,
            1,
            -4,
            0,
            Support.TestPath("pdfbox", "1976-7-6T17:22:1GMT-4")
        );
        CheckParse(BAD, 7, 6, 17, 22, 1, -4, 0, Support.TestPath("pdfbox", "2076-7-6T17:22:1EDT"));
        CheckParse(1960, 7, 6, 17, 22, 1, -5, 0, Support.TestPath("pdfbox", "1960-7-6T17:22:1EST"));
        CheckParse(1977, 7, 6, 0, 0, 0, 0, 0, "Wednesday, Jul 6, 1977");
        CheckParse(
            1978,
            7,
            6,
            17,
            22,
            1,
            0,
            0,
            Support.TestPath("pdfbox", "Thu Jul 6, 1978 17:22:1")
        );
        CheckParse(
            1979,
            7,
            6,
            17,
            22,
            1,
            +8,
            0,
            Support.TestPath("pdfbox", "Friday July 6 17:22:1 GMT+08:00 1979")
        );
        CheckParse(
            1980,
            7,
            6,
            16,
            23,
            0,
            0,
            0,
            Support.TestPath("pdfbox", "Sun, Jul 6, 1980 at 4:23pm")
        );
        CheckParse(1981, 7, 6, 0, 0, 0, 0, 0, "Monday, July 6, 1981");
        CheckParse(1982, 7, 6, 17, 22, 1, 0, 0, Support.TestPath("pdfbox", "6 Jul 1982 17:22:1"));
        CheckParse(1983, 7, 6, 17, 22, 1, 0, 0, Support.TestPath("pdfbox", "7/6/1983 17:22:1"));
        CheckParse(1984, 7, 6, 17, 22, 1, 0, 0, Support.TestPath("pdfbox", "7/6/1984 17:22:01"));
        CheckParse(1985, 7, 6, 0, 0, 0, 0, 0, Support.TestPath("pdfbox", "7/6/1985"));
        CheckParse(1986, 7, 6, 0, 0, 0, 0, 0, Support.TestPath("pdfbox", "07/06/1986"));
        CheckParse(1987, 7, 6, 17, 22, 1, 0, 0, Support.TestPath("pdfbox", "7/6/1987 17:22:1"));
        CheckParse(1988, 7, 6, 0, 0, 0, 0, 0, Support.TestPath("pdfbox", "7/6/1988"));
        CheckParse(
            year - 79,
            1,
            1,
            0,
            0,
            0,
            0,
            0,
            Support.TestPath("pdfbox", $"1/1/{(year - 79) % 100} 00:00:00")
        );
        CheckParse(
            year + 19,
            1,
            1,
            0,
            0,
            0,
            0,
            0,
            Support.TestPath("pdfbox", $"1/1/{(year + 19) % 100}")
        );
        CheckParse(
            1991,
            7,
            6,
            17,
            7,
            1,
            +6,
            0,
            Support.TestPath("pdfbox", "19910706 17:7:1 Z+0600")
        );
        CheckParse(1992, 7, 6, 17, 7, 1, 0, 0, Support.TestPath("pdfbox", "19920706 17:07:01"));
        CheckParse(1993, 7, 6, 0, 0, 0, 0, 0, "19930706+00'00'");
        CheckParse(1994, 7, 6, 0, 0, 0, 1, 0, "19940706+01'00'");
        CheckParse(1995, 7, 6, 0, 0, 0, 2, 0, "19950706+02'00'");
        CheckParse(1996, 7, 6, 0, 0, 0, 3, 0, "19960706+03'00'");
        CheckParse(1997, 7, 6, 0, 0, 0, -10, 0, "19970706-10'00'");
        CheckParse(1998, 7, 6, 0, 0, 0, -11, 0, "19980706-11'00'");
        CheckParse(1999, 7, 6, 0, 0, 0, 0, 0, "19990706");
        CheckParse(2073, 12, 25, 0, 8, 0, 0, 0, Support.TestPath("pdfbox", "2073 12 25:08"));
        CheckParse(
            2016,
            4,
            11,
            16,
            1,
            15,
            12,
            0,
            Support.TestPath("pdfbox", "D:20160411160115+12'00'")
        );
    }

    static void CheckToString(
        int yr,
        int mon,
        int day,
        int hr,
        int min,
        int sec,
        TimeZoneInfo tz,
        int offsetHours,
        int offsetMinutes
    ) {
        DateTimeOffset? cal = JavaCompat.CalendarInstance(tz);
        cal = JavaCompat.CalendarSet(cal, yr, mon - 1, day, hr, min, sec);
        var pdfDate = JavaCompat.JavaStringFormat(
            CultureInfo.GetCultureInfo("en-US"),
            Support.TestPath("pdfbox", "D:%04d%02d%02d%02d%02d%02d%+03d'%02d'"),
            yr,
            mon,
            day,
            hr,
            min,
            sec,
            offsetHours,
            offsetMinutes
        );
        var iso8601Date = JavaCompat.JavaStringFormat(
            CultureInfo.GetCultureInfo("en-US"),
            Support.TestPath("pdfbox", "%04d-%02d-%02dT%02d:%02d:%02d%+03d:%02d"),
            yr,
            mon,
            day,
            hr,
            min,
            sec,
            offsetHours,
            offsetMinutes
        );
        JavaAssertions.Equal(pdfDate, DateConverter.ToString(cal), null);
        JavaAssertions.Equal(iso8601Date, DateConverter.ToISO8601(cal), null);
    }

    internal virtual void TestToString() {
        var tzPgh = JavaCompat.GetTimeZone(Support.TestPath("pdfbox", "America/New_York"));
        var tzBerlin = JavaCompat.GetTimeZone(Support.TestPath("pdfbox", "Europe/Berlin"));
        var tzMaputo = JavaCompat.GetTimeZone(Support.TestPath("pdfbox", "Africa/Maputo"));
        var tzAruba = JavaCompat.GetTimeZone(Support.TestPath("pdfbox", "America/Aruba"));
        var tzJamaica = JavaCompat.GetTimeZone(Support.TestPath("pdfbox", "America/Jamaica"));
        var tzMcMurdo = JavaCompat.GetTimeZone(Support.TestPath("pdfbox", "Antartica/McMurdo"));
        var tzAdelaide = JavaCompat.GetTimeZone(Support.TestPath("pdfbox", "Australia/Adelaide"));
        JavaAssertions.Null(DateConverter.ToCalendar((COSString)null), null);
        JavaAssertions.Null(DateConverter.ToCalendar((string)null), null);
        JavaAssertions.Null(DateConverter.ToCalendar(Support.TestPath("pdfbox", "D:    ")), null);
        JavaAssertions.Null(DateConverter.ToCalendar(Support.TestPath("pdfbox", "D:")), null);
        CheckToString(2013, 8, 28, 3, 14, 15, tzPgh, -4, 0);
        CheckToString(2014, 2, 28, 3, 14, 15, tzPgh, -5, 0);
        CheckToString(2015, 8, 28, 3, 14, 15, tzBerlin, +2, 0);
        CheckToString(2016, 2, 28, 3, 14, 15, tzBerlin, +1, 0);
        CheckToString(2017, 8, 28, 3, 14, 15, tzAruba, -4, 0);
        CheckToString(2018, 1, 1, 1, 14, 15, tzJamaica, -5, 0);
        CheckToString(2019, 12, 31, 12, 59, 59, tzJamaica, -5, 0);
        CheckToString(2020, 2, 29, 0, 0, 0, tzMaputo, +2, 0);
        CheckToString(2015, 8, 28, 3, 14, 15, tzAdelaide, +9, 30);
        CheckToString(2016, 2, 28, 3, 14, 15, tzAdelaide, +10, 30);
        for (int m = 1; m <= 12; ++m) {
            CheckToString(1980 + m, m, 1, 1, 14, 15, tzMcMurdo, +0, 0);
        }
    }

    static void CheckParseTZ(int expect, string src) {
        var dest = DateConverter.NewGreg();
        DateConverter.ParseTZoffset(
            Support.TestPath("pdfbox", src),
            ref dest,
            new JavaParsePosition(0)
        );
        JavaAssertions.Equal(expect, JavaCompat.CalendarGet(dest, 15), null);
    }

    internal virtual void TestParseTZ() {
        CheckParseTZ(0 * HRS + unchecked(0 * MINS), Support.TestPath("pdfbox", "+00:00"));
        CheckParseTZ(0 * HRS + unchecked(0 * MINS), "-0000");
        CheckParseTZ(1 * HRS + unchecked(0 * MINS), Support.TestPath("pdfbox", "+1:00"));
        CheckParseTZ(-(1 * HRS + unchecked(0 * MINS)), Support.TestPath("pdfbox", "-1:00"));
        CheckParseTZ(-(1 * HRS + unchecked(30 * MINS)), "-0130");
        CheckParseTZ(11 * HRS + unchecked(59 * MINS), "1159");
        CheckParseTZ(12 * HRS + unchecked(30 * MINS), "1230");
        CheckParseTZ(-(12 * HRS + unchecked(30 * MINS)), Support.TestPath("pdfbox", "-12:30"));
        CheckParseTZ(0 * HRS + unchecked(0 * MINS), "Z");
        CheckParseTZ(-(8 * HRS + unchecked(0 * MINS)), "PST");
        CheckParseTZ(0 * HRS + unchecked(0 * MINS), "EDT");
        CheckParseTZ(-(3 * HRS + unchecked(0 * MINS)), "GMT-0300");
        CheckParseTZ(+(11 * HRS + unchecked(0 * MINS)), Support.TestPath("pdfbox", "GMT+11:00"));
        CheckParseTZ(
            -(6 * HRS + unchecked(0 * MINS)),
            Support.TestPath("pdfbox", "America/Chicago")
        );
        CheckParseTZ(+(3 * HRS + unchecked(0 * MINS)), Support.TestPath("pdfbox", "Europe/Moscow"));
        CheckParseTZ(
            +(9 * HRS + unchecked(30 * MINS)),
            Support.TestPath("pdfbox", "Australia/Adelaide")
        );
        CheckParseTZ(5 * HRS + unchecked(0 * MINS), "0500");
        CheckParseTZ(5 * HRS + unchecked(0 * MINS), "+0500");
        CheckParseTZ(11 * HRS + unchecked(0 * MINS), "+11'00'");
        CheckParseTZ(0, "Z");
        CheckParseTZ(12 * HRS + unchecked(0 * MINS), Support.TestPath("pdfbox", "+12:00"));
        CheckParseTZ(-(12 * HRS + unchecked(0 * MINS)), Support.TestPath("pdfbox", "-12:00"));
        CheckParseTZ(14 * HRS + unchecked(0 * MINS), "1400");
        CheckParseTZ(-(14 * HRS + unchecked(0 * MINS)), "-1400");
    }

    static void CheckFormatOffset(double off, string expect) {
        var tz =
            JavaCompat.NewSimpleTimeZone(JavaCompat.NumberIntValue(off * 60 * 60 * 1000), "junkID");
        var got = DateConverter.FormatTZoffset(
            JavaCompat.TimeZoneRawOffset(tz),
            Support.TestPath("pdfbox", ":")
        );
        JavaAssertions.Equal(expect, got, null);
    }

    internal virtual void TestFormatTZoffset() {
        CheckFormatOffset(-12.1D, Support.TestPath("pdfbox", "-12:06"));
        CheckFormatOffset(12.1D, Support.TestPath("pdfbox", "+12:06"));
        CheckFormatOffset(0, Support.TestPath("pdfbox", "+00:00"));
        CheckFormatOffset(-1, Support.TestPath("pdfbox", "-01:00"));
        CheckFormatOffset(0.5D, Support.TestPath("pdfbox", "+00:30"));
        CheckFormatOffset(-0.5D, Support.TestPath("pdfbox", "-00:30"));
        CheckFormatOffset(0.1D, Support.TestPath("pdfbox", "+00:06"));
        CheckFormatOffset(-0.1D, Support.TestPath("pdfbox", "-00:06"));
        CheckFormatOffset(-12, Support.TestPath("pdfbox", "-12:00"));
        CheckFormatOffset(12, Support.TestPath("pdfbox", "+12:00"));
        CheckFormatOffset(-11.5D, Support.TestPath("pdfbox", "-11:30"));
        CheckFormatOffset(11.5D, Support.TestPath("pdfbox", "+11:30"));
        CheckFormatOffset(11.9D, Support.TestPath("pdfbox", "+11:54"));
        CheckFormatOffset(11.1D, Support.TestPath("pdfbox", "+11:06"));
        CheckFormatOffset(-11.9D, Support.TestPath("pdfbox", "-11:54"));
        CheckFormatOffset(-11.1D, Support.TestPath("pdfbox", "-11:06"));
        CheckFormatOffset(14, Support.TestPath("pdfbox", "+14:00"));
        CheckFormatOffset(-14, Support.TestPath("pdfbox", "-14:00"));
    }

    [Xunit.Fact]
    public void __Upstream_4210391190_44b5dc4960ebb745() {
        try {
            TestDateConversion();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1105651232_503f3547b5b2d5e7() {
        try {
            TestDateConverter();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0449595279_c89c40a307bd56d2() {
        try {
            TestExtract();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2716052674_8ca3708f17633427() {
        try {
            TestFormatTZoffset();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0961916807_41ab5fda86585707() {
        try {
            TestParseTZ();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1084901662_54565a0602417721() {
        try {
            TestToString();
        } finally { }
    }
}
