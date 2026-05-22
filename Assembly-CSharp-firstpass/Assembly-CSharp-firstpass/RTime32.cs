using System;

namespace Steamworks
{
	// Token: 0x020001E2 RID: 482
	[Serializable]
	public struct RTime32 : IEquatable<RTime32>, IComparable<RTime32>
	{
		// Token: 0x06000B96 RID: 2966 RVA: 0x00010321 File Offset: 0x0000E521
		public RTime32(uint value)
		{
			this.m_RTime32 = value;
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0001032A File Offset: 0x0000E52A
		public override string ToString()
		{
			return this.m_RTime32.ToString();
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x00010337 File Offset: 0x0000E537
		public override bool Equals(object other)
		{
			return other is RTime32 && this == (RTime32)other;
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00010354 File Offset: 0x0000E554
		public override int GetHashCode()
		{
			return this.m_RTime32.GetHashCode();
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00010361 File Offset: 0x0000E561
		public static bool operator ==(RTime32 x, RTime32 y)
		{
			return x.m_RTime32 == y.m_RTime32;
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x00010371 File Offset: 0x0000E571
		public static bool operator !=(RTime32 x, RTime32 y)
		{
			return !(x == y);
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0001037D File Offset: 0x0000E57D
		public static explicit operator RTime32(uint value)
		{
			return new RTime32(value);
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x00010385 File Offset: 0x0000E585
		public static explicit operator uint(RTime32 that)
		{
			return that.m_RTime32;
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00010361 File Offset: 0x0000E561
		public bool Equals(RTime32 other)
		{
			return this.m_RTime32 == other.m_RTime32;
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0001038D File Offset: 0x0000E58D
		public int CompareTo(RTime32 other)
		{
			return this.m_RTime32.CompareTo(other.m_RTime32);
		}

		// Token: 0x04000B9B RID: 2971
		public uint m_RTime32;
	}
}
