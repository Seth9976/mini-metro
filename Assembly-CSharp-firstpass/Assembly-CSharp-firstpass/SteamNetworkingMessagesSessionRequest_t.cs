using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A2 RID: 162
	[CallbackIdentity(1251)]
	[StructLayout(0, Pack = 8)]
	public struct SteamNetworkingMessagesSessionRequest_t
	{
		// Token: 0x040001A6 RID: 422
		public const int k_iCallback = 1251;

		// Token: 0x040001A7 RID: 423
		public SteamNetworkingIdentity m_identityRemote;
	}
}
