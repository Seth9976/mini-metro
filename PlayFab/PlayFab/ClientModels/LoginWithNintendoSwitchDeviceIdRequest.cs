using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200037C RID: 892
	[Serializable]
	public class LoginWithNintendoSwitchDeviceIdRequest : PlayFabRequestCommon
	{
		// Token: 0x04001252 RID: 4690
		public bool? CreateAccount;

		// Token: 0x04001253 RID: 4691
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001254 RID: 4692
		public string EncryptedRequest;

		// Token: 0x04001255 RID: 4693
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001256 RID: 4694
		public string NintendoSwitchDeviceId;

		// Token: 0x04001257 RID: 4695
		public string PlayerSecret;

		// Token: 0x04001258 RID: 4696
		public string TitleId;
	}
}
