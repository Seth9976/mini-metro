using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200003A RID: 58
	[CallbackIdentity(336)]
	[StructLayout(0, Pack = 4)]
	public struct FriendRichPresenceUpdate_t
	{
		// Token: 0x04000035 RID: 53
		public const int k_iCallback = 336;

		// Token: 0x04000036 RID: 54
		public CSteamID m_steamIDFriend;

		// Token: 0x04000037 RID: 55
		public AppId_t m_nAppID;
	}
}
