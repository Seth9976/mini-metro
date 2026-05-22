using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001E0 RID: 480
	[Serializable]
	public class GetEntityDraftItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A65 RID: 2661
		public string ContinuationToken;

		// Token: 0x04000A66 RID: 2662
		public int Count;

		// Token: 0x04000A67 RID: 2663
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A68 RID: 2664
		public EntityKey Entity;

		// Token: 0x04000A69 RID: 2665
		public string Filter;
	}
}
