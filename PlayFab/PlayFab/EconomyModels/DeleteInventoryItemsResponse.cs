using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001D0 RID: 464
	[Serializable]
	public class DeleteInventoryItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000A3D RID: 2621
		public string IdempotencyId;

		// Token: 0x04000A3E RID: 2622
		public List<string> TransactionIds;
	}
}
