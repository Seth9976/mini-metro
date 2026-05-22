using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000208 RID: 520
	[Serializable]
	public class PurchaseInventoryItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000AE7 RID: 2791
		public string IdempotencyId;

		// Token: 0x04000AE8 RID: 2792
		public List<string> TransactionIds;
	}
}
