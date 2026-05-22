using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003A4 RID: 932
	[Serializable]
	public class RegisterPlayFabUserRequest : PlayFabRequestCommon
	{
		// Token: 0x04001324 RID: 4900
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001325 RID: 4901
		public string DisplayName;

		// Token: 0x04001326 RID: 4902
		public string Email;

		// Token: 0x04001327 RID: 4903
		public string EncryptedRequest;

		// Token: 0x04001328 RID: 4904
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001329 RID: 4905
		public string Password;

		// Token: 0x0400132A RID: 4906
		public string PlayerSecret;

		// Token: 0x0400132B RID: 4907
		public bool? RequireBothUsernameAndEmail;

		// Token: 0x0400132C RID: 4908
		public string TitleId;

		// Token: 0x0400132D RID: 4909
		public string Username;
	}
}
