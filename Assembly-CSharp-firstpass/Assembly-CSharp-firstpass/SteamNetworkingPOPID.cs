using System;

namespace Steamworks
{
	// Token: 0x020001D6 RID: 470
	[Serializable]
	public struct SteamNetworkingPOPID : IEquatable<SteamNetworkingPOPID>, IComparable<SteamNetworkingPOPID>
	{
		// Token: 0x06000B15 RID: 2837 RVA: 0x0000FCB2 File Offset: 0x0000DEB2
		public SteamNetworkingPOPID(uint value)
		{
			this.m_SteamNetworkingPOPID = value;
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0000FCBB File Offset: 0x0000DEBB
		public override string ToString()
		{
			return this.m_SteamNetworkingPOPID.ToString();
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0000FCC8 File Offset: 0x0000DEC8
		public override bool Equals(object other)
		{
			return other is SteamNetworkingPOPID && this == (SteamNetworkingPOPID)other;
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0000FCE5 File Offset: 0x0000DEE5
		public override int GetHashCode()
		{
			return this.m_SteamNetworkingPOPID.GetHashCode();
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0000FCF2 File Offset: 0x0000DEF2
		public static bool operator ==(SteamNetworkingPOPID x, SteamNetworkingPOPID y)
		{
			return x.m_SteamNetworkingPOPID == y.m_SteamNetworkingPOPID;
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0000FD02 File Offset: 0x0000DF02
		public static bool operator !=(SteamNetworkingPOPID x, SteamNetworkingPOPID y)
		{
			return !(x == y);
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0000FD0E File Offset: 0x0000DF0E
		public static explicit operator SteamNetworkingPOPID(uint value)
		{
			return new SteamNetworkingPOPID(value);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0000FD16 File Offset: 0x0000DF16
		public static explicit operator uint(SteamNetworkingPOPID that)
		{
			return that.m_SteamNetworkingPOPID;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0000FCF2 File Offset: 0x0000DEF2
		public bool Equals(SteamNetworkingPOPID other)
		{
			return this.m_SteamNetworkingPOPID == other.m_SteamNetworkingPOPID;
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0000FD1E File Offset: 0x0000DF1E
		public int CompareTo(SteamNetworkingPOPID other)
		{
			return this.m_SteamNetworkingPOPID.CompareTo(other.m_SteamNetworkingPOPID);
		}

		// Token: 0x04000B86 RID: 2950
		public uint m_SteamNetworkingPOPID;
	}
}
