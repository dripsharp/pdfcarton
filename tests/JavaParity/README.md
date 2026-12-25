# Java parity tests

These run the same operations through PdfCarton and the original Java PDFBox
3.0.8 and compare the results. Java runs live, so each side is also tested on
PDFs the other one wrote.

```sh
bb tests/JavaParity/parity.clj             # everything, 15-30 seconds
bb tests/JavaParity/parity.clj Fonts Xmp   # only some areas
```

You need babashka, a JDK (CI uses 25), Maven and the .NET 10 SDK. The first run
downloads the Java libraries and PDFBox's test files into `target/`.

## How it works

Each folder in `probes/` is one area. It has a Java program and a C# program
that write the same rows: `family <tab> id <tab> value`. `parity.clj` fails if a
row differs. To add a check, write the same row from both programs. To add an
area, add a folder, then list it in `JavaParity.slnx` and in `areas` in
`parity.clj`.

- `known-differences.edn` lists the differences we accept, each with a reason.
- `rendering-limits.edn` says how far each rendered page may be from Java's.
  Antialiasing differs between Skia and Java, so pages never match exactly.
  After a rendering run, `target/run/Rendering/pictures` shows each page as Java,
  .NET and the difference.

On Windows, dates without a zone use the computer's zone on both sides, because
.NET ignores `TZ` there. Elsewhere both sides use UTC.

## Changing the PDFBox version

Change the version in `pom.xml` and `pdfbox-commit` in `parity.clj` together.

The programs came from the DripSharp repository at commit `d85388c`.
