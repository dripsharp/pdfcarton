// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class DefaultGsubWorkerTest {
    [Fact(DisplayName = "Transformation result is actually a read-only version of the argument")]
    public void ApplyTransforms() {
        var sut = new DefaultGsubWorker();
        var originalGlyphIds = JavaCompat.AsList(1, 2, 3, 4, 5);
        var pseudoTransformedIds = sut.ApplyTransforms(originalGlyphIds);
        Action modification = pseudoTransformedIds.Clear;
        JavaAssertions.Equal(originalGlyphIds, pseudoTransformedIds, null);
        JavaAssertions.Throws<NotSupportedException>(modification, null);
    }
}
