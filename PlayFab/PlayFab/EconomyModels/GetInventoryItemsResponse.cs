using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001E7 RID: 487
	[Serializable]
	public class GetInventoryItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000A7D RID: 2685
		public string ContinuationToken;

		// Token: 0x04000A7E RID: 2686
		public List<InventoryItem> Items;
	}
}
