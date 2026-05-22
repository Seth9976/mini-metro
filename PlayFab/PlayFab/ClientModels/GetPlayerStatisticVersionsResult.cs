using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200030E RID: 782
	[Serializable]
	public class GetPlayerStatisticVersionsResult : PlayFabResultCommon
	{
		// Token: 0x0400111D RID: 4381
		public List<PlayerStatisticVersion> StatisticVersions;
	}
}
