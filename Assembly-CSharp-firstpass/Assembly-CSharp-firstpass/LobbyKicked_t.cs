using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200007F RID: 127
	[CallbackIdentity(512)]
	[StructLayout(0, Pack = 8)]
	public struct LobbyKicked_t
	{
		// Token: 0x04000146 RID: 326
		public const int k_iCallback = 512;

		// Token: 0x04000147 RID: 327
		public ulong m_ulSteamIDLobby;

		// Token: 0x04000148 RID: 328
		public ulong m_ulSteamIDAdmin;

		// Token: 0x04000149 RID: 329
		public byte m_bKickedDueToDisconnect;
	}
}
