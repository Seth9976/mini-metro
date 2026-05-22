using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000231 RID: 561
	[Serializable]
	public class TransferInventoryItemsOperation : PlayFabBaseModel
	{
		// Token: 0x04000B71 RID: 2929
		public int Amount;

		// Token: 0x04000B72 RID: 2930
		public bool DeleteEmptyStacks;

		// Token: 0x04000B73 RID: 2931
		public InventoryItemReference GivingItem;

		// Token: 0x04000B74 RID: 2932
		public InventoryItemReference ReceivingItem;
	}
}
