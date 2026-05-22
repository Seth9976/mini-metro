using System;
using System.Globalization;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 16-bit unsigned integer objects to and from other representations.</summary>
	// Token: 0x02000319 RID: 793
	public class UInt16Converter : BaseNumberConverter
	{
		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x060013BE RID: 5054 RVA: 0x0004CAA5 File Offset: 0x0004ACA5
		internal override Type TargetType
		{
			get
			{
				return typeof(ushort);
			}
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x0004CAB1 File Offset: 0x0004ACB1
		internal override object FromString(string value, int radix)
		{
			return Convert.ToUInt16(value, radix);
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x0004CABF File Offset: 0x0004ACBF
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return ushort.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x0004CAD0 File Offset: 0x0004ACD0
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((ushort)value).ToString("G", formatInfo);
		}
	}
}
