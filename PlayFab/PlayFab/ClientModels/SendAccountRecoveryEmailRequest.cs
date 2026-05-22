using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003B7 RID: 951
	[Serializable]
	public class SendAccountRecoveryEmailRequest : PlayFabRequestCommon
	{
		// Token: 0x04001351 RID: 4945
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001352 RID: 4946
		public string Email;

		// Token: 0x04001353 RID: 4947
		public string EmailTemplateId;

		// Token: 0x04001354 RID: 4948
		public string TitleId;
	}
}
