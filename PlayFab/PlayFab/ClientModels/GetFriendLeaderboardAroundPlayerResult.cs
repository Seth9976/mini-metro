using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F3 RID: 755
	[Serializable]
	public class GetFriendLeaderboardAroundPlayerResult : PlayFabResultCommon
	{
		// Token: 0x040010C0 RID: 4288
		public List<PlayerLeaderboardEntry> Leaderboard;

		// Token: 0x040010C1 RID: 4289
		public DateTime? NextReset;

		// Token: 0x040010C2 RID: 4290
		public int Version;
	}
}
