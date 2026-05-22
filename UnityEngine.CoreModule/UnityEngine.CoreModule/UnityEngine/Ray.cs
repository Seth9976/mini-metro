using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace UnityEngine
{
	// Token: 0x0200008D RID: 141
	public struct Ray : IFormattable
	{
		// Token: 0x060001AB RID: 427 RVA: 0x000055C7 File Offset: 0x000037C7
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Ray(Vector3 origin, Vector3 direction)
		{
			this.m_Origin = origin;
			this.m_Direction = direction.normalized;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001AC RID: 428 RVA: 0x000055E0 File Offset: 0x000037E0
		public Vector3 origin
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Origin;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001AD RID: 429 RVA: 0x000055F8 File Offset: 0x000037F8
		public Vector3 direction
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Direction;
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00005610 File Offset: 0x00003810
		public Vector3 GetPoint(float distance)
		{
			return this.m_Origin + this.m_Direction * distance;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000563C File Offset: 0x0000383C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00005658 File Offset: 0x00003858
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = string.IsNullOrEmpty(format);
			if (flag)
			{
				format = "F2";
			}
			bool flag2 = formatProvider == null;
			if (flag2)
			{
				formatProvider = CultureInfo.InvariantCulture.NumberFormat;
			}
			return UnityString.Format("Origin: {0}, Dir: {1}", new object[]
			{
				this.m_Origin.ToString(format, formatProvider),
				this.m_Direction.ToString(format, formatProvider)
			});
		}

		// Token: 0x040001A4 RID: 420
		private Vector3 m_Origin;

		// Token: 0x040001A5 RID: 421
		private Vector3 m_Direction;
	}
}
