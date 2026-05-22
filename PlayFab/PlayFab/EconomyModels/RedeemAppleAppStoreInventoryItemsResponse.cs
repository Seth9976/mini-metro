using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200020D RID: 525
	[Serializable]
	public class RedeemAppleAppStoreInventoryItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000AF7 RID: 2807
		public List<RedemptionFailure> Failed;

		// Token: 0x04000AF8 RID: 2808
		public List<RedemptionSuccess> Succeeded;

		// Token: 0x04000AF9 RID: 2809
		public List<string> TransactionIds;
	}
}
