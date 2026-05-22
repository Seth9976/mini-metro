using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000582 RID: 1410
	internal struct Win32_SOCKADDR
	{
		// Token: 0x0400187B RID: 6267
		public ushort AddressFamily;

		// Token: 0x0400187C RID: 6268
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 28)]
		public byte[] AddressData;
	}
}
