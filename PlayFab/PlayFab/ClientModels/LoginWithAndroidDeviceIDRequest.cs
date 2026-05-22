using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000370 RID: 880
	[Serializable]
	public class LoginWithAndroidDeviceIDRequest : PlayFabRequestCommon
	{
		// Token: 0x040011F7 RID: 4599
		public string AndroidDevice;

		// Token: 0x040011F8 RID: 4600
		public string AndroidDeviceId;

		// Token: 0x040011F9 RID: 4601
		public bool? CreateAccount;

		// Token: 0x040011FA RID: 4602
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011FB RID: 4603
		public string EncryptedRequest;

		// Token: 0x040011FC RID: 4604
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x040011FD RID: 4605
		public string OS;

		// Token: 0x040011FE RID: 4606
		public string PlayerSecret;

		// Token: 0x040011FF RID: 4607
		public string TitleId;
	}
}
