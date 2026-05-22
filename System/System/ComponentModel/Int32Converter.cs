using System;
using System.Globalization;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 32-bit signed integer objects to and from other representations.</summary>
	// Token: 0x020002E3 RID: 739
	public class Int32Converter : BaseNumberConverter
	{
		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x060011D2 RID: 4562 RVA: 0x0004785D File Offset: 0x00045A5D
		internal override Type TargetType
		{
			get
			{
				return typeof(int);
			}
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x00047869 File Offset: 0x00045A69
		internal override object FromString(string value, int radix)
		{
			return Convert.ToInt32(value, radix);
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x00047877 File Offset: 0x00045A77
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return int.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x00047888 File Offset: 0x00045A88
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((int)value).ToString("G", formatInfo);
		}
	}
}
