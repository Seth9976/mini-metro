using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000206 RID: 518
	[Serializable]
	public class PurchaseInventoryItemsOperation : PlayFabBaseModel
	{
		// Token: 0x04000AD9 RID: 2777
		public int Amount;

		// Token: 0x04000ADA RID: 2778
		public bool DeleteEmptyStacks;

		// Token: 0x04000ADB RID: 2779
		public InventoryItemReference Item;

		// Token: 0x04000ADC RID: 2780
		public List<PurchasePriceAmount> PriceAmounts;

		// Token: 0x04000ADD RID: 2781
		public string StoreId;
	}
}
