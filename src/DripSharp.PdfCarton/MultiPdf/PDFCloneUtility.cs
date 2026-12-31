// Mechanically translated from: org/apache/pdfbox/multipdf/PDFCloneUtility.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.MultiPdf;

public class PDFCloneUtility {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDFCloneUtility));

    readonly PDDocument destination = null;

    readonly IDictionary<COSBase, COSBase> clonedVersion =
        JavaCompat.NewJavaDictionary<COSBase, COSBase>();

    readonly ISet<COSBase> clonedValues = new HashSet<COSBase>();

    protected internal PDFCloneUtility(PDDocument dest) {
        this.destination = dest;
    }

    internal virtual PDDocument Destination => this.destination;

    public virtual TCOSBASE CloneForNewDocument<TCOSBASE>(TCOSBASE @base)
        where TCOSBASE : COSBase {
        if (@base is null) {
            return null;
        }
        var retval = JavaCompat.MapGet(this.clonedVersion, @base);
        if (retval != null) {
            return JavaCompat.CastReference<TCOSBASE>(retval);
        }
        if (JavaCompat.CollectionContains(this.clonedValues, @base)) {
            return @base;
        }
        retval = CloneCOSBaseForNewDocument(@base);
        this.clonedVersion[@base] = retval;
        this.clonedValues.Add(retval);
        return JavaCompat.CastReference<TCOSBASE>(retval);
    }

    COSBase CloneCOSBaseForNewDocument(COSBase @base) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (@base is COSObject) {
            var actual = ((COSObject)@base).GetObject();
            if (actual == null) {
                ((COSObject)@base).CheckNotOverLimit();
            }
            var clone = CloneForNewDocument(actual);
            if (clone is COSArray clonedArray && ContainsArray(clonedArray)) {
                // It was an object of its own, so others may refer to it as well. Writing it out
                // for each of them could double the size at every level of such arrays.
                clonedArray.IsDirect = false;
            }
            return clone;
        }
        if (@base is COSArray) {
            return CloneCOSArray((COSArray)@base);
        }
        if (@base is COSStream) {
            return CloneCOSStream((COSStream)@base);
        }
        if (@base is COSDictionary) {
            return CloneCOSDictionary((COSDictionary)@base);
        }
        return @base;
    }

    static bool ContainsArray(COSArray array) {
        for (int i = 0; i < array.Count; i++) {
            if (array.Get(i) is COSArray) {
                return true;
            }
        }
        return false;
    }

    COSArray CloneCOSArray(COSArray array) {
        var newArray = new COSArray();
        // First, because an array can contain itself further down.
        this.clonedVersion[array] = newArray;
        for (int i = 0; i < array.Count; i++) {
            var value = array.Get(i);
            if (HasSelfReference(array, value)) {
                newArray.Add(newArray);
            } else {
                newArray.Add(CloneForNewDocument(value));
            }
        }
        return newArray;
    }

    COSStream CloneCOSStream(COSStream stream) {
        stream.CheckCanBeCopied();
        var newStream = this.destination.Document.CreateCOSStream();
        using (var output = newStream.CreateRawOutputStream())
        using (var input = stream.CreateRawInputStream()) {
            IOUtils.Copy(input, output);
        }
        this.clonedVersion[stream] = newStream;
        foreach (var entry in stream.Items) {
            var value = entry.Value;
            if (HasSelfReference(stream, value)) {
                newStream.SetItem(entry.Key, newStream);
            } else {
                newStream.SetItem(entry.Key, CloneForNewDocument(value));
            }
        }
        return newStream;
    }

    COSDictionary CloneCOSDictionary(COSDictionary dictionary) {
        var newDictionary = new COSDictionary();
        this.clonedVersion[dictionary] = newDictionary;
        foreach (var entry in dictionary.Items) {
            var value = entry.Value;
            if (HasSelfReference(dictionary, value)) {
                newDictionary.SetItem(entry.Key, newDictionary);
            } else {
                newDictionary.SetItem(entry.Key, CloneForNewDocument(value));
            }
        }
        return newDictionary;
    }

    internal virtual void CloneMerge(ICOSObjectable @base, ICOSObjectable target) {
        if (@base == null || @base == target) {
            return;
        }
        CloneMergeCOSBase(@base.COSObject, target.COSObject);
    }

    void CloneMergeCOSBase(COSBase source, COSBase target) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        COSBase sourceBase = source is COSObject ? ((COSObject)source).GetObject() : source;
        if (sourceBase == null) {
            (source as COSObject)?.CheckNotOverLimit();
        }
        COSBase targetBase = target is COSObject ? ((COSObject)target).GetObject() : target;
        if (sourceBase is COSArray && targetBase is COSArray) {
            var array = (COSArray)sourceBase;
            var targetBaseArray = (COSArray)targetBase;
            for (int i = 0; i < array.Count; i++) {
                targetBaseArray.Add(CloneForNewDocument(array.Get(i)));
            }
        } else {
            if (sourceBase is COSDictionary && targetBase is COSDictionary) {
                var sourceDict = (COSDictionary)sourceBase;
                var targetDict = (COSDictionary)targetBase;
                foreach (var entry in sourceDict.Items) {
                    var key = entry.Key;
                    var value = entry.Value;
                    if (targetDict.GetItem(key) != null) {
                        CloneMerge(value, targetDict.GetItem(key));
                    } else {
                        targetDict.SetItem(key, CloneForNewDocument(value));
                    }
                }
            }
        }
    }

    bool HasSelfReference(COSBase parent, COSBase value) {
        if (value is COSObject) {
            var actual = ((COSObject)value).GetObject();
            if (actual == parent) {
                var cosObj = (COSObject)value;
                LOG.LogWarning(
                    "{Name} object has a reference to itself: {Key}",
                    ((object)parent).GetType().Name,
                    cosObj.Key
                );
                return true;
            }
        }
        return false;
    }
}
