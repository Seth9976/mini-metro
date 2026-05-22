using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001E4 RID: 484
	[Serializable]
	public class GetInventoryCollectionIdsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A71 RID: 2673
		public string ContinuationToken;

		// Token: 0x04000A72 RID: 2674
		public int Count;

		// Token: 0x04000A73 RID: 2675
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A74 RID: 2676
		public EntityKey Entity;
	}
}
