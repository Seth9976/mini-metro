using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000210 RID: 528
	[Serializable]
	public class RedeemMicrosoftStoreInventoryItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B01 RID: 2817
		public string CollectionId;

		// Token: 0x04000B02 RID: 2818
		public string CollectionsIdKey;

		// Token: 0x04000B03 RID: 2819
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B04 RID: 2820
		public EntityKey Entity;

		// Token: 0x04000B05 RID: 2821
		public string XboxToken;
	}
}
