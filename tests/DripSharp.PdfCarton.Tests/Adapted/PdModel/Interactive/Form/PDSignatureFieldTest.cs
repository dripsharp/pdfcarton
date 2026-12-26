// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDSignatureFieldTest {
    PDDocument document = null;

    PDAcroForm acroForm = null;

    internal virtual void SetUp() {
        this.document = new PDDocument();
        this.acroForm = new PDAcroForm(this.document);
    }

    internal virtual void CreateDefaultSignatureField() {
        var sigField = new PDSignatureField(this.acroForm);
        sigField.PartialName = "SignatureField";
        JavaAssertions.Equal(
            sigField.FieldType,
            sigField.COSObject.GetNameAsString(COSName.Ft),
            null
        );
        JavaAssertions.Equal("Sig", sigField.FieldType, null);
        JavaAssertions.Equal(COSName.Annot, sigField.COSObject.GetItem(COSName.Type), null);
        JavaAssertions.Equal(
            PDAnnotationWidget.SubType,
            sigField.COSObject.GetNameAsString(COSName.Subtype),
            null
        );
        IList<PDField> fields = new List<PDField>();
        fields.Add(sigField);
        this.acroForm.Fields = fields;
        JavaAssertions.NotNull(this.acroForm.GetField("SignatureField"), null);
    }

    internal virtual void SetValueForAbstractedSignatureField() {
        var sigField = new PDSignatureField(this.acroForm);
        sigField.PartialName = "SignatureField";
        JavaAssertions.Throws<NotSupportedException>(
            () => {
                sigField.SetValue("Can't set value using String");
            },
            null
        );
    }

    internal virtual void TestGetContents() {
        var signature = new PDSignature();
        signature.ByteRange = new int[] { 0, 10, 30, 10 };
        var by = JavaCompat.StringGetBytes(
            "AAAAAAAAAA<313233343536373839>BBBBBBBBBB",
            JavaStandardCharsets.ISO88591
        );
        JavaAssertions.Equal(
            "123456789",
            JavaCompat.NewString(signature.GetContents(by), Encoding.UTF8),
            null
        );
        JavaAssertions.Equal(
            "123456789",
            JavaCompat.NewString(
                signature.GetContents(JavaCompat.NewMemoryStream(by)),
                Encoding.UTF8
            ),
            null
        );
    }

    [Xunit.Fact]
    public void __Upstream_1380863015_3aa10957eec38a19() {
        SetUp();
        try {
            CreateDefaultSignatureField();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3823494141_d152ac57efbdbe62() {
        SetUp();
        try {
            SetValueForAbstractedSignatureField();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2998586526_aa13422f0b91c9c0() {
        SetUp();
        try {
            TestGetContents();
        } finally { }
    }
}
