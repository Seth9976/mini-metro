using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200003C RID: 60
	[CallbackIdentity(338)]
	[StructLayout(0, Pack = 4)]
	public struct GameConnectedClanChatMsg_t
	{
		// Token: 0x0400003B RID: 59
		public const int k_iCallback = 338;

		// Token: 0x0400003C RID: 60
		public CSteamID m_steamIDClanChat;

		// Token: 0x0400003D RID: 61
		public CSteamID m_steamIDUser;

		// Token: 0x0400003E RID: 62
		public int m_iMessageID;
	}
}
