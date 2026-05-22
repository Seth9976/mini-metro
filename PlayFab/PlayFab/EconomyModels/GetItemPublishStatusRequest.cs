using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001EC RID: 492
	[Serializable]
	public class GetItemPublishStatusRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A8B RID: 2699
		public CatalogAlternateId AlternateId;

		// Token: 0x04000A8C RID: 2700
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A8D RID: 2701
		public EntityKey Entity;

		// Token: 0x04000A8E RID: 2702
		public string Id;
	}
}
