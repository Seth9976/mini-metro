using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A9 RID: 169
	[CallbackIdentity(5702)]
	[StructLayout(0, Pack = 8)]
	public struct SteamRemotePlaySessionDisconnected_t
	{
		// Token: 0x040001BA RID: 442
		public const int k_iCallback = 5702;

		// Token: 0x040001BB RID: 443
		public RemotePlaySessionID_t m_unSessionID;
	}
}
