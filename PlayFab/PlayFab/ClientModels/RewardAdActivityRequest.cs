using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003B4 RID: 948
	[Serializable]
	public class RewardAdActivityRequest : PlayFabRequestCommon
	{
		// Token: 0x04001344 RID: 4932
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001345 RID: 4933
		public string PlacementId;

		// Token: 0x04001346 RID: 4934
		public string RewardId;
	}
}
