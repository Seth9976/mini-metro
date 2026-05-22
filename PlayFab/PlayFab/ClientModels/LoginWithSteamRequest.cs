using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000380 RID: 896
	[Serializable]
	public class LoginWithSteamRequest : PlayFabRequestCommon
	{
		// Token: 0x0400126F RID: 4719
		public bool? CreateAccount;

		// Token: 0x04001270 RID: 4720
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001271 RID: 4721
		public string EncryptedRequest;

		// Token: 0x04001272 RID: 4722
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001273 RID: 4723
		public string PlayerSecret;

		// Token: 0x04001274 RID: 4724
		public string SteamTicket;

		// Token: 0x04001275 RID: 4725
		public string TitleId;
	}
}
