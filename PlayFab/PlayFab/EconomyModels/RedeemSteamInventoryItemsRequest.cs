using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000216 RID: 534
	[Serializable]
	public class RedeemSteamInventoryItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B18 RID: 2840
		public string CollectionId;

		// Token: 0x04000B19 RID: 2841
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B1A RID: 2842
		public EntityKey Entity;
	}
}
