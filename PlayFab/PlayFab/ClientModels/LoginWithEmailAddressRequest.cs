using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000373 RID: 883
	[Serializable]
	public class LoginWithEmailAddressRequest : PlayFabRequestCommon
	{
		// Token: 0x0400120E RID: 4622
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400120F RID: 4623
		public string Email;

		// Token: 0x04001210 RID: 4624
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001211 RID: 4625
		public string Password;

		// Token: 0x04001212 RID: 4626
		public string TitleId;
	}
}
