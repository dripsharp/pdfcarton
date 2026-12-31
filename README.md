# PdfCarton

[![DripSharp.PdfCarton on NuGet](https://img.shields.io/nuget/vpre/DripSharp.PdfCarton?logo=nuget&label=DripSharp.PdfCarton)](https://www.nuget.org/packages/DripSharp.PdfCarton)

Read, create, render, and edit PDFs in .NET. PdfCarton is based on Apache PDFBox, with an API that follows .NET conventions. It is an independent project and is not affiliated with, endorsed by, or sponsored by the Apache Software Foundation.

## History and plan

PdfCarton began as a mechanical translation of Apache PDFBox 3.0.8 from Java to C#, made with [DripSharp](https://github.com/dripsharp/dripsharp). That gave it PDFBox's features and most of its test suite, but also code that read like translated Java.

From here on it is developed by hand in this repository, and the code is no longer regenerated. The goal is to make it as correct and as fast as possible:

- **Correct:** Java PDFBox stays the reference. The [Java parity tests](https://github.com/dripsharp/pdfcarton/blob/master/tests/JavaParity/README.md) run both libraries and compare the results, and any difference we accept is listed with a reason.
- **Fast:** with those tests as a safety net, translated code can be replaced with faster, more natural .NET code.
- **At home in .NET:** the API uses properties, delegates, `Stream`, `FileInfo` and `byte[]`, not their Java counterparts.

Fixes and improvements belong here, not in DripSharp.

## Projects

- [`DripSharp.PdfCarton`](src/DripSharp.PdfCarton/DripSharp.PdfCarton.csproj) — PdfCarton (`netstandard2.0`, version `3.0.8-alpha.9`)
- [`DripSharp.PdfCarton.Fonts`](src/DripSharp.PdfCarton.Fonts/DripSharp.PdfCarton.Fonts.csproj) — PdfCarton Fonts (`netstandard2.0`, version `3.0.8-alpha.9`)
- [`DripSharp.PdfCarton.IO`](src/DripSharp.PdfCarton.IO/DripSharp.PdfCarton.IO.csproj) — PdfCarton I/O (`netstandard2.0`, version `3.0.8-alpha.9`)
- [`DripSharp.PdfCarton.Preflight`](src/DripSharp.PdfCarton.Preflight/DripSharp.PdfCarton.Preflight.csproj) — PdfCarton Preflight (`netstandard2.0`, version `3.0.8-alpha.9`)
- [`DripSharp.PdfCarton.Xmp`](src/DripSharp.PdfCarton.Xmp/DripSharp.PdfCarton.Xmp.csproj) — PdfCarton XMP (`netstandard2.0`, version `3.0.8-alpha.9`)

## Framework compatibility

Every production library has one target framework: `netstandard2.0`. Repository test projects, runners, probes, differential hosts, and package consumers execute on `net10.0` while referencing or consuming those production assemblies.

.NET Framework 4.8 compatibility is inferred from the `netstandard2.0` contract and compatible dependency assets. This repository does not build or run a .NET Framework 4.8 host and does not empirically certify net48 runtime behavior.


## Install

The first public release is a prerelease. Install from nuget.org:

```sh
dotnet add package DripSharp.PdfCarton --version 3.0.8-alpha.9
```


## Coming from Java PDFBox

Classes keep their PDFBox names (`PDDocument`, `COSName`, `PDFTextStripper`), so its documentation and examples still help. The rest follows .NET:

| Java PDFBox | PdfCarton |
| --- | --- |
| `document.getNumberOfPages()` | `document.NumberOfPages` |
| `info.setTitle("…")` | `info.Title = "…"` |
| `result.isValid()` | `result.IsValid` |
| `array.size()`, `name.getName()` | `array.Count`, `name.Value` |
| `page.getContents()` | `page.GetContents()` |
| `RandomAccessRead`, `COSObjectable` and other interfaces | `IRandomAccessRead`, `ICOSObjectable` |
| `AnnotationFilter` and other single-method interfaces | a delegate, so pass a lambda |
| overriding `startPage(page)` in `PDFTextStripper` | overriding `OnStartPage(page)` |
| `PageMode.USE_OPTIONAL_CONTENT` | `PageMode.UseOptionalContent`, a C# `enum` |
| `FontName.TIMES_ROMAN.getName()`, `renderingMode.isFill()` | `FontName.TimesRoman.GetName()`, `renderingMode.IsFill()` (extension methods) |
| `preferences.setPrintArea(BOUNDARY.TrimBox)` | `preferences.PrintArea = PageBoundary.TrimBox` |
| `byte[]` (signed), `File`, `InputStream` | `byte[]`, `FileInfo`, `Stream` |
| `org.apache.pdfbox.pdmodel` | `DripSharp.PdfCarton.PdModel` |

A getter that does real work, such as opening a stream or building a new list, stays a method. So does a setter that takes another type than its getter returns, for example `PDField.SetWidgets`.

An enum cannot be null. Where PDFBox returns null for a missing value, PdfCarton returns a nullable enum, for example `Standard14Fonts.GetMappedFontName`.

`PDDocument.Protect` encrypts with AES-256 unless you choose something else. PDFBox's default is RC4 with a 40-bit key, which is easy to break. PDF readers from before about 2010 cannot open AES-256 files. For those, set `EncryptionKeyLength = 128` and `IsPreferAES = true` on the policy, which gives AES-128. With `EncryptionKeyLength = 128` alone you get RC4, as in PDFBox, and `EncryptionKeyLength = 40` gives PDFBox's default. AES-256 also refuses a few passwords that RC4 takes, such as those with control characters, with an `ArgumentException` when you save. When you protect a file for certificates, the data for each recipient is always encrypted with AES-256, where PDFBox uses RC2. Files that use the old methods still open.

Versions up to `3.0.8-alpha.8` had the Java-style members. Code written for them needs these changes.

## Settings

`PdfCartonSettings` holds settings for the whole process:

```csharp
// Why an image or a font in a damaged file was skipped, and so on. By default nothing is logged.
PdfCartonSettings.LoggerFactory = loggerFactory; // Microsoft.Extensions.Logging

// Limits for files from people you do not trust. These are the defaults; null means no limit.
PdfCartonSettings.MaxImagePixels = 180_000_000;        // width x height of an image in a PDF
PdfCartonSettings.MaxPagePixels = 180_000_000;         // width x height of a rendered page
PdfCartonSettings.MaxDecodedStreamBytes = 100_000_000; // a compressed stream, once decoded
PdfCartonSettings.MaxPages = 100_000;                  // pages in a PDF
PdfCartonSettings.MaxPageTime = TimeSpan.FromMinutes(2); // rendering a page, extracting its text, validating it, or PDImageXObject.GetImage
PdfCartonSettings.MaxPageCharacters = 1_000_000;       // text extraction from a page, or text it clips to
```

A file of a few kilobytes can ask for gigabytes of memory, by declaring a huge image or page or with data that decompresses to thousands of times its size. It can also ask for years of work, with forms that each draw the next one ten times. Java PDFBox mostly allows this; PdfCarton does not:

- Rendering leaves out images, tiling patterns and page contents that are over a limit, logs a warning and draws the rest. Reading one directly, or rendering a page that is too large (also to print it at a raster DPI), throws an `IOException` that names the setting.
- A stream may always decode to 20 times its compressed size, so large attachments still open. An image may also decode to what its width and height need.
- A JBIG2 image is made of smaller ones. Together, they may take the memory of four images of `MaxImagePixels` at one bit per pixel: 90 MB with the default limit, and never less than 16 MB. Decoding them may also take about as much work as decoding four such images, or 134 million pixels if that is more.
- `MaxImagePixels` also applies to image files you add to a PDF, if their pixels have to be decoded. JPEG files, and many PNG and fax files, are added as they are. Preflight reports a larger thumbnail in the XMP metadata as a validation error.
- An inline image is left out if it uses `JBIG2Decode` or `JPXDecode`, which PDF allows only for other images. A filter that it repeats is applied once.
- An annotation without an appearance gets one when it is rendered. A cloudy border of more than 20,000 curls becomes a plain one, and a page gets no more appearances once they take `MaxDecodedStreamBytes`.
- The generated appearance of a form field shows at most the first 100,000 characters of its value. The value itself stays whole.
- Text extraction separates the text of a page by its first 1,000 article beads that have a rectangle.
- The character maps (`cmap`) of a TrueType font may have 1,179,648 entries together, a little more than Unicode has. This limit is fixed. An embedded font with more is replaced like a damaged one, and loading it yourself throws an `IOException`.
- A PDF with too many pages does not load. Lower this limit if you only expect small documents. A damaged file can claim more pages than it has. It loads if those that exist are within the limit, but `NumberOfPages` is still what the file claims, as in PDFBox, and can be up to two billion. `foreach` over `Pages` gives only the pages that exist.
- A page that takes too long, or has too many characters, ends with an `IOException` that names the setting. The next page starts with the full time again.
- Preflight has the same limits, except those on the pixels of a page and the characters of its text. `MaxPageTime` is for everything that belongs to one page: its content, annotations and resources, with their forms, patterns and glyphs. The form fields of the document together get that time once more. When it is up, the rest of the page is not checked, a validation error names the setting, and the next page follows.
- Streams can lie inside each other, so that copying each one would write the file thousands of times. Once those that were read add up to more than four times the file, saving, merging or splitting throws an `IOException` when it gets to another one. What was written by then is not a complete PDF.
- A save without compression lists the object numbers that are not in use, as Java does, but only up to 10,000 or four for each object. With more, the cross-reference table gets a section for each range in use.
- Saving gives new numbers to objects, after the highest one in the file. If that is so high that a new number would have more than ten digits, saving throws an `IOException`.
- XML may have at most 100 elements inside each other, and 1,000 attributes for an element. The same number applies to namespaces, to CDATA sections and texts in a row, and to nodes outside the root element. This applies to XMP metadata, XFDF files and XFA forms. Other XML throws an `XmpParsingException` or `IOException`, and preflight reports it as an error in the metadata.
- Preflight reports at most `PreflightConfiguration.MaxErrors` errors, 10,000 by default. If there are more, the last one says so, and the pages that are left are not checked. PDFBox looks at the limit only after each page. Fields that share their kids are checked once.
- The messages of preflight name a wrong dictionary, array or stream by its type, with its object number if it has one, or by its place in the file. PDFBox puts the text of the object and of all that it refers to in the message, cut to 400 characters.
- A file that nests too deeply, or without end, throws an `InsufficientExecutionStackException`. A stack overflow would end the whole process. Tiling patterns painted with each other are left out after 8 levels instead.
- Preflight follows outlines, form fields, popup annotations and color spaces up to 200 levels deep, and up to 200 objects inside each other, such as forms, patterns and their resources. Deeper ones are not checked, and a validation error says so. PDFBox has no such limit.
- `PreflightParser.Validate` always closes the file. If the validation runs into an unexpected exception, it ends there, and the last error of the result names the exception. Only an `OutOfMemoryException`, `InsufficientExecutionStackException`, `TypeInitializationException` or a page limit that is hit outside a page is thrown to the caller. PDFBox throws every exception but those of its parser.
- The XML report of preflight writes characters that XML does not allow as `\u0001`, for example. PDFBox puts them in the report as they are.
- If memory runs out while rendering a page or extracting its text, the caller gets the `OutOfMemoryException`. Unlike with a limit, the rest of the page is not drawn.

Streams can be kept in a scratch file instead of in memory, with `MemoryUsageSetting.SetupTempFileOnly` or `SetupMixed`. Only the document that made the file can open it, and it goes away with the process, also if the document is never disposed. On Linux and macOS, it is not listed in its folder while it is in use. Its size has no limit unless you pass one.

What the limits do not cover:

- Time, characters and pixels are limited for each page, not for the whole file. The longest a file can take is `MaxPages` times `MaxPageTime`, which is months with the default limits.
- The time is checked between steps. One step, such as filling a path with millions of points, can run several seconds over.
- There is no time limit on loading, saving, merging or splitting a file, nor on what preflight checks outside the pages and form fields, such as the metadata and the outline.
- With the default limits, a single page can still take up to about 4 GB. If memory is short, set lower ones.

For files from strangers, the safest place is still a separate process with a memory limit, which you can end when it takes too long.

## System fonts

A PDF can use a font without containing it. PdfCarton then looks for that font, or a similar one, among the fonts of the system. The first time a process needs this, it looks through the font directories of the system and of the user, and reads the names and properties of every font there. With the cache described below it also computes a checksum of each file. On a PC with 433 fonts this took about a second.

To avoid that the next time, it writes what it found to a file named `.pdfbox.cache`. By default this file is in the profile of the user the process runs as, or in the temporary directory if the profile cannot be written to. Java PDFBox uses the same file. You can put it elsewhere, or turn it off:

```csharp
PdfCartonSettings.FontCacheDirectory = "/var/lib/myapp"; // must exist; null, the default, is the user's profile
PdfCartonSettings.UseFontCache = false;                  // no file; every process reads the fonts again, without checksums
```

Set these before you open a document, because the fonts are only looked up once in a process. If the directory you choose does not exist or cannot be written to, there is no cache, and a warning is logged.

- The time counts towards `MaxPageTime` of the page that needs the fonts first. The search itself is never cut short, but that page can end with an `IOException` if it takes too long. To do the search when your application starts, call `FontMappers.Instance.GetFontBoxFont("Helvetica", null)`.
- A cache file that is damaged is ignored and written again. So is one that is wrong about a font that a document uses: each font file is compared with it before its first use. Unlike in Java PDFBox, the file cannot make PdfCarton open anything that is not in a font directory.
- Someone who can write the file can still hide a font, so that documents get a similar one instead. On Linux, the temporary directory is often shared by all users. If the user your server runs as has no profile it can write to, choose a directory or turn the cache off.

## Many threads

You can work on several documents at once, with one thread per document. If you do, turn on the server garbage collector in your application's project file:

```xml
<ServerGarbageCollection>true</ServerGarbageCollection>
```

Reading a PDF creates many small objects. The default collector cleans them up on one thread while the others wait. Extracting text on 8 threads of a 16-core laptop was almost twice as fast with the server collector. ASP.NET Core applications already use it.

## Build and test

From a clean checkout:

### `DripSharp.PdfCarton.ReleaseSmoke`

```sh
dotnet restore tests/DripSharp.PdfCarton.ReleaseSmoke/DripSharp.PdfCarton.ReleaseSmoke.csproj
dotnet build tests/DripSharp.PdfCarton.ReleaseSmoke/DripSharp.PdfCarton.ReleaseSmoke.csproj --configuration Release --no-restore --no-incremental -warnaserror
dotnet test tests/DripSharp.PdfCarton.ReleaseSmoke/DripSharp.PdfCarton.ReleaseSmoke.csproj --configuration Release --no-restore --no-build
```

### `DripSharp.PdfCarton.Tests`

```sh
dotnet restore tests/DripSharp.PdfCarton.Tests/DripSharp.PdfCarton.Tests.csproj
dotnet build tests/DripSharp.PdfCarton.Tests/DripSharp.PdfCarton.Tests.csproj --configuration Release --no-restore --no-incremental -warnaserror
dotnet test tests/DripSharp.PdfCarton.Tests/DripSharp.PdfCarton.Tests.csproj --configuration Release --no-restore --no-build
```

See [`tests/README.md`](tests/README.md) for more about these suites. To compare PdfCarton with Java PDFBox, see [`tests/JavaParity`](tests/JavaParity/README.md).

## Upstream

PdfCarton was translated from Apache PDFBox 3.0.8 at commit [`9286e47d89d6877005c9d2d0f2fd38793a62519a`](https://github.com/apache/pdfbox/tree/9286e47d89d6877005c9d2d0f2fd38793a62519a). Upstream identity and attribution are preserved; this independent .NET library is not developed, endorsed, or supported by the upstream project.

## License and notices

See [`LICENSE`](LICENSE) for the license and [`NOTICE`](NOTICE) for upstream attribution and the DripSharp translation notice.
