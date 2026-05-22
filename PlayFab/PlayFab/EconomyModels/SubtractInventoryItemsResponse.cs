using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200022E RID: 558
	[Serializable]
	public class SubtractInventoryItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000B6D RID: 2925
		public string IdempotencyId;

		// Token: 0x04000B6E RID: 2926
		public List<string> TransactionIds;
	}
}
