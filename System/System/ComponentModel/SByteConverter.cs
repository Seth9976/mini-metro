using System;
using System.Globalization;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 8-bit unsigned integer objects to and from a string.</summary>
	// Token: 0x0200030C RID: 780
	public class SByteConverter : BaseNumberConverter
	{
		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001378 RID: 4984 RVA: 0x0004C2E4 File Offset: 0x0004A4E4
		internal override Type TargetType
		{
			get
			{
				return typeof(sbyte);
			}
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x0004C2F0 File Offset: 0x0004A4F0
		internal override object FromString(string value, int radix)
		{
			return Convert.ToSByte(value, radix);
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x0004C2FE File Offset: 0x0004A4FE
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return sbyte.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0004C310 File Offset: 0x0004A510
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((sbyte)value).ToString("G", formatInfo);
		}
	}
}
