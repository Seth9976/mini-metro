using System;
using System.Globalization;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 64-bit signed integer objects to and from various other representations.</summary>
	// Token: 0x020002E4 RID: 740
	public class Int64Converter : BaseNumberConverter
	{
		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x000478A9 File Offset: 0x00045AA9
		internal override Type TargetType
		{
			get
			{
				return typeof(long);
			}
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x000478B5 File Offset: 0x00045AB5
		internal override object FromString(string value, int radix)
		{
			return Convert.ToInt64(value, radix);
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x000478C3 File Offset: 0x00045AC3
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return long.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x000478D4 File Offset: 0x00045AD4
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((long)value).ToString("G", formatInfo);
		}
	}
}
