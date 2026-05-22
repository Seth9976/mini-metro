using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002FD RID: 765
	[Serializable]
	public class GetLeaderboardRequest : PlayFabRequestCommon
	{
		// Token: 0x040010E3 RID: 4323
		public Dictionary<string, string> CustomTags;

		// Token: 0x040010E4 RID: 4324
		public int? MaxResultsCount;

		// Token: 0x040010E5 RID: 4325
		public PlayerProfileViewConstraints ProfileConstraints;

		// Token: 0x040010E6 RID: 4326
		public int StartPosition;

		// Token: 0x040010E7 RID: 4327
		public string StatisticName;

		// Token: 0x040010E8 RID: 4328
		public int? Version;
	}
}
