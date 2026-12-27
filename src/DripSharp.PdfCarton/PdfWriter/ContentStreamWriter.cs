// Mechanically translated from: org/apache/pdfbox/pdfwriter/ContentStreamWriter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdfWriter;

public class ContentStreamWriter {
    readonly Stream output = null;

    public static readonly byte[] Space = new byte[] { (byte)32 };

    public static readonly byte[] Eol = new byte[] { (byte)10 };

    public ContentStreamWriter(Stream @out) {
        this.output = @out;
    }

    public virtual void WriteToken(COSBase @base) {
        WriteObject(@base);
    }

    public virtual void WriteToken(Operator op) {
        WriteObject(op);
    }

    public virtual void WriteTokens(params object[] tokens) {
        foreach (var token in tokens) {
            WriteObject(token);
        }
        JavaCompat.OutputStreamWrite(
            this.output,
            JavaCompat.StringGetBytes("\n", JavaStandardCharsets.USASCII)
        );
    }

    public virtual void WriteTokens(IEnumerable<object> tokens) {
        foreach (var token in tokens) {
            WriteObject(token);
        }
    }

    void WriteObject(object o) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (o is COSBase) {
            WriteObject((COSBase)o);
        } else {
            if (o is Operator) {
                WriteObject((Operator)o);
            } else {
                throw new IOException(
                    $"Error:Unknown type in content stream:{JavaCompat.StringValueOf(o)}"
                );
            }
        }
    }

    void WriteObject(Operator op) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (op.Name == OperatorName.BeginInlineImage) {
            JavaCompat.OutputStreamWrite(
                this.output,
                JavaCompat.StringGetBytes(
                    OperatorName.BeginInlineImage,
                    JavaStandardCharsets.ISO88591
                )
            );
            this.output.Write(Eol, 0, Eol.Length);
            var dic = op.ImageParameters;
            foreach (var key in dic.KeySet()) {
                var value = dic.GetDictionaryObject(key);
                key.WritePDF(this.output);
                this.output.Write(Space, 0, Space.Length);
                WriteObject(value);
                this.output.Write(Eol, 0, Eol.Length);
            }
            JavaCompat.OutputStreamWrite(
                this.output,
                JavaCompat.StringGetBytes(
                    OperatorName.BeginInlineImageData,
                    JavaStandardCharsets.ISO88591
                )
            );
            this.output.Write(Eol, 0, Eol.Length);
            this.output.Write(op.ImageData, 0, op.ImageData.Length);
            this.output.Write(Eol, 0, Eol.Length);
            JavaCompat.OutputStreamWrite(
                this.output,
                JavaCompat.StringGetBytes(
                    OperatorName.EndInlineImage,
                    JavaStandardCharsets.ISO88591
                )
            );
            this.output.Write(Eol, 0, Eol.Length);
        } else {
            JavaCompat.OutputStreamWrite(
                this.output,
                JavaCompat.StringGetBytes(op.Name, JavaStandardCharsets.ISO88591)
            );
            this.output.Write(Eol, 0, Eol.Length);
        }
    }

    void WriteObject(COSBase o) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (o is COSString) {
            COSWriter.WriteString((COSString)o, this.output);
            this.output.Write(Space, 0, Space.Length);
        } else {
            if (o is COSFloat) {
                ((COSFloat)o).WritePDF(this.output);
                this.output.Write(Space, 0, Space.Length);
            } else {
                if (o is COSInteger) {
                    ((COSInteger)o).WritePDF(this.output);
                    this.output.Write(Space, 0, Space.Length);
                } else {
                    if (o is COSBoolean) {
                        ((COSBoolean)o).WritePDF(this.output);
                        this.output.Write(Space, 0, Space.Length);
                    } else {
                        if (o is COSName) {
                            ((COSName)o).WritePDF(this.output);
                            this.output.Write(Space, 0, Space.Length);
                        } else {
                            if (o is COSArray) {
                                var array = (COSArray)o;
                                this.output.Write(
                                    COSWriter.ArrayOpen,
                                    0,
                                    COSWriter.ArrayOpen.Length
                                );
                                for (int i = 0; i < array.Count; i++) {
                                    WriteObject(array.Get(i));
                                }
                                this.output.Write(
                                    COSWriter.ArrayClose,
                                    0,
                                    COSWriter.ArrayClose.Length
                                );
                                this.output.Write(Space, 0, Space.Length);
                            } else {
                                if (o is COSDictionary) {
                                    var obj = (COSDictionary)o;
                                    this.output.Write(
                                        COSWriter.DictOpen,
                                        0,
                                        COSWriter.DictOpen.Length
                                    );
                                    foreach (var entry in obj.EntrySet()) {
                                        if (entry.Value != null) {
                                            WriteObject(entry.Key);
                                            WriteObject(entry.Value);
                                        }
                                    }
                                    this.output.Write(
                                        COSWriter.DictClose,
                                        0,
                                        COSWriter.DictClose.Length
                                    );
                                    this.output.Write(Space, 0, Space.Length);
                                } else {
                                    if (o is COSNull) {
                                        JavaCompat.OutputStreamWrite(
                                            this.output,
                                            JavaCompat.StringGetBytes(
                                                "null",
                                                JavaStandardCharsets.USASCII
                                            )
                                        );
                                        this.output.Write(Space, 0, Space.Length);
                                    } else {
                                        throw new IOException($"Error:Unknown type in content stream:{o}");
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
