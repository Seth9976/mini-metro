using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200041A RID: 1050
	[Serializable]
	public class ValidateAmazonReceiptRequest : PlayFabRequestCommon
	{
		// Token: 0x0400146F RID: 5231
		public string CatalogVersion;

		// Token: 0x04001470 RID: 5232
		public string CurrencyCode;

		// Token: 0x04001471 RID: 5233
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001472 RID: 5234
		public int PurchasePrice;

		// Token: 0x04001473 RID: 5235
		public string ReceiptId;

		// Token: 0x04001474 RID: 5236
		public string UserId;
	}
}
