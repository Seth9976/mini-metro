using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000381 RID: 897
	[Serializable]
	public class LoginWithTwitchRequest : PlayFabRequestCommon
	{
		// Token: 0x04001276 RID: 4726
		public string AccessToken;

		// Token: 0x04001277 RID: 4727
		public bool? CreateAccount;

		// Token: 0x04001278 RID: 4728
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001279 RID: 4729
		public string EncryptedRequest;

		// Token: 0x0400127A RID: 4730
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x0400127B RID: 4731
		public string PlayerSecret;

		// Token: 0x0400127C RID: 4732
		public string TitleId;
	}
}
