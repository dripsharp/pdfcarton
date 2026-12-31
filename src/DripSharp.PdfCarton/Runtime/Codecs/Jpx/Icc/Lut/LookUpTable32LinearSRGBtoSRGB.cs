#nullable disable
#pragma warning disable
/// <summary>**************************************************************************
/// 
/// 
/// Copyright Eastman Kodak Company, 343 State Street, Rochester, NY 14650
/// $Date $
/// ***************************************************************************
/// </summary>
using System;

namespace CoreJ2K.Icc.Lut
{

    /// <summary> A Linear 32 bit SRGB to SRGB lut
    /// 
    /// </summary>
    /// <version> 	1.0
    /// </version>
    /// <author> 	Bruce A. Kern
    /// </author>
    internal class LookUpTable32LinearSRGBtoSRGB : LookUpTable32
    {
        private readonly int inMax;
        private readonly double normalize;
        private readonly int cutOff;
        private readonly double shadowSlope;
        private readonly double scaleAfterExp;
        private readonly double exponent;
        private readonly double reduceAfterExp;
        private readonly int shift;

        /// <summary> Factory method for creating the lut.</summary>
        /// <param name="wShadowCutoff">size of shadow region
        /// </param>
        /// <param name="dfShadowSlope">shadow region parameter
        /// </param>
        /// <param name="ksRGBLinearMaxValue">size of lut
        /// </param>
        /// <param name="ksRGB8ScaleAfterExp">post shadow region parameter
        /// </param>
        /// <param name="ksRGBExponent">post shadow region parameter
        /// </param>
        /// <param name="ksRGB8ReduceAfterEx">post shadow region parameter
        /// </param>
        /// <param name="keepValues">whether to compute all values now and keep them
        /// </param>
        /// <returns> the lut
        /// </returns>
        public static LookUpTable32LinearSRGBtoSRGB createInstance(int inMax, int outMax, double shadowCutoff, double shadowSlope, double scaleAfterExp, double exponent, double reduceAfterExp, bool keepValues)
        {
            return new LookUpTable32LinearSRGBtoSRGB(inMax, outMax, shadowCutoff, shadowSlope, scaleAfterExp, exponent, reduceAfterExp, keepValues);
        }

        /// <summary> Construct the lut</summary>
        /// <param name="wShadowCutoff">size of shadow region
        /// </param>
        /// <param name="dfShadowSlope">shadow region parameter
        /// </param>
        /// <param name="ksRGBLinearMaxValue">size of lut
        /// </param>
        /// <param name="ksRGB8ScaleAfterExp">post shadow region parameter
        /// </param>
        /// <param name="ksRGBExponent">post shadow region parameter
        /// </param>
        /// <param name="ksRGB8ReduceAfterExp">post shadow region parameter
        /// </param>
        /// <param name="keepValues">whether to compute all values now and keep them
        /// </param>
        protected internal LookUpTable32LinearSRGBtoSRGB(int inMax, int outMax, double shadowCutoff, double shadowSlope, double scaleAfterExp, double exponent, double reduceAfterExp, bool keepValues) : base(keepValues ? inMax + 1 : 0, outMax)
        {
            this.inMax = inMax;
            this.exponent = exponent;

            // Normalization factor for the index.
            normalize = 1.0 / inMax;

            // Generate the final linear-sRGB to non-linear sRGB LUT    

            // calculate where shadow portion of lut ends.
            cutOff = (int)Math.Floor(shadowCutoff * inMax);

            // Scale to account for output
            this.shadowSlope = shadowSlope * outMax;

            // Our output needs to be centered on zero so we shift it down.
            shift = (int)((outMax + 1L) / 2);

            // Scale values for output.
            this.scaleAfterExp = scaleAfterExp * outMax;
            this.reduceAfterExp = reduceAfterExp * outMax;

            for (var i = 0; i < lut.Length; i++)
            {
                lut[i] = Compute(i);
            }
        }

        private int Compute(int index) => (int)(index <= cutOff
            ? Math.Floor(shadowSlope * (index * normalize) + 0.5) - shift
            : Math.Floor(scaleAfterExp * Math.Pow(index * normalize, exponent) - reduceAfterExp + 0.5) - shift);

        /// <summary> The sRGB value for a linear value, which is rounded and clipped to the size of the lut</summary>
        public int Convert(double linear)
        {
            linear += 0.5;
            var index = linear >= inMax ? inMax : linear > 0 ? (int)linear : 0;
            return lut.Length > 0 ? lut[index] : Compute(index);
        }

        public override string ToString()
        {
            var rep = new System.Text.StringBuilder("[LookUpTable32LinearSRGBtoSRGB:");
            return rep.Append("]").ToString();
        }
    }
}