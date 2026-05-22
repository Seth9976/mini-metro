using System;

namespace Steamworks
{
	// Token: 0x020001C4 RID: 452
	[Serializable]
	public struct SteamItemInstanceID_t : IEquatable<SteamItemInstanceID_t>, IComparable<SteamItemInstanceID_t>
	{
		// Token: 0x06000A91 RID: 2705 RVA: 0x0000F5D5 File Offset: 0x0000D7D5
		public SteamItemInstanceID_t(ulong value)
		{
			this.m_SteamItemInstanceID = value;
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x0000F5DE File Offset: 0x0000D7DE
		public override string ToString()
		{
			return this.m_SteamItemInstanceID.ToString();
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x0000F5EB File Offset: 0x0000D7EB
		public override bool Equals(object other)
		{
			return other is SteamItemInstanceID_t && this == (SteamItemInstanceID_t)other;
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0000F608 File Offset: 0x0000D808
		public override int GetHashCode()
		{
			return this.m_SteamItemInstanceID.GetHashCode();
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0000F615 File Offset: 0x0000D815
		public static bool operator ==(SteamItemInstanceID_t x, SteamItemInstanceID_t y)
		{
			return x.m_SteamItemInstanceID == y.m_SteamItemInstanceID;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0000F625 File Offset: 0x0000D825
		public static bool operator !=(SteamItemInstanceID_t x, SteamItemInstanceID_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x0000F631 File Offset: 0x0000D831
		public static explicit operator SteamItemInstanceID_t(ulong value)
		{
			return new SteamItemInstanceID_t(value);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0000F639 File Offset: 0x0000D839
		public static explicit operator ulong(SteamItemInstanceID_t that)
		{
			return that.m_SteamItemInstanceID;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x0000F615 File Offset: 0x0000D815
		public bool Equals(SteamItemInstanceID_t other)
		{
			return this.m_SteamItemInstanceID == other.m_SteamItemInstanceID;
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x0000F641 File Offset: 0x0000D841
		public int CompareTo(SteamItemInstanceID_t other)
		{
			return this.m_SteamItemInstanceID.CompareTo(other.m_SteamItemInstanceID);
		}

		// Token: 0x04000B59 RID: 2905
		public static readonly SteamItemInstanceID_t Invalid = new SteamItemInstanceID_t(ulong.MaxValue);

		// Token: 0x04000B5A RID: 2906
		public ulong m_SteamItemInstanceID;
	}
}
