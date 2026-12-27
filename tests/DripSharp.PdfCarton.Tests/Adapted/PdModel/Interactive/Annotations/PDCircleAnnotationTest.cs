// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDCircleAnnotationTest {
    [Fact]
    public void CreateDefaultCircleAnnotation() {
        PDAnnotation annotation = new PDAnnotationCircle();
        JavaAssertions.Equal(COSName.Annot, annotation.COSObject.GetItem(COSName.Type), null);
        JavaAssertions.Equal(
            PDAnnotationCircle.SubType,
            annotation.COSObject.GetNameAsString(COSName.Subtype),
            null
        );
    }
}
