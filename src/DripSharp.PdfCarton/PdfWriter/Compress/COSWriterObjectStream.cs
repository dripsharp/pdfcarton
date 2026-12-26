// Mechanically translated from: org/apache/pdfbox/pdfwriter/compress/COSWriterObjectStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdfWriter.Compress;

public class COSWriterObjectStream {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(COSWriterObjectStream));

    readonly COSWriterCompressionPool compressionPool = null;

    readonly IList<COSObjectKey> preparedKeys;

    readonly IList<COSBase> preparedObjects;

    public COSWriterObjectStream(COSWriterCompressionPool compressionPool) {
        this.preparedKeys = new List<COSObjectKey>();
        this.preparedObjects = new List<COSBase>();

        this.compressionPool = compressionPool;
    }

    public virtual void PrepareStreamObject(COSObjectKey key, COSBase @object) {
        if (key != null && @object != null) {
            this.preparedKeys.Add(key);
            this.preparedObjects.Add(@object is COSObject ? ((COSObject)@object).GetObject() : @object);
        }
    }

    public virtual IList<COSObjectKey> PreparedKeys => JavaCompat.UnmodifiableList(this.preparedKeys);

    public virtual COSStream WriteObjectsToStream(COSStream stream) {
        var objectCount = this.preparedKeys.Count;
        stream.SetItem(COSName.Type, COSName.ObjStm);
        stream.SetInt(COSName.N, objectCount);
        IList<long> objectNumbers = new List<long>(objectCount);
        IList<DirectAccessByteArrayOutputStream> objectsBuffer =
            new List<DirectAccessByteArrayOutputStream>(objectCount);
        for (int i = 0; i < objectCount; i++) {
            using (var partialOutput = new DirectAccessByteArrayOutputStream(this)) {
                objectNumbers.Add(this.preparedKeys[i].Number);
                var @base = this.preparedObjects[i];
                WriteObject(partialOutput, @base, true);
                objectsBuffer.Add(partialOutput);
            }
        }
        byte[] offsetsMapBuffer;
        long nextObjectOffset = 0;
        using (var partialOutput = new JavaByteArrayOutputStream()) {
            for (int i = 0; i < objectNumbers.Count; i++) {
                JavaCompat.OutputStreamWrite(
                    partialOutput,
                    JavaCompat.StringGetBytes(
                        JavaCompat.StringValueOf(objectNumbers[i]),
                        JavaStandardCharsets.ISO88591
                    )
                );
                partialOutput.Write(COSWriter.Space, 0, COSWriter.Space.Length);
                JavaCompat.OutputStreamWrite(
                    partialOutput,
                    JavaCompat.StringGetBytes(
                        JavaCompat.StringValueOf(nextObjectOffset),
                        JavaStandardCharsets.ISO88591
                    )
                );
                partialOutput.Write(COSWriter.Space, 0, COSWriter.Space.Length);
                nextObjectOffset += checked((int)objectsBuffer[i].Length);
            }
            offsetsMapBuffer = partialOutput.ToArray();
        }

        using (var output = stream.CreateOutputStream(COSName.FlateDecode)) {
            output.Write(offsetsMapBuffer, 0, offsetsMapBuffer.Length);
            stream.SetInt(COSName.First, offsetsMapBuffer.Length);
            foreach (var rawObject in objectsBuffer) {
                output.Write(rawObject.GetRawData(), 0, checked((int)rawObject.Length));
            }
        }
        return stream;
    }

    void WriteObject(Stream output, COSBase @object, bool topLevel) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (@object == null) {
            return;
        }
        COSBase @base;
        if (@object is COSObject) {
            if (!topLevel) {
                var actualKey = ((COSObject)@object).Key;
                if (actualKey != null) {
                    WriteObjectReference(output, actualKey);
                    return;
                }
            }
            @base = ((COSObject)@object).GetObject();
            if (@base == null) {
                LOG.LogDebug(
                    "Can't dereference indirect object, writing COSNull instead {Object}",
                    @object
                );
                WriteCOSNull(output);
                return;
            }
            if (@base is COSObject) {
                LOG.LogError("COSObject {Object} references another COSObject?!", @object);
            }
        } else {
            @base = @object;
        }
        if (!topLevel && this.compressionPool.Contains(@base)) {
            var key = this.compressionPool.GetKey(@base);
            if (key == null) {
                throw new IOException(
                    $"Error: Adding unknown object reference to object stream:{@object}"
                );
            }
            WriteObjectReference(output, key);
            return;
        }
        if (@base is COSString) {
            WriteCOSString(output, (COSString)@base);
        } else {
            if (@base is COSFloat) {
                WriteCOSFloat(output, (COSFloat)@base);
            } else {
                if (@base is COSInteger) {
                    WriteCOSInteger(output, (COSInteger)@base);
                } else {
                    if (@base is COSBoolean) {
                        WriteCOSBoolean(output, (COSBoolean)@base);
                    } else {
                        if (@base is COSName) {
                            WriteCOSName(output, (COSName)@base);
                        } else {
                            if (@base is COSArray) {
                                WriteCOSArray(output, (COSArray)@base);
                            } else {
                                if (@base is COSDictionary) {
                                    WriteCOSDictionary(output, (COSDictionary)@base);
                                } else {
                                    if (@base is COSNull) {
                                        WriteCOSNull(output);
                                    } else {
                                        throw new IOException(
                                            $"Error: Unknown type in object stream:{@object}"
                                        );
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    void WriteCOSString(Stream output, COSString cosString) {
        COSWriter.WriteString(cosString, output);
        output.Write(COSWriter.Space, 0, COSWriter.Space.Length);
    }

    void WriteCOSFloat(Stream output, COSFloat cosFloat) {
        cosFloat.WritePDF(output);
        output.Write(COSWriter.Space, 0, COSWriter.Space.Length);
    }

    void WriteCOSInteger(Stream output, COSInteger cosInteger) {
        cosInteger.WritePDF(output);
        output.Write(COSWriter.Space, 0, COSWriter.Space.Length);
    }

    void WriteCOSBoolean(Stream output, COSBoolean cosBoolean) {
        cosBoolean.WritePDF(output);
        output.Write(COSWriter.Space, 0, COSWriter.Space.Length);
    }

    void WriteCOSName(Stream output, COSName cosName) {
        cosName.WritePDF(output);
        output.Write(COSWriter.Space, 0, COSWriter.Space.Length);
    }

    void WriteCOSArray(Stream output, COSArray cosArray) {
        output.Write(COSWriter.ArrayOpen, 0, COSWriter.ArrayOpen.Length);
        foreach (var value in cosArray) {
            if (value == null) {
                WriteCOSNull(output);
            } else {
                WriteObject(output, value, false);
            }
        }
        output.Write(COSWriter.ArrayClose, 0, COSWriter.ArrayClose.Length);
        output.Write(COSWriter.Space, 0, COSWriter.Space.Length);
    }

    void WriteCOSDictionary(Stream output, COSDictionary cosDictionary) {
        output.Write(COSWriter.DictOpen, 0, COSWriter.DictOpen.Length);
        foreach (var entry in cosDictionary.EntrySet()) {
            if (entry.Value != null) {
                WriteObject(output, entry.Key, true);
                WriteObject(output, entry.Value, false);
            }
        }
        output.Write(COSWriter.DictClose, 0, COSWriter.DictClose.Length);
        output.Write(COSWriter.Space, 0, COSWriter.Space.Length);
    }

    void WriteObjectReference(Stream output, COSObjectKey indirectReference) {
        JavaCompat.OutputStreamWrite(
            output,
            JavaCompat.StringGetBytes(
                JavaCompat.StringValueOf(indirectReference.Number),
                JavaStandardCharsets.ISO88591
            )
        );
        output.Write(COSWriter.Space, 0, COSWriter.Space.Length);
        JavaCompat.OutputStreamWrite(
            output,
            JavaCompat.StringGetBytes(
                JavaCompat.StringValueOf(indirectReference.Generation),
                JavaStandardCharsets.ISO88591
            )
        );
        output.Write(COSWriter.Space, 0, COSWriter.Space.Length);
        output.Write(COSWriter.Reference, 0, COSWriter.Reference.Length);
        output.Write(COSWriter.Space, 0, COSWriter.Space.Length);
    }

    void WriteCOSNull(Stream output) {
        output.Write(COSNull.NullBytes, 0, COSNull.NullBytes.Length);
        output.Write(COSWriter.Space, 0, COSWriter.Space.Length);
    }

    internal class DirectAccessByteArrayOutputStream : JavaByteArrayOutputStream {
        public virtual byte[] GetRawData() {
            return ToArray();
        }

        readonly COSWriterObjectStream outer;

        internal DirectAccessByteArrayOutputStream(COSWriterObjectStream __outer) {
            this.outer = __outer;
        }
    }
}
