using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000093 RID: 147
	[Serializable]
	public class CreateRemoteUserResponse : PlayFabResultCommon
	{
		// Token: 0x0400050E RID: 1294
		public DateTime? ExpirationTime;

		// Token: 0x0400050F RID: 1295
		public string Password;

		// Token: 0x04000510 RID: 1296
		public string Username;
	}
}
