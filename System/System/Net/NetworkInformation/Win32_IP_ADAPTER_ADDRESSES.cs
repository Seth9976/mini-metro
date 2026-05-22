using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200057D RID: 1405
	[StructLayout(0, CharSet = CharSet.Unicode)]
	internal struct Win32_IP_ADAPTER_ADDRESSES
	{
		// Token: 0x04001836 RID: 6198
		public AlignmentUnion Alignment;

		// Token: 0x04001837 RID: 6199
		public IntPtr Next;

		// Token: 0x04001838 RID: 6200
		[MarshalAs(UnmanagedType.LPStr)]
		public string AdapterName;

		// Token: 0x04001839 RID: 6201
		public IntPtr FirstUnicastAddress;

		// Token: 0x0400183A RID: 6202
		public IntPtr FirstAnycastAddress;

		// Token: 0x0400183B RID: 6203
		public IntPtr FirstMulticastAddress;

		// Token: 0x0400183C RID: 6204
		public IntPtr FirstDnsServerAddress;

		// Token: 0x0400183D RID: 6205
		public string DnsSuffix;

		// Token: 0x0400183E RID: 6206
		public string Description;

		// Token: 0x0400183F RID: 6207
		public string FriendlyName;

		// Token: 0x04001840 RID: 6208
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public byte[] PhysicalAddress;

		// Token: 0x04001841 RID: 6209
		public uint PhysicalAddressLength;

		// Token: 0x04001842 RID: 6210
		public uint Flags;

		// Token: 0x04001843 RID: 6211
		public uint Mtu;

		// Token: 0x04001844 RID: 6212
		public NetworkInterfaceType IfType;

		// Token: 0x04001845 RID: 6213
		public OperationalStatus OperStatus;

		// Token: 0x04001846 RID: 6214
		public int Ipv6IfIndex;

		// Token: 0x04001847 RID: 6215
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public uint[] ZoneIndices;

		// Token: 0x04001848 RID: 6216
		public IntPtr FirstPrefix;

		// Token: 0x04001849 RID: 6217
		public ulong TransmitLinkSpeed;

		// Token: 0x0400184A RID: 6218
		public ulong ReceiveLinkSpeed;

		// Token: 0x0400184B RID: 6219
		public IntPtr FirstWinsServerAddress;

		// Token: 0x0400184C RID: 6220
		public IntPtr FirstGatewayAddress;

		// Token: 0x0400184D RID: 6221
		public uint Ipv4Metric;

		// Token: 0x0400184E RID: 6222
		public uint Ipv6Metric;

		// Token: 0x0400184F RID: 6223
		public ulong Luid;

		// Token: 0x04001850 RID: 6224
		public Win32_SOCKET_ADDRESS Dhcpv4Server;

		// Token: 0x04001851 RID: 6225
		public uint CompartmentId;

		// Token: 0x04001852 RID: 6226
		public ulong NetworkGuid;

		// Token: 0x04001853 RID: 6227
		public int ConnectionType;

		// Token: 0x04001854 RID: 6228
		public int TunnelType;

		// Token: 0x04001855 RID: 6229
		public Win32_SOCKET_ADDRESS Dhcpv6Server;

		// Token: 0x04001856 RID: 6230
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 130)]
		public byte[] Dhcpv6ClientDuid;

		// Token: 0x04001857 RID: 6231
		public ulong Dhcpv6ClientDuidLength;

		// Token: 0x04001858 RID: 6232
		public ulong Dhcpv6Iaid;

		// Token: 0x04001859 RID: 6233
		public IntPtr FirstDnsSuffix;
	}
}
