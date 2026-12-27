// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class TestUtils {
    public static IList<string> GetStringsFromStream(PDField field) {
        var widget = field.Widgets[0];
        var parser = new PDFStreamParser(widget.GetNormalAppearanceStream());
        var tokens = parser.Parse();
        return JavaCompat.ToListValues(
            JavaCompat.Map(
                JavaCompat.Map(
                    JavaCompat.Map(
                        JavaCompat.StreamFilter(
                            JavaCompat.Stream(tokens),
                            (value0) => typeof(COSString).IsInstanceOfType(value0)
                        ),
                        (value0) => JavaCompat.ClassCast<COSString>(typeof(COSString), value0)
                    ),
                    (value0) => value0.String
                ),
                (value0) => JavaCompat.StringTrim(value0)
            )
        );
    }
}
