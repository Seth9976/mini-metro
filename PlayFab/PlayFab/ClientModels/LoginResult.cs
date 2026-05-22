using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200036F RID: 879
	[Serializable]
	public class LoginResult : PlayFabLoginResultCommon
	{
		// Token: 0x040011EF RID: 4591
		public EntityTokenResponse EntityToken;

		// Token: 0x040011F0 RID: 4592
		public GetPlayerCombinedInfoResultPayload InfoResultPayload;

		// Token: 0x040011F1 RID: 4593
		public DateTime? LastLoginTime;

		// Token: 0x040011F2 RID: 4594
		public bool NewlyCreated;

		// Token: 0x040011F3 RID: 4595
		public string PlayFabId;

		// Token: 0x040011F4 RID: 4596
		public string SessionTicket;

		// Token: 0x040011F5 RID: 4597
		public UserSettings SettingsForUser;

		// Token: 0x040011F6 RID: 4598
		public TreatmentAssignment TreatmentAssignment;
	}
}
