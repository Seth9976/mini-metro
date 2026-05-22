using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200008F RID: 143
	[UsedByNativeCode]
	public struct RectInt : IEquatable<RectInt>, IFormattable
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001DB RID: 475 RVA: 0x00005E04 File Offset: 0x00004004
		// (set) Token: 0x060001DC RID: 476 RVA: 0x00005E1C File Offset: 0x0000401C
		public int x
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_XMin;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_XMin = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00005E28 File Offset: 0x00004028
		// (set) Token: 0x060001DE RID: 478 RVA: 0x00005E40 File Offset: 0x00004040
		public int y
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_YMin;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_YMin = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001DF RID: 479 RVA: 0x00005E4C File Offset: 0x0000404C
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x00005E64 File Offset: 0x00004064
		public int width
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Width;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_Width = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x00005E70 File Offset: 0x00004070
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x00005E88 File Offset: 0x00004088
		public int height
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Height;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_Height = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00005E94 File Offset: 0x00004094
		public int xMin
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Math.Min(this.m_XMin, this.m_XMin + this.m_Width);
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00005EC0 File Offset: 0x000040C0
		public int yMin
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Math.Min(this.m_YMin, this.m_YMin + this.m_Height);
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00005EEC File Offset: 0x000040EC
		public int xMax
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Math.Max(this.m_XMin, this.m_XMin + this.m_Width);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x00005F18 File Offset: 0x00004118
		public int yMax
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Math.Max(this.m_YMin, this.m_YMin + this.m_Height);
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00005F42 File Offset: 0x00004142
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public RectInt(int xMin, int yMin, int width, int height)
		{
			this.m_XMin = xMin;
			this.m_YMin = yMin;
			this.m_Width = width;
			this.m_Height = height;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00005F64 File Offset: 0x00004164
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Overlaps(RectInt other)
		{
			return other.xMin < this.xMax && other.xMax > this.xMin && other.yMin < this.yMax && other.yMax > this.yMin;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00005FB8 File Offset: 0x000041B8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00005FD4 File Offset: 0x000041D4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = formatProvider == null;
			if (flag)
			{
				formatProvider = CultureInfo.InvariantCulture.NumberFormat;
			}
			return UnityString.Format("(x:{0}, y:{1}, width:{2}, height:{3})", new object[]
			{
				this.x.ToString(format, formatProvider),
				this.y.ToString(format, formatProvider),
				this.width.ToString(format, formatProvider),
				this.height.ToString(format, formatProvider)
			});
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00006058 File Offset: 0x00004258
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(RectInt other)
		{
			return this.m_XMin == other.m_XMin && this.m_YMin == other.m_YMin && this.m_Width == other.m_Width && this.m_Height == other.m_Height;
		}

		// Token: 0x040001AA RID: 426
		private int m_XMin;

		// Token: 0x040001AB RID: 427
		private int m_YMin;

		// Token: 0x040001AC RID: 428
		private int m_Width;

		// Token: 0x040001AD RID: 429
		private int m_Height;
	}
}
