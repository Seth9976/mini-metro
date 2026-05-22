using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200041D RID: 1053
	[Serializable]
	public class ValidateGooglePlayPurchaseResult : PlayFabResultCommon
	{
		// Token: 0x0400147C RID: 5244
		public List<PurchaseReceiptFulfillment> Fulfillments;
	}
}
