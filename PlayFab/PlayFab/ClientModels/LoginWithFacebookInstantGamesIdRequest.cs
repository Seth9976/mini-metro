using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000374 RID: 884
	[Serializable]
	public class LoginWithFacebookInstantGamesIdRequest : PlayFabRequestCommon
	{
		// Token: 0x04001213 RID: 4627
		public bool? CreateAccount;

		// Token: 0x04001214 RID: 4628
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001215 RID: 4629
		public string EncryptedRequest;

		// Token: 0x04001216 RID: 4630
		public string FacebookInstantGamesSignature;

		// Token: 0x04001217 RID: 4631
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001218 RID: 4632
		public string PlayerSecret;

		// Token: 0x04001219 RID: 4633
		public string TitleId;
	}
}
