using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A3 RID: 163
	[CallbackIdentity(1252)]
	[StructLayout(0, Pack = 8)]
	public struct SteamNetworkingMessagesSessionFailed_t
	{
		// Token: 0x040001A8 RID: 424
		public const int k_iCallback = 1252;

		// Token: 0x040001A9 RID: 425
		public SteamNetConnectionInfo_t m_info;
	}
}
