// Mechanically translated from: org/apache/pdfbox/filter/DecodeOptions.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Drawing;
using SkiaSharp;

namespace DripSharp.PdfCarton.Filters;

public class DecodeOptions {
    public static readonly DecodeOptions Default = new FinalDecodeOptions(true);

    SKRectI sourceRegion = default;

    int subsamplingX = 1;

    int subsamplingY = 1;

    int subsamplingOffsetX = 0;

    int subsamplingOffsetY = 0;

    bool filterSubsampled = false;

    public DecodeOptions() { }

    public DecodeOptions(SKRectI sourceRegion) {
        this.sourceRegion = sourceRegion;
    }

    public DecodeOptions(int x, int y, int width, int height)
        : this(DrawingHelpers.RectangleI(x, y, width, height)) { }

    public DecodeOptions(int subsampling) {
        this.subsamplingX = subsampling;
        this.subsamplingY = subsampling;
    }

    public virtual SKRectI SourceRegion {
        get => this.sourceRegion;
        set => this.sourceRegion = value;
    }

    public virtual int SubsamplingX {
        get => this.subsamplingX;
        set => this.subsamplingX = value;
    }

    public virtual int SubsamplingY {
        get => this.subsamplingY;
        set => this.subsamplingY = value;
    }

    public virtual int SubsamplingOffsetX {
        get => this.subsamplingOffsetX;
        set => this.subsamplingOffsetX = value;
    }

    public virtual int SubsamplingOffsetY {
        get => this.subsamplingOffsetY;
        set => this.subsamplingOffsetY = value;
    }

    public virtual bool IsFilterSubsampled {
        get => this.filterSubsampled;
        internal set => this.filterSubsampled = value;
    }

    internal class FinalDecodeOptions : DecodeOptions {
        internal FinalDecodeOptions(bool filterSubsampled) {
            base.IsFilterSubsampled = filterSubsampled;
        }

        public override SKRectI SourceRegion {
            set { throw new NotSupportedException("This instance may not be modified."); }
        }

        public override int SubsamplingX {
            set { throw new NotSupportedException("This instance may not be modified."); }
        }

        public override int SubsamplingY {
            set { throw new NotSupportedException("This instance may not be modified."); }
        }

        public override int SubsamplingOffsetX {
            set { throw new NotSupportedException("This instance may not be modified."); }
        }

        public override int SubsamplingOffsetY {
            set { throw new NotSupportedException("This instance may not be modified."); }
        }

        public override bool IsFilterSubsampled {
            get => base.IsFilterSubsampled;
            internal set { }
        }
    }
}
