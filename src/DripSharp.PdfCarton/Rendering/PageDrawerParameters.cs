// Mechanically translated from: org/apache/pdfbox/rendering/PageDrawerParameters.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel;

namespace DripSharp.PdfCarton.Rendering;

public sealed class PageDrawerParameters {
    readonly PDFRenderer renderer = null;

    readonly PDPage page = null;

    readonly bool subsamplingAllowed = default;

    readonly RenderDestination destination = null;

    readonly RenderingHints renderingHints = null;

    readonly float imageDownscalingOptimizationThreshold = default;

    internal PageDrawerParameters(
        PDFRenderer renderer,
        PDPage page,
        bool subsamplingAllowed,
        RenderDestination destination,
        RenderingHints renderingHints,
        float imageDownscalingOptimizationThreshold
    ) {
        this.renderer = renderer;
        this.page = page;
        this.subsamplingAllowed = subsamplingAllowed;
        this.destination = destination;
        this.renderingHints = renderingHints;
        this.imageDownscalingOptimizationThreshold = imageDownscalingOptimizationThreshold;
    }

    public PDPage Page => this.page;

    internal PDFRenderer Renderer => this.renderer;

    public bool IsSubsamplingAllowed => this.subsamplingAllowed;

    public RenderDestination Destination => this.destination;

    public RenderingHints RenderingHints => this.renderingHints;

    public float ImageDownscalingOptimizationThreshold =>
        this.imageDownscalingOptimizationThreshold;
}
