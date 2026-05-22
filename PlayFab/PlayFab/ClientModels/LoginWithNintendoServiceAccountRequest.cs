using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200037B RID: 891
	[Serializable]
	public class LoginWithNintendoServiceAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x0400124B RID: 4683
		public bool? CreateAccount;

		// Token: 0x0400124C RID: 4684
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400124D RID: 4685
		public string EncryptedRequest;

		// Token: 0x0400124E RID: 4686
		public string IdentityToken;

		// Token: 0x0400124F RID: 4687
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001250 RID: 4688
		public string PlayerSecret;

		// Token: 0x04001251 RID: 4689
		public string TitleId;
	}
}
