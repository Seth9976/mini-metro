using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000420 RID: 1056
	[Serializable]
	public class ValidateWindowsReceiptRequest : PlayFabRequestCommon
	{
		// Token: 0x04001483 RID: 5251
		public string CatalogVersion;

		// Token: 0x04001484 RID: 5252
		public string CurrencyCode;

		// Token: 0x04001485 RID: 5253
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001486 RID: 5254
		public uint PurchasePrice;

		// Token: 0x04001487 RID: 5255
		public string Receipt;
	}
}
