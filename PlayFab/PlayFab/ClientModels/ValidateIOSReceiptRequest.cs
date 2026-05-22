using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200041E RID: 1054
	[Serializable]
	public class ValidateIOSReceiptRequest : PlayFabRequestCommon
	{
		// Token: 0x0400147D RID: 5245
		public string CatalogVersion;

		// Token: 0x0400147E RID: 5246
		public string CurrencyCode;

		// Token: 0x0400147F RID: 5247
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001480 RID: 5248
		public int PurchasePrice;

		// Token: 0x04001481 RID: 5249
		public string ReceiptData;
	}
}
