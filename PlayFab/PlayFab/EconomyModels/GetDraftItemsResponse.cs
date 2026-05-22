using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001DF RID: 479
	[Serializable]
	public class GetDraftItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000A63 RID: 2659
		public string ContinuationToken;

		// Token: 0x04000A64 RID: 2660
		public List<CatalogItem> Items;
	}
}
