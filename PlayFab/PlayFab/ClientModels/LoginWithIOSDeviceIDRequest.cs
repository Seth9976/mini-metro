using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000379 RID: 889
	[Serializable]
	public class LoginWithIOSDeviceIDRequest : PlayFabRequestCommon
	{
		// Token: 0x0400123A RID: 4666
		public bool? CreateAccount;

		// Token: 0x0400123B RID: 4667
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400123C RID: 4668
		public string DeviceId;

		// Token: 0x0400123D RID: 4669
		public string DeviceModel;

		// Token: 0x0400123E RID: 4670
		public string EncryptedRequest;

		// Token: 0x0400123F RID: 4671
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04001240 RID: 4672
		public string OS;

		// Token: 0x04001241 RID: 4673
		public string PlayerSecret;

		// Token: 0x04001242 RID: 4674
		public string TitleId;
	}
}
