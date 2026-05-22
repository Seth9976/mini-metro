using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001CE RID: 462
	[Serializable]
	public class DeleteInventoryItemsOperation : PlayFabBaseModel
	{
		// Token: 0x04000A37 RID: 2615
		public InventoryItemReference Item;
	}
}
