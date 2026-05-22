using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000375 RID: 885
	[Serializable]
	public class LoginWithFacebookRequest : PlayFabRequestCommon
	{
		// Token: 0x0400121A RID: 4634
		public string AccessToken;

		// Token: 0x0400121B RID: 4635
		public bool? CreateAccount;

		// Token: 0x0400121C RID: 4636
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400121D RID: 4637
		public string EncryptedRequest;

		// Token: 0x0400121E RID: 4638
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x0400121F RID: 4639
		public string PlayerSecret;

		// Token: 0x04001220 RID: 4640
		public string TitleId;
	}
}
