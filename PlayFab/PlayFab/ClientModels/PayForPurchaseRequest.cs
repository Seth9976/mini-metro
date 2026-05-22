using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200038F RID: 911
	[Serializable]
	public class PayForPurchaseRequest : PlayFabRequestCommon
	{
		// Token: 0x040012B5 RID: 4789
		public string Currency;

		// Token: 0x040012B6 RID: 4790
		public Dictionary<string, string> CustomTags;

		// Token: 0x040012B7 RID: 4791
		public string OrderId;

		// Token: 0x040012B8 RID: 4792
		public string ProviderName;

		// Token: 0x040012B9 RID: 4793
		public string ProviderTransactionId;
	}
}
