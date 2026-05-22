using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001F0 RID: 496
	[Serializable]
	public class GetItemReviewsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A96 RID: 2710
		public CatalogAlternateId AlternateId;

		// Token: 0x04000A97 RID: 2711
		public string ContinuationToken;

		// Token: 0x04000A98 RID: 2712
		public int Count;

		// Token: 0x04000A99 RID: 2713
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A9A RID: 2714
		public string Id;

		// Token: 0x04000A9B RID: 2715
		public string OrderBy;
	}
}
