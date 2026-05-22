using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000574 RID: 1396
	internal sealed class Win32NetworkInterface2 : NetworkInterface
	{
		// Token: 0x06002594 RID: 9620
		[DllImport("iphlpapi.dll", SetLastError = true)]
		private static extern int GetIfEntry(ref Win32_MIB_IFROW row);

		// Token: 0x06002595 RID: 9621 RVA: 0x00097084 File Offset: 0x00095284
		internal Win32NetworkInterface2(Win32_IP_ADAPTER_ADDRESSES addr)
		{
			this.addr = addr;
			this.mib4 = default(Win32_MIB_IFROW);
			this.mib4.Index = addr.Alignment.IfIndex;
			if (Win32NetworkInterface2.GetIfEntry(ref this.mib4) != 0)
			{
				this.mib4.Index = -1;
			}
			this.mib6 = default(Win32_MIB_IFROW);
			this.mib6.Index = addr.Ipv6IfIndex;
			if (Win32NetworkInterface2.GetIfEntry(ref this.mib6) != 0)
			{
				this.mib6.Index = -1;
			}
			this.ip4stats = new Win32IPv4InterfaceStatistics(this.mib4);
			this.ip_if_props = new Win32IPInterfaceProperties2(addr, this.mib4, this.mib6);
		}

		// Token: 0x06002596 RID: 9622 RVA: 0x00097138 File Offset: 0x00095338
		public override IPInterfaceProperties GetIPProperties()
		{
			return this.ip_if_props;
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06002597 RID: 9623 RVA: 0x00097140 File Offset: 0x00095340
		public override NetworkInterfaceType NetworkInterfaceType
		{
			get
			{
				return this.addr.IfType;
			}
		}

		// Token: 0x04001817 RID: 6167
		private Win32_IP_ADAPTER_ADDRESSES addr;

		// Token: 0x04001818 RID: 6168
		private Win32_MIB_IFROW mib4;

		// Token: 0x04001819 RID: 6169
		private Win32_MIB_IFROW mib6;

		// Token: 0x0400181A RID: 6170
		private Win32IPv4InterfaceStatistics ip4stats;

		// Token: 0x0400181B RID: 6171
		private IPInterfaceProperties ip_if_props;
	}
}
