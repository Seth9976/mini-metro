using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200020E RID: 526
	[Serializable]
	public class RedeemGooglePlayInventoryItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000AFA RID: 2810
		public string CollectionId;

		// Token: 0x04000AFB RID: 2811
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000AFC RID: 2812
		public EntityKey Entity;

		// Token: 0x04000AFD RID: 2813
		public List<GooglePlayProductPurchase> Purchases;
	}
}
