using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000421 RID: 1057
	[Serializable]
	public class ValidateWindowsReceiptResult : PlayFabResultCommon
	{
		// Token: 0x04001488 RID: 5256
		public List<PurchaseReceiptFulfillment> Fulfillments;
	}
}
