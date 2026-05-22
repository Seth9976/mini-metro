using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200020C RID: 524
	[Serializable]
	public class RedeemAppleAppStoreInventoryItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000AF3 RID: 2803
		public string CollectionId;

		// Token: 0x04000AF4 RID: 2804
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000AF5 RID: 2805
		public EntityKey Entity;

		// Token: 0x04000AF6 RID: 2806
		public string Receipt;
	}
}
