using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200041F RID: 1055
	[Serializable]
	public class ValidateIOSReceiptResult : PlayFabResultCommon
	{
		// Token: 0x04001482 RID: 5250
		public List<PurchaseReceiptFulfillment> Fulfillments;
	}
}
