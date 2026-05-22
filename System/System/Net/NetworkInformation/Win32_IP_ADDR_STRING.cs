using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200057F RID: 1407
	internal struct Win32_IP_ADDR_STRING
	{
		// Token: 0x04001872 RID: 6258
		public IntPtr Next;

		// Token: 0x04001873 RID: 6259
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
		public string IpAddress;

		// Token: 0x04001874 RID: 6260
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
		public string IpMask;

		// Token: 0x04001875 RID: 6261
		public uint Context;
	}
}
