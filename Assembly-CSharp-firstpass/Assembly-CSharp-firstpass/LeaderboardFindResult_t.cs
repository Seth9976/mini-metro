using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000EA RID: 234
	[CallbackIdentity(1104)]
	[StructLayout(0, Pack = 8)]
	public struct LeaderboardFindResult_t
	{
		// Token: 0x040002CB RID: 715
		public const int k_iCallback = 1104;

		// Token: 0x040002CC RID: 716
		public SteamLeaderboard_t m_hSteamLeaderboard;

		// Token: 0x040002CD RID: 717
		public byte m_bLeaderboardFound;
	}
}
