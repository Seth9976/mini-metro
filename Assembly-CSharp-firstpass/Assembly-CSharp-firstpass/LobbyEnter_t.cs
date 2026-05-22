using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000079 RID: 121
	[CallbackIdentity(504)]
	[StructLayout(0, Pack = 8)]
	public struct LobbyEnter_t
	{
		// Token: 0x0400012C RID: 300
		public const int k_iCallback = 504;

		// Token: 0x0400012D RID: 301
		public ulong m_ulSteamIDLobby;

		// Token: 0x0400012E RID: 302
		public uint m_rgfChatPermissions;

		// Token: 0x0400012F RID: 303
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bLocked;

		// Token: 0x04000130 RID: 304
		public uint m_EChatRoomEnterResponse;
	}
}
