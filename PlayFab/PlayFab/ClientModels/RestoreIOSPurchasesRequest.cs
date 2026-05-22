using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003B2 RID: 946
	[Serializable]
	public class RestoreIOSPurchasesRequest : PlayFabRequestCommon
	{
		// Token: 0x04001340 RID: 4928
		public string CatalogVersion;

		// Token: 0x04001341 RID: 4929
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001342 RID: 4930
		public string ReceiptData;
	}
}
