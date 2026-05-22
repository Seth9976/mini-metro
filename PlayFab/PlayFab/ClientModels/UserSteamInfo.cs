using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000416 RID: 1046
	[Serializable]
	public class UserSteamInfo : PlayFabBaseModel
	{
		// Token: 0x0400145E RID: 5214
		public TitleActivationStatus? SteamActivationStatus;

		// Token: 0x0400145F RID: 5215
		public string SteamCountry;

		// Token: 0x04001460 RID: 5216
		public Currency? SteamCurrency;

		// Token: 0x04001461 RID: 5217
		public string SteamId;

		// Token: 0x04001462 RID: 5218
		public string SteamName;
	}
}
