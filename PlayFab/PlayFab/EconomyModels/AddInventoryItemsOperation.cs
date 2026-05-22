using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001B1 RID: 433
	[Serializable]
	public class AddInventoryItemsOperation : PlayFabBaseModel
	{
		// Token: 0x040008DC RID: 2268
		public int Amount;

		// Token: 0x040008DD RID: 2269
		public InventoryItemReference Item;
	}
}
