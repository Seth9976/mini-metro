using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000232 RID: 562
	[Serializable]
	public class TransferInventoryItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B75 RID: 2933
		public int Amount;

		// Token: 0x04000B76 RID: 2934
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B77 RID: 2935
		public bool DeleteEmptyStacks;

		// Token: 0x04000B78 RID: 2936
		public string GivingCollectionId;

		// Token: 0x04000B79 RID: 2937
		public EntityKey GivingEntity;

		// Token: 0x04000B7A RID: 2938
		public InventoryItemReference GivingItem;

		// Token: 0x04000B7B RID: 2939
		public string IdempotencyId;

		// Token: 0x04000B7C RID: 2940
		public string ReceivingCollectionId;

		// Token: 0x04000B7D RID: 2941
		public EntityKey ReceivingEntity;

		// Token: 0x04000B7E RID: 2942
		public InventoryItemReference ReceivingItem;
	}
}
