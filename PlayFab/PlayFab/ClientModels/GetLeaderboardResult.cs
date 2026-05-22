using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002FE RID: 766
	[Serializable]
	public class GetLeaderboardResult : PlayFabResultCommon
	{
		// Token: 0x040010E9 RID: 4329
		public List<PlayerLeaderboardEntry> Leaderboard;

		// Token: 0x040010EA RID: 4330
		public DateTime? NextReset;

		// Token: 0x040010EB RID: 4331
		public int Version;
	}
}
