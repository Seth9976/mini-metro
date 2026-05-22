using System;
using System.Globalization;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert single-precision, floating point number objects to and from various other representations.</summary>
	// Token: 0x0200030E RID: 782
	public class SingleConverter : BaseNumberConverter
	{
		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06001382 RID: 4994 RVA: 0x0000297A File Offset: 0x00000B7A
		internal override bool AllowHex
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x0004C3A3 File Offset: 0x0004A5A3
		internal override Type TargetType
		{
			get
			{
				return typeof(float);
			}
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x0004C3AF File Offset: 0x0004A5AF
		internal override object FromString(string value, int radix)
		{
			return Convert.ToSingle(value, CultureInfo.CurrentCulture);
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x0004C3C1 File Offset: 0x0004A5C1
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return float.Parse(value, NumberStyles.Float, formatInfo);
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x0004C3D4 File Offset: 0x0004A5D4
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((float)value).ToString("R", formatInfo);
		}
	}
}
