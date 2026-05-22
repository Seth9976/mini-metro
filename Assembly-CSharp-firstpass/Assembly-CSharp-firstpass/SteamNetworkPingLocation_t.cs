using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000173 RID: 371
	[StructLayout(0, Pack = 8)]
	public struct SteamNetworkPingLocation_t
	{
		// Token: 0x04000AA3 RID: 2723
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] m_data;
	}
}
