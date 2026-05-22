using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003B3 RID: 947
	[Serializable]
	public class RestoreIOSPurchasesResult : PlayFabResultCommon
	{
		// Token: 0x04001343 RID: 4931
		public List<PurchaseReceiptFulfillment> Fulfillments;
	}
}
