using System;

namespace Steamworks
{
	// Token: 0x020001CD RID: 461
	[Serializable]
	public struct HSteamNetConnection : IEquatable<HSteamNetConnection>, IComparable<HSteamNetConnection>
	{
		// Token: 0x06000AD8 RID: 2776 RVA: 0x0000F922 File Offset: 0x0000DB22
		public HSteamNetConnection(uint value)
		{
			this.m_HSteamNetConnection = value;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0000F92B File Offset: 0x0000DB2B
		public override string ToString()
		{
			return this.m_HSteamNetConnection.ToString();
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0000F938 File Offset: 0x0000DB38
		public override bool Equals(object other)
		{
			return other is HSteamNetConnection && this == (HSteamNetConnection)other;
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0000F955 File Offset: 0x0000DB55
		public override int GetHashCode()
		{
			return this.m_HSteamNetConnection.GetHashCode();
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0000F962 File Offset: 0x0000DB62
		public static bool operator ==(HSteamNetConnection x, HSteamNetConnection y)
		{
			return x.m_HSteamNetConnection == y.m_HSteamNetConnection;
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0000F972 File Offset: 0x0000DB72
		public static bool operator !=(HSteamNetConnection x, HSteamNetConnection y)
		{
			return !(x == y);
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0000F97E File Offset: 0x0000DB7E
		public static explicit operator HSteamNetConnection(uint value)
		{
			return new HSteamNetConnection(value);
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0000F986 File Offset: 0x0000DB86
		public static explicit operator uint(HSteamNetConnection that)
		{
			return that.m_HSteamNetConnection;
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0000F962 File Offset: 0x0000DB62
		public bool Equals(HSteamNetConnection other)
		{
			return this.m_HSteamNetConnection == other.m_HSteamNetConnection;
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x0000F98E File Offset: 0x0000DB8E
		public int CompareTo(HSteamNetConnection other)
		{
			return this.m_HSteamNetConnection.CompareTo(other.m_HSteamNetConnection);
		}

		// Token: 0x04000B63 RID: 2915
		public static readonly HSteamNetConnection Invalid = new HSteamNetConnection(0U);

		// Token: 0x04000B64 RID: 2916
		public uint m_HSteamNetConnection;
	}
}
