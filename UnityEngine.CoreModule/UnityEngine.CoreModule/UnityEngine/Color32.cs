using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000D8 RID: 216
	[UsedByNativeCode]
	[DefaultMember("Item")]
	[StructLayout(2)]
	public struct Color32 : IFormattable
	{
		// Token: 0x06000448 RID: 1096 RVA: 0x00009EBB File Offset: 0x000080BB
		public Color32(byte r, byte g, byte b, byte a)
		{
			this.rgba = 0;
			this.r = r;
			this.g = g;
			this.b = b;
			this.a = a;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00009EE4 File Offset: 0x000080E4
		public static implicit operator Color32(Color c)
		{
			return new Color32((byte)Mathf.Round(Mathf.Clamp01(c.r) * 255f), (byte)Mathf.Round(Mathf.Clamp01(c.g) * 255f), (byte)Mathf.Round(Mathf.Clamp01(c.b) * 255f), (byte)Mathf.Round(Mathf.Clamp01(c.a) * 255f));
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00009F58 File Offset: 0x00008158
		public static implicit operator Color(Color32 c)
		{
			return new Color((float)c.r / 255f, (float)c.g / 255f, (float)c.b / 255f, (float)c.a / 255f);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00009FA4 File Offset: 0x000081A4
		public static Color32 Lerp(Color32 a, Color32 b, float t)
		{
			t = Mathf.Clamp01(t);
			return new Color32((byte)((float)a.r + (float)(b.r - a.r) * t), (byte)((float)a.g + (float)(b.g - a.g) * t), (byte)((float)a.b + (float)(b.b - a.b) * t), (byte)((float)a.a + (float)(b.a - a.a) * t));
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0000A028 File Offset: 0x00008228
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0000A044 File Offset: 0x00008244
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = formatProvider == null;
			if (flag)
			{
				formatProvider = CultureInfo.InvariantCulture.NumberFormat;
			}
			return UnityString.Format("RGBA({0}, {1}, {2}, {3})", new object[]
			{
				this.r.ToString(format, formatProvider),
				this.g.ToString(format, formatProvider),
				this.b.ToString(format, formatProvider),
				this.a.ToString(format, formatProvider)
			});
		}

		// Token: 0x04000422 RID: 1058
		[Ignore(DoesNotContributeToSize = true)]
		[FieldOffset(0)]
		private int rgba;

		// Token: 0x04000423 RID: 1059
		[FieldOffset(0)]
		public byte r;

		// Token: 0x04000424 RID: 1060
		[FieldOffset(1)]
		public byte g;

		// Token: 0x04000425 RID: 1061
		[FieldOffset(2)]
		public byte b;

		// Token: 0x04000426 RID: 1062
		[FieldOffset(3)]
		public byte a;
	}
}
