using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000040 RID: 64
	[CallbackIdentity(342)]
	[StructLayout(0, Pack = 4)]
	public struct JoinClanChatRoomCompletionResult_t
	{
		// Token: 0x04000049 RID: 73
		public const int k_iCallback = 342;

		// Token: 0x0400004A RID: 74
		public CSteamID m_steamIDClanChat;

		// Token: 0x0400004B RID: 75
		public EChatRoomEnterResponse m_eChatRoomEnterResponse;
	}
}
