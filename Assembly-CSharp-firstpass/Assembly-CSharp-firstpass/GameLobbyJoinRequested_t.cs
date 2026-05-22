using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000037 RID: 55
	[CallbackIdentity(333)]
	[StructLayout(0, Pack = 8)]
	public struct GameLobbyJoinRequested_t
	{
		// Token: 0x04000029 RID: 41
		public const int k_iCallback = 333;

		// Token: 0x0400002A RID: 42
		public CSteamID m_steamIDLobby;

		// Token: 0x0400002B RID: 43
		public CSteamID m_steamIDFriend;
	}
}
