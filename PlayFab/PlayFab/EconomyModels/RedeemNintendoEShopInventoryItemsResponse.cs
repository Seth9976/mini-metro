using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000213 RID: 531
	[Serializable]
	public class RedeemNintendoEShopInventoryItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000B0D RID: 2829
		public List<RedemptionFailure> Failed;

		// Token: 0x04000B0E RID: 2830
		public List<RedemptionSuccess> Succeeded;

		// Token: 0x04000B0F RID: 2831
		public List<string> TransactionIds;
	}
}
