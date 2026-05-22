using System;

namespace Steamworks
{
	// Token: 0x020001E8 RID: 488
	[Serializable]
	public struct SteamLeaderboardEntries_t : IEquatable<SteamLeaderboardEntries_t>, IComparable<SteamLeaderboardEntries_t>
	{
		// Token: 0x06000BD1 RID: 3025 RVA: 0x000107B4 File Offset: 0x0000E9B4
		public SteamLeaderboardEntries_t(ulong value)
		{
			this.m_SteamLeaderboardEntries = value;
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x000107BD File Offset: 0x0000E9BD
		public override string ToString()
		{
			return this.m_SteamLeaderboardEntries.ToString();
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x000107CA File Offset: 0x0000E9CA
		public override bool Equals(object other)
		{
			return other is SteamLeaderboardEntries_t && this == (SteamLeaderboardEntries_t)other;
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x000107E7 File Offset: 0x0000E9E7
		public override int GetHashCode()
		{
			return this.m_SteamLeaderboardEntries.GetHashCode();
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x000107F4 File Offset: 0x0000E9F4
		public static bool operator ==(SteamLeaderboardEntries_t x, SteamLeaderboardEntries_t y)
		{
			return x.m_SteamLeaderboardEntries == y.m_SteamLeaderboardEntries;
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00010804 File Offset: 0x0000EA04
		public static bool operator !=(SteamLeaderboardEntries_t x, SteamLeaderboardEntries_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00010810 File Offset: 0x0000EA10
		public static explicit operator SteamLeaderboardEntries_t(ulong value)
		{
			return new SteamLeaderboardEntries_t(value);
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x00010818 File Offset: 0x0000EA18
		public static explicit operator ulong(SteamLeaderboardEntries_t that)
		{
			return that.m_SteamLeaderboardEntries;
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x000107F4 File Offset: 0x0000E9F4
		public bool Equals(SteamLeaderboardEntries_t other)
		{
			return this.m_SteamLeaderboardEntries == other.m_SteamLeaderboardEntries;
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x00010820 File Offset: 0x0000EA20
		public int CompareTo(SteamLeaderboardEntries_t other)
		{
			return this.m_SteamLeaderboardEntries.CompareTo(other.m_SteamLeaderboardEntries);
		}

		// Token: 0x04000BA7 RID: 2983
		public ulong m_SteamLeaderboardEntries;
	}
}
