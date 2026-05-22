using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000229 RID: 553
	[Serializable]
	public class SubmitItemReviewVoteRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B5C RID: 2908
		public CatalogAlternateId AlternateId;

		// Token: 0x04000B5D RID: 2909
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B5E RID: 2910
		public EntityKey Entity;

		// Token: 0x04000B5F RID: 2911
		public string ItemId;

		// Token: 0x04000B60 RID: 2912
		public string ReviewId;

		// Token: 0x04000B61 RID: 2913
		public HelpfulnessVote? Vote;
	}
}
