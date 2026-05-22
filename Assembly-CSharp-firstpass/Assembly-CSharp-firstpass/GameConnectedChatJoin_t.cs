using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200003D RID: 61
	[CallbackIdentity(339)]
	[StructLayout(0, Pack = 8)]
	public struct GameConnectedChatJoin_t
	{
		// Token: 0x0400003F RID: 63
		public const int k_iCallback = 339;

		// Token: 0x04000040 RID: 64
		public CSteamID m_steamIDClanChat;

		// Token: 0x04000041 RID: 65
		public CSteamID m_steamIDUser;
	}
}
