using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200021C RID: 540
	[Serializable]
	public class ReportItemReviewRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B2B RID: 2859
		public CatalogAlternateId AlternateId;

		// Token: 0x04000B2C RID: 2860
		public ConcernCategory? ConcernCategory;

		// Token: 0x04000B2D RID: 2861
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B2E RID: 2862
		public EntityKey Entity;

		// Token: 0x04000B2F RID: 2863
		public string ItemId;

		// Token: 0x04000B30 RID: 2864
		public string Reason;

		// Token: 0x04000B31 RID: 2865
		public string ReviewId;
	}
}
