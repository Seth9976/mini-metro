using System;

namespace Steamworks
{
	// Token: 0x020001E9 RID: 489
	[Serializable]
	public struct SteamLeaderboard_t : IEquatable<SteamLeaderboard_t>, IComparable<SteamLeaderboard_t>
	{
		// Token: 0x06000BDB RID: 3035 RVA: 0x00010833 File Offset: 0x0000EA33
		public SteamLeaderboard_t(ulong value)
		{
			this.m_SteamLeaderboard = value;
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0001083C File Offset: 0x0000EA3C
		public override string ToString()
		{
			return this.m_SteamLeaderboard.ToString();
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00010849 File Offset: 0x0000EA49
		public override bool Equals(object other)
		{
			return other is SteamLeaderboard_t && this == (SteamLeaderboard_t)other;
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00010866 File Offset: 0x0000EA66
		public override int GetHashCode()
		{
			return this.m_SteamLeaderboard.GetHashCode();
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00010873 File Offset: 0x0000EA73
		public static bool operator ==(SteamLeaderboard_t x, SteamLeaderboard_t y)
		{
			return x.m_SteamLeaderboard == y.m_SteamLeaderboard;
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00010883 File Offset: 0x0000EA83
		public static bool operator !=(SteamLeaderboard_t x, SteamLeaderboard_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0001088F File Offset: 0x0000EA8F
		public static explicit operator SteamLeaderboard_t(ulong value)
		{
			return new SteamLeaderboard_t(value);
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00010897 File Offset: 0x0000EA97
		public static explicit operator ulong(SteamLeaderboard_t that)
		{
			return that.m_SteamLeaderboard;
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00010873 File Offset: 0x0000EA73
		public bool Equals(SteamLeaderboard_t other)
		{
			return this.m_SteamLeaderboard == other.m_SteamLeaderboard;
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x0001089F File Offset: 0x0000EA9F
		public int CompareTo(SteamLeaderboard_t other)
		{
			return this.m_SteamLeaderboard.CompareTo(other.m_SteamLeaderboard);
		}

		// Token: 0x04000BA8 RID: 2984
		public ulong m_SteamLeaderboard;
	}
}
