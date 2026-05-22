using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001E2 RID: 482
	[Serializable]
	public class GetEntityItemReviewRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A6C RID: 2668
		public CatalogAlternateId AlternateId;

		// Token: 0x04000A6D RID: 2669
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A6E RID: 2670
		public EntityKey Entity;

		// Token: 0x04000A6F RID: 2671
		public string Id;
	}
}
