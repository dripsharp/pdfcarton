#nullable disable
#pragma warning disable
/// <summary>**************************************************************************
/// 
/// 
/// Copyright Eastman Kodak Company, 343 State Street, Rochester, NY 14650
/// $Date $
/// ***************************************************************************
/// </summary>

using Tags_ICCCurveType = CoreJ2K.Icc.Tags.ICCCurveType;

namespace CoreJ2K.Icc.Lut
{

    /// <summary> Toplevel class for a float [] lut.
    /// 
    /// </summary>
    /// <version> 	1.0
    /// </version>
    /// <author> 	Bruce A. Kern
    /// </author>
    internal abstract class LookUpTableFP : LookUpTable
    {

        /// <summary>The lut values, or null if each is computed when it is used. </summary>
        private float[]? lut;

        /// <summary>The largest index. </summary>
        protected readonly int maxInput;

        /// <summary> Factory method for getting a lut from a given curve.</summary>
        /// <param name="curve"> the data
        /// </param>
        /// <param name="maxInput">the largest index
        /// </param>
        /// <param name="keepValues">whether to compute all values now and keep them
        /// </param>
        /// <returns> the lookup table
        /// </returns>

        public static LookUpTableFP createInstance(Tags_ICCCurveType curve, int maxInput, bool keepValues)
        {

            LookUpTableFP table = curve.nEntries == 1
                ? new LookUpTableFPGamma(curve, maxInput)
                : new LookUpTableFPInterp(curve, maxInput);
            if (keepValues)
            {
                var values = new float[maxInput + 1];
                for (var i = 0; i < values.Length; i++)
                {
                    values[i] = table.Compute(i);
                }
                table.lut = values;
            }
            return table;
        }

        /// <summary> Construct an empty lut</summary>
        /// <param name="maxInput">the largest index
        /// </param>
        protected internal LookUpTableFP(Tags_ICCCurveType curve, int maxInput) : base(curve, 0)
        {
            this.maxInput = maxInput;
        }

        /// <summary> Computes the value for an index between 0 and maxInput</summary>
        protected abstract float Compute(int index);

        /// <summary> lut accessor</summary>
        /// <param name="index">of the element
        /// </param>
        /// <returns> the lut [index]
        /// </returns>
        public float this[int index] => lut != null ? lut[index] : Compute(index);
    }
}