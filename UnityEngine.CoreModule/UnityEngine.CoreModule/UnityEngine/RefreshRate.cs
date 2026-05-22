using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000099 RID: 153
	[NativeType("Runtime/Graphics/RefreshRate.h")]
	public struct RefreshRate : IEquatable<RefreshRate>, IComparable<RefreshRate>
	{
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000215 RID: 533 RVA: 0x000064A6 File Offset: 0x000046A6
		public double value
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.numerator / this.denominator;
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x000064BC File Offset: 0x000046BC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(RefreshRate other)
		{
			bool flag = this.denominator == 0U;
			bool flag2;
			if (flag)
			{
				flag2 = other.denominator == 0U;
			}
			else
			{
				bool flag3 = other.denominator == 0U;
				flag2 = !flag3 && (ulong)this.numerator * (ulong)other.denominator == (ulong)this.denominator * (ulong)other.numerator;
			}
			return flag2;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00006518 File Offset: 0x00004718
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int CompareTo(RefreshRate other)
		{
			bool flag = this.denominator == 0U;
			int num;
			if (flag)
			{
				num = ((other.denominator == 0U) ? 0 : 1);
			}
			else
			{
				bool flag2 = other.denominator == 0U;
				if (flag2)
				{
					num = -1;
				}
				else
				{
					num = ((ulong)this.numerator * (ulong)other.denominator).CompareTo((ulong)this.denominator * (ulong)other.numerator);
				}
			}
			return num;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00006580 File Offset: 0x00004780
		public override string ToString()
		{
			return this.value.ToString(CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x040001BF RID: 447
		public uint numerator;

		// Token: 0x040001C0 RID: 448
		public uint denominator;
	}
}
