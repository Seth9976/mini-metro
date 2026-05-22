using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200022D RID: 557
	[Serializable]
	public class SubtractInventoryItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B66 RID: 2918
		public int Amount;

		// Token: 0x04000B67 RID: 2919
		public string CollectionId;

		// Token: 0x04000B68 RID: 2920
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B69 RID: 2921
		public bool DeleteEmptyStacks;

		// Token: 0x04000B6A RID: 2922
		public EntityKey Entity;

		// Token: 0x04000B6B RID: 2923
		public string IdempotencyId;

		// Token: 0x04000B6C RID: 2924
		public InventoryItemReference Item;
	}
}
