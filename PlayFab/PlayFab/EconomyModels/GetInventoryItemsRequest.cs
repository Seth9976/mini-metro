using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001E6 RID: 486
	[Serializable]
	public class GetInventoryItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A77 RID: 2679
		public string CollectionId;

		// Token: 0x04000A78 RID: 2680
		public string ContinuationToken;

		// Token: 0x04000A79 RID: 2681
		public int Count;

		// Token: 0x04000A7A RID: 2682
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A7B RID: 2683
		public EntityKey Entity;

		// Token: 0x04000A7C RID: 2684
		public string Filter;
	}
}
