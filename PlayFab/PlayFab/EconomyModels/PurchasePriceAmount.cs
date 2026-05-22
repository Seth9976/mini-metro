using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200020A RID: 522
	[Serializable]
	public class PurchasePriceAmount : PlayFabBaseModel
	{
		// Token: 0x04000AE9 RID: 2793
		public int Amount;

		// Token: 0x04000AEA RID: 2794
		public string ItemId;

		// Token: 0x04000AEB RID: 2795
		public string StackId;
	}
}
