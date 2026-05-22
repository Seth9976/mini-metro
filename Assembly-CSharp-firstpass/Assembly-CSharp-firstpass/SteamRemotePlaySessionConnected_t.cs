using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A8 RID: 168
	[CallbackIdentity(5701)]
	[StructLayout(0, Pack = 8)]
	public struct SteamRemotePlaySessionConnected_t
	{
		// Token: 0x040001B8 RID: 440
		public const int k_iCallback = 5701;

		// Token: 0x040001B9 RID: 441
		public RemotePlaySessionID_t m_unSessionID;
	}
}
