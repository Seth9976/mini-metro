using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001F1 RID: 497
	[Serializable]
	public class GetItemReviewsResponse : PlayFabResultCommon
	{
		// Token: 0x04000A9C RID: 2716
		public string ContinuationToken;

		// Token: 0x04000A9D RID: 2717
		public List<Review> Reviews;
	}
}
