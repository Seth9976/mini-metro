using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000577 RID: 1399
	internal struct Win32_FIXED_INFO
	{
		// Token: 0x0400181E RID: 6174
		public string HostName;

		// Token: 0x0400181F RID: 6175
		public string DomainName;

		// Token: 0x04001820 RID: 6176
		public IntPtr CurrentDnsServer;

		// Token: 0x04001821 RID: 6177
		public Win32_IP_ADDR_STRING DnsServerList;

		// Token: 0x04001822 RID: 6178
		public NetBiosNodeType NodeType;

		// Token: 0x04001823 RID: 6179
		public string ScopeId;

		// Token: 0x04001824 RID: 6180
		public uint EnableRouting;

		// Token: 0x04001825 RID: 6181
		public uint EnableProxy;

		// Token: 0x04001826 RID: 6182
		public uint EnableDns;
	}
}
