using System;

namespace Steamworks
{
	// Token: 0x020001E3 RID: 483
	[Serializable]
	public struct SiteId_t : IEquatable<SiteId_t>, IComparable<SiteId_t>
	{
		// Token: 0x06000BA0 RID: 2976 RVA: 0x000103A0 File Offset: 0x0000E5A0
		public SiteId_t(ulong value)
		{
			this.m_SiteId = value;
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x000103A9 File Offset: 0x0000E5A9
		public override string ToString()
		{
			return this.m_SiteId.ToString();
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x000103B6 File Offset: 0x0000E5B6
		public override bool Equals(object other)
		{
			return other is SiteId_t && this == (SiteId_t)other;
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x000103D3 File Offset: 0x0000E5D3
		public override int GetHashCode()
		{
			return this.m_SiteId.GetHashCode();
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x000103E0 File Offset: 0x0000E5E0
		public static bool operator ==(SiteId_t x, SiteId_t y)
		{
			return x.m_SiteId == y.m_SiteId;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x000103F0 File Offset: 0x0000E5F0
		public static bool operator !=(SiteId_t x, SiteId_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x000103FC File Offset: 0x0000E5FC
		public static explicit operator SiteId_t(ulong value)
		{
			return new SiteId_t(value);
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00010404 File Offset: 0x0000E604
		public static explicit operator ulong(SiteId_t that)
		{
			return that.m_SiteId;
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x000103E0 File Offset: 0x0000E5E0
		public bool Equals(SiteId_t other)
		{
			return this.m_SiteId == other.m_SiteId;
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x0001040C File Offset: 0x0000E60C
		public int CompareTo(SiteId_t other)
		{
			return this.m_SiteId.CompareTo(other.m_SiteId);
		}

		// Token: 0x04000B9C RID: 2972
		public static readonly SiteId_t Invalid = new SiteId_t(0UL);

		// Token: 0x04000B9D RID: 2973
		public ulong m_SiteId;
	}
}
