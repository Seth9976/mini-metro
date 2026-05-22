using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000378 RID: 888
	[Serializable]
	public class LoginWithGooglePlayGamesServicesRequest : PlayFabRequestCommon
	{
		// Token: 0x04001233 RID: 4659
		public bool? CreateAccount;

		// Token: 0x04001234 RID: 4660
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001235 RID: 4661
		public string EncryptedRequest;

		// Token: 0x04001236 RID: 4662
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001237 RID: 4663
		public string PlayerSecret;

		// Token: 0x04001238 RID: 4664
		public string ServerAuthCode;

		// Token: 0x04001239 RID: 4665
		public string TitleId;
	}
}
