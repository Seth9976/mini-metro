using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000382 RID: 898
	[Serializable]
	public class LoginWithXboxRequest : PlayFabRequestCommon
	{
		// Token: 0x0400127D RID: 4733
		public bool? CreateAccount;

		// Token: 0x0400127E RID: 4734
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400127F RID: 4735
		public string EncryptedRequest;

		// Token: 0x04001280 RID: 4736
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001281 RID: 4737
		public string PlayerSecret;

		// Token: 0x04001282 RID: 4738
		public string TitleId;

		// Token: 0x04001283 RID: 4739
		public string XboxToken;
	}
}
