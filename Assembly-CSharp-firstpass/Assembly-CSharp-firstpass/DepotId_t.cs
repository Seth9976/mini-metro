using System;

namespace Steamworks
{
	// Token: 0x020001DF RID: 479
	[Serializable]
	public struct DepotId_t : IEquatable<DepotId_t>, IComparable<DepotId_t>
	{
		// Token: 0x06000B75 RID: 2933 RVA: 0x0001017B File Offset: 0x0000E37B
		public DepotId_t(uint value)
		{
			this.m_DepotId = value;
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x00010184 File Offset: 0x0000E384
		public override string ToString()
		{
			return this.m_DepotId.ToString();
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x00010191 File Offset: 0x0000E391
		public override bool Equals(object other)
		{
			return other is DepotId_t && this == (DepotId_t)other;
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x000101AE File Offset: 0x0000E3AE
		public override int GetHashCode()
		{
			return this.m_DepotId.GetHashCode();
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x000101BB File Offset: 0x0000E3BB
		public static bool operator ==(DepotId_t x, DepotId_t y)
		{
			return x.m_DepotId == y.m_DepotId;
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x000101CB File Offset: 0x0000E3CB
		public static bool operator !=(DepotId_t x, DepotId_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x000101D7 File Offset: 0x0000E3D7
		public static explicit operator DepotId_t(uint value)
		{
			return new DepotId_t(value);
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x000101DF File Offset: 0x0000E3DF
		public static explicit operator uint(DepotId_t that)
		{
			return that.m_DepotId;
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x000101BB File Offset: 0x0000E3BB
		public bool Equals(DepotId_t other)
		{
			return this.m_DepotId == other.m_DepotId;
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x000101E7 File Offset: 0x0000E3E7
		public int CompareTo(DepotId_t other)
		{
			return this.m_DepotId.CompareTo(other.m_DepotId);
		}

		// Token: 0x04000B95 RID: 2965
		public static readonly DepotId_t Invalid = new DepotId_t(0U);

		// Token: 0x04000B96 RID: 2966
		public uint m_DepotId;
	}
}
