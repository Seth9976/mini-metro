using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000372 RID: 882
	[Serializable]
	public class LoginWithCustomIDRequest : PlayFabRequestCommon
	{
		// Token: 0x04001207 RID: 4615
		public bool? CreateAccount;

		// Token: 0x04001208 RID: 4616
		public string CustomId;

		// Token: 0x04001209 RID: 4617
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400120A RID: 4618
		public string EncryptedRequest;

		// Token: 0x0400120B RID: 4619
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x0400120C RID: 4620
		public string PlayerSecret;

		// Token: 0x0400120D RID: 4621
		public string TitleId;
	}
}
