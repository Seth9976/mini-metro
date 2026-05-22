using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200020F RID: 527
	[Serializable]
	public class RedeemGooglePlayInventoryItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000AFE RID: 2814
		public List<RedemptionFailure> Failed;

		// Token: 0x04000AFF RID: 2815
		public List<RedemptionSuccess> Succeeded;

		// Token: 0x04000B00 RID: 2816
		public List<string> TransactionIds;
	}
}
