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
using Tags_ICCCurveType = CoreJ2K.Icc.Tags.ICCCurveType;

namespace CoreJ2K.Icc.Lut
{

    /// <summary> Class Description
    /// 
    /// </summary>
    /// <version> 	1.0
    /// </version>
    /// <author> 	Bruce A. Kern
    /// </author>

    internal class LookUpTableFPGamma : LookUpTableFP
    {

        internal double dfE = -1;

        public LookUpTableFPGamma(Tags_ICCCurveType curve, int maxInput) : base(curve, maxInput)
        {

            // Gamma exponent for inverse transformation
            dfE = Tags_ICCCurveType.CurveGammaToDouble(curve.entry(0));
        }

        protected override float Compute(int index) => (float)Math.Pow((double)index / maxInput, dfE);

        /// <summary> Create an abbreviated string representation of a 16 bit lut.</summary>
        /// <returns> the lut as a String
        /// </returns>
        public override string ToString()
        {
            var rep = new System.Text.StringBuilder("[LookUpTableGamma ");
            //int row, col;
            rep.Append($"dfe= {dfE}");
            rep.Append($", nentries= {maxInput + 1L}");
            return rep.Append("]").ToString();
        }
    }
}