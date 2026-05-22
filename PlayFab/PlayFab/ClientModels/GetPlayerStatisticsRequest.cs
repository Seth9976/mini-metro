using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200030B RID: 779
	[Serializable]
	public class GetPlayerStatisticsRequest : PlayFabRequestCommon
	{
		// Token: 0x04001117 RID: 4375
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001118 RID: 4376
		public List<string> StatisticNames;

		// Token: 0x04001119 RID: 4377
		public List<StatisticNameVersion> StatisticNameVersions;
	}
}
