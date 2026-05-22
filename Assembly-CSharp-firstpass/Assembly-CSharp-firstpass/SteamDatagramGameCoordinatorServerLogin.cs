using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000170 RID: 368
	[StructLayout(0, Pack = 8)]
	public struct SteamDatagramGameCoordinatorServerLogin
	{
		// Token: 0x04000A83 RID: 2691
		public SteamNetworkingIdentity m_identity;

		// Token: 0x04000A84 RID: 2692
		public SteamDatagramHostedAddress m_routing;

		// Token: 0x04000A85 RID: 2693
		public AppId_t m_nAppID;

		// Token: 0x04000A86 RID: 2694
		public RTime32 m_rtime;

		// Token: 0x04000A87 RID: 2695
		public int m_cbAppData;

		// Token: 0x04000A88 RID: 2696
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2048)]
		public byte[] m_appData;
	}
}
