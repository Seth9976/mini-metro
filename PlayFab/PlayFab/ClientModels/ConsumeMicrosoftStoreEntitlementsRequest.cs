using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002BE RID: 702
	[Serializable]
	public class ConsumeMicrosoftStoreEntitlementsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E79 RID: 3705
		public string CatalogVersion;

		// Token: 0x04000E7A RID: 3706
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000E7B RID: 3707
		public MicrosoftStorePayload MarketplaceSpecificData;
	}
}
