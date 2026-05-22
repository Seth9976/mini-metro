using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E7 RID: 743
	[Serializable]
	public class GetCatalogItemsResult : PlayFabResultCommon
	{
		// Token: 0x0400109D RID: 4253
		public List<CatalogItem> Catalog;
	}
}
