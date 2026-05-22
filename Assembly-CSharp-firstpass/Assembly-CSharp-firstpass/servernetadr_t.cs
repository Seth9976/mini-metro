using System;

namespace Steamworks
{
	// Token: 0x020001A9 RID: 425
	[Serializable]
	public struct servernetadr_t
	{
		// Token: 0x0600098E RID: 2446 RVA: 0x0000E566 File Offset: 0x0000C766
		public void Init(uint ip, ushort usQueryPort, ushort usConnectionPort)
		{
			this.m_unIP = ip;
			this.m_usQueryPort = usQueryPort;
			this.m_usConnectionPort = usConnectionPort;
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0000E57D File Offset: 0x0000C77D
		public ushort GetQueryPort()
		{
			return this.m_usQueryPort;
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0000E585 File Offset: 0x0000C785
		public void SetQueryPort(ushort usPort)
		{
			this.m_usQueryPort = usPort;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0000E58E File Offset: 0x0000C78E
		public ushort GetConnectionPort()
		{
			return this.m_usConnectionPort;
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x0000E596 File Offset: 0x0000C796
		public void SetConnectionPort(ushort usPort)
		{
			this.m_usConnectionPort = usPort;
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0000E59F File Offset: 0x0000C79F
		public uint GetIP()
		{
			return this.m_unIP;
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0000E5A7 File Offset: 0x0000C7A7
		public void SetIP(uint unIP)
		{
			this.m_unIP = unIP;
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0000E5B0 File Offset: 0x0000C7B0
		public string GetConnectionAddressString()
		{
			return servernetadr_t.ToString(this.m_unIP, this.m_usConnectionPort);
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x0000E5C3 File Offset: 0x0000C7C3
		public string GetQueryAddressString()
		{
			return servernetadr_t.ToString(this.m_unIP, this.m_usQueryPort);
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x0000E5D8 File Offset: 0x0000C7D8
		public static string ToString(uint unIP, ushort usPort)
		{
			return string.Format("{0}.{1}.{2}.{3}:{4}", new object[]
			{
				(ulong)(unIP >> 24) & 255UL,
				(ulong)(unIP >> 16) & 255UL,
				(ulong)(unIP >> 8) & 255UL,
				(ulong)unIP & 255UL,
				usPort
			});
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x0000E64A File Offset: 0x0000C84A
		public static bool operator <(servernetadr_t x, servernetadr_t y)
		{
			return x.m_unIP < y.m_unIP || (x.m_unIP == y.m_unIP && x.m_usQueryPort < y.m_usQueryPort);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0000E67A File Offset: 0x0000C87A
		public static bool operator >(servernetadr_t x, servernetadr_t y)
		{
			return x.m_unIP > y.m_unIP || (x.m_unIP == y.m_unIP && x.m_usQueryPort > y.m_usQueryPort);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0000E6AA File Offset: 0x0000C8AA
		public override bool Equals(object other)
		{
			return other is servernetadr_t && this == (servernetadr_t)other;
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0000E6C7 File Offset: 0x0000C8C7
		public override int GetHashCode()
		{
			return this.m_unIP.GetHashCode() + this.m_usQueryPort.GetHashCode() + this.m_usConnectionPort.GetHashCode();
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0000E6EC File Offset: 0x0000C8EC
		public static bool operator ==(servernetadr_t x, servernetadr_t y)
		{
			return x.m_unIP == y.m_unIP && x.m_usQueryPort == y.m_usQueryPort && x.m_usConnectionPort == y.m_usConnectionPort;
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0000E71A File Offset: 0x0000C91A
		public static bool operator !=(servernetadr_t x, servernetadr_t y)
		{
			return !(x == y);
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0000E6EC File Offset: 0x0000C8EC
		public bool Equals(servernetadr_t other)
		{
			return this.m_unIP == other.m_unIP && this.m_usQueryPort == other.m_usQueryPort && this.m_usConnectionPort == other.m_usConnectionPort;
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x0000E726 File Offset: 0x0000C926
		public int CompareTo(servernetadr_t other)
		{
			return this.m_unIP.CompareTo(other.m_unIP) + this.m_usQueryPort.CompareTo(other.m_usQueryPort) + this.m_usConnectionPort.CompareTo(other.m_usConnectionPort);
		}

		// Token: 0x04000B1D RID: 2845
		private ushort m_usConnectionPort;

		// Token: 0x04000B1E RID: 2846
		private ushort m_usQueryPort;

		// Token: 0x04000B1F RID: 2847
		private uint m_unIP;
	}
}
