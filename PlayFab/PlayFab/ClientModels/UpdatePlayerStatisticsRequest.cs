using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003FA RID: 1018
	[Serializable]
	public class UpdatePlayerStatisticsRequest : PlayFabRequestCommon
	{
		// Token: 0x040013FD RID: 5117
		public Dictionary<string, string> CustomTags;

		// Token: 0x040013FE RID: 5118
		public List<StatisticUpdate> Statistics;
	}
}
