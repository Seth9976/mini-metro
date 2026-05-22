using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001E1 RID: 481
	[Serializable]
	public class GetEntityDraftItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000A6A RID: 2666
		public string ContinuationToken;

		// Token: 0x04000A6B RID: 2667
		public List<CatalogItem> Items;
	}
}
