using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200007A RID: 122
	[CallbackIdentity(505)]
	[StructLayout(0, Pack = 8)]
	public struct LobbyDataUpdate_t
	{
		// Token: 0x04000131 RID: 305
		public const int k_iCallback = 505;

		// Token: 0x04000132 RID: 306
		public ulong m_ulSteamIDLobby;

		// Token: 0x04000133 RID: 307
		public ulong m_ulSteamIDMember;

		// Token: 0x04000134 RID: 308
		public byte m_bSuccess;
	}
}
