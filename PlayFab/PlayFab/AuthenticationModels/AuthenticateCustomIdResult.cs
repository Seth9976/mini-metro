using System;
using PlayFab.SharedModels;

namespace PlayFab.AuthenticationModels
{
	// Token: 0x0200042F RID: 1071
	[Serializable]
	public class AuthenticateCustomIdResult : PlayFabResultCommon
	{
		// Token: 0x04001771 RID: 6001
		public EntityTokenResponse EntityToken;

		// Token: 0x04001772 RID: 6002
		public bool NewlyCreated;
	}
}
