using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200040B RID: 1035
	[Serializable]
	public class UserGoogleInfo : PlayFabBaseModel
	{
		// Token: 0x0400142F RID: 5167
		public string GoogleEmail;

		// Token: 0x04001430 RID: 5168
		public string GoogleGender;

		// Token: 0x04001431 RID: 5169
		public string GoogleId;

		// Token: 0x04001432 RID: 5170
		public string GoogleLocale;

		// Token: 0x04001433 RID: 5171
		public string GoogleName;
	}
}
