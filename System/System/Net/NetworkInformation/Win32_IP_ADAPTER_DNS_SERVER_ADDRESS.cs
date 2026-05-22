using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000581 RID: 1409
	internal struct Win32_IP_ADAPTER_DNS_SERVER_ADDRESS
	{
		// Token: 0x04001878 RID: 6264
		public Win32LengthFlagsUnion LengthFlags;

		// Token: 0x04001879 RID: 6265
		public IntPtr Next;

		// Token: 0x0400187A RID: 6266
		public Win32_SOCKET_ADDRESS Address;
	}
}
