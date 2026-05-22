using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000BE RID: 190
	[Serializable]
	public class GetContainerRegistryCredentialsResponse : PlayFabResultCommon
	{
		// Token: 0x040005A7 RID: 1447
		public string DnsName;

		// Token: 0x040005A8 RID: 1448
		public string Password;

		// Token: 0x040005A9 RID: 1449
		public string Username;
	}
}
