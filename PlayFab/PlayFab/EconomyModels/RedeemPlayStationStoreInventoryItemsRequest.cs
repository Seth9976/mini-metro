using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000214 RID: 532
	[Serializable]
	public class RedeemPlayStationStoreInventoryItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B10 RID: 2832
		public string AuthorizationCode;

		// Token: 0x04000B11 RID: 2833
		public string CollectionId;

		// Token: 0x04000B12 RID: 2834
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B13 RID: 2835
		public EntityKey Entity;

		// Token: 0x04000B14 RID: 2836
		public string ServiceLabel;
	}
}
