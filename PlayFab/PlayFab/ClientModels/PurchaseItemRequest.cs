using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000398 RID: 920
	[Serializable]
	public class PurchaseItemRequest : PlayFabRequestCommon
	{
		// Token: 0x040012FC RID: 4860
		public string CatalogVersion;

		// Token: 0x040012FD RID: 4861
		public string CharacterId;

		// Token: 0x040012FE RID: 4862
		public Dictionary<string, string> CustomTags;

		// Token: 0x040012FF RID: 4863
		public string ItemId;

		// Token: 0x04001300 RID: 4864
		public int Price;

		// Token: 0x04001301 RID: 4865
		public string StoreId;

		// Token: 0x04001302 RID: 4866
		public string VirtualCurrency;
	}
}
