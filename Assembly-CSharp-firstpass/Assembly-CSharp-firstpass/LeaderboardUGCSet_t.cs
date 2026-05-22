using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000F1 RID: 241
	[CallbackIdentity(1111)]
	[StructLayout(0, Pack = 8)]
	public struct LeaderboardUGCSet_t
	{
		// Token: 0x040002E6 RID: 742
		public const int k_iCallback = 1111;

		// Token: 0x040002E7 RID: 743
		public EResult m_eResult;

		// Token: 0x040002E8 RID: 744
		public SteamLeaderboard_t m_hSteamLeaderboard;
	}
}
