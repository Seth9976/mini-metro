using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000390 RID: 912
	[Serializable]
	public class PayForPurchaseResult : PlayFabResultCommon
	{
		// Token: 0x040012BA RID: 4794
		public uint CreditApplied;

		// Token: 0x040012BB RID: 4795
		public string OrderId;

		// Token: 0x040012BC RID: 4796
		public string ProviderData;

		// Token: 0x040012BD RID: 4797
		public string ProviderToken;

		// Token: 0x040012BE RID: 4798
		public string PurchaseConfirmationPageURL;

		// Token: 0x040012BF RID: 4799
		public string PurchaseCurrency;

		// Token: 0x040012C0 RID: 4800
		public uint PurchasePrice;

		// Token: 0x040012C1 RID: 4801
		public TransactionStatus? Status;

		// Token: 0x040012C2 RID: 4802
		public Dictionary<string, int> VCAmount;

		// Token: 0x040012C3 RID: 4803
		public Dictionary<string, int> VirtualCurrency;
	}
}
