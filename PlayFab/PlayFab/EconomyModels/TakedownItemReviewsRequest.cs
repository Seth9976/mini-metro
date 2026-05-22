using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200022F RID: 559
	[Serializable]
	public class TakedownItemReviewsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B6F RID: 2927
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B70 RID: 2928
		public List<ReviewTakedown> Reviews;
	}
}
