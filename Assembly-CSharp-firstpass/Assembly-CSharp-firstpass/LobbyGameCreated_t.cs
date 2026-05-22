using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200007D RID: 125
	[CallbackIdentity(509)]
	[StructLayout(0, Pack = 8)]
	public struct LobbyGameCreated_t
	{
		// Token: 0x0400013F RID: 319
		public const int k_iCallback = 509;

		// Token: 0x04000140 RID: 320
		public ulong m_ulSteamIDLobby;

		// Token: 0x04000141 RID: 321
		public ulong m_ulSteamIDGameServer;

		// Token: 0x04000142 RID: 322
		public uint m_unIP;

		// Token: 0x04000143 RID: 323
		public ushort m_usPort;
	}
}
