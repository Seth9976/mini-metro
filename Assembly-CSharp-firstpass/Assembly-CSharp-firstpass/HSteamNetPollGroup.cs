using System;

namespace Steamworks
{
	// Token: 0x020001CE RID: 462
	[Serializable]
	public struct HSteamNetPollGroup : IEquatable<HSteamNetPollGroup>, IComparable<HSteamNetPollGroup>
	{
		// Token: 0x06000AE3 RID: 2787 RVA: 0x0000F9AE File Offset: 0x0000DBAE
		public HSteamNetPollGroup(uint value)
		{
			this.m_HSteamNetPollGroup = value;
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0000F9B7 File Offset: 0x0000DBB7
		public override string ToString()
		{
			return this.m_HSteamNetPollGroup.ToString();
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0000F9C4 File Offset: 0x0000DBC4
		public override bool Equals(object other)
		{
			return other is HSteamNetPollGroup && this == (HSteamNetPollGroup)other;
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0000F9E1 File Offset: 0x0000DBE1
		public override int GetHashCode()
		{
			return this.m_HSteamNetPollGroup.GetHashCode();
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x0000F9EE File Offset: 0x0000DBEE
		public static bool operator ==(HSteamNetPollGroup x, HSteamNetPollGroup y)
		{
			return x.m_HSteamNetPollGroup == y.m_HSteamNetPollGroup;
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0000F9FE File Offset: 0x0000DBFE
		public static bool operator !=(HSteamNetPollGroup x, HSteamNetPollGroup y)
		{
			return !(x == y);
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0000FA0A File Offset: 0x0000DC0A
		public static explicit operator HSteamNetPollGroup(uint value)
		{
			return new HSteamNetPollGroup(value);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0000FA12 File Offset: 0x0000DC12
		public static explicit operator uint(HSteamNetPollGroup that)
		{
			return that.m_HSteamNetPollGroup;
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0000F9EE File Offset: 0x0000DBEE
		public bool Equals(HSteamNetPollGroup other)
		{
			return this.m_HSteamNetPollGroup == other.m_HSteamNetPollGroup;
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0000FA1A File Offset: 0x0000DC1A
		public int CompareTo(HSteamNetPollGroup other)
		{
			return this.m_HSteamNetPollGroup.CompareTo(other.m_HSteamNetPollGroup);
		}

		// Token: 0x04000B65 RID: 2917
		public static readonly HSteamNetPollGroup Invalid = new HSteamNetPollGroup(0U);

		// Token: 0x04000B66 RID: 2918
		public uint m_HSteamNetPollGroup;
	}
}
