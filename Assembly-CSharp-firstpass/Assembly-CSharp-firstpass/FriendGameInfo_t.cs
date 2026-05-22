using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000164 RID: 356
	[StructLayout(0, Pack = 8)]
	public struct FriendGameInfo_t
	{
		// Token: 0x04000A39 RID: 2617
		public CGameID m_gameID;

		// Token: 0x04000A3A RID: 2618
		public uint m_unGameIP;

		// Token: 0x04000A3B RID: 2619
		public ushort m_usGamePort;

		// Token: 0x04000A3C RID: 2620
		public ushort m_usQueryPort;

		// Token: 0x04000A3D RID: 2621
		public CSteamID m_steamIDLobby;
	}
}
