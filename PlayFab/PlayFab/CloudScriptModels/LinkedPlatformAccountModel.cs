using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000264 RID: 612
	[Serializable]
	public class LinkedPlatformAccountModel : PlayFabBaseModel
	{
		// Token: 0x04000D16 RID: 3350
		public string Email;

		// Token: 0x04000D17 RID: 3351
		public LoginIdentityProvider? Platform;

		// Token: 0x04000D18 RID: 3352
		public string PlatformUserId;

		// Token: 0x04000D19 RID: 3353
		public string Username;
	}
}
