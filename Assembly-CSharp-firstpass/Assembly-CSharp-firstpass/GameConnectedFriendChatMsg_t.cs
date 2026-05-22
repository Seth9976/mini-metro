using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000041 RID: 65
	[CallbackIdentity(343)]
	[StructLayout(0, Pack = 4)]
	public struct GameConnectedFriendChatMsg_t
	{
		// Token: 0x0400004C RID: 76
		public const int k_iCallback = 343;

		// Token: 0x0400004D RID: 77
		public CSteamID m_steamIDUser;

		// Token: 0x0400004E RID: 78
		public int m_iMessageID;
	}
}
