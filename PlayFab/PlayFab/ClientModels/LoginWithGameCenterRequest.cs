using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000376 RID: 886
	[Serializable]
	public class LoginWithGameCenterRequest : PlayFabRequestCommon
	{
		// Token: 0x04001221 RID: 4641
		public bool? CreateAccount;

		// Token: 0x04001222 RID: 4642
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001223 RID: 4643
		public string EncryptedRequest;

		// Token: 0x04001224 RID: 4644
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001225 RID: 4645
		public string PlayerId;

		// Token: 0x04001226 RID: 4646
		public string PlayerSecret;

		// Token: 0x04001227 RID: 4647
		public string PublicKeyUrl;

		// Token: 0x04001228 RID: 4648
		public string Salt;

		// Token: 0x04001229 RID: 4649
		public string Signature;

		// Token: 0x0400122A RID: 4650
		public string Timestamp;

		// Token: 0x0400122B RID: 4651
		public string TitleId;
	}
}
