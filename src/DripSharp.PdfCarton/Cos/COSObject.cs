// Mechanically translated from: org/apache/pdfbox/cos/COSObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Cos;

public class COSObject : COSBase, ICOSUpdateInfo {
    COSBase baseObject = null;

    ICOSParser parser = null;

    bool isDereferenced;

    readonly COSUpdateState updateState = null;

    static readonly ILogger LOG = PdfCartonLogger.For(typeof(COSObject));

    public COSObject(COSBase @object) {
        this.isDereferenced = false;

        this.updateState = new COSUpdateState(this);
        this.baseObject = @object;
        this.isDereferenced = true;
    }

    public COSObject(COSBase @object, COSObjectKey objectKey) : this(objectKey, (ICOSParser)null) {
        this.baseObject = @object;
        this.isDereferenced = true;
    }

    public COSObject(COSBase @object, ICOSParser parser) {
        this.isDereferenced = false;

        this.updateState = new COSUpdateState(this);
        this.baseObject = @object;
        this.isDereferenced = @object != null;
        this.parser = parser;
    }

    public COSObject(COSObjectKey key, ICOSParser parser) {
        this.isDereferenced = false;

        this.updateState = new COSUpdateState(this);
        this.parser = parser;
        Key = key;
    }

    public virtual bool IsObjectNull => this.baseObject == null;

    public virtual COSBase GetObject() {
        if (!this.isDereferenced && this.parser != null) {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            try {
                this.isDereferenced = true;
                this.baseObject = this.parser.DereferenceCOSObject(this);
                UpdateState.DereferenceChild(this.baseObject);
            } catch (IOException e) {
                LOG.LogError(e, "Can't dereference {Value}", this);
            } finally {
                this.parser = null;
            }
        }
        return this.baseObject;
    }

    public void SetToNull() {
        if (this.baseObject != null) {
            UpdateState.Update();
        }
        this.baseObject = COSNull.Null;
        this.parser = null;
    }

    public override string ToString() {
        return $"COSObject{{{Key}}}";
    }

    public virtual long ObjectNumber => Key != null ? Key.Number : 0;

    public virtual int GenerationNumber => Key != null ? Key.Generation : 0;

    public override void Accept(ICOSVisitor visitor) {
        visitor.VisitFromObject(this);
    }

    public virtual bool IsDereferenced => this.isDereferenced;

    public virtual COSUpdateState UpdateState => this.updateState;

    public virtual bool IsNeedToBeUpdated {
        get => UpdateState.IsUpdated;
        set => UpdateState.Update(value);
    }

    public virtual COSIncrement ToIncrement() {
        return UpdateState.ToIncrement();
    }
}
