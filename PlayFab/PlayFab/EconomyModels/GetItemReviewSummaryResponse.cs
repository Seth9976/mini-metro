using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001F3 RID: 499
	[Serializable]
	public class GetItemReviewSummaryResponse : PlayFabResultCommon
	{
		// Token: 0x04000AA1 RID: 2721
		public Review LeastFavorableReview;

		// Token: 0x04000AA2 RID: 2722
		public Review MostFavorableReview;

		// Token: 0x04000AA3 RID: 2723
		public Rating Rating;

		// Token: 0x04000AA4 RID: 2724
		public int ReviewsCount;
	}
}
