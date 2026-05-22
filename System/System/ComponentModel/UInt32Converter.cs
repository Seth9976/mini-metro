using System;
using System.Globalization;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 32-bit unsigned integer objects to and from various other representations.</summary>
	// Token: 0x0200031A RID: 794
	public class UInt32Converter : BaseNumberConverter
	{
		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x0004CAF1 File Offset: 0x0004ACF1
		internal override Type TargetType
		{
			get
			{
				return typeof(uint);
			}
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x0004CAFD File Offset: 0x0004ACFD
		internal override object FromString(string value, int radix)
		{
			return Convert.ToUInt32(value, radix);
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x0004CB0B File Offset: 0x0004AD0B
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return uint.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x0004CB1C File Offset: 0x0004AD1C
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((uint)value).ToString("G", formatInfo);
		}
	}
}
