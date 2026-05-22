using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200021A RID: 538
	[Serializable]
	public class ReportItemRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B25 RID: 2853
		public CatalogAlternateId AlternateId;

		// Token: 0x04000B26 RID: 2854
		public ConcernCategory? ConcernCategory;

		// Token: 0x04000B27 RID: 2855
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B28 RID: 2856
		public EntityKey Entity;

		// Token: 0x04000B29 RID: 2857
		public string Id;

		// Token: 0x04000B2A RID: 2858
		public string Reason;
	}
}
