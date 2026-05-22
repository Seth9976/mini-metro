using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000571 RID: 1393
	internal class Win32IPInterfaceProperties2 : IPInterfaceProperties
	{
		// Token: 0x0600258D RID: 9613 RVA: 0x00096F61 File Offset: 0x00095161
		public Win32IPInterfaceProperties2(Win32_IP_ADAPTER_ADDRESSES addr, Win32_MIB_IFROW mib4, Win32_MIB_IFROW mib6)
		{
			this.addr = addr;
			this.mib4 = mib4;
			this.mib6 = mib6;
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x0600258E RID: 9614 RVA: 0x00096F7E File Offset: 0x0009517E
		public override IPAddressCollection DnsAddresses
		{
			get
			{
				return Win32IPAddressCollection.FromDnsServer(this.addr.FirstDnsServerAddress);
			}
		}

		// Token: 0x04001813 RID: 6163
		private readonly Win32_IP_ADAPTER_ADDRESSES addr;

		// Token: 0x04001814 RID: 6164
		private readonly Win32_MIB_IFROW mib4;

		// Token: 0x04001815 RID: 6165
		private readonly Win32_MIB_IFROW mib6;
	}
}
