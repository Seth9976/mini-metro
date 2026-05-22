using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000239 RID: 569
	[Serializable]
	public class UpdateInventoryItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B89 RID: 2953
		public string CollectionId;

		// Token: 0x04000B8A RID: 2954
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B8B RID: 2955
		public EntityKey Entity;

		// Token: 0x04000B8C RID: 2956
		public string IdempotencyId;

		// Token: 0x04000B8D RID: 2957
		public InventoryItem Item;
	}
}
