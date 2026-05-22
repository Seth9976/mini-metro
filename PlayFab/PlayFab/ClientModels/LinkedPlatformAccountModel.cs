using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000350 RID: 848
	[Serializable]
	public class LinkedPlatformAccountModel : PlayFabBaseModel
	{
		// Token: 0x04001199 RID: 4505
		public string Email;

		// Token: 0x0400119A RID: 4506
		public LoginIdentityProvider? Platform;

		// Token: 0x0400119B RID: 4507
		public string PlatformUserId;

		// Token: 0x0400119C RID: 4508
		public string Username;
	}
}
