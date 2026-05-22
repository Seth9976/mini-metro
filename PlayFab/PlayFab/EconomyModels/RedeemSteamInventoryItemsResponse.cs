using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000217 RID: 535
	[Serializable]
	public class RedeemSteamInventoryItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000B1B RID: 2843
		public List<RedemptionFailure> Failed;

		// Token: 0x04000B1C RID: 2844
		public List<RedemptionSuccess> Succeeded;

		// Token: 0x04000B1D RID: 2845
		public List<string> TransactionIds;
	}
}
