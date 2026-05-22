using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000224 RID: 548
	[Serializable]
	public class SearchItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000B51 RID: 2897
		public string ContinuationToken;

		// Token: 0x04000B52 RID: 2898
		public List<CatalogItem> Items;
	}
}
