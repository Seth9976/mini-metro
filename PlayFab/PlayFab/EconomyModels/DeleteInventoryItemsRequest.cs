using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001CF RID: 463
	[Serializable]
	public class DeleteInventoryItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A38 RID: 2616
		public string CollectionId;

		// Token: 0x04000A39 RID: 2617
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A3A RID: 2618
		public EntityKey Entity;

		// Token: 0x04000A3B RID: 2619
		public string IdempotencyId;

		// Token: 0x04000A3C RID: 2620
		public InventoryItemReference Item;
	}
}
