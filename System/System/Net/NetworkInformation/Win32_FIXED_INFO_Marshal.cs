using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000578 RID: 1400
	internal struct Win32_FIXED_INFO_Marshal
	{
		// Token: 0x04001827 RID: 6183
		[FixedBuffer(typeof(byte), 132)]
		public Win32_FIXED_INFO_Marshal.<HostName>e__FixedBuffer HostName;

		// Token: 0x04001828 RID: 6184
		[FixedBuffer(typeof(byte), 132)]
		public Win32_FIXED_INFO_Marshal.<DomainName>e__FixedBuffer DomainName;

		// Token: 0x04001829 RID: 6185
		public IntPtr CurrentDnsServer;

		// Token: 0x0400182A RID: 6186
		public Win32_IP_ADDR_STRING DnsServerList;

		// Token: 0x0400182B RID: 6187
		public NetBiosNodeType NodeType;

		// Token: 0x0400182C RID: 6188
		[FixedBuffer(typeof(byte), 260)]
		public Win32_FIXED_INFO_Marshal.<ScopeId>e__FixedBuffer ScopeId;

		// Token: 0x0400182D RID: 6189
		public uint EnableRouting;

		// Token: 0x0400182E RID: 6190
		public uint EnableProxy;

		// Token: 0x0400182F RID: 6191
		public uint EnableDns;

		// Token: 0x02000579 RID: 1401
		[UnsafeValueType]
		[CompilerGenerated]
		[StructLayout(0, Size = 132)]
		public struct <HostName>e__FixedBuffer
		{
			// Token: 0x04001830 RID: 6192
			public byte FixedElementField;
		}

		// Token: 0x0200057A RID: 1402
		[UnsafeValueType]
		[CompilerGenerated]
		[StructLayout(0, Size = 132)]
		public struct <DomainName>e__FixedBuffer
		{
			// Token: 0x04001831 RID: 6193
			public byte FixedElementField;
		}

		// Token: 0x0200057B RID: 1403
		[CompilerGenerated]
		[UnsafeValueType]
		[StructLayout(0, Size = 260)]
		public struct <ScopeId>e__FixedBuffer
		{
			// Token: 0x04001832 RID: 6194
			public byte FixedElementField;
		}
	}
}
