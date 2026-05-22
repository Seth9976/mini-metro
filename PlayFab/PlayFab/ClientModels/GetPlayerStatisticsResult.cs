using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200030C RID: 780
	[Serializable]
	public class GetPlayerStatisticsResult : PlayFabResultCommon
	{
		// Token: 0x0400111A RID: 4378
		public List<StatisticValue> Statistics;
	}
}
