using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A9 RID: 681
	[Serializable]
	public class AdRewardResults : PlayFabBaseModel
	{
		// Token: 0x04000E2E RID: 3630
		public List<AdRewardItemGranted> GrantedItems;

		// Token: 0x04000E2F RID: 3631
		public Dictionary<string, int> GrantedVirtualCurrencies;

		// Token: 0x04000E30 RID: 3632
		public Dictionary<string, int> IncrementedStatistics;
	}
}
