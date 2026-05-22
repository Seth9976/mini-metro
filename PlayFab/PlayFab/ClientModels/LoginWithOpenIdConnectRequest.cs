using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200037D RID: 893
	[Serializable]
	public class LoginWithOpenIdConnectRequest : PlayFabRequestCommon
	{
		// Token: 0x04001259 RID: 4697
		public string ConnectionId;

		// Token: 0x0400125A RID: 4698
		public bool? CreateAccount;

		// Token: 0x0400125B RID: 4699
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400125C RID: 4700
		public string EncryptedRequest;

		// Token: 0x0400125D RID: 4701
		public string IdToken;

		// Token: 0x0400125E RID: 4702
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x0400125F RID: 4703
		public string PlayerSecret;

		// Token: 0x04001260 RID: 4704
		public string TitleId;
	}
}
