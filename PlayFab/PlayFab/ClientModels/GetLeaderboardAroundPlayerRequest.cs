using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F9 RID: 761
	[Serializable]
	public class GetLeaderboardAroundPlayerRequest : PlayFabRequestCommon
	{
		// Token: 0x040010D8 RID: 4312
		public Dictionary<string, string> CustomTags;

		// Token: 0x040010D9 RID: 4313
		public int? MaxResultsCount;

		// Token: 0x040010DA RID: 4314
		public string PlayFabId;

		// Token: 0x040010DB RID: 4315
		public PlayerProfileViewConstraints ProfileConstraints;

		// Token: 0x040010DC RID: 4316
		public string StatisticName;

		// Token: 0x040010DD RID: 4317
		public int? Version;
	}
}
