using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200022C RID: 556
	[Serializable]
	public class SubtractInventoryItemsOperation : PlayFabBaseModel
	{
		// Token: 0x04000B63 RID: 2915
		public int Amount;

		// Token: 0x04000B64 RID: 2916
		public bool DeleteEmptyStacks;

		// Token: 0x04000B65 RID: 2917
		public InventoryItemReference Item;
	}
}
