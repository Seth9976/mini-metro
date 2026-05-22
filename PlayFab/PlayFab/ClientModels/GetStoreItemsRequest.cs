using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000334 RID: 820
	[Serializable]
	public class GetStoreItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04001152 RID: 4434
		public string CatalogVersion;

		// Token: 0x04001153 RID: 4435
		public string StoreId;
	}
}
