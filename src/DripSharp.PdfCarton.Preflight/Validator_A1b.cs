// Mechanically translated from: org/apache/pdfbox/preflight/Validator_A1b.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Xml;
using DripSharp.PdfCarton.Preflight.Parser;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight;

public class Validator_A1b {
    public static void Main(string[] args) {
        if (args.Length == 0) {
            Usage();
            Environment.Exit(1);
        }
        int posFile = 0;
        var outputXml = "xml" == args[posFile];
        posFile += outputXml ? 1 : 0;
        var isGroup = "group" == args[posFile];
        posFile += isGroup ? 1 : 0;
        var isBatch = "batch" == args[posFile];
        posFile += isBatch ? 1 : 0;
        if (isGroup || isBatch) {
            var ftp = ListFiles(args[posFile]);
            int status = 0;
            if (!outputXml) {
                foreach (var file2 in ftp) {
                    status |= RunSimple(file2);
                }
                Environment.Exit(status);
            } else {
                var transformer = JavaCompat.XmlWriterSettingsClone(new XmlWriterSettings());
                JavaCompat.XmlSetOutputProperty(transformer, "indent", "yes");
                JavaCompat.XmlSetOutputProperty(
                    transformer,
                    "{http://xml.apache.org/xslt}indent-amount",
                    "2"
                );
                var xrp = new XmlResultParser();
                if (isGroup) {
                    var document = new XmlDocument();
                    var root = document.CreateElement("preflights");
                    document.AppendChild(root);
                    root.SetAttribute("count", JavaCompat.JavaStringFormat("%d", ftp.Count));
                    foreach (var file2 in ftp) {
                        var result = xrp.Validate(document, file2);
                        root.AppendChild(result);
                    }
                    JavaCompat.XmlTransform(
                        transformer,
                        document,
                        JavaCompat.OpenFileOutput(JavaCompat.NewJavaFile($"{args[posFile]}.preflight.xml"))
                    );
                } else {
                    foreach (var file2 in ftp) {
                        var result = xrp.Validate(file2);
                        var document = result.OwnerDocument;
                        document.AppendChild(result);
                        JavaCompat.XmlTransform(
                            transformer,
                            document,
                            JavaCompat.OpenFileOutput(
                                JavaCompat.NewJavaFile(
                                    $"{JavaCompat.FileGetAbsolutePath(file2)}.preflight.xml"
                                )
                            )
                        );
                    }
                }
            }
        } else {
            if (!outputXml) {
                Environment.Exit(RunSimple(JavaCompat.NewJavaFile(args[posFile])));
            } else {
                var xrp = new XmlResultParser();
                var result = xrp.Validate(JavaCompat.NewJavaFile(args[posFile]));
                var document = result.OwnerDocument;
                document.AppendChild(result);
                var transformer = JavaCompat.XmlWriterSettingsClone(new XmlWriterSettings());
                JavaCompat.XmlSetOutputProperty(transformer, "indent", "yes");
                JavaCompat.XmlSetOutputProperty(
                    transformer,
                    "{http://xml.apache.org/xslt}indent-amount",
                    "2"
                );
                JavaCompat.XmlTransform(transformer, document, JavaCompat.@out);
            }
        }
    }

    static void Usage() {
        var version = Util.Version.GetVersion();
        JavaCompat.@out.WriteLine(
            "Usage : java org.apache.pdfbox.preflight.Validator_A1b [xml] [<mode>] <file path>"
        );
        JavaCompat.@out.WriteLine();
        JavaCompat.@out.WriteLine(" * xml : if set, generate xml output instead of text");
        JavaCompat.@out.WriteLine(
            " * <mode> : if set, <file path> must be a file containing the PDF files to parse. <mode> can have 2 values:"
        );
        JavaCompat.@out.WriteLine(
            "       batch : generate xml result files for each PDF file in the list"
        );
        JavaCompat.@out.WriteLine(
            "       group : generate one xml result file for all the PDF files in the list."
        );
        JavaCompat.@out.WriteLine($"Version : {version}");
    }

    static int RunSimple(JavaFile file) {
        var result = PreflightParser.Validate(file);
        if (result.IsValid) {
            JavaCompat.@out.WriteLine($"The file {file.Name} is a valid PDF/A-1b file");
            JavaCompat.@out.WriteLine();
            return 0;
        } else {
            JavaCompat.@out.WriteLine($"The file {file.Name} is not a valid PDF/A-1b file, error(s) :");
            foreach (var error in result.ErrorsList) {
                JavaCompat.@out.Write($"{error.ErrorCode} : {error.Details}");
                if (error.PageNumber != null) {
                    JavaCompat.@out.WriteLine($" on page {error.PageNumber.Value + 1}");
                } else {
                    JavaCompat.@out.WriteLine();
                }
            }
            JavaCompat.@out.WriteLine();
            return -1;
        }
    }

    static IList<JavaFile> ListFiles(string path) {
        IList<JavaFile> files = new List<JavaFile>();
        var f = JavaCompat.NewJavaFile(path);
        if (JavaCompat.FileIsFile(f)) {
            var fr = JavaCompat.OpenFileReader(f);
            using (var bufferedReader = fr) {
                while (JavaCompat.ReaderReady(bufferedReader)) {
                    var fn = JavaCompat.NewJavaFile(bufferedReader.ReadLine());
                    if (JavaCompat.FileExists(fn)) {
                        files.Add(fn);
                    }
                }
            }
        } else {
            var fileList = JavaCompat.FileListFiles(f);
            if (fileList != null) {
                JavaCompat.AddAll(files, JavaCompat.AsList(fileList));
            }
        }
        return files;
    }
}
