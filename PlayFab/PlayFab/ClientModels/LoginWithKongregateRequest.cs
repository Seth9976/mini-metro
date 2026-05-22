using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200037A RID: 890
	[Serializable]
	public class LoginWithKongregateRequest : PlayFabRequestCommon
	{
		// Token: 0x04001243 RID: 4675
		public string AuthTicket;

		// Token: 0x04001244 RID: 4676
		public bool? CreateAccount;

		// Token: 0x04001245 RID: 4677
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001246 RID: 4678
		public string EncryptedRequest;

		// Token: 0x04001247 RID: 4679
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001248 RID: 4680
		public string KongregateId;

		// Token: 0x04001249 RID: 4681
		public string PlayerSecret;

		// Token: 0x0400124A RID: 4682
		public string TitleId;
	}
}
