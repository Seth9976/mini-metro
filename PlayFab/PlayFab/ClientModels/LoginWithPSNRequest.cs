using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200037F RID: 895
	[Serializable]
	public class LoginWithPSNRequest : PlayFabRequestCommon
	{
		// Token: 0x04001266 RID: 4710
		public string AuthCode;

		// Token: 0x04001267 RID: 4711
		public bool? CreateAccount;

		// Token: 0x04001268 RID: 4712
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001269 RID: 4713
		public string EncryptedRequest;

		// Token: 0x0400126A RID: 4714
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x0400126B RID: 4715
		public int? IssuerId;

		// Token: 0x0400126C RID: 4716
		public string PlayerSecret;

		// Token: 0x0400126D RID: 4717
		public string RedirectUri;

		// Token: 0x0400126E RID: 4718
		public string TitleId;
	}
}
