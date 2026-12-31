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

    /// <summary> An interpolated floating point lut
    /// 
    /// </summary>
    /// <version> 	1.0
    /// </version>
    /// <author> 	Bruce A.Kern
    /// </author>
    internal class LookUpTableFPInterp : LookUpTableFP
    {

        /// <summary> Create an abbreviated string representation of a 16 bit lut.</summary>
        /// <returns> the lut as a String
        /// </returns>
        public override string ToString()
        {
            var rep = new System.Text.StringBuilder("[LookUpTable32 ").Append(
                $" nentries= {maxInput + 1L}");
            return rep.Append("]").ToString();
        }

        private readonly double dfRatio; // Ratio of LUT input points to curve values

        /// <summary> Construct the lut from the curve data</summary>
        /// <oaram>   curve the data </oaram>
        /// <oaram>   maxInput the largest index </oaram>
        public LookUpTableFPInterp(Tags_ICCCurveType curve, int maxInput) : base(curve, maxInput)
        {
            dfRatio = (curve.nEntries - 1) / (double)maxInput;
        }

        protected override float Compute(int index)
        {
            var dfTargetIndex = index * dfRatio; // Target index into interpolation table
            var dfLowIndex = Math.Floor(dfTargetIndex);
            var dwLowIndex = (int)dfLowIndex;
            var dwHighIndex = (int)Math.Ceiling(dfTargetIndex);
            var dfLow = Tags_ICCCurveType.CurveToDouble(curve.entry(dwLowIndex));
            if (dwLowIndex == dwHighIndex)
            {
                return (float)dfLow;
            }
            var dfHigh = Tags_ICCCurveType.CurveToDouble(curve.entry(dwHighIndex));
            return (float)(dfLow + (dfHigh - dfLow) * (dfTargetIndex - dfLowIndex));
        }
    }
}