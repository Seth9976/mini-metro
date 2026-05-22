using System;

namespace Steamworks
{
	// Token: 0x020001D7 RID: 471
	[Serializable]
	public struct RemotePlaySessionID_t : IEquatable<RemotePlaySessionID_t>, IComparable<RemotePlaySessionID_t>
	{
		// Token: 0x06000B1F RID: 2847 RVA: 0x0000FD31 File Offset: 0x0000DF31
		public RemotePlaySessionID_t(uint value)
		{
			this.m_RemotePlaySessionID = value;
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0000FD3A File Offset: 0x0000DF3A
		public override string ToString()
		{
			return this.m_RemotePlaySessionID.ToString();
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0000FD47 File Offset: 0x0000DF47
		public override bool Equals(object other)
		{
			return other is RemotePlaySessionID_t && this == (RemotePlaySessionID_t)other;
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0000FD64 File Offset: 0x0000DF64
		public override int GetHashCode()
		{
			return this.m_RemotePlaySessionID.GetHashCode();
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0000FD71 File Offset: 0x0000DF71
		public static bool operator ==(RemotePlaySessionID_t x, RemotePlaySessionID_t y)
		{
			return x.m_RemotePlaySessionID == y.m_RemotePlaySessionID;
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0000FD81 File Offset: 0x0000DF81
		public static bool operator !=(RemotePlaySessionID_t x, RemotePlaySessionID_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0000FD8D File Offset: 0x0000DF8D
		public static explicit operator RemotePlaySessionID_t(uint value)
		{
			return new RemotePlaySessionID_t(value);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0000FD95 File Offset: 0x0000DF95
		public static explicit operator uint(RemotePlaySessionID_t that)
		{
			return that.m_RemotePlaySessionID;
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0000FD71 File Offset: 0x0000DF71
		public bool Equals(RemotePlaySessionID_t other)
		{
			return this.m_RemotePlaySessionID == other.m_RemotePlaySessionID;
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0000FD9D File Offset: 0x0000DF9D
		public int CompareTo(RemotePlaySessionID_t other)
		{
			return this.m_RemotePlaySessionID.CompareTo(other.m_RemotePlaySessionID);
		}

		// Token: 0x04000B87 RID: 2951
		public uint m_RemotePlaySessionID;
	}
}
