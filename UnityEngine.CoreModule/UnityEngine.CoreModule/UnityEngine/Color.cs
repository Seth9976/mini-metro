using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000D7 RID: 215
	[DefaultMember("Item")]
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	[NativeHeader("Runtime/Math/Color.h")]
	[NativeClass("ColorRGBAf")]
	public struct Color : IEquatable<Color>, IFormattable
	{
		// Token: 0x06000429 RID: 1065 RVA: 0x000097D7 File Offset: 0x000079D7
		public Color(float r, float g, float b, float a)
		{
			this.r = r;
			this.g = g;
			this.b = b;
			this.a = a;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x000097F7 File Offset: 0x000079F7
		public Color(float r, float g, float b)
		{
			this.r = r;
			this.g = g;
			this.b = b;
			this.a = 1f;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000981C File Offset: 0x00007A1C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00009838 File Offset: 0x00007A38
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = string.IsNullOrEmpty(format);
			if (flag)
			{
				format = "F3";
			}
			bool flag2 = formatProvider == null;
			if (flag2)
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

		// Token: 0x0600042D RID: 1069 RVA: 0x000098C0 File Offset: 0x00007AC0
		public override int GetHashCode()
		{
			return this.GetHashCode();
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000098EC File Offset: 0x00007AEC
		public override bool Equals(object other)
		{
			bool flag = !(other is Color);
			return !flag && this.Equals((Color)other);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00009920 File Offset: 0x00007B20
		public bool Equals(Color other)
		{
			return this.r.Equals(other.r) && this.g.Equals(other.g) && this.b.Equals(other.b) && this.a.Equals(other.a);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00009980 File Offset: 0x00007B80
		public static Color operator +(Color a, Color b)
		{
			return new Color(a.r + b.r, a.g + b.g, a.b + b.b, a.a + b.a);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x000099CC File Offset: 0x00007BCC
		public static Color operator -(Color a, Color b)
		{
			return new Color(a.r - b.r, a.g - b.g, a.b - b.b, a.a - b.a);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00009A18 File Offset: 0x00007C18
		public static Color operator *(Color a, Color b)
		{
			return new Color(a.r * b.r, a.g * b.g, a.b * b.b, a.a * b.a);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00009A64 File Offset: 0x00007C64
		public static Color operator *(Color a, float b)
		{
			return new Color(a.r * b, a.g * b, a.b * b, a.a * b);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00009A9C File Offset: 0x00007C9C
		public static Color operator *(float b, Color a)
		{
			return new Color(a.r * b, a.g * b, a.b * b, a.a * b);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00009AD4 File Offset: 0x00007CD4
		public static bool operator ==(Color lhs, Color rhs)
		{
			return lhs == rhs;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00009AF8 File Offset: 0x00007CF8
		public static bool operator !=(Color lhs, Color rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00009B14 File Offset: 0x00007D14
		public static Color Lerp(Color a, Color b, float t)
		{
			t = Mathf.Clamp01(t);
			return new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, a.a + (b.a - a.a) * t);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00009B8C File Offset: 0x00007D8C
		public static Color LerpUnclamped(Color a, Color b, float t)
		{
			return new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, a.a + (b.a - a.a) * t);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00009BFC File Offset: 0x00007DFC
		internal Color RGBMultiplied(float multiplier)
		{
			return new Color(this.r * multiplier, this.g * multiplier, this.b * multiplier, this.a);
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x00009C34 File Offset: 0x00007E34
		public static Color red
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return new Color(1f, 0f, 0f, 1f);
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00009C60 File Offset: 0x00007E60
		public static Color green
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return new Color(0f, 1f, 0f, 1f);
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00009C8C File Offset: 0x00007E8C
		public static Color blue
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return new Color(0f, 0f, 1f, 1f);
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00009CB8 File Offset: 0x00007EB8
		public static Color white
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return new Color(1f, 1f, 1f, 1f);
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00009CE4 File Offset: 0x00007EE4
		public static Color black
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return new Color(0f, 0f, 0f, 1f);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00009D10 File Offset: 0x00007F10
		public static Color yellow
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return new Color(1f, 0.92156863f, 0.015686275f, 1f);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00009D3C File Offset: 0x00007F3C
		public static Color magenta
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return new Color(1f, 0f, 1f, 1f);
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00009D68 File Offset: 0x00007F68
		public static Color gray
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return new Color(0.5f, 0.5f, 0.5f, 1f);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00009D94 File Offset: 0x00007F94
		public static Color grey
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return new Color(0.5f, 0.5f, 0.5f, 1f);
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x00009DC0 File Offset: 0x00007FC0
		public static Color clear
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return new Color(0f, 0f, 0f, 0f);
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00009DEC File Offset: 0x00007FEC
		public Color linear
		{
			get
			{
				return new Color(Mathf.GammaToLinearSpace(this.r), Mathf.GammaToLinearSpace(this.g), Mathf.GammaToLinearSpace(this.b), this.a);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00009E2C File Offset: 0x0000802C
		public float maxColorComponent
		{
			get
			{
				return Mathf.Max(Mathf.Max(this.r, this.g), this.b);
			}
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00009E5C File Offset: 0x0000805C
		public static implicit operator Vector4(Color c)
		{
			return new Vector4(c.r, c.g, c.b, c.a);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00009E8C File Offset: 0x0000808C
		public static implicit operator Color(Vector4 v)
		{
			return new Color(v.x, v.y, v.z, v.w);
		}

		// Token: 0x0400041E RID: 1054
		public float r;

		// Token: 0x0400041F RID: 1055
		public float g;

		// Token: 0x04000420 RID: 1056
		public float b;

		// Token: 0x04000421 RID: 1057
		public float a;
	}
}
