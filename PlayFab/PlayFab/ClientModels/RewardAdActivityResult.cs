using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003B5 RID: 949
	[Serializable]
	public class RewardAdActivityResult : PlayFabResultCommon
	{
		// Token: 0x04001347 RID: 4935
		public string AdActivityEventId;

		// Token: 0x04001348 RID: 4936
		public List<string> DebugResults;

		// Token: 0x04001349 RID: 4937
		public string PlacementId;

		// Token: 0x0400134A RID: 4938
		public string PlacementName;

		// Token: 0x0400134B RID: 4939
		public int? PlacementViewsRemaining;

		// Token: 0x0400134C RID: 4940
		public double? PlacementViewsResetMinutes;

		// Token: 0x0400134D RID: 4941
		public AdRewardResults RewardResults;
	}
}
