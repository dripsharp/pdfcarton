// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Globalization;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Preflight.Parser;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight;

public class Benchmark {
    public static void Main(string[] args) {
        if (args.Length < 3) {
            Support.ErrorStream.WriteLine(
                Support.TestPath(
                    "preflight",
                    "Usage : Benchmark loop resultFile <file1 ... filen|dir>"
                )
            );
            Environment.Exit(255);
        }
        var loop = JavaCompat.ParseInt(Support.TestPath("preflight", args[0]), 10);
        var resFile =
            Support.NewFileWriter(Support.TestFile(Support.TestPath("preflight", args[1])));
        IList<JavaFile> lfd = new List<JavaFile>();
        for (int i = 2; i < args.Length; ++i) {
            var fi = Support.TestFile(Support.TestPath("preflight", args[i]));
            if (JavaCompat.FileIsDirectory(fi)) {
                var cf = Support.ListFiles(fi, (string[])null, true);
                JavaCompat.AddAll(lfd, cf);
            } else {
                lfd.Add(fi);
            }
        }
        var sdf = new JavaSimpleDateFormat(
            Support.TestPath("preflight", "dd/MM/yyyy hh:mm:ss.Z"),
            CultureInfo.InvariantCulture
        );
        var startGTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var size = lfd.Count;
        for (int i = 0; i < loop; i++) {
            var file = lfd[JavaCompat.IntegralRemainder(i, size)];
            var startLTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var result = PreflightParser.Validate(file);
            if (!result.IsValid) {
                resFile.Write(
                    Support.TestPath(
                        "preflight",
                        $"{JavaCompat.FileGetAbsolutePath(file)} isn't PDF/A\n"
                    )
                );
                foreach (var error in result.ErrorsList) {
                    resFile.Write(
                        Support.TestPath("preflight", $"{error.ErrorCode} : {error.Details}\n")
                    );
                }
            }
            var endLTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            resFile.Write(
                Support.TestPath("preflight", $"{file.Name} (ms) : {endLTime - startLTime}\n")
            );
            resFile.Flush();
        }
        var endGTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        resFile.Write(
            Support.TestPath(
                "preflight",
                $"Start : {sdf.Format(DateTimeOffset.FromUnixTimeMilliseconds(startGTime))}\n"
            )
        );
        resFile.Write(
            Support.TestPath(
                "preflight",
                $"End : {sdf.Format(DateTimeOffset.FromUnixTimeMilliseconds(endGTime))}\n"
            )
        );
        resFile.Write(Support.TestPath("preflight", $"Duration (ms) : {endGTime - startGTime}\n"));
        resFile.Write(
            Support.TestPath(
                "preflight",
                $"Average (ms) : {(int)JavaCompat.IntegralDivide(endGTime - startGTime,
      loop)}\n"
            )
        );
        JavaCompat.@out.WriteLine(
            Support.TestPath(
                "preflight",
                $"Start : {sdf.Format(DateTimeOffset.FromUnixTimeMilliseconds(startGTime))}"
            )
        );
        JavaCompat.@out.WriteLine(
            Support.TestPath(
                "preflight",
                $"End : {sdf.Format(DateTimeOffset.FromUnixTimeMilliseconds(endGTime))}"
            )
        );
        JavaCompat.@out.WriteLine(
            Support.TestPath("preflight", $"Duration (ms) : {endGTime
      - startGTime}")
        );
        JavaCompat.@out.WriteLine(
            Support.TestPath(
                "preflight",
                $"Average (ms) : {(int)JavaCompat.IntegralDivide(endGTime - startGTime,
      loop)}"
            )
        );
        resFile.Flush();
        IOUtils.CloseQuietly(resFile);
    }
}
