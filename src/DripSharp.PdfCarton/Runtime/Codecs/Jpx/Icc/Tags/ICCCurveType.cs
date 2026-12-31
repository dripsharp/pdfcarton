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

namespace CoreJ2K.Icc.Tags
{

    /// <summary> The ICCCurve tag
    /// 
    /// </summary>
    /// <version> 	1.0
    /// </version>
    /// <author> 	Bruce A. Kern
    /// </author>
    internal class ICCCurveType : ICCTag
    {
        /// <summary>Tag fields </summary>
        public new int type;
        /// <summary>Tag fields </summary>
        public int reserved;
        /// <summary>Tag fields </summary>
        public int nEntries;
        /// <summary>
        /// Where the entries are in the data. They are not copied: many tags can share the same ones.
        /// </summary>
        private readonly int entries;

        /// <summary>Return the string rep of this tag. </summary>
        public override string ToString()
        {
            var rep = new System.Text.StringBuilder("[").Append(base.ToString()).Append(" nentries = ").Append(Convert.ToString(nEntries)).Append(
                $", length = {Convert.ToString(nEntries)} ... ");
            return rep.Append("]").ToString();
        }

        /// <summary>Normalization utility </summary>
        public static double CurveToDouble(int entry)
        {
            return entry / 65535.0;
        }

        /// <summary>Normalization utility </summary>
        public static short DoubleToCurve(double entry)
        {
            return (short)Math.Floor(entry * 65535.0 + 0.5);
        }

        /// <summary>Normalization utility </summary>
        public static double CurveGammaToDouble(int entry)
        {
            return entry / 256.0;
        }


        /// <summary> Construct this tag from its constituant parts</summary>
        /// <param name="signature">tag id
        /// </param>
        /// <param name="data">array of bytes
        /// </param>
        /// <param name="offset">to data in the data array
        /// </param>
        /// <param name="length">of data in the data array
        /// </param>
        protected internal ICCCurveType(int signature, byte[] data, int offset, int length) : base(signature, data, offset, offset + 2 * ICCProfile.int_size)
        {
            type = ICCProfile.GetInt(data, offset);
            reserved = ICCProfile.GetInt(data, offset + ICCProfile.int_size);
            nEntries = ICCProfile.GetInt(data, offset + 2 * ICCProfile.int_size);
            entries = offset + 3 * ICCProfile.int_size;
            ICCProfile.CheckCount(data, entries, nEntries, ICCProfile.short_size);
        }


        /// <summary>Accessor for curve entry at index. </summary>
        public int entry(int i)
        {
            if ((uint)i >= (uint)nEntries)
                throw new IndexOutOfRangeException();
            return ICCProfile.GetShort(data, entries + i * ICCProfile.short_size) & 0xFFFF;
        }
    }
}