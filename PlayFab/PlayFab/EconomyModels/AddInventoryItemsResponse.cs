using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001B3 RID: 435
	[Serializable]
	public class AddInventoryItemsResponse : PlayFabResultCommon
	{
		// Token: 0x040008E4 RID: 2276
		public string IdempotencyId;

		// Token: 0x040008E5 RID: 2277
		public List<string> TransactionIds;
	}
}
