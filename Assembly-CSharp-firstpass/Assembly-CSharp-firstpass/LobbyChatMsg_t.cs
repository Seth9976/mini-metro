using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200007C RID: 124
	[CallbackIdentity(507)]
	[StructLayout(0, Pack = 8)]
	public struct LobbyChatMsg_t
	{
		// Token: 0x0400013A RID: 314
		public const int k_iCallback = 507;

		// Token: 0x0400013B RID: 315
		public ulong m_ulSteamIDLobby;

		// Token: 0x0400013C RID: 316
		public ulong m_ulSteamIDUser;

		// Token: 0x0400013D RID: 317
		public byte m_eChatEntryType;

		// Token: 0x0400013E RID: 318
		public uint m_iChatID;
	}
}
