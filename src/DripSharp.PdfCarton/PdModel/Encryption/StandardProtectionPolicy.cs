// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/StandardProtectionPolicy.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.PdModel.Encryption;

public sealed class StandardProtectionPolicy : ProtectionPolicy {
    AccessPermission permissions = null;

    string ownerPassword;

    string userPassword;

    public StandardProtectionPolicy(
        string ownerPassword,
        string userPassword,
        AccessPermission permissions
    ) {
        this.ownerPassword = "";
        this.userPassword = "";

        this.ownerPassword = ownerPassword;
        this.userPassword = userPassword;
        this.permissions = permissions;
    }

    public AccessPermission Permissions {
        get => this.permissions;
        set => this.permissions = value;
    }

    public string OwnerPassword {
        get => this.ownerPassword;
        set => this.ownerPassword = value;
    }

    public string UserPassword {
        get => this.userPassword;
        set => this.userPassword = value;
    }
}
