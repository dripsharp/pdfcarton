// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/AccessPermission.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.PdModel.Encryption;

public class AccessPermission {
    const int DEFAULT_PERMISSIONS = ~3;

    const int PRINT_BIT = 3;

    const int MODIFICATION_BIT = 4;

    const int EXTRACT_BIT = 5;

    const int MODIFY_ANNOTATIONS_BIT = 6;

    const int FILL_IN_FORM_BIT = 9;

    const int EXTRACT_FOR_ACCESSIBILITY_BIT = 10;

    const int ASSEMBLE_DOCUMENT_BIT = 11;

    const int FAITHFUL_PRINT_BIT = 12;

    int bytes = default;

    bool readOnly = false;

    public AccessPermission() {
        this.bytes = DEFAULT_PERMISSIONS;
    }

    public AccessPermission(byte[] b) {
        this.bytes = 0;
        this.bytes |= (int)b[0];
        this.bytes <<= 8;
        this.bytes |= (int)b[1];
        this.bytes <<= 8;
        this.bytes |= (int)b[2];
        this.bytes <<= 8;
        this.bytes |= (int)b[3];
    }

    public AccessPermission(int permissions) {
        this.bytes = permissions;
    }

    bool IsPermissionBitOn(int bit) {
        return (this.bytes & (1 << (bit - 1))) != 0;
    }

    bool SetPermissionBit(int bit, bool value) {
        var permissions = this.bytes;
        if (value) {
            permissions = permissions | (1 << (bit - 1));
        } else {
            permissions = permissions & ~(1 << (bit - 1));
        }
        this.bytes = permissions;
        return (this.bytes & (1 << (bit - 1))) != 0;
    }

    public virtual bool IsOwnerPermission => CanAssembleDocument
        && CanExtractContent
        && CanExtractForAccessibility
        && CanFillInForm
        && CanModify
        && CanModifyAnnotations
        && CanPrint
        && CanPrintFaithful;

    public static AccessPermission OwnerAccessPermission {
        get {
            var ret = new AccessPermission();
            ret.CanAssembleDocument = true;
            ret.CanExtractContent = true;
            ret.CanExtractForAccessibility = true;
            ret.CanFillInForm = true;
            ret.CanModify = true;
            ret.CanModifyAnnotations = true;
            ret.CanPrint = true;
            ret.CanPrintFaithful = true;
            return ret;
        }
    }

    public virtual int GetPermissionBytesForPublicKey() {
        SetPermissionBit(1, true);
        SetPermissionBit(7, false);
        SetPermissionBit(8, false);
        for (int i = 13; i <= 32; i++) {
            SetPermissionBit(i, false);
        }
        return this.bytes;
    }

    public virtual int PermissionBytes => this.bytes;

    public virtual bool CanPrint {
        get => IsPermissionBitOn(PRINT_BIT);
        set {
            if (!this.readOnly) {
                SetPermissionBit(PRINT_BIT, value);
            }
        }
    }

    public virtual bool CanModify {
        get => IsPermissionBitOn(MODIFICATION_BIT);
        set {
            if (!this.readOnly) {
                SetPermissionBit(MODIFICATION_BIT, value);
            }
        }
    }

    public virtual bool CanExtractContent {
        get => IsPermissionBitOn(EXTRACT_BIT);
        set {
            if (!this.readOnly) {
                SetPermissionBit(EXTRACT_BIT, value);
            }
        }
    }

    public virtual bool CanModifyAnnotations {
        get => IsPermissionBitOn(MODIFY_ANNOTATIONS_BIT);
        set {
            if (!this.readOnly) {
                SetPermissionBit(MODIFY_ANNOTATIONS_BIT, value);
            }
        }
    }

    public virtual bool CanFillInForm {
        get => IsPermissionBitOn(FILL_IN_FORM_BIT);
        set {
            if (!this.readOnly) {
                SetPermissionBit(FILL_IN_FORM_BIT, value);
            }
        }
    }

    public virtual bool CanExtractForAccessibility {
        get => IsPermissionBitOn(EXTRACT_FOR_ACCESSIBILITY_BIT);
        set {
            if (!this.readOnly) {
                SetPermissionBit(EXTRACT_FOR_ACCESSIBILITY_BIT, value);
            }
        }
    }

    public virtual bool CanAssembleDocument {
        get => IsPermissionBitOn(ASSEMBLE_DOCUMENT_BIT);
        set {
            if (!this.readOnly) {
                SetPermissionBit(ASSEMBLE_DOCUMENT_BIT, value);
            }
        }
    }

    public virtual bool CanPrintFaithful {
        get => IsPermissionBitOn(FAITHFUL_PRINT_BIT);
        set {
            if (!this.readOnly) {
                SetPermissionBit(FAITHFUL_PRINT_BIT, value);
            }
        }
    }

    public virtual void SetReadOnly() {
        this.readOnly = true;
    }

    public virtual bool IsReadOnly => this.readOnly;

    protected internal virtual bool HasAnyRevision3PermissionSet {
        get {
            if (CanFillInForm) {
                return true;
            }
            if (CanExtractForAccessibility) {
                return true;
            }
            if (CanAssembleDocument) {
                return true;
            }
            return CanPrintFaithful;
        }
    }
}
