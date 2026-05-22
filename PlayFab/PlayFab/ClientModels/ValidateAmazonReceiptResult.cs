using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200041B RID: 1051
	[Serializable]
	public class ValidateAmazonReceiptResult : PlayFabResultCommon
	{
		// Token: 0x04001475 RID: 5237
		public List<PurchaseReceiptFulfillment> Fulfillments;
	}
}
