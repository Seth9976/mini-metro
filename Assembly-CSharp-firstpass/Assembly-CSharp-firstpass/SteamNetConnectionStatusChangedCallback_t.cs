using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A4 RID: 164
	[CallbackIdentity(1221)]
	[StructLayout(0, Pack = 8)]
	public struct SteamNetConnectionStatusChangedCallback_t
	{
		// Token: 0x040001AA RID: 426
		public const int k_iCallback = 1221;

		// Token: 0x040001AB RID: 427
		public HSteamNetConnection m_hConn;

		// Token: 0x040001AC RID: 428
		public SteamNetConnectionInfo_t m_info;

		// Token: 0x040001AD RID: 429
		public ESteamNetworkingConnectionState m_eOldState;
	}
}
