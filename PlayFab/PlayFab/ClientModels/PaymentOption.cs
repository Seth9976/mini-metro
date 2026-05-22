using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000391 RID: 913
	[Serializable]
	public class PaymentOption : PlayFabBaseModel
	{
		// Token: 0x040012C4 RID: 4804
		public string Currency;

		// Token: 0x040012C5 RID: 4805
		public uint Price;

		// Token: 0x040012C6 RID: 4806
		public string ProviderName;

		// Token: 0x040012C7 RID: 4807
		public uint StoreCredit;
	}
}
