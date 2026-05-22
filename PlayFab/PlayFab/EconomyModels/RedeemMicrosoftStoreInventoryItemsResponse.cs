using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000211 RID: 529
	[Serializable]
	public class RedeemMicrosoftStoreInventoryItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000B06 RID: 2822
		public List<RedemptionFailure> Failed;

		// Token: 0x04000B07 RID: 2823
		public List<RedemptionSuccess> Succeeded;

		// Token: 0x04000B08 RID: 2824
		public List<string> TransactionIds;
	}
}
