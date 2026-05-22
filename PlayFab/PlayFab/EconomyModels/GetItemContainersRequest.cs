using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001E8 RID: 488
	[Serializable]
	public class GetItemContainersRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A7F RID: 2687
		public CatalogAlternateId AlternateId;

		// Token: 0x04000A80 RID: 2688
		public string ContinuationToken;

		// Token: 0x04000A81 RID: 2689
		public int Count;

		// Token: 0x04000A82 RID: 2690
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A83 RID: 2691
		public EntityKey Entity;

		// Token: 0x04000A84 RID: 2692
		public string Id;
	}
}
