using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001B2 RID: 434
	[Serializable]
	public class AddInventoryItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x040008DE RID: 2270
		public int Amount;

		// Token: 0x040008DF RID: 2271
		public string CollectionId;

		// Token: 0x040008E0 RID: 2272
		public Dictionary<string, string> CustomTags;

		// Token: 0x040008E1 RID: 2273
		public EntityKey Entity;

		// Token: 0x040008E2 RID: 2274
		public string IdempotencyId;

		// Token: 0x040008E3 RID: 2275
		public InventoryItemReference Item;
	}
}
