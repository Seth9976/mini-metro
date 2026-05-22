using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002FA RID: 762
	[Serializable]
	public class GetLeaderboardAroundPlayerResult : PlayFabResultCommon
	{
		// Token: 0x040010DE RID: 4318
		public List<PlayerLeaderboardEntry> Leaderboard;

		// Token: 0x040010DF RID: 4319
		public DateTime? NextReset;

		// Token: 0x040010E0 RID: 4320
		public int Version;
	}
}
