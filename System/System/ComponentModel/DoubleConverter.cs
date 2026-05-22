using System;
using System.Globalization;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert double-precision, floating point number objects to and from various other representations.</summary>
	// Token: 0x020002C6 RID: 710
	public class DoubleConverter : BaseNumberConverter
	{
		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06001115 RID: 4373 RVA: 0x0000297A File Offset: 0x00000B7A
		internal override bool AllowHex
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x00046C4D File Offset: 0x00044E4D
		internal override Type TargetType
		{
			get
			{
				return typeof(double);
			}
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x00046C59 File Offset: 0x00044E59
		internal override object FromString(string value, int radix)
		{
			return Convert.ToDouble(value, CultureInfo.CurrentCulture);
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x00046C6B File Offset: 0x00044E6B
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return double.Parse(value, NumberStyles.Float, formatInfo);
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x00046C80 File Offset: 0x00044E80
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((double)value).ToString("R", formatInfo);
		}
	}
}
