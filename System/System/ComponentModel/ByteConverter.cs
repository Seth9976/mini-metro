using System;
using System.Globalization;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 8-bit unsigned integer objects to and from various other representations.</summary>
	// Token: 0x020002A9 RID: 681
	public class ByteConverter : BaseNumberConverter
	{
		// Token: 0x17000399 RID: 921
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x00044436 File Offset: 0x00042636
		internal override Type TargetType
		{
			get
			{
				return typeof(byte);
			}
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x00044442 File Offset: 0x00042642
		internal override object FromString(string value, int radix)
		{
			return Convert.ToByte(value, radix);
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x00044450 File Offset: 0x00042650
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return byte.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x00044460 File Offset: 0x00042660
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((byte)value).ToString("G", formatInfo);
		}
	}
}
