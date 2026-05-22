using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200007B RID: 123
	[CallbackIdentity(506)]
	[StructLayout(0, Pack = 8)]
	public struct LobbyChatUpdate_t
	{
		// Token: 0x04000135 RID: 309
		public const int k_iCallback = 506;

		// Token: 0x04000136 RID: 310
		public ulong m_ulSteamIDLobby;

		// Token: 0x04000137 RID: 311
		public ulong m_ulSteamIDUserChanged;

		// Token: 0x04000138 RID: 312
		public ulong m_ulSteamIDMakingChange;

		// Token: 0x04000139 RID: 313
		public uint m_rgfChatMemberStateChange;
	}
}
