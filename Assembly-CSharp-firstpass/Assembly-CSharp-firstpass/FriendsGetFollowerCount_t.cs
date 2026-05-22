using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000042 RID: 66
	[CallbackIdentity(344)]
	[StructLayout(0, Pack = 4)]
	public struct FriendsGetFollowerCount_t
	{
		// Token: 0x0400004F RID: 79
		public const int k_iCallback = 344;

		// Token: 0x04000050 RID: 80
		public EResult m_eResult;

		// Token: 0x04000051 RID: 81
		public CSteamID m_steamID;

		// Token: 0x04000052 RID: 82
		public int m_nCount;
	}
}
