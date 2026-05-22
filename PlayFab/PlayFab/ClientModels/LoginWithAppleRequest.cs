using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000371 RID: 881
	[Serializable]
	public class LoginWithAppleRequest : PlayFabRequestCommon
	{
		// Token: 0x04001200 RID: 4608
		public bool? CreateAccount;

		// Token: 0x04001201 RID: 4609
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001202 RID: 4610
		public string EncryptedRequest;

		// Token: 0x04001203 RID: 4611
		public string IdentityToken;

		// Token: 0x04001204 RID: 4612
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001205 RID: 4613
		public string PlayerSecret;

		// Token: 0x04001206 RID: 4614
		public string TitleId;
	}
}
