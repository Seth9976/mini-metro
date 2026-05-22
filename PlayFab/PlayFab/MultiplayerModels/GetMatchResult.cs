using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C6 RID: 198
	[Serializable]
	public class GetMatchResult : PlayFabResultCommon
	{
		// Token: 0x040005C4 RID: 1476
		public string ArrangementString;

		// Token: 0x040005C5 RID: 1477
		public string MatchId;

		// Token: 0x040005C6 RID: 1478
		public List<MatchmakingPlayerWithTeamAssignment> Members;

		// Token: 0x040005C7 RID: 1479
		public List<string> RegionPreferences;

		// Token: 0x040005C8 RID: 1480
		public ServerDetails ServerDetails;
	}
}
