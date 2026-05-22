using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000212 RID: 530
	[Serializable]
	public class RedeemNintendoEShopInventoryItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B09 RID: 2825
		public string CollectionId;

		// Token: 0x04000B0A RID: 2826
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B0B RID: 2827
		public EntityKey Entity;

		// Token: 0x04000B0C RID: 2828
		public string NintendoServiceAccountIdToken;
	}
}
