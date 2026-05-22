using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000215 RID: 533
	[Serializable]
	public class RedeemPlayStationStoreInventoryItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000B15 RID: 2837
		public List<RedemptionFailure> Failed;

		// Token: 0x04000B16 RID: 2838
		public List<RedemptionSuccess> Succeeded;

		// Token: 0x04000B17 RID: 2839
		public List<string> TransactionIds;
	}
}
