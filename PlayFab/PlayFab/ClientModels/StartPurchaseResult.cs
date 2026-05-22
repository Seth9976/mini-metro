using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003C0 RID: 960
	[Serializable]
	public class StartPurchaseResult : PlayFabResultCommon
	{
		// Token: 0x04001369 RID: 4969
		public List<CartItem> Contents;

		// Token: 0x0400136A RID: 4970
		public string OrderId;

		// Token: 0x0400136B RID: 4971
		public List<PaymentOption> PaymentOptions;

		// Token: 0x0400136C RID: 4972
		public Dictionary<string, int> VirtualCurrencyBalances;
	}
}
