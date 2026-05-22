using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200023A RID: 570
	[Serializable]
	public class UpdateInventoryItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000B8E RID: 2958
		public string IdempotencyId;

		// Token: 0x04000B8F RID: 2959
		public List<string> TransactionIds;
	}
}
