using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200039A RID: 922
	[Serializable]
	public class PurchaseReceiptFulfillment : PlayFabBaseModel
	{
		// Token: 0x04001304 RID: 4868
		public List<ItemInstance> FulfilledItems;

		// Token: 0x04001305 RID: 4869
		public string RecordedPriceSource;

		// Token: 0x04001306 RID: 4870
		public string RecordedTransactionCurrency;

		// Token: 0x04001307 RID: 4871
		public uint? RecordedTransactionTotal;
	}
}
