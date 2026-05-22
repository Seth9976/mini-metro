using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003BB RID: 955
	[Serializable]
	public class SetPlayerSecretRequest : PlayFabRequestCommon
	{
		// Token: 0x04001357 RID: 4951
		public string EncryptedRequest;

		// Token: 0x04001358 RID: 4952
		public string PlayerSecret;
	}
}
