using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000080 RID: 128
	[CallbackIdentity(513)]
	[StructLayout(0, Pack = 8)]
	public struct LobbyCreated_t
	{
		// Token: 0x0400014A RID: 330
		public const int k_iCallback = 513;

		// Token: 0x0400014B RID: 331
		public EResult m_eResult;

		// Token: 0x0400014C RID: 332
		public ulong m_ulSteamIDLobby;
	}
}
