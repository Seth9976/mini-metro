using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000255 RID: 597
	[Serializable]
	public class ContactEmailInfoModel : PlayFabBaseModel
	{
		// Token: 0x04000BE0 RID: 3040
		public string EmailAddress;

		// Token: 0x04000BE1 RID: 3041
		public string Name;

		// Token: 0x04000BE2 RID: 3042
		public EmailVerificationStatus? VerificationStatus;
	}
}
