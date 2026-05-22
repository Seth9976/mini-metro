using System;

namespace Steamworks
{
	// Token: 0x020001D5 RID: 469
	[Serializable]
	public struct SteamNetworkingMicroseconds : IEquatable<SteamNetworkingMicroseconds>, IComparable<SteamNetworkingMicroseconds>
	{
		// Token: 0x06000B0B RID: 2827 RVA: 0x0000FC33 File Offset: 0x0000DE33
		public SteamNetworkingMicroseconds(long value)
		{
			this.m_SteamNetworkingMicroseconds = value;
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0000FC3C File Offset: 0x0000DE3C
		public override string ToString()
		{
			return this.m_SteamNetworkingMicroseconds.ToString();
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0000FC49 File Offset: 0x0000DE49
		public override bool Equals(object other)
		{
			return other is SteamNetworkingMicroseconds && this == (SteamNetworkingMicroseconds)other;
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0000FC66 File Offset: 0x0000DE66
		public override int GetHashCode()
		{
			return this.m_SteamNetworkingMicroseconds.GetHashCode();
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0000FC73 File Offset: 0x0000DE73
		public static bool operator ==(SteamNetworkingMicroseconds x, SteamNetworkingMicroseconds y)
		{
			return x.m_SteamNetworkingMicroseconds == y.m_SteamNetworkingMicroseconds;
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0000FC83 File Offset: 0x0000DE83
		public static bool operator !=(SteamNetworkingMicroseconds x, SteamNetworkingMicroseconds y)
		{
			return !(x == y);
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0000FC8F File Offset: 0x0000DE8F
		public static explicit operator SteamNetworkingMicroseconds(long value)
		{
			return new SteamNetworkingMicroseconds(value);
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0000FC97 File Offset: 0x0000DE97
		public static explicit operator long(SteamNetworkingMicroseconds that)
		{
			return that.m_SteamNetworkingMicroseconds;
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0000FC73 File Offset: 0x0000DE73
		public bool Equals(SteamNetworkingMicroseconds other)
		{
			return this.m_SteamNetworkingMicroseconds == other.m_SteamNetworkingMicroseconds;
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0000FC9F File Offset: 0x0000DE9F
		public int CompareTo(SteamNetworkingMicroseconds other)
		{
			return this.m_SteamNetworkingMicroseconds.CompareTo(other.m_SteamNetworkingMicroseconds);
		}

		// Token: 0x04000B85 RID: 2949
		public long m_SteamNetworkingMicroseconds;
	}
}
