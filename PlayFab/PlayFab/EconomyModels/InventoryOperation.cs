using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001FE RID: 510
	[Serializable]
	public class InventoryOperation : PlayFabBaseModel
	{
		// Token: 0x04000ABF RID: 2751
		public AddInventoryItemsOperation Add;

		// Token: 0x04000AC0 RID: 2752
		public DeleteInventoryItemsOperation Delete;

		// Token: 0x04000AC1 RID: 2753
		public PurchaseInventoryItemsOperation Purchase;

		// Token: 0x04000AC2 RID: 2754
		public SubtractInventoryItemsOperation Subtract;

		// Token: 0x04000AC3 RID: 2755
		public TransferInventoryItemsOperation Transfer;

		// Token: 0x04000AC4 RID: 2756
		public UpdateInventoryItemsOperation Update;
	}
}
