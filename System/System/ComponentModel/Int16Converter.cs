using System;
using System.Globalization;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 16-bit signed integer objects to and from other representations.</summary>
	// Token: 0x020002E2 RID: 738
	public class Int16Converter : BaseNumberConverter
	{
		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x060011CD RID: 4557 RVA: 0x00047813 File Offset: 0x00045A13
		internal override Type TargetType
		{
			get
			{
				return typeof(short);
			}
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x0004781F File Offset: 0x00045A1F
		internal override object FromString(string value, int radix)
		{
			return Convert.ToInt16(value, radix);
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x0004782D File Offset: 0x00045A2D
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return short.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060011D0 RID: 4560 RVA: 0x0004783C File Offset: 0x00045A3C
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((short)value).ToString("G", formatInfo);
		}
	}
}
