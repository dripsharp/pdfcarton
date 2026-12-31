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

    /// <summary> A text based ICC tag
    /// 
    /// </summary>
    /// <version> 	1.0
    /// </version>
    /// <author> 	Bruce A. Kern
    /// </author>
    internal class ICCTextDescriptionType : ICCTag
    {

        /// <summary>Tag fields </summary>
        public new int type;
        /// <summary>Tag fields </summary>
        public int reserved;
        /// <summary>Tag fields </summary>
        public int size;
        /// <summary>Where the text is in the data. It is not copied: many tags can share the same one. </summary>
        private readonly int text;

        /// <summary> Construct this tag from its constituent parts</summary>
        /// <param name="signature">tag id</param>
        /// <param name="data">array of bytes</param>
        /// <param name="offset">to data in the data array</param>
        /// <param name="length">of data in the data array</param>
        protected internal ICCTextDescriptionType(int signature, byte[] data, int offset, int length) : base(signature, data, offset, length)
        {

            type = ICCProfile.GetInt(data, offset);
            offset += ICCProfile.int_size;

            reserved = ICCProfile.GetInt(data, offset);
            offset += ICCProfile.int_size;

            size = ICCProfile.GetInt(data, offset);
            offset += ICCProfile.int_size;

            if (size < 1)
                throw new System.IO.IOException($"ICC text states a size of {size}.");
            ICCProfile.CheckCount(data, offset, size - 1, 1);
            text = offset;
        }

        /// <summary>Return the string rep of this tag. </summary>
        public override string ToString()
        {
            return $"[{base.ToString()} \"{System.Text.Encoding.UTF8.GetString(data, text, size - 1)}\"]";
        }
    }
}