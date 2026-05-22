using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001FC RID: 508
	[Serializable]
	public class InventoryItem : PlayFabBaseModel
	{
		// Token: 0x04000AB8 RID: 2744
		public int Amount;

		// Token: 0x04000AB9 RID: 2745
		public string Id;

		// Token: 0x04000ABA RID: 2746
		public string StackId;

		// Token: 0x04000ABB RID: 2747
		public string Type;
	}
}
