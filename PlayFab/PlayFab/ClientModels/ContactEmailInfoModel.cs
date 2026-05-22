using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002C6 RID: 710
	[Serializable]
	public class ContactEmailInfoModel : PlayFabBaseModel
	{
		// Token: 0x04000E89 RID: 3721
		public string EmailAddress;

		// Token: 0x04000E8A RID: 3722
		public string Name;

		// Token: 0x04000E8B RID: 3723
		public EmailVerificationStatus? VerificationStatus;
	}
}
