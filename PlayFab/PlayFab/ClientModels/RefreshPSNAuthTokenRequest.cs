using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200039F RID: 927
	[Serializable]
	public class RefreshPSNAuthTokenRequest : PlayFabRequestCommon
	{
		// Token: 0x04001312 RID: 4882
		public string AuthCode;

		// Token: 0x04001313 RID: 4883
		public int? IssuerId;

		// Token: 0x04001314 RID: 4884
		public string RedirectUri;
	}
}
