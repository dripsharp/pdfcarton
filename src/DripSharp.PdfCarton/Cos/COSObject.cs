// Mechanically translated from: org/apache/pdfbox/cos/COSObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Cos;

public class COSObject : COSBase, ICOSUpdateInfo {
    COSBase baseObject = null;

    ICOSParser parser = null;

    bool isDereferenced;

    // Set while the object is over a limit. It then has a value, but not one that can be read now.
    ReadFailure failure = null;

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
        if (!this.isDereferenced
            && this.parser != null
            && (this.failure == null || this.failure.MayBeOver)
        ) {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            bool isInterrupted = false;
            try {
                this.isDereferenced = true;
                this.failure = null;
                this.baseObject = this.parser.DereferenceCOSObject(this);
                this.parser = null;
                UpdateState.DereferenceChild(this.baseObject);
            } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
                LOG.LogError(e, "Can't dereference {Value}", this);
                var error = new ReadFailure(e);
                if (error.IsOverLimit) {
                    this.failure = error;
                    this.isDereferenced = false;
                }
            } catch (Exception e) when (NoteInterruption(e, out isInterrupted)) {
                // Never here. To catch and throw again takes stack for each object that needs the next
                // one, and what is thrown can be that there is hardly any left.
            } finally {
                if (isInterrupted) {
                    // The page ran out of time, or the process out of memory. It can be read later.
                    this.isDereferenced = this.parser == null;
                } else if (this.failure == null) {
                    this.parser = null;
                }
            }
        }
        return this.baseObject;
    }

    // Always false, so that the exception goes on.
    static bool NoteInterruption(Exception error, out bool isInterrupted) {
        isInterrupted = !ExceptionFilters.CanHandle(error);
        return false;
    }

    /// <summary>
    /// Throws if GetObject returns null only because the object is over a limit. For those who
    /// would lose it by taking it for null, such as a save.
    /// </summary>
    internal void CheckNotOverLimit() {
        if (this.failure != null) {
            throw this.failure.Again();
        }
    }

    public void SetToNull() {
        if (this.baseObject != null) {
            UpdateState.Update();
        }
        this.baseObject = COSNull.Null;
        this.parser = null;
        this.failure = null;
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
