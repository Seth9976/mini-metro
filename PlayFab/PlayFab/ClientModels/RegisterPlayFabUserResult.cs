using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003A5 RID: 933
	[Serializable]
	public class RegisterPlayFabUserResult : PlayFabLoginResultCommon
	{
		// Token: 0x0400132E RID: 4910
		public EntityTokenResponse EntityToken;

		// Token: 0x0400132F RID: 4911
		public string PlayFabId;

		// Token: 0x04001330 RID: 4912
		public string SessionTicket;

		// Token: 0x04001331 RID: 4913
		public UserSettings SettingsForUser;

		// Token: 0x04001332 RID: 4914
		public string Username;
	}
}
