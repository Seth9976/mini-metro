using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000300 RID: 768
	[Serializable]
	public class GetPaymentTokenResult : PlayFabResultCommon
	{
		// Token: 0x040010ED RID: 4333
		public string OrderId;

		// Token: 0x040010EE RID: 4334
		public string ProviderToken;
	}
}
