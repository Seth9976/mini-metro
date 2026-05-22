using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000078 RID: 120
	[CallbackIdentity(503)]
	[StructLayout(0, Pack = 8)]
	public struct LobbyInvite_t
	{
		// Token: 0x04000128 RID: 296
		public const int k_iCallback = 503;

		// Token: 0x04000129 RID: 297
		public ulong m_ulSteamIDUser;

		// Token: 0x0400012A RID: 298
		public ulong m_ulSteamIDLobby;

		// Token: 0x0400012B RID: 299
		public ulong m_ulGameID;
	}
}
