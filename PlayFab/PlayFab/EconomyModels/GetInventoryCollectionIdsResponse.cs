using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001E5 RID: 485
	[Serializable]
	public class GetInventoryCollectionIdsResponse : PlayFabResultCommon
	{
		// Token: 0x04000A75 RID: 2677
		public List<string> CollectionIds;

		// Token: 0x04000A76 RID: 2678
		public string ContinuationToken;
	}
}
