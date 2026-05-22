using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200033C RID: 828
	[Serializable]
	public class GetTitlePublicKeyRequest : PlayFabRequestCommon
	{
		// Token: 0x0400115F RID: 4447
		public string TitleId;

		// Token: 0x04001160 RID: 4448
		public string TitleSharedSecret;
	}
}
