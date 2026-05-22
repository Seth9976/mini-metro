using System;

namespace Steamworks
{
	// Token: 0x020001CC RID: 460
	[Serializable]
	public struct HSteamListenSocket : IEquatable<HSteamListenSocket>, IComparable<HSteamListenSocket>
	{
		// Token: 0x06000ACD RID: 2765 RVA: 0x0000F896 File Offset: 0x0000DA96
		public HSteamListenSocket(uint value)
		{
			this.m_HSteamListenSocket = value;
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0000F89F File Offset: 0x0000DA9F
		public override string ToString()
		{
			return this.m_HSteamListenSocket.ToString();
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0000F8AC File Offset: 0x0000DAAC
		public override bool Equals(object other)
		{
			return other is HSteamListenSocket && this == (HSteamListenSocket)other;
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0000F8C9 File Offset: 0x0000DAC9
		public override int GetHashCode()
		{
			return this.m_HSteamListenSocket.GetHashCode();
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0000F8D6 File Offset: 0x0000DAD6
		public static bool operator ==(HSteamListenSocket x, HSteamListenSocket y)
		{
			return x.m_HSteamListenSocket == y.m_HSteamListenSocket;
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0000F8E6 File Offset: 0x0000DAE6
		public static bool operator !=(HSteamListenSocket x, HSteamListenSocket y)
		{
			return !(x == y);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0000F8F2 File Offset: 0x0000DAF2
		public static explicit operator HSteamListenSocket(uint value)
		{
			return new HSteamListenSocket(value);
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0000F8FA File Offset: 0x0000DAFA
		public static explicit operator uint(HSteamListenSocket that)
		{
			return that.m_HSteamListenSocket;
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0000F8D6 File Offset: 0x0000DAD6
		public bool Equals(HSteamListenSocket other)
		{
			return this.m_HSteamListenSocket == other.m_HSteamListenSocket;
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0000F902 File Offset: 0x0000DB02
		public int CompareTo(HSteamListenSocket other)
		{
			return this.m_HSteamListenSocket.CompareTo(other.m_HSteamListenSocket);
		}

		// Token: 0x04000B61 RID: 2913
		public static readonly HSteamListenSocket Invalid = new HSteamListenSocket(0U);

		// Token: 0x04000B62 RID: 2914
		public uint m_HSteamListenSocket;
	}
}
