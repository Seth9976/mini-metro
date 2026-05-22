using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000207 RID: 519
	[Serializable]
	public class PurchaseInventoryItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000ADE RID: 2782
		public int Amount;

		// Token: 0x04000ADF RID: 2783
		public string CollectionId;

		// Token: 0x04000AE0 RID: 2784
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000AE1 RID: 2785
		public bool DeleteEmptyStacks;

		// Token: 0x04000AE2 RID: 2786
		public EntityKey Entity;

		// Token: 0x04000AE3 RID: 2787
		public string IdempotencyId;

		// Token: 0x04000AE4 RID: 2788
		public InventoryItemReference Item;

		// Token: 0x04000AE5 RID: 2789
		public List<PurchasePriceAmount> PriceAmounts;

		// Token: 0x04000AE6 RID: 2790
		public string StoreId;
	}
}
