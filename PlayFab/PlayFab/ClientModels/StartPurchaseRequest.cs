using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003BF RID: 959
	[Serializable]
	public class StartPurchaseRequest : PlayFabRequestCommon
	{
		// Token: 0x04001365 RID: 4965
		public string CatalogVersion;

		// Token: 0x04001366 RID: 4966
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001367 RID: 4967
		public List<ItemPurchaseRequest> Items;

		// Token: 0x04001368 RID: 4968
		public string StoreId;
	}
}
