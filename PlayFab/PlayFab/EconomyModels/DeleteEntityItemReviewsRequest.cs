using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001CA RID: 458
	[Serializable]
	public class DeleteEntityItemReviewsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A32 RID: 2610
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A33 RID: 2611
		public EntityKey Entity;
	}
}
