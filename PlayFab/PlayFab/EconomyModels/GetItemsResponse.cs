using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001F5 RID: 501
	[Serializable]
	public class GetItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000AA9 RID: 2729
		public List<CatalogItem> Items;
	}
}
