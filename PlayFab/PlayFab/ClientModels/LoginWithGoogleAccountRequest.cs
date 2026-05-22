using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000377 RID: 887
	[Serializable]
	public class LoginWithGoogleAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x0400122C RID: 4652
		public bool? CreateAccount;

		// Token: 0x0400122D RID: 4653
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400122E RID: 4654
		public string EncryptedRequest;

		// Token: 0x0400122F RID: 4655
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001230 RID: 4656
		public string PlayerSecret;

		// Token: 0x04001231 RID: 4657
		public string ServerAuthCode;

		// Token: 0x04001232 RID: 4658
		public string TitleId;
	}
}
