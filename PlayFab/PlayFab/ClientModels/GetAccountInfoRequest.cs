using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E2 RID: 738
	[Serializable]
	public class GetAccountInfoRequest : PlayFabRequestCommon
	{
		// Token: 0x04001094 RID: 4244
		public string Email;

		// Token: 0x04001095 RID: 4245
		public string PlayFabId;

		// Token: 0x04001096 RID: 4246
		public string TitleDisplayName;

		// Token: 0x04001097 RID: 4247
		public string Username;
	}
}
