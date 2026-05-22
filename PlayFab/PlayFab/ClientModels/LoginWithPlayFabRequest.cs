using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200037E RID: 894
	[Serializable]
	public class LoginWithPlayFabRequest : PlayFabRequestCommon
	{
		// Token: 0x04001261 RID: 4705
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001262 RID: 4706
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001263 RID: 4707
		public string Password;

		// Token: 0x04001264 RID: 4708
		public string TitleId;

		// Token: 0x04001265 RID: 4709
		public string Username;
	}
}
