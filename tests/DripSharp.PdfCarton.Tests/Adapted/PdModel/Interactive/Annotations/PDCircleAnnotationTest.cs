// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDCircleAnnotationTest {
    internal virtual void CreateDefaultCircleAnnotation() {
        PDAnnotation annotation = new PDAnnotationCircle();
        JavaAssertions.Equal(COSName.Annot, annotation.COSObject.GetItem(COSName.Type), null);
        JavaAssertions.Equal(
            PDAnnotationCircle.SubType,
            annotation.COSObject.GetNameAsString(COSName.Subtype),
            null
        );
    }

    [Xunit.Fact]
    public void __Upstream_0827200484_506479fc8b523d9e() {
        try {
            CreateDefaultCircleAnnotation();
        } finally { }
    }
}
