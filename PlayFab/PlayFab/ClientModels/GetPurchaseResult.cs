using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000330 RID: 816
	[Serializable]
	public class GetPurchaseResult : PlayFabResultCommon
	{
		// Token: 0x04001145 RID: 4421
		public string OrderId;

		// Token: 0x04001146 RID: 4422
		public string PaymentProvider;

		// Token: 0x04001147 RID: 4423
		public DateTime PurchaseDate;

		// Token: 0x04001148 RID: 4424
		public string TransactionId;

		// Token: 0x04001149 RID: 4425
		public string TransactionStatus;
	}
}
