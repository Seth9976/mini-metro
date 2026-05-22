using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200041C RID: 1052
	[Serializable]
	public class ValidateGooglePlayPurchaseRequest : PlayFabRequestCommon
	{
		// Token: 0x04001476 RID: 5238
		public string CatalogVersion;

		// Token: 0x04001477 RID: 5239
		public string CurrencyCode;

		// Token: 0x04001478 RID: 5240
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001479 RID: 5241
		public uint? PurchasePrice;

		// Token: 0x0400147A RID: 5242
		public string ReceiptJson;

		// Token: 0x0400147B RID: 5243
		public string Signature;
	}
}
