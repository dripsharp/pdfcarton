# PdfCarton

[![DripSharp.PdfCarton on NuGet](https://img.shields.io/nuget/vpre/DripSharp.PdfCarton?logo=nuget&label=DripSharp.PdfCarton)](https://www.nuget.org/packages/DripSharp.PdfCarton)

Read, create, render, and edit PDFs in .NET, with the APIs of Apache PDFBox. PdfCarton is an independent project and is not affiliated with, endorsed by, or sponsored by the Apache Software Foundation.

## History and plan

PdfCarton began as a mechanical translation of Apache PDFBox 3.0.8 from Java to C#, made with [DripSharp](https://github.com/dripsharp/dripsharp). That gave it PDFBox's features and most of its test suite, but also code that still reads like translated Java.

From here on it is developed by hand in this repository, and the code is no longer regenerated. The goal is to make it as correct and as fast as possible:

- **Correct:** Java PDFBox stays the reference. The [Java parity tests](https://github.com/dripsharp/pdfcarton/blob/master/tests/JavaParity/README.md) run both libraries and compare the results, and any difference we accept is listed with a reason.
- **Fast:** with those tests as a safety net, translated code can be replaced with faster, more natural .NET code.

Fixes and improvements belong here, not in DripSharp.

## Projects

- [`DripSharp.PdfCarton`](src/DripSharp.PdfCarton/DripSharp.PdfCarton.csproj) — PdfCarton (`netstandard2.0`, version `3.0.8-alpha.8`)
- [`DripSharp.PdfCarton.Fonts`](src/DripSharp.PdfCarton.Fonts/DripSharp.PdfCarton.Fonts.csproj) — PdfCarton Fonts (`netstandard2.0`, version `3.0.8-alpha.8`)
- [`DripSharp.PdfCarton.IO`](src/DripSharp.PdfCarton.IO/DripSharp.PdfCarton.IO.csproj) — PdfCarton I/O (`netstandard2.0`, version `3.0.8-alpha.8`)
- [`DripSharp.PdfCarton.Preflight`](src/DripSharp.PdfCarton.Preflight/DripSharp.PdfCarton.Preflight.csproj) — PdfCarton Preflight (`netstandard2.0`, version `3.0.8-alpha.8`)
- [`DripSharp.PdfCarton.Xmp`](src/DripSharp.PdfCarton.Xmp/DripSharp.PdfCarton.Xmp.csproj) — PdfCarton XMP (`netstandard2.0`, version `3.0.8-alpha.8`)

## Framework compatibility

Every production library has one target framework: `netstandard2.0`. Repository test projects, runners, probes, differential hosts, and package consumers execute on `net10.0` while referencing or consuming those production assemblies.

.NET Framework 4.8 compatibility is inferred from the `netstandard2.0` contract and compatible dependency assets. This repository does not build or run a .NET Framework 4.8 host and does not empirically certify net48 runtime behavior.


## Install

The first public release is a prerelease. Install from nuget.org:

```sh
dotnet add package DripSharp.PdfCarton --version 3.0.8-alpha.8
```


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
