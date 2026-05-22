using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001F2 RID: 498
	[Serializable]
	public class GetItemReviewSummaryRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A9E RID: 2718
		public CatalogAlternateId AlternateId;

		// Token: 0x04000A9F RID: 2719
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000AA0 RID: 2720
		public string Id;
	}
}
