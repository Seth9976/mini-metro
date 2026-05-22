using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001F7 RID: 503
	[Serializable]
	public class GetMicrosoftStoreAccessTokensResponse : PlayFabResultCommon
	{
		// Token: 0x04000AAB RID: 2731
		public string CollectionsAccessToken;

		// Token: 0x04000AAC RID: 2732
		public DateTime CollectionsAccessTokenExpirationDate;
	}
}
