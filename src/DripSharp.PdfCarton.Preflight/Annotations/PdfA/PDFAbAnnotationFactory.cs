// Mechanically translated from: org/apache/pdfbox/preflight/annotation/pdfa/PDFAbAnnotationFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;

namespace DripSharp.PdfCarton.Preflight.Annotations.PdfA;

public class PDFAbAnnotationFactory : AnnotationValidatorFactory {
    protected internal override void InitializeClasses() {
        this.ValidatorClasses[PDAnnotationText.SubType] = typeof(TextAnnotationValidator);
        this.ValidatorClasses[PDAnnotationLink.SubType] = typeof(LinkAnnotationValidator);
        this.ValidatorClasses[PDAnnotationFreeText.SubType] = typeof(FreeTextAnnotationValidator);
        this.ValidatorClasses[PDAnnotationLine.SubType] = typeof(LineAnnotationValidator);
        this.ValidatorClasses[PDAnnotationSquare.SubType] = typeof(SquareAnnotationValidator);
        this.ValidatorClasses[PDAnnotationCircle.SubType] = typeof(CircleAnnotationValidator);
        this.ValidatorClasses[PDAnnotationHighlight.SubType] = typeof(HighlightAnnotationValidator);
        this.ValidatorClasses[PDAnnotationUnderline.SubType] = typeof(UnderlineAnnotationValidator);
        this.ValidatorClasses[PDAnnotationStrikeout.SubType] = typeof(StrikeoutAnnotationValidator);
        this.ValidatorClasses[PDAnnotationSquiggly.SubType] = typeof(SquigglyAnnotationValidator);
        this.ValidatorClasses[PDAnnotationRubberStamp.SubType] = typeof(RubberStampAnnotationValidator);
        this.ValidatorClasses[PDAnnotationInk.SubType] = typeof(InkAnnotationValidator);
        this.ValidatorClasses[PDAnnotationPopup.SubType] = typeof(PopupAnnotationValidator);
        this.ValidatorClasses[PDAnnotationWidget.SubType] = typeof(WidgetAnnotationValidator);
        this.ValidatorClasses[PreflightConstants.AnnotDictionaryValueSubtypePrintermark] =
            typeof(PrintMarkAnnotationValidator);
        this.ValidatorClasses[PreflightConstants.AnnotDictionaryValueSubtypeTrapnet] =
            typeof(TrapNetAnnotationValidator);
    }
}
