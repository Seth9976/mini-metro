using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000335 RID: 821
	[Serializable]
	public class GetStoreItemsResult : PlayFabResultCommon
	{
		// Token: 0x04001154 RID: 4436
		public string CatalogVersion;

		// Token: 0x04001155 RID: 4437
		public StoreMarketingModel MarketingData;

		// Token: 0x04001156 RID: 4438
		public SourceType? Source;

		// Token: 0x04001157 RID: 4439
		public List<StoreItem> Store;

		// Token: 0x04001158 RID: 4440
		public string StoreId;
	}
}
