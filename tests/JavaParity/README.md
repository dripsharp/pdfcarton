# Java parity tests

These run the same operations through PdfCarton and the original Java PDFBox
3.0.8 and compare the results. Java runs live, so each side is also tested on
PDFs the other one wrote. `parity.clj` checks each part of the API and runs on
every pull request. `corpus.clj`, described below, checks many more PDFs and runs
in the full verification.

```sh
bb tests/JavaParity/parity.clj             # everything, 15-30 seconds
bb tests/JavaParity/parity.clj Fonts Xmp   # only some areas
```

You need babashka, a JDK (CI uses 25), Maven and the .NET 10 SDK. The first run
downloads the Java libraries and PDFBox's test files into `target/`.

## How parity.clj works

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

## The corpus: corpus.clj

`corpus.clj` runs both libraries on about 2,000 PDFs from the test suites of
pdf.js, qpdf and PDFBox. Many are broken on purpose, or use rare features.

```sh
bb tests/JavaParity/corpus.clj                          # everything, 2-3 minutes
bb tests/JavaParity/corpus.clj jpx issue16263           # only names containing these
bb tests/JavaParity/corpus.clj --keep-java jpx          # reuse Java's last results
```

The PDFs are not in this repository. The first run downloads them into
`target/corpus/`, from the commits given in `corpus.edn`, so every run sees the
same files. They keep their own licenses. To add a source, add a Git repository
to `:sources`.

For each PDF it compares loading, document information, text (first 50 pages),
the first page at 72 DPI, and saving and reloading. A crash or a hang only loses
that one PDF. It fails if:

- one library crashes, hangs or fails with an error and the other does not;
- the information or text differs;
- more than 0.6% of the page's pixels are clearly different.

`corpus.edn` lists the exceptions, each with a reason: `:skip`, `:known`, and
`:same-picture` for PDFs that Java itself draws wrongly but that must look like
another one. An entry in `:known` that is no longer needed also fails the run.

`target/corpus-run/pictures` shows each page that differs, as Java, .NET and the
difference. When you fix a bug found here, also add a small test for it to
`tests/DripSharp.PdfCarton.Tests/RegressionTests.cs`, which runs on every pull
request.

## Changing the PDFBox version

Change the version in `pom.xml` and `pdfbox-commit` in `parity.clj` together.

The programs came from the DripSharp repository at commit `d85388c`.
