using System;
using System.Globalization;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 64-bit unsigned integer objects to and from other representations.</summary>
	// Token: 0x0200031B RID: 795
	public class UInt64Converter : BaseNumberConverter
	{
		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x060013C8 RID: 5064 RVA: 0x0004CB3D File Offset: 0x0004AD3D
		internal override Type TargetType
		{
			get
			{
				return typeof(ulong);
			}
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x0004CB49 File Offset: 0x0004AD49
		internal override object FromString(string value, int radix)
		{
			return Convert.ToUInt64(value, radix);
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x0004CB57 File Offset: 0x0004AD57
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return ulong.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x0004CB68 File Offset: 0x0004AD68
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((ulong)value).ToString("G", formatInfo);
		}
	}
}
