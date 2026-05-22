using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002C0 RID: 704
	[Serializable]
	public class ConsumePS5EntitlementsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E7D RID: 3709
		public string CatalogVersion;

		// Token: 0x04000E7E RID: 3710
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000E7F RID: 3711
		public PlayStation5Payload MarketplaceSpecificData;
	}
}
